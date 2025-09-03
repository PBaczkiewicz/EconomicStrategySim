using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;

public class City : MonoBehaviour
{
    [ExecuteAlways]
    [Header("City")]
    public string cityName = "";
    public List<Route> connections = new List<Route>();
    public List<TransportOrder> orders = new List<TransportOrder>();
    public List<Cargo> cityCargos = new List<Cargo>();

    [SerializeField] TextMeshPro cityLabel;

    public string CityName
    {
        get => cityName;
        set
        {
            cityName = value;
            UpdateName();
        }
    }


    private void OnValidate()
    {
        // wywo³ywane przy zmianie wartoœci w Inspectorze
        UpdateName();
        FindConnectedRoutes();


    }

    private void UpdateName()
    {
        if (!string.IsNullOrEmpty(cityName))
        {
            gameObject.name = $"City_{cityName}";
            if(cityLabel != null)
            {
                cityLabel.text = cityName;
            }
        }

    }
    public void Start()
    {
        // Ustawiamy nazwê miasta na podstawie komponentu City
        UpdateName();
        FindConnectedRoutes();
        orders.Clear();
        AddOrder(TestTransportOrder());
    }
    public void FindConnectedRoutes()
    {
        // Szukamy wszystkich obiektów w scenie
        GameObject[] allObjects = GameObject.FindObjectsOfType<GameObject>();

        connections.Clear();

        foreach (GameObject obj in allObjects)
        {
            // Sprawdzamy, czy nazwa obiektu zawiera nazwê miasta
            if (obj.name.Contains(cityName) && obj.name.Contains("Route"))
            {
                // Dodajemy do listy po³¹czeñ
                connections.Add(obj.GetComponent<Route>());
            }
        }
    }

    public TransportOrder TestTransportOrder()
    {
        TransportOrder order = new TransportOrder();
        order.sourceCity = this;
        order.destinationCity = connections.Count > 0 ? connections.SelectMany(c => c.cities).FirstOrDefault(c=> c !=this.gameObject).GetComponent<City>() : null; // Przyk³adowe przypisanie pierwszego po³¹czenia jako destynacji
        order.orderName = "Zamówienie transportowe";
        order.cargos.Add(new Cargo { cargoName = "Towar 1", weight = 10f, transportOrder=order, vehicle=null, });
        order.payment = 100f;
        //if (order.destinationCity == null) return null;
        return order;
    }

    public void AddOrder(TransportOrder order)
    {
        if (!orders.Contains(order) && order.destinationCity!=null)
        {
            orders.Add(order);
            foreach(var x in order.cargos)
            {
                cityCargos.Add(x);
            }
        }
    }

    public Cargo GetCargo()
    {
        return cityCargos.FirstOrDefault(); // Pobiera pierwszy ³adunek, który nie jest przypisany do ¿adnego transportu
    }


    public void RemoveCargo(Cargo cargo)
    {
        cityCargos.Remove(cargo);
    }
}
