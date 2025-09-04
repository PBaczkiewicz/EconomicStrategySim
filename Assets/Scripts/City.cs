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
    public string cityNameKey = ""; // klucz do t³umaczenia nazwy miasta
    public List<Route> connections = new List<Route>();
    public List<TransportOrder> orders = new List<TransportOrder>();

    public CityClicked cityClicked;
    //public List<Cargo2> cityCargos = new List<Cargo2>();

    [SerializeField] TextMeshPro cityLabel;

    private void Awake()
    {
        LocalizationManager.OnLanguageChanged += UpdateName;
    }
    void OnDestroy()
    {
        LocalizationManager.OnLanguageChanged -= UpdateName;
    }

    private void OnValidate()
    {
        // wywo³ywane przy zmianie wartoœci w Inspectorze
        UpdateName();
        FindConnectedRoutes();


    }
    public string CityName
    {
        get => cityName;
        set
        {
            cityName = value;
            UpdateName();
        }
    }

    public void Start()
    {
        cityClicked = this.GetComponent<CityClicked>();
        UpdateName();
        FindConnectedRoutes();
        orders.Clear();
        AddOrder(TestTransportOrder());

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
        order.orderName = "Zamówienie transportowe";
        order.cargos.Add(
            new Cargo {
                sourceCity=this, 
                destinationCity= connections.Count > 0 ? connections.SelectMany(c => c.cities).FirstOrDefault(c => c != this.gameObject).GetComponent<City>() : null,
            cargoName = "Towar 1", 
                goods = 
                { 
                    new Goods 
                    { 
                        cargoName = "£adunek 1", 
                        cargoType = Goods.CargoType.Food, 
                        weight = 0.5f 
                    } 
                } 
            });
        order.payment = 100f;
        //if (order.destinationCity == null) return null;
        return order;
    }

    public void AddOrder(TransportOrder order)
    {
        if (!orders.Contains(order) && order.cargos.Count()>0)
        {
            orders.Add(order);
            orders.Add(order);
            orders.Add(order);
            orders.Add(order);
            orders.Add(order);
            orders.Add(order);
            orders.Add(order);
        }
    }


    //public Cargo GetCargo()
    //{
    //    return cityCargos.FirstOrDefault(); // Pobiera pierwszy ³adunek, który nie jest przypisany do ¿adnego transportu
    //}


    //public void RemoveCargo(Cargo2 cargo)
    //{
    //    cityCargos.Remove(cargo);
    //}
}
