using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UICityPanel : MonoBehaviour
{
    [Header("Main City Info")]
    public TextMeshProUGUI cityNameText;
    public TextMeshProUGUI citySizeText;
    [SerializeField] private float expandAnimationTime = 0.25f;   // czas animacji w sekundach
    public City city;
    public Player player;
    [SerializeField] private TransportOrder selectedOrder = null;
    [SerializeField] private Vehicle selectedVehicle = null;
    public bool cityOrders = true;
    [SerializeField] SpriteManager sM;

    [Header("Images")]
    public Sprite tendentionArrow;
    public Sprite tendentionDoubleArrow;
    public Sprite tendentionNeutral;

    [Header("Resource bar object")]
    public UIResourceBar resourceFood;
    public UIResourceBar resourceResources;
    public UIResourceBar resourceBuildingMaterials;
    public UIResourceBar resourceFuel;
    public UIResourceBar resourceLuxuryGoods;
    public UIResourceBar resourceElectronics;
    public UIResourceBar resourceMedicines;
    //public Slider resourceFoodBar;
    //public Image resourceFoodTendention;
    //public TextMeshProUGUI resourceFoodPercentage;

    [Header("Resource options")]
    [SerializeField] private float neutralChangeThreshold = 0.005f;
    [SerializeField] private float smallChangeThreshold = 0.05f;
    public GameObject transportOrderButton;
    public GameObject vehicleButton;

    [Header("Left panel (Orders)")]
    public Transform orderListContent;
    public TextMeshProUGUI orderDetails;
    [SerializeField] private RectTransform leftExpandablePanel; // panel do rozwijania
    [SerializeField] private Button leftExpandablePanelButton;           // przycisk do otwierania/zamykania
    [SerializeField] private float leftPanelStandardWidth = 200f;   // standardowa szerokoœæ w px
    [SerializeField] private float leftPanelExpandedWidth = 300f;    // docelowa szerokoœæ w px
    private bool leftPanelIsExpanded = false;
    private Coroutine leftPanelAnimRoutine;
    [SerializeField] Button acceptOrderButton;

    [SerializeField] private TextMeshProUGUI orderListText;

    [Header("Right panel (Vehicles)")]
    [SerializeField] private RectTransform rightExpandablePanel; // panel do rozwijania
    [SerializeField] private Button rightExpandablePanelButton;           // przycisk do otwierania/zamykania
    [SerializeField] private float rightPanelStandardWidth = 200f;   // standardowa szerokoœæ w px
    [SerializeField] private float rightPanelExpandedWidth = 300f;    // docelowa szerokoœæ w px
    private bool rightPanelIsExpanded = false;
    private Coroutine rightPanelAnimRoutine;
    //public Transform arrow; // strza³ka do wskazania stanu
    public Transform vehicleListContent;
    public TextMeshProUGUI vehicleDetail;

    [Header("Down panel (Cargo management)")]
    public RectTransform cargoManagementPanel;
    private Button downExpandablePanelButton;
    private bool downPanelIsExpanded = false;
    private Coroutine downPanelAnimRoutine;
    [SerializeField] int hideDownPanelIncrease = 200;

    [Header("Buttons")]

    [SerializeField] private Button showOrdersCity;
    [SerializeField] private Button showOrdersPlayer;
    [SerializeField] private Button loadCargo;
    [SerializeField] private Button unloadCargo;

    void DefaultPanel()
    {
        if (leftExpandablePanel != null)
        {
            leftExpandablePanel.sizeDelta = new Vector2(leftPanelStandardWidth, leftExpandablePanel.sizeDelta.y);
            leftPanelIsExpanded = false;
        }
        if (rightExpandablePanel != null)
        {
            rightExpandablePanel.sizeDelta = new Vector2(rightPanelStandardWidth, rightExpandablePanel.sizeDelta.y);
            rightPanelIsExpanded = false;
        }
        cargoManagementPanel.sizeDelta = new Vector2(cargoManagementPanel.sizeDelta.x, 0);
        showOrdersCity.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ExtendedTab);
        showOrdersCity.GetComponent<Image>().color = Color.white;
        showOrdersCity.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Middle;
        showOrdersPlayer.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
        showOrdersPlayer.GetComponent<Image>().color = sM.Hex("#CFCFCF");
        showOrdersPlayer.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;

        loadCargo.interactable = false;
        unloadCargo.interactable = false;

    }

    void SwitchOrdersToCity()
    {
        cityOrders = true;
    }

    void SwitchOrdersToPlayer()
    {
        cityOrders = false;
    }

    public void HideCityPanel()
    {
        DefaultPanel();
        gameObject.SetActive(false);
    }

    public void ShowCityPanel(City city)
    {
        if (city == null) Debug.Log(StackTraceUtility.ExtractStackTrace());
        this.city = city;
        DefaultPanel();
        UpdateTabs();
        gameObject.SetActive(true);
    }
    private void Awake()
    {
        LocalizationManager.OnLanguageChanged += UpdateTabs;
        LocalizationManager.OnLanguageChanged += UpdateOrderDetails;
        LocalizationManager.OnLanguageChanged += UpdateVehicleDetails;
        //if (leftExpandablePanelButton != null)
        //    leftExpandablePanelButton.onClick.AddListener(LeftPanelToggle);

        //if (rightExpandablePanelButton != null)
        //    rightExpandablePanelButton.onClick.AddListener(RightPanelToggle);
        showOrdersCity.onClick.AddListener(() => { ShowCityOrdersButtonClicked(); });
        showOrdersPlayer.onClick.AddListener(() => { ShowPlayerOrdersButtonClicked(); });
        acceptOrderButton.onClick.AddListener(() => { DownPanelToggle(); });//to do, wywaliæ pokazywanie panelu dolnego
        DefaultPanel();
        HideCityPanel();
    }

    private void OnDestroy()
    {
        LocalizationManager.OnLanguageChanged -= UpdateTabs;
        LocalizationManager.OnLanguageChanged -= UpdateOrderDetails;
        LocalizationManager.OnLanguageChanged -= UpdateVehicleDetails;
    }
    private void OnDisable()
    {
        ShowCityOrdersButtonClicked();
    }
    void ShowCityOrdersButtonClicked()
    {
        showOrdersCity.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ExtendedTab);
        showOrdersCity.GetComponent<Image>().color = Color.white;
        showOrdersCity.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Middle;
        showOrdersPlayer.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
        showOrdersPlayer.GetComponent<Image>().color = sM.Hex("#CFCFCF");
        showOrdersPlayer.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;
        SwitchOrdersToCity(); 
        UpdateOrderList();
    }

    void ShowPlayerOrdersButtonClicked()
    {
        showOrdersPlayer.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ExtendedTab);
        showOrdersPlayer.GetComponent<Image>().color = Color.white;
        showOrdersPlayer.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Middle;
        showOrdersCity.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
        showOrdersCity.GetComponent<Image>().color = sM.Hex("#CFCFCF");
        showOrdersCity.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;

        SwitchOrdersToPlayer(); 
        UpdateOrderList();
    }

    void UpdateTabs()
    {
        if (city != null)
        {
            if (cityNameText != null) cityNameText.text = city.cityName;
            switch (city.citySize)
            {
                case City.CitySize.SmallTown:
                    if (citySizeText != null) citySizeText.text = LocalizationManager.GetText("smallTownText");
                    break;
                case City.CitySize.City:
                    if (citySizeText != null) citySizeText.text = LocalizationManager.GetText("cityText");
                    break;
                case City.CitySize.BigCity:
                    if (citySizeText != null) citySizeText.text = LocalizationManager.GetText("bigCityText");
                    break;
                case City.CitySize.MajorCity:
                    if (citySizeText != null) citySizeText.text = LocalizationManager.GetText("majorCityText");
                    break;
                case City.CitySize.Capital:
                    if (citySizeText != null) citySizeText.text = LocalizationManager.GetText("capitalText");
                    break;
            }
            UpdateResourceBars();
            UpdateOrderList();
            UpdateVehicleList();
        }
    }

    void UpdateResourceBars()
    {
        UpdateResourceBar(resourceFood, city.lastWeekResourceFood, city.currentResourceFood);
        UpdateResourceBar(resourceFuel, city.lastWeekResourceFuel, city.currentResourceFuel);
        UpdateResourceBar(resourceMedicines, city.lastWeekResourceMedicines, city.currentResourceMedicines);
        UpdateResourceBar(resourceResources, city.lastWeekResourceResources, city.currentResourceResources);
        UpdateResourceBar(resourceBuildingMaterials, city.lastWeekResourceBuildingMaterials, city.currentResourceBuildingMaterials);
        UpdateResourceBar(resourceLuxuryGoods, city.lastWeekResourceLuxuryGoods, city.currentResourceLuxuryGoods);
        UpdateResourceBar(resourceElectronics, city.lastWeekResourceElectronics, city.currentResourceElectronics);
    }
    void UpdateResourceBar(UIResourceBar resource, float lastWeekValue, float currentValue)
    {
        resource.slider.value = currentValue;
        float resourceChange = (currentValue - lastWeekValue) * 100;
        if (resourceChange > 0f)
        {
            resource.percentage.color = Color.green;
            resource.percentage.text = $"+{resourceChange:F2}%";
        }
        else
        {
            resource.percentage.color = Color.red;
            resource.percentage.text = $"{resourceChange:F2}%";
        }
        if (resourceChange > neutralChangeThreshold && resourceChange < smallChangeThreshold)
        {
            resource.image.sprite = tendentionArrow;
            resource.image.color = Color.green;
            resource.image.gameObject.transform.eulerAngles = new Vector3(0, 0, -90f);
        }
        else if (resourceChange > smallChangeThreshold)
        {
            resource.image.sprite = tendentionDoubleArrow;
            resource.image.color = Color.green;
            resource.image.gameObject.transform.eulerAngles = new Vector3(0, 0, -90f);
        }
        else if (resourceChange < -neutralChangeThreshold && resourceChange > -smallChangeThreshold)
        {
            resource.image.sprite = tendentionArrow;
            resource.image.color = Color.red;
            resource.image.gameObject.transform.eulerAngles = new Vector3(0, 0, 90f);
        }
        else if (resourceChange < -smallChangeThreshold)
        {
            resource.image.sprite = tendentionDoubleArrow;
            resource.image.color = Color.red;
            resource.image.gameObject.transform.eulerAngles = new Vector3(0, 0, 90f);
        }
        else
        {
            resource.image.sprite = tendentionNeutral;
            resource.image.color = Color.yellow;
            resource.image.gameObject.transform.eulerAngles = new Vector3(0, 0, 0f);
        }

    }

    void UpdateOrderList()
    {
        if (city == null) return;
        // wyczyœæ stare przyciski
        foreach (Transform child in orderListContent)
        {
            Destroy(child.gameObject);
        }
        // stwórz przyciski dla wszystkich pojazdów

        if (cityOrders)
        {
            foreach (TransportOrder o in city.orders)
            {
                GameObject buttonObj = Instantiate(transportOrderButton, orderListContent);
                var ob = buttonObj.GetComponent<UICityPanelTransportOrderButton>();
                ob.UpperUpdate($"{o.GetSourceCities} - {o.GetDestinationCities}");
                ob.MiddleUpdate($"{o.payment}{LocalizationManager.GetText("euroSign")}  {(o.GetTotalAmount > 0 ? $"{LocalizationManager.GetText("orderAmountText")}: {o.GetTotalAmount}" : "")} {LocalizationManager.GetText("orderTransportPackage")}: {o.GetPackageMeans} {(o.GetCubics > 0 ? $"{LocalizationManager.GetText("cbmText")} {o.GetCubics.ToString("F2")}" : "")}");
                ob.LowerUpdate($"{LocalizationManager.GetText("orderRequirements")}: {o.GetCargoRequirements}");
                buttonObj.GetComponent<Button>().onClick.AddListener(() => LeftPanelToggle(o));
            }
            orderListText.text = LocalizationManager.GetText("orderText");

        }
        else {
            foreach (TransportOrder o in player.transportOrders.Where(x => x.GetDestinationCities.Contains(city.cityName)))
            {
                GameObject buttonObj = Instantiate(transportOrderButton, orderListContent);
                var ob = buttonObj.GetComponent<UICityPanelTransportOrderButton>();
                ob.UpperUpdate($"{o.GetSourceCities} - {o.GetDestinationCities}");
                ob.MiddleUpdate($"{o.payment}{LocalizationManager.GetText("euroSign")}  {(o.GetTotalAmount > 0 ? $"{LocalizationManager.GetText("orderAmountText")}: {o.GetTotalAmount}" : "")} {LocalizationManager.GetText("orderTransportPackage")}: {o.GetPackageMeans} {(o.GetCubics > 0 ? $"{LocalizationManager.GetText("cbmText")} {o.GetCubics.ToString("F2")}" : "")}");
                ob.LowerUpdate($"{LocalizationManager.GetText("orderRequirements")}: {o.GetCargoRequirements}");
                buttonObj.GetComponent<Button>().onClick.AddListener(() => LeftPanelToggle(o));
            }
            orderListText.text = LocalizationManager.GetText("playerOrdersText");
        }

    }

    void UpdateVehicleList()
    {
        // wyczyœæ stare przyciski
        foreach (Transform child in vehicleListContent)
        {
            Destroy(child.gameObject);
        }
        // stwórz przyciski dla wszystkich pojazdów
        foreach (Vehicle v in player.vehicles.Where(x => x.currentCity == city))
        {
            GameObject buttonObj = Instantiate(vehicleButton, vehicleListContent);
            var ob = buttonObj.GetComponent<UICityPanelVehicleButton>();

            ob.vehicleName.text = v.vehicleName;
            ob.cargoBaySize.text = $"{v.length.ToString("F2")}{LocalizationManager.GetText("mText")} x {v.width.ToString("F2")}{LocalizationManager.GetText("mText")} x {v.height.ToString("F2")}{LocalizationManager.GetText("mText")}";
            ob.status.text = v.cargos.Count > 0 ? $"{LocalizationManager.GetText("loadedInText")} {v.GetVehicleFullness}%" : LocalizationManager.GetText("noCargoText");

            buttonObj.GetComponent<Button>().onClick.AddListener(() => RightPanelToggle(v));
        }
    }
    private void LeftPanelToggle(TransportOrder order)
    {
        bool otherOrderSelected = selectedOrder != null && selectedOrder != order;
        if (selectedOrder != order || selectedOrder == null)
        {
            selectedOrder = order;
            UpdateOrderDetails();
        }
        if (leftPanelIsExpanded == false || (leftPanelIsExpanded && !otherOrderSelected))
        {


            leftPanelIsExpanded = !leftPanelIsExpanded;

            if (leftPanelAnimRoutine != null)
                StopCoroutine(leftPanelAnimRoutine);

            leftPanelAnimRoutine = StartCoroutine(LeftPanelAnimateWidth(leftPanelIsExpanded));

            if (leftExpandablePanelButton != null)
            {
                // prosta animacja obrotu strza³ki
                leftExpandablePanelButton.transform.rotation = Quaternion.Euler(0, 0, leftPanelIsExpanded ? 180 : 0);
            }
        }
    }
    void UpdateOrderDetails()
    {
        //orderDetails.text = "";
        if (selectedOrder != null)
        {
            orderDetails.text = $"{LocalizationManager.GetText("orderText")}: {selectedOrder.orderNameKey}\n\n" +
                $"{LocalizationManager.GetText("orderLoadingText")}: {selectedOrder.GetSourceCities}\n" +
                $"{LocalizationManager.GetText("orderUnloadingText")}: {selectedOrder.GetDestinationCities}\n" +
                $"{LocalizationManager.GetText("orderDistanceText")}: {selectedOrder.totalDistance} {LocalizationManager.GetText("kmText")}\n\n" +
                $"{LocalizationManager.GetText("orderRateText")}: {selectedOrder.payment}{LocalizationManager.GetText("euroSign")} " +
                $"({selectedOrder.GetEuroPerKm}{LocalizationManager.GetText("euroPerKmSign")})\n\n" +
                $"{LocalizationManager.GetText("orderTransportPackage")}: {selectedOrder.GetPackageMeans}\n" +
                $"{LocalizationManager.GetText("orderAmountText")}: {selectedOrder.GetTotalAmount}\n" +
                $"{(selectedOrder.GetCubics > 0 ? $"{LocalizationManager.GetText("vehicleCargoCubics")}: {selectedOrder.GetCubics}\n\n" : "\n")}" +
                $"{LocalizationManager.GetText("orderRequirements")}: {selectedOrder.GetCargoRequirements}\n\n" +
                $"{LocalizationManager.GetText("cargoText")}:";

            foreach (Cargo c in selectedOrder.cargos)
            {
                orderDetails.text +=
                    $"\n{c.cargoNameKey}\n" +
                    $"{LocalizationManager.GetText("orderUnloadingText")}: {c.destinationCity.cityName}\n" +
                    $"{LocalizationManager.GetText("orderAmountText")}: {c.amount} {c.transportPackageKey} {(c.cargoCubics > 0 ? $" ({c.cargoCubics} {LocalizationManager.GetText("cbmText")})\n" : "\n")}" +
                    $"{LocalizationManager.GetText("packageSizeText")}: {c.packageSize.width.ToString("F2")}{LocalizationManager.GetText("mText")} x {c.packageSize.length.ToString("F2")}{LocalizationManager.GetText("mText")} x {c.packageSize.height.ToString("F2")}{LocalizationManager.GetText("mText")} ({c.Layering})\n" +
                    $"{LocalizationManager.GetText("weightText")}: {c.totalWeight} {LocalizationManager.GetText("tonnesText").ToLower()}\n" +
                    $"{LocalizationManager.GetText("loadingTimeText")}: {c.loadingTime} {LocalizationManager.GetText("hoursText").ToLower()}\n" +
                    $"{LocalizationManager.GetText("unloadingTimeText")}: {c.loadingTime} {LocalizationManager.GetText("hoursText").ToLower()}\n" +
                    $"{LocalizationManager.GetText("orderRequirements")}: {c.GetCargoRequirements}";
            }

        }
    }
    void UpdateVehicleDetails()
    {
        if (selectedVehicle != null)
        {
            var cargoLength = 0f;
            foreach (var x in selectedVehicle.cargos)
            {
                cargoLength += selectedVehicle.CheckCargoSizeRequired(x);
            }

            vehicleDetail.text = $"{LocalizationManager.GetText("selectedVehicleText")}: {selectedVehicle.vehicleName}\n\n" +
                $"{LocalizationManager.GetText("vehicleCargoStatText")}:\n" +
                $"{LocalizationManager.GetText("vehicleCargoLength")}: {selectedVehicle.length.ToString()} {LocalizationManager.GetText("mText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoWidth")}: {selectedVehicle.width.ToString()} {LocalizationManager.GetText("mText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoHeight")}: {selectedVehicle.height.ToString()} {LocalizationManager.GetText("mText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoTonnage")}: {selectedVehicle.maxLoadWeight.ToString()} {LocalizationManager.GetText("kgText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoCubics")}:  {selectedVehicle.Cubics.ToString("F2")} {LocalizationManager.GetText("m3Text").ToLower()}\n\n" +
                $"{LocalizationManager.GetText("vehicleCargoFreeLength")}: {(selectedVehicle.length - cargoLength).ToString("F2")} {LocalizationManager.GetText("metersText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoFreeWeight")}: {(selectedVehicle.maxLoadWeight - selectedVehicle.CargoWeight).ToString()} {LocalizationManager.GetText("kgText").ToLower()}\n";


            foreach (Cargo c in selectedVehicle.cargos)
            {
                vehicleDetail.text +=
                    $"\n{c.cargoNameKey}\n" +
                    $"{LocalizationManager.GetText("orderUnloadingText")}: {c.destinationCity.cityName}\n" +
                    $"{LocalizationManager.GetText("orderAmountText")}: {c.amount} {c.transportPackageKey} {(c.cargoCubics > 0 ? $" ({c.cargoCubics} {LocalizationManager.GetText("cbmText")})\n" : "\n")}" +
                    $"{LocalizationManager.GetText("weightText")}: {c.totalWeight} {LocalizationManager.GetText("tonnesText").ToLower()}\n" +
                    $"{LocalizationManager.GetText("loadedCargoLengthText")}: {selectedVehicle.CheckCargoSizeRequired(c)}{LocalizationManager.GetText("mText")}\n";
            }
        }
    }
    private IEnumerator LeftPanelAnimateWidth(bool expand)
    {
        float start = leftExpandablePanel.sizeDelta.x;
        float end = expand ? leftPanelExpandedWidth + leftPanelStandardWidth : leftPanelStandardWidth;
        float elapsed = 0f;

        while (elapsed < expandAnimationTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / expandAnimationTime));
            float newWidth = Mathf.Lerp(start, end, t);
            leftExpandablePanel.sizeDelta = new Vector2(newWidth, leftExpandablePanel.sizeDelta.y);
            yield return null;
        }

        leftExpandablePanel.sizeDelta = new Vector2(end, leftExpandablePanel.sizeDelta.y);
        leftPanelAnimRoutine = null;
    }
    private void RightPanelToggle(Vehicle vehicle)
    {
        bool otherVehicleSelected = selectedVehicle != null && selectedVehicle != vehicle;
        if (selectedVehicle != vehicle || selectedVehicle == null)
        {
            selectedVehicle = vehicle;
            UpdateVehicleDetails();
        }
        else
        {
            selectedVehicle = null;
        }
        if (rightPanelIsExpanded == false || (rightPanelIsExpanded && !otherVehicleSelected))
        {

            rightPanelIsExpanded = !rightPanelIsExpanded;

            if (rightPanelAnimRoutine != null)
                StopCoroutine(rightPanelAnimRoutine);

            rightPanelAnimRoutine = StartCoroutine(RightPanelAnimateWidth(rightPanelIsExpanded));

            if (rightExpandablePanelButton != null)
            {
                // prosta animacja obrotu strza³ki
                rightExpandablePanelButton.transform.rotation = Quaternion.Euler(0, 0, rightPanelIsExpanded ? 180 : 0);
            }
        }
    }
    private IEnumerator RightPanelAnimateWidth(bool expand)
    {
        float start = rightExpandablePanel.sizeDelta.x;
        float end = expand ? rightPanelExpandedWidth + rightPanelStandardWidth : rightPanelStandardWidth;
        float elapsed = 0f;

        while (elapsed < expandAnimationTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / expandAnimationTime));
            float newWidth = Mathf.Lerp(start, end, t);
            rightExpandablePanel.sizeDelta = new Vector2(newWidth, rightExpandablePanel.sizeDelta.y);
            yield return null;
        }

        rightExpandablePanel.sizeDelta = new Vector2(end, rightExpandablePanel.sizeDelta.y);
        rightPanelAnimRoutine = null;
    }

    private void DownPanelToggle()
    {
        downPanelIsExpanded = !downPanelIsExpanded;

        if (downPanelAnimRoutine != null)
            StopCoroutine(downPanelAnimRoutine);

        downPanelAnimRoutine = StartCoroutine(DownPanelAnimateHeight(downPanelIsExpanded));

        // Jeœli chcesz obracaæ strza³kê:
        // if (downExpandablePanelButton != null)
        //     downExpandablePanelButton.transform.rotation = Quaternion.Euler(0, 0, downPanelIsExpanded ? 180 : 0);
    }

    private IEnumerator DownPanelAnimateHeight(bool expand)
    {
        float startHeight = cargoManagementPanel.sizeDelta.y;
        float targetHeight = expand ? 200f : 0f; // 500 po rozwiniêciu, 0 po schowaniu
        float elapsed = 0f;

        while (elapsed < expandAnimationTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / expandAnimationTime));
            float newHeight = Mathf.Lerp(startHeight, targetHeight, t);
            cargoManagementPanel.sizeDelta = new Vector2(cargoManagementPanel.sizeDelta.x, newHeight);
            yield return null;
        }

        cargoManagementPanel.sizeDelta = new Vector2(cargoManagementPanel.sizeDelta.x, targetHeight);
        downPanelAnimRoutine = null;
    }
}