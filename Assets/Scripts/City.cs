using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Linq;
using System;

public class City : MonoBehaviour
{
    #region City Resources
    [Header("Food")]
    public float lastWeekResourceFoodPrice = 100f; // cena ¿ywnoœci z ostatniego tygodnia
    public float baseResourceFoodPricePerTon = 100f; // bazowa cena ¿ywnoœci za tonê
    public float currentResourceFoodPricePerTon = 100f; // aktualna cena ¿ywnoœci za tonê
    public float resourceFoodPricePerTonModifier = 0f; // modyfikator ceny ¿ywnoœci (np. z budynków, wydarzeñ itp.)
    public float resourceFoodPricePerTonMultiplier = 0f; // mno¿nik ceny ¿ywnoœci (np. z budynków, wydarzeñ itp.)

    [Range(0f, 2f)] public float baseResourceFood = 1f; // bazowy zapas ¿ywnoœci
    public float lastWeekResourceFood = 1f;
    [Range(0f, 5f)] public float currentResourceFood = 1f; // aktualny zapas ¿ywnoœci

    public float baseResourceFoodProduction = 0.1f; // bazowa produkcja ¿ywnoœci na tydzieñ
    public float resourceFoodProduction = 0.1f; // produkcja ¿ywnoœci na tydzieñ
    public float resourceFoodProductionModifier = 0f; // modyfikator produkcji ¿ywnoœci (np. z budynków, wydarzeñ itp.)
    public float resourceFoodProductionMultiplier = 0f; // mno¿nik produkcji ¿ywnoœci (np. z budynków, wydarzeñ itp.)

    public float baseResourceFoodConsumption = 0.1f; // bazowa konsumpcja ¿ywnoœci na tydzieñ
    public float resourceFoodConsumption = 0.1f; // konsumpcja ¿ywnoœci na tydzieñ
    public float resourceFoodConsumptionModifier = 0f; // modyfikator konsumpcji ¿ywnoœci (np. z budynków, wydarzeñ itp.)
    public float resourceFoodConsumptionMultiplier = 0f; // mno¿nik konsumpcji ¿ywnoœci (np. z budynków, wydarzeñ itp.)

    public float lastWeekResourceFoodTrade = 0f; // import/export ¿ywnoœci z ostatniego tygodnia
    public float resourceFoodTrade = 0f; // import/export ¿ywnoœci
    public float resourceFoodTradeModifier = 0f; // modyfikator importu/eksportu ¿ywnoœci (np. z budynków, wydarzeñ itp.)
    public float resourceFoodTradeMultiplier = 0f; // mno¿nik importu/eksportu ¿ywnoœci (np. z budynków, wydarzeñ itp.)

    public float baseResourceFoodDegrading = 0.95f; // pozosta³y procent ¿ywnoœci z poprzedniego tygodnia
    public float currentResourceFoodDegrading = 0.95f; // aktualne psucie siê ¿ywnoœci na tydzieñ
    public float resourceFoodDegradingModifier = 0f; // modyfikator psucia siê ¿ywnoœci (np. z budynków, wydarzeñ itp.)
    public float resourceFoodDegradingMultiplier = 0f; // mno¿nik psucia siê ¿ywnoœci (np. z budynków, wydarzeñ itp.)

    [Header("Resources")]
    public float lasetWeekResourceResourcesPrice = 100f;
    public float baseResourceResourcesPricePerTon = 100f;
    public float currentResourceResourcesPricePerTon = 100f;
    public float resourceResourcesPricePerTonModifier = 0f;
    public float resourceResourcesPricePerTonMultiplier = 0f;

    [Range(0f, 2f)] public float baseResourceResources = 1f;
    public float lastWeekResourceResources = 1f;
    [Range(0f, 5f)] public float currentResourceResources = 1f;

    public float baseResourceResourcesProduction = 0.1f;
    public float resourceResourcesProduction = 0.1f;
    public float resourceResourcesProductionModifier = 0f;
    public float resourceResourcesProductionMultiplier = 0f;

    public float baseResourceResourcesConsumption = 0.1f;
    public float resourceResourcesConsumption = 0.1f;
    public float resourceResourcesConsumptionModifier = 0f;
    public float resourceResourcesConsumptionMultiplier = 0f;

    public float lastWeekResourceResourcesTrade = 0f;
    public float resourceResourcesTrade = 0f;
    public float resourceResourcesTradeModifier = 0f;
    public float resourceResourcesTradeMultiplier = 0f;

    public float baseResourceResourcesDegrading = 0.95f;
    public float currentResourceResourcesDegrading = 0.95f;
    public float resourceResourcesDegradingModifier = 0f;
    public float resourceResourcesDegradingMultiplier = 0f;

    [Header("BuildingMaterials")]
    public float lasetWeekResourceBuildingMaterialsPrice = 100f;
    public float baseResourceBuildingMaterialsPricePerTon = 100f;
    public float currentResourceBuildingMaterialsPricePerTon = 100f;
    public float resourceBuildingMaterialsPricePerTonModifier = 0f;
    public float resourceBuildingMaterialsPricePerTonMultiplier = 0f;

    [Range(0f, 2f)] public float baseResourceBuildingMaterials = 1f;
    public float lastWeekResourceBuildingMaterials = 1f;
    [Range(0f, 5f)] public float currentResourceBuildingMaterials = 1f;

    public float baseResourceBuildingMaterialsProduction = 0.1f;
    public float resourceBuildingMaterialsProduction = 0.1f;
    public float resourceBuildingMaterialsProductionModifier = 0f;
    public float resourceBuildingMaterialsProductionMultiplier = 0f;

    public float baseResourceBuildingMaterialsConsumption = 0.1f;
    public float resourceBuildingMaterialsConsumption = 0.1f;
    public float resourceBuildingMaterialsConsumptionModifier = 0f;
    public float resourceBuildingMaterialsConsumptionMultiplier = 0f;

    public float lastWeekResourceBuildingMaterialsTrade = 0f;
    public float resourceBuildingMaterialsTrade = 0f;
    public float resourceBuildingMaterialsTradeModifier = 0f;
    public float resourceBuildingMaterialsTradeMultiplier = 0f;

    public float baseResourceBuildingMaterialsDegrading = 0.95f;
    public float currentResourceBuildingMaterialsDegrading = 0.95f;
    public float resourceBuildingMaterialsDegradingModifier = 0f;
    public float resourceBuildingMaterialsDegradingMultiplier = 0f;

    [Header("Fuel")]
    public float lasetWeekResourceFuelPrice = 100f;
    public float baseResourceFuelPricePerTon = 100f;
    public float currentResourceFuelPricePerTon = 100f;
    public float resourceFuelPricePerTonModifier = 0f;
    public float resourceFuelPricePerTonMultiplier = 0f;

    [Range(0f, 2f)] public float baseResourceFuel = 1f;
    public float lastWeekResourceFuel = 1f;
    [Range(0f, 5f)] public float currentResourceFuel = 1f;

    public float baseResourceFuelProduction = 0.1f;
    public float resourceFuelProduction = 0.1f;
    public float resourceFuelProductionModifier = 0f;
    public float resourceFuelProductionMultiplier = 0f;

    public float baseResourceFuelConsumption = 0.1f;
    public float resourceFuelConsumption = 0.1f;
    public float resourceFuelConsumptionModifier = 0f;
    public float resourceFuelConsumptionMultiplier = 0f;

    public float lastWeekResourceFuelTrade = 0f;
    public float resourceFuelTrade = 0f;
    public float resourceFuelTradeModifier = 0f;
    public float resourceFuelTradeMultiplier = 0f;

    public float baseResourceFuelDegrading = 0.95f;
    public float currentResourceFuelDegrading = 0.95f;
    public float resourceFuelDegradingModifier = 0f;
    public float resourceFuelDegradingMultiplier = 0f;

    [Header("LuxuryGoods")]
    public float lasetWeekResourceLuxuryGoodsPrice = 100f;
    public float baseResourceLuxuryGoodsPricePerTon = 100f;
    public float currentResourceLuxuryGoodsPricePerTon = 100f;
    public float resourceLuxuryGoodsPricePerTonModifier = 0f;
    public float resourceLuxuryGoodsPricePerTonMultiplier = 0f;

    [Range(0f, 2f)] public float baseResourceLuxuryGoods = 1f;
    public float lastWeekResourceLuxuryGoods = 1f;
    [Range(0f, 5f)] public float currentResourceLuxuryGoods = 1f;

    public float baseResourceLuxuryGoodsProduction = 0.1f;
    public float resourceLuxuryGoodsProduction = 0.1f;
    public float resourceLuxuryGoodsProductionModifier = 0f;
    public float resourceLuxuryGoodsProductionMultiplier = 0f;

    public float baseResourceLuxuryGoodsConsumption = 0.1f;
    public float resourceLuxuryGoodsConsumption = 0.1f;
    public float resourceLuxuryGoodsConsumptionModifier = 0f;
    public float resourceLuxuryGoodsConsumptionMultiplier = 0f;

    public float lastWeekResourceLuxuryGoodsTrade = 0f;
    public float resourceLuxuryGoodsTrade = 0f;
    public float resourceLuxuryGoodsTradeModifier = 0f;
    public float resourceLuxuryGoodsTradeMultiplier = 0f;

    public float baseResourceLuxuryGoodsDegrading = 0.95f;
    public float currentResourceLuxuryGoodsDegrading = 0.95f;
    public float resourceLuxuryGoodsDegradingModifier = 0f;
    public float resourceLuxuryGoodsDegradingMultiplier = 0f;

    [Header("Electronics")]
    public float lasetWeekResourceElectronicsPrice = 100f;
    public float baseResourceElectronicsPricePerTon = 100f;
    public float currentResourceElectronicsPricePerTon = 100f;
    public float resourceElectronicsPricePerTonModifier = 0f;
    public float resourceElectronicsPricePerTonMultiplier = 0f;

    [Range(0f, 2f)] public float baseResourceElectronics = 1f;
    public float lastWeekResourceElectronics = 1f;
    [Range(0f, 5f)] public float currentResourceElectronics = 1f;

    public float baseResourceElectronicsProduction = 0.1f;
    public float resourceElectronicsProduction = 0.1f;
    public float resourceElectronicsProductionModifier = 0f;
    public float resourceElectronicsProductionMultiplier = 0f;

    public float baseResourceElectronicsConsumption = 0.1f;
    public float resourceElectronicsConsumption = 0.1f;
    public float resourceElectronicsConsumptionModifier = 0f;
    public float resourceElectronicsConsumptionMultiplier = 0f;

    public float lastWeekResourceElectronicsTrade = 0f;
    public float resourceElectronicsTrade = 0f;
    public float resourceElectronicsTradeModifier = 0f;
    public float resourceElectronicsTradeMultiplier = 0f;

    public float baseResourceElectronicsDegrading = 0.95f;
    public float currentResourceElectronicsDegrading = 0.95f;
    public float resourceElectronicsDegradingModifier = 0f;
    public float resourceElectronicsDegradingMultiplier = 0f;

    [Header("Medicines")]
    public float lasetWeekResourceMedicinesPrice = 100f;
    public float baseResourceMedicinesPricePerTon = 100f;
    public float currentResourceMedicinesPricePerTon = 100f;
    public float resourceMedicinesPricePerTonModifier = 0f;
    public float resourceMedicinesPricePerTonMultiplier = 0f;

    [Range(0f, 2f)] public float baseResourceMedicines = 1f;
    public float lastWeekResourceMedicines = 1f;
    [Range(0f, 5f)] public float currentResourceMedicines = 1f;

    public float baseResourceMedicinesProduction = 0.1f;
    public float resourceMedicinesProduction = 0.1f;
    public float resourceMedicinesProductionModifier = 0f;
    public float resourceMedicinesProductionMultiplier = 0f;

    public float baseResourceMedicinesConsumption = 0.1f;
    public float resourceMedicinesConsumption = 0.1f;
    public float resourceMedicinesConsumptionModifier = 0f;
    public float resourceMedicinesConsumptionMultiplier = 0f;

    public float lastWeekResourceMedicinesTrade = 0f;
    public float resourceMedicinesTrade = 0f;
    public float resourceMedicinesTradeModifier = 0f;
    public float resourceMedicinesTradeMultiplier = 0f;

    public float baseResourceMedicinesDegrading = 0.95f;
    public float currentResourceMedicinesDegrading = 0.95f;
    public float resourceMedicinesDegradingModifier = 0f;
    public float resourceMedicinesDegradingMultiplier = 0f;
    #endregion
    [Header("City  modifiers")]
    public float productionRate = 1f; // ogólny wspó³czynnik produkcji
    public float consumptionRate = 1f; // ogólny wspó³czynnik konsumpcji

    [ExecuteAlways]
    [Header("City")]
    public CitySize citySize = CitySize.SmallTown;
    public Country country;
    public string cityName = "";
    //public string cityNameKey = ""; // klucz do t³umaczenia nazwy miasta
    public List<Route> connections = new List<Route>();
    public List<TransportOrder> orders = new List<TransportOrder>();

    public CityClicked cityClicked;
    //public List<Cargo2> cityCargos = new List<Cargo2>();

    [SerializeField] TextMeshPro cityLabel;

    public static List<City> AllCities()
    {
        return GameObject.FindObjectsOfType<City>().ToList();
    }
    public enum CitySize
    {
        SmallTown,
        City,
        BigCity,
        MajorCity,
        Capital
    }
    public enum Country
    {
        PL, //poland
        DE, //germany
        FR, //france
        IT, //italy
        ES, //spain
        UK, //united kingdom
        CZ, //czechia
        SK, //slovakia
        LT, //lithuania
        LV, //latvia
        EE, //estonia
        BY, //belarus
        UA, //ukraine
        HU, //hungary
        AT, //austria
        CH, //switzerland
        NL, //netherlands
        BE, //belgium
        LU, //luxembourg
        PT, //portugal
        SL, //slovenia
        HR, //croatia
        BA, //bosnia and herzegovina
        RS, //serbia
        RO, //romania
    }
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
        AddOrder(TestTransportOrder("Towar 1"));
        AddOrder(TestTransportOrder("Towar 2"));
        RandomizeResources();
    }

    //TO DO delete after testing
    void RandomizeResources()
    {
        currentResourceBuildingMaterials = UnityEngine.Random.Range(0.1f, 1.5f);
        currentResourceElectronics = UnityEngine.Random.Range(0.1f, 1.5f);
        currentResourceFood = UnityEngine.Random.Range(0.1f, 1.5f);
        currentResourceFuel = UnityEngine.Random.Range(0.1f, 1.5f);
        currentResourceLuxuryGoods = UnityEngine.Random.Range(0.1f, 1.5f);
        currentResourceMedicines = UnityEngine.Random.Range(0.1f, 1.5f);
        currentResourceResources = UnityEngine.Random.Range(0.1f, 1.5f);
    }


    private void UpdateName()
    {
        if (!string.IsNullOrEmpty(cityName))
        {
            gameObject.name = $"City_{cityName}";
            if (cityLabel != null)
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

    public TransportOrder TestTransportOrder(string name)
    {
        TransportOrder order = new TransportOrder();
        //TransportOrderManager.CreateOrder(order, this.country, DateTime.Now);
        //order.SetOrderNumber(1,"PL",DateTime.Now);
        order.cargos.Add(
            new Cargo
            {
                transportOrder = order,
                sourceCity = this,
                cargoNameKey = name,
                destinationCity = connections.Count > 0 ? connections.SelectMany(c => c.cities).FirstOrDefault(c => c != this.gameObject).GetComponent<City>() : null,
                cargoType = Cargo.CargoType.Food,
                totalWeight = 500f,
                packageSize = new UnitSize(0.8f, 1.2f, 1f)
            });
        order.payment = 100f;
        //if (order.destinationCity == null) return null;
        return order;
    }

    public void AddOrder(TransportOrder order)
    {
        if (!orders.Contains(order) && order.cargos.Count() > 0)
        {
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
