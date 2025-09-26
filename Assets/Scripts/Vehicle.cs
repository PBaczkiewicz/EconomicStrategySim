using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Malfunction;

public class Vehicle : MonoBehaviour
{
    public City currentCity;
    public City destinationCity;
    public Player owner;

    public Queue<City> cityQueue = new Queue<City>(); //TO DO - zaimplementować kolejkowanie podróży

    public float speed = 5f;
    public bool moving = false;
    public bool Moving
    {
        get
        {
            return moving;
        }
        set
        {
            moving = value;
            if (moving) this.GetComponent<SpriteRenderer>().enabled = true;
            else this.GetComponent<SpriteRenderer>().enabled = false;
        }
    }
    //public float LengthOccupied = 0f; //długość pojazdu zajęta przez ładunki
    public List<Cargo> cargos = new List<Cargo>(); // lista ładunków, które pojazd przewiozi

    public UIVehicleList uiVehicleList;
    public UIVehiclePanelController uiVehiclePanel;

    [Header("Vehicle designation")]
    public string vehicleName = "Pojazd123";
    public VehicleType type;

    [Header("Load bay dimensions")]
    public float length = 4f; // długość pojazdu w metrach
    public float width = 2.45f; // szerokość pojazdu w metrach
    public float height = 2.6f; // wysokość pojazdu w metrach
    public float maxLoadWeight = 10000f; // maksymalna ładowność w kg


    //public float emptyWeight = 3000f; // waga pojazdu bez ładunku w kg

    [Header("Vehicle characteristics")]
    public float baseFuelUsage = 22f; // spalanie na 100km
    public int mileage = 200000; // przebieg w km
    public int maximumSpeed = 90;
    public float failureIncreasePerKm = 0.05f; // wzrost awaryjności na 1000km

    public float maximumFuelTank = 200f; // pojemność zbiornika paliwa
    public float baseFailureRate = 1f;

    [Header("Vehicle stats")]
    public float currentFuelUsage = 0f;
    public float currentFailureRate = 0f;
    public int currentMaximumSpeed = 90;
    public float currentSpeed = 0f;
    public float currentFuel = 200f;
    public List<Malfunction> malfunctions = new List<Malfunction>();
    public List<Cargo.CargoRequirement> requirementsMet = new List<Cargo.CargoRequirement>();
    public float CargoWeight
    {
        get
        {
            float sum = 0f;
            foreach (var x in cargos)
            {
                sum += x.totalWeight;
            }
            return sum;
        }
    }
    public float LengthOccupied
    {
        get
        {
            float length = 0f;
            foreach (var c in cargos)
            {
                length += CheckCargoSizeRequired(c);
            }
            return length;
        }
    }
    public float Cubics
    {
        get
        {
            return length * width * height;
        }
    }
    public int GetVehicleFullness
    {
        get
        {
            return (int)((LengthOccupied / length) * 100f);
        }
    }
    public string GetDestinationCities
    {
        get
        {
            return string.Join(", ", cargos.Select(x => x.destinationCity.cityName).Distinct());
        }
    }

    [Header("Transit time")]
    private Route currentRoute;
    private Vector3[] routePoints;
    private float progress = 0f; // 0 = start, 1 = koniec
    private float travelTimeSeconds; // ile sekund gry trwa przejazd
    private City startCity, endCity;
    private Queue<Route> remainingRoutes = new Queue<Route>();
    private City nextCity;
    private void Awake()
    {
        InitializeParts();
        //AddTestCargo(false);
        //AddTestCargo(true);
    }

    private void AddTestCargo(bool layer)
    {
        Cargo cargo = new Cargo
        {
            vehicle = this,
            sourceCity = currentCity,
            destinationCity = currentCity,
            cargoNameKey = "Testowy ładunek",
            amount = 6,
            packageSize = new(0.8f, 1.2f, 1f),
            loadingTime = 1f,
            unloadingTime = 1f,
            canBeLayered = layer,
            delivered = false,
            totalWeight = 1000f
        };
        TransportOrder to = new TransportOrder();
        to.cargos.Add(cargo);
        to.SetOrderNumber(1, "PL", DateTime.Now);
        to.taken = true;
        owner.transportOrders.Add(to);


        cargos.Add(cargo);
    }

    private void InitializeParts()
    {
        malfunctions = new List<Malfunction>
        {
            new Malfunction { nameKey = "malfunctionTires", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionEngine", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionTransmission", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionBrakes", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionSuspension", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionBodywork", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionTrailer", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionExhaust", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionFuelSystem", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionCoolingSystem", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionSteering", severity = Severity.Hidden, currentStage= 0f },
            new Malfunction { nameKey = "malfunctionOther", severity = Severity.Hidden, currentStage= 0f }
        };
    }

    //public UIOrders uiOrders;
    public void SetPath(List<Route> path, City startCity)
    {
        remainingRoutes.Clear();
        foreach (var r in path) remainingRoutes.Enqueue(r);

        currentCity = startCity;
        StartNextRoute();
    }

    private void StartNextRoute()
    {
        if (remainingRoutes.Count == 0)
        {
            Moving = false;
            Debug.Log("Pojazd dotarł do końcowego miasta.");
            return;

        }
        Moving = true;
        currentRoute = remainingRoutes.Dequeue();

        // wybierz początek/koniec w zależności od tego, gdzie jesteśmy
        if (Vector3.Distance(currentCity.transform.position,
                             currentRoute.cities[0].transform.position) < 0.1f)
        {
            nextCity = currentRoute.cities[1].GetComponent<City>();
        }
        else
        {
            nextCity = currentRoute.cities[0].GetComponent<City>();
        }

        // pobierz punkty LineRenderer
        routePoints = new Vector3[currentRoute.lineRenderer.positionCount];
        currentRoute.lineRenderer.GetPositions(routePoints);
        for (int i = 0; i < routePoints.Length; i++) routePoints[i].z = -1;

        // dopasuj kierunek jazdy
        if (Vector3.Distance(currentCity.transform.position, routePoints[0]) >
            Vector3.Distance(currentCity.transform.position, routePoints[^1]))
        {
            Array.Reverse(routePoints);
        }

        transform.position = routePoints[0];

        // policz czas przejazdu tylko dla tego odcinka
        float travelTimeHours = currentRoute.distance / currentSpeed;
        travelTimeSeconds = travelTimeHours * 3600f;
        progress = 0f;
        uiVehiclePanel.UpdateTabs();
        Debug.Log($"Start trasy {currentCity.cityName} → {nextCity.cityName}, {currentRoute.distance} km");
    }
    bool CheckRoutes(City destinationCity)
    {
        if (currentCity != null)
        {


            foreach (Route x in currentCity.connections)
            {
                if (x.cities.Contains(destinationCity.gameObject))
                {
                    return true;
                }
            }
        }
        return false;
    }

    void Update()
    {
        if (currentRoute == null) return;

        // aktualizuj progress w oparciu o czas gry
        progress += GameTimeManager.Instance.GameDeltaTime / travelTimeSeconds;
        progress = Mathf.Clamp01(progress);

        // przesuń pojazd po LineRenderer
        Vector3 newPos = GetPointOnLine(progress);
        Vector3 dir = (newPos - transform.position).normalized;
        transform.position = newPos;

        // obrót pojazdu
        if (dir != Vector3.zero)
        {
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 180f);
        }

        // jeśli dotarł do końca tego odcinka
        if (progress >= 1f)
        {
            UpdateVehicle(currentRoute);
            currentCity = nextCity;
            currentRoute = null;

            Debug.Log($"Pojazd dotarł do miasta {currentCity.cityName}");

            StartNextRoute();
        }

    }
    void UpdateVehicle(Route route)
    {
        mileage+=route.distance;
        currentFuel-= (route.distance / 100) * currentFuelUsage;
        foreach(var m in malfunctions) m.MalfunctionProgress();
    }

    void OnDestinationArriving()
    {
        uiVehicleList.GenerateList();
        if (cityQueue.Count == 0 || cityQueue == null)
        {
            //uiOrders.ShowOrders(destinationCity);
            this.GetComponent<SpriteRenderer>().enabled = false;
            destinationCity = null;
            uiVehiclePanel.UpdateTabs();
        }
        else
        {
            destinationCity = cityQueue.Dequeue(); //kolejkowanie podróży
        }
    }


    public void HighlightPath(List<Route> path)
    {
        foreach (Route route in GameObject.FindObjectsOfType<Route>())
            route.ResetLine();

        if (path == null) return;

        foreach (var r in path) r.HighlightLine(Color.white);
    }
    private Vector3 GetPointOnLine(float t)
    {
        float totalLength = 0f;
        float[] segLengths = new float[routePoints.Length - 1];
        for (int i = 0; i < segLengths.Length; i++)
        {
            segLengths[i] = Vector3.Distance(routePoints[i], routePoints[i + 1]);
            totalLength += segLengths[i];
        }

        float targetDist = t * totalLength;
        float traveled = 0f;

        for (int i = 0; i < segLengths.Length; i++)
        {
            if (traveled + segLengths[i] >= targetDist)
            {
                float localT = (targetDist - traveled) / segLengths[i];
                return Vector3.Lerp(routePoints[i], routePoints[i + 1], localT);
            }
            traveled += segLengths[i];
        }

        return routePoints[^1];
    }

    public void CancelJourney()
    {
        remainingRoutes.Clear();
        currentRoute = null;
        Debug.Log($"Podróż anulowana, pojazd zatrzymuje się w {currentCity.cityName}");
    }

    //Returns length occupied after loading cargo, if it returns -1, cargo cannot be loaded (height too small)
    public float CheckCargoSizeRequired(Cargo cargo)
    {
        float cargoLength = 0f;
        int amountInRow = 1;
        if (cargo.packageSize.width > 0) amountInRow = (int)(this.width / cargo.packageSize.width);
        int amountInLayer = 1;
        if (cargo.packageSize.height > 0) amountInLayer = (int)(this.height / cargo.packageSize.height);

        if (amountInRow == 0 || amountInLayer == 0)
        {
            return -1;
        }
        if (!cargo.canBeLayered) amountInLayer = 1;
        int amountGrouped = amountInRow * amountInLayer;
        for (int i = 0; i < cargo.amount; i += amountGrouped)
        {
            cargoLength += cargo.packageSize.length;
        }
        if (cargoLength > this.length) return cargoLength;
        else return cargoLength;
    }

    public void UpdateCurrentStats()
    {
        float cargoWeight = 0f;
        foreach (var c in cargos)
        {
            cargoWeight += c.totalWeight;
        }
        currentFuelUsage = baseFuelUsage + (0.4f * (cargoWeight / 1000));

        currentFailureRate = baseFailureRate + (failureIncreasePerKm * (mileage / 1000));

        currentMaximumSpeed = maximumSpeed;

        foreach (var m in malfunctions)
        {
            m.MalfunctionEffect(this);
        }
    }

    public void LoadCargo(Cargo cargo)
    {
        if (CheckCargoSizeRequired(cargo) <= length - LengthOccupied && cargo.totalWeight + CargoWeight <= maxLoadWeight)
        {
            cargos.Add(cargo);
            cargo.vehicle = this;
            //cargo.sourceCity.cityCargos.Remove(cargo);
            Debug.Log($"{vehicleName} załadował {cargo.cargoNameKey} w {currentCity.cityName}");
            uiVehicleList.GenerateList();
            uiVehiclePanel.UpdateTabs();
        }
        else
        {
            Debug.Log($"Nie można załadować ładunku {cargo.cargoNameKey} do pojazdu {vehicleName}, brak miejsca lub przekroczona ładowność");
        }
    }

    public void UnloadCargo(Cargo cargo)
    {
        cargo.delivered = true;
        cargos.Remove(cargo);
        Debug.Log($"Rozładowano towar {cargo.cargoNameKey}");
    }

    public enum VehicleType
    {
        Bus,
        RigidTruck,
        ArticulatedTruck
    }

}

[System.Serializable]
public class Malfunction
{
    //public Vehicle vehicle; // vehicle affected by malfunction

    public Severity severity = Severity.Hidden; // severity status
    public string nameKey = ""; // name localization key
    public string descriptionKey = ""; // description localization key
    public float nextStage = 100f; // threshold for next stage
    public float currentStage = 0f; // current progress
    public float increasePerIncident = 0f; // increase per incident
    public float increasePerDay = 0f; // increase per day
    public float increasePerKm = 0f; // increase per km
    public float removalCost = 0f; // cost to remove

    public Type? type; // type of malfunction

    public void MalfunctionProgress()
    {
        currentStage += increasePerDay;

        if (currentStage >= nextStage)
        {
            //TO DO - increase severity, apply effects, set nextStage
        }




    }
    public Malfunction(string nameKey, string descriptionKey, float nextStage, float currentStage, float increasePerIncident, float increasePerDay, float increasePerKm, float removalCost, Type? type, Severity severity = Severity.Hidden)
    {
        this.severity = severity;
        this.nameKey = nameKey;
        this.descriptionKey = descriptionKey;
        this.nextStage = nextStage;
        this.currentStage = currentStage;
        this.increasePerIncident = increasePerIncident;
        this.increasePerDay = increasePerDay;
        this.increasePerKm = increasePerKm;
        this.removalCost = removalCost;
        this.type = type;
    }

    public Malfunction()
    {

    }

    public void MalfunctionEffect(Vehicle v)
    {
        if (severity == Severity.Hidden) return;
        switch (type)
        {
            case Type.Tires:
                // effects on tires
                break;
            case Type.Engine:
                // effects on engine
                break;
            case Type.Transmission:
                // effects on transmission
                break;
            case Type.Brakes:
                // effects on brakes
                break;
            case Type.Suspension:
                // effects on suspension
                break;
            case Type.Bodywork:
                // effects on bodywork
                break;
            case Type.Exhaust:
                // effects on exhaust system
                break;
            case Type.FuelSystem:
                // effects on fuel system
                break;
            case Type.CoolingSystem:
                // effects on cooling system
                break;
            case Type.Steering:
                // effects on steering system
                break;
            case Type.PowerGenerator:
                // effects on power generator
                break;
            case Type.Lift:
                // effects on lift system
                break;
            case Type.HDS:
                // effects on HDS
                break;
            case Type.Other:
                // effects on other systems
                break;

            default:
                break;
        }
    }


    [System.Serializable]
    public enum Severity
    {
        Hidden,
        Minor,
        Average,
        Major
    }

    public enum Type
    {
        Tires,
        Engine,
        Transmission,
        Brakes,
        Suspension,
        Bodywork,
        Exhaust,
        FuelSystem,
        CoolingSystem,
        Steering,
        PowerGenerator,
        Lift,
        HDS,
        Other,
        Trailer

    }
}


