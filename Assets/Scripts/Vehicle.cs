using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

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
    public float lengthOccupied = 0f; //d³ugoœæ pojazdu zajêta przez ³adunki
    public List<Cargo> cargos = new List<Cargo>(); // lista ³adunków, które pojazd przewiozi

    [Header("Vehicle stats")]
    public string vehicleName = "Pojazd123";
    public VehicleType type;
    public UIVehicleList vehicleListUI;
    public float length = 4f; // d³ugoœæ pojazdu w metrach
    public float width = 2.45f; // szerokoœæ pojazdu w metrach
    public float height = 2.6f; // wysokoœæ pojazdu w metrach
    public float maxLoadWeight = 10000f; // maksymalna ³adownoœæ w kg
    public float Cubics
    {
        get
        {
            return length * width * height;
        }
    }

    //public UIOrders uiOrders;
    public void SetPath(Vector3 start, City destinationCity)//Vector3 end)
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
            this.destinationCity = destinationCity;
            Vector3 end = this.destinationCity.transform.position;
            end.z = -1;
            pathPoints = new Vector3[] { start, end };
            currentPoint = 0;
            transform.position = start;
            moving = true;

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

            if (this.GetComponent<SpriteRenderer>().enabled != true)
                this.GetComponent<SpriteRenderer>().enabled = true;
            currentPoint++;
            if (currentPoint >= pathPoints.Length)
            {
                currentCity = destinationCity; // aktualizacja bie¿¹cego miasta
                OnDestinationArriving();
                moving = false; // koniec trasy
                Debug.Log("Pojazd dotar³ do celu!");
            }
        }
    }

    void OnDestinationArriving()
    {
        vehicleListUI.GenerateList();
        if (cityQueue.Count == 0 || cityQueue == null)
        {
            //uiOrders.ShowOrders(destinationCity);
            this.GetComponent<SpriteRenderer>().enabled = false;
            destinationCity = null;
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

