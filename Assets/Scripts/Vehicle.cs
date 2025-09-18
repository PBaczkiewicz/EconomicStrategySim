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

    public Queue<City> cityQueue = new Queue<City>(); //TO DO - zaimplementowaæ kolejkowanie podró¿y

    public float speed = 5f;
    private Vector3[] pathPoints;
    private int currentPoint = 0;
    public bool moving = false;
    //public float LengthOccupied = 0f; //d³ugoœæ pojazdu zajêta przez ³adunki
    public List<Cargo> cargos = new List<Cargo>(); // lista ³adunków, które pojazd przewiozi

    public UIVehicleList uiVehicleList;
    public UIVehiclePanelController uiVehiclePanel;

    [Header("Vehicle designation")]
    public string vehicleName = "Pojazd123";
    public VehicleType type;

    [Header("Load bay dimensions")]
    public float length = 4f; // d³ugoœæ pojazdu w metrach
    public float width = 2.45f; // szerokoœæ pojazdu w metrach
    public float height = 2.6f; // wysokoœæ pojazdu w metrach
    public float maxLoadWeight = 10000f; // maksymalna ³adownoœæ w kg


    //public float emptyWeight = 3000f; // waga pojazdu bez ³adunku w kg

    [Header("Vehicle characteristics")]
    public float baseFuelUsage = 22f; // spalanie na 100km
    public int mileage = 200000; // przebieg w km
    public int maximumSpeed = 90;
    public float failureIncreasePerKm = 0.05f; // wzrost awaryjnoœci na 1000km

    public float maximumFuelTank = 200f; // pojemnoœæ zbiornika paliwa
    public float baseFailureRate = 1f;

    [Header("Vehicle stats")]
    public float currentFuelUsage = 0f;
    public float currentFailureRate = 0f;
    public int currentMaximumSpeed = 90;
    public float currentSpeed = 0f;
    public float currentFuel = 200f;
    public List<Malfunction> malfunctions = new List<Malfunction>();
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
    

    private void Awake()
    {
        InitializeParts();
        AddTestCargo(false);
        AddTestCargo(true);
    }

    private void AddTestCargo(bool layer)
    {
        Cargo cargo = new Cargo
        {
            vehicle = this,
            sourceCity = currentCity,
            destinationCity = currentCity,
            cargoNameKey = "Testowy ³adunek",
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
    public void SetPath(City destinationCity)//Vector3 end)
    {
        if (moving == false)
        {
            if (!CheckRoutes(destinationCity))
            {
                Debug.Log($"Nie ma po³¹czenia z miasta {currentCity} do miasta {destinationCity}");
                return;
            }
            if (destinationCity == currentCity)
            {
                Debug.Log("Pojazd jest ju¿ w mieœcie docelowym: " + destinationCity.cityName);
                return;
            }
            Debug.Log("Pojazd ruszy³ do miasta " + destinationCity.cityName);
            this.transform.position = new Vector3(currentCity.transform.position.x, currentCity.transform.position.y, -1);
            if (this.GetComponent<SpriteRenderer>().enabled != true)
                this.GetComponent<SpriteRenderer>().enabled = true;

            this.destinationCity = destinationCity;
            Vector3 end = this.destinationCity.transform.position;
            end.z = -1;
            pathPoints = new Vector3[] { this.currentCity.transform.position, end };
            currentPoint = 0;
            transform.position = this.currentCity.transform.position;
            moving = true;
            uiVehicleList.GenerateList();
            uiVehiclePanel.UpdateTabs();

            Vector3 direction = destinationCity.transform.position - transform.position;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle - 180f));



        }
        else if (moving == true) Debug.Log("Pojazd jest ju¿ w ruchu!");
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
        if (!moving || pathPoints == null || currentPoint >= pathPoints.Length) return;

        // poruszanie siê do punktu docelowego
        transform.position = Vector3.MoveTowards(transform.position, pathPoints[currentPoint], speed * Time.deltaTime);

        // sprawdzenie czy dotar³ do punktu
        if (Vector3.Distance(transform.position, pathPoints[currentPoint]) < 0.01f)
        {


            currentPoint++;
            if (currentPoint >= pathPoints.Length)
            {
                currentCity = destinationCity; // aktualizacja bie¿¹cego miasta
                moving = false; // koniec trasy
                OnDestinationArriving();
                Debug.Log("Pojazd dotar³ do celu!");
            }
        }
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
            destinationCity = cityQueue.Dequeue(); //kolejkowanie podró¿y
        }
    }

    //Returns length occupied after loading cargo, if it returns -1, cargo cannot be loaded (height too small)
    public float CheckCargoSizeRequired(Cargo cargo)
    {
        float cargoLength = 0f;

        int amountInRow = (int)(this.width / cargo.packageSize.width);
        int amountInLayer = (int)(this.height / cargo.packageSize.height);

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
        //if (cargo == null) return;

        //cargos.Add(cargo);
        //cargo.vehicle = this;

        //Debug.Log($"{vehicleName} za³adowa³ {cargo.cargoName}");
    }

    public void UnloadCargo(City city)
    {
        //var toUnload = cargos
        //    //.Where(c => c.transportOrder.destinationCity == city)
        //    .ToList();

        //foreach (var cargo in toUnload)
        //{

        //    if (cargo.transportOrder.destinationCity == city)
        //    {
        //        // Gracz dostaje zap³atê
        //        owner.playerController.AddMoney(cargo.transportOrder.payment);

        //        Debug.Log($"Roz³adowano {cargo.cargoName} w {city.cityName}, gracz zarobi³ {cargo.transportOrder.payment}$");
        //        //toRemove.Add(cargo);
        //    }

        //    currentCity.cityCargos.Add(cargo);
        //    cargos.Remove(cargo);
        //    cargo.vehicle = null;
        //    Debug.Log($"{vehicleName} roz³adowa³ {cargo.cargoName} w {city.cityName}");

        //}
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


