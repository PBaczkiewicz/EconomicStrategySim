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
    [SerializeField] float expandAnimationTime = 0.25f;   // czas animacji w sekundach
    public City city;
    public Player player;
    [SerializeField] TransportOrder selectedOrder = null;
    [SerializeField] Vehicle selectedVehicle = null;
    public Vehicle SelectedVehicle { get { return selectedVehicle; } set { selectedVehicle = value; LoadCargoAvailibility(); } }
    [SerializeField] Cargo selectedCargo = null;
    public Cargo SelectedCargo { get { return selectedCargo; } set { selectedCargo = value; LoadCargoAvailibility(); } }
    [SerializeField] Cargo selectedPlayerCargo = null;
    public Cargo SelectedPlayerCargo { get { return selectedPlayerCargo; } set { selectedPlayerCargo = value; UnloadCargoAvailibility(); } }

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
    [SerializeField] float neutralChangeThreshold = 0.005f;
    [SerializeField] float smallChangeThreshold = 0.05f;
    public GameObject transportOrderButton;
    public GameObject vehicleButton;
    public GameObject cargoButton;
    public UIVehicleList uiVehicleList;

    [Header("Left panel (Orders)")]
    public Transform orderListContent;
    public TextMeshProUGUI orderDetails;
    [SerializeField] RectTransform leftExpandablePanel; // panel do rozwijania
    [SerializeField] Button leftExpandablePanelButton;           // przycisk do otwierania/zamykania
    [SerializeField] float leftPanelStandardWidth = 200f;   // standardowa szerokoœæ w px
    [SerializeField] float leftPanelExpandedWidth = 300f;    // docelowa szerokoœæ w px
    bool leftPanelIsExpanded = false;
    Coroutine leftPanelAnimRoutine;
    [SerializeField] Button acceptOrderButton;

    [SerializeField] TextMeshProUGUI orderListText;

    [Header("Right panel (Vehicles)")]
    [SerializeField] RectTransform rightExpandablePanel; // panel do rozwijania
    [SerializeField] Button rightExpandablePanelButton;           // przycisk do otwierania/zamykania
    [SerializeField] float rightPanelStandardWidth = 200f;   // standardowa szerokoœæ w px
    [SerializeField] float rightPanelExpandedWidth = 300f;    // docelowa szerokoœæ w px
    bool rightPanelIsExpanded = false;
    Coroutine rightPanelAnimRoutine;
    //public Transform arrow; // strza³ka do wskazania stanu
    public Transform vehicleListContent;
    public TextMeshProUGUI vehicleDetail;

    [Header("Down panel (Cargo management)")]
    public RectTransform cargoManagementPanel;
    [SerializeField] Button downExpandablePanelButton;
    bool downPanelIsExpanded = false;
    Coroutine downPanelAnimRoutine;
    [SerializeField] Transform playerCargosToUnload;
    [SerializeField] Transform cityCargosToLoad;

    [Header("Buttons")]

    [SerializeField] Button showOrdersCity;
    [SerializeField] Button showOrdersPlayer;
    [SerializeField] Button loadCargo;
    [SerializeField] Button unloadCargo;
    //[SerializeField]  Button cargoPanelButton;
    #region Base setup
    void Awake()
    {
        LocalizationManager.OnLanguageChanged += UpdateTabs;
        LocalizationManager.OnLanguageChanged += UpdateOrderDetails;
        LocalizationManager.OnLanguageChanged += UpdateVehicleDetails;
        LocalizationManager.OnLanguageChanged += UpdatePlayerCargos;
        LocalizationManager.OnLanguageChanged += UpdateCityCargos;
        //if (leftExpandablePanelButton != null)
        //    leftExpandablePanelButton.onClick.AddListener(LeftPanelToggle);

        //if (rightExpandablePanelButton != null)
        //    rightExpandablePanelButton.onClick.AddListener(RightPanelToggle);
        showOrdersCity.onClick.AddListener(() => { ShowCityOrdersButtonClicked(); });
        showOrdersPlayer.onClick.AddListener(() => { ShowPlayerOrdersButtonClicked(); });
        downExpandablePanelButton.onClick.AddListener(() => { DownPanelToggle(); });
        acceptOrderButton.onClick.AddListener(() => { AcceptOrder(); });
        loadCargo.onClick.AddListener(() => { LoadCargo(); });
        unloadCargo.onClick.AddListener(() => { UnloadCargo(); });
        DefaultPanel();
        HideCityPanel();
    }
    void OnDestroy()
    {
        LocalizationManager.OnLanguageChanged -= UpdateTabs;
        LocalizationManager.OnLanguageChanged -= UpdateOrderDetails;
        LocalizationManager.OnLanguageChanged -= UpdateVehicleDetails;
        LocalizationManager.OnLanguageChanged -= UpdatePlayerCargos;
        LocalizationManager.OnLanguageChanged -= UpdateCityCargos;
    }
    void OnDisable()
    {
        ShowCityOrdersButtonClicked();
    }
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
        if (downExpandablePanelButton != null)
        {
            downExpandablePanelButton.transform.rotation = Quaternion.Euler(0, 0, downPanelIsExpanded ? -90 : 90);
            cargoManagementPanel.sizeDelta = new Vector2(cargoManagementPanel.sizeDelta.x, 0);
            downPanelIsExpanded = false;
        }
        loadCargo.interactable = false;
        unloadCargo.interactable = false;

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
        selectedVehicle = null;
        selectedCargo = null;
        selectedPlayerCargo = null;
        selectedOrder = null;
        gameObject.SetActive(true);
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
    #endregion
    #region Main tab (city resources)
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
    #endregion
    #region Left tab (orders)
    IEnumerator LeftPanelAnimateWidth(bool expand)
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
    void LeftPanelToggle(TransportOrder order)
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
            foreach (TransportOrder o in city.orders.Where(x => x.taken == false))
            {
                GameObject buttonObj = Instantiate(transportOrderButton, orderListContent);
                var ob = buttonObj.GetComponent<TripleTextButton>();
                ob.UpperUpdate($"{o.GetSourceCities} - {o.GetDestinationCities}");
                ob.MiddleUpdate($"{o.payment}{LocalizationManager.GetText("euroSign")}  {(o.GetTotalAmount > 0 ? $"{LocalizationManager.GetText("orderAmountText")}: {o.GetTotalAmount}" : "")} {LocalizationManager.GetText("orderTransportPackage")}: {o.GetPackageMeans} {(o.GetCubics > 0 ? $"{LocalizationManager.GetText("cbmText")} {o.GetCubics.ToString("F2")}" : "")}");
                ob.LowerUpdate($"{LocalizationManager.GetText("orderRequirements")}: {o.GetCargoRequirements}");
                buttonObj.GetComponent<Button>().onClick.AddListener(() => LeftPanelToggle(o));
            }
            orderListText.text = LocalizationManager.GetText("orderText");

        }
        else
        {
            foreach (TransportOrder o in player.transportOrders.Where(x => x.GetDestinationCities.Contains(city.cityName) || x.GetSourceCities.Contains(city.cityName)))
            {
                GameObject buttonObj = Instantiate(transportOrderButton, orderListContent);
                var ob = buttonObj.GetComponent<TripleTextButton>();
                ob.UpperUpdate($"{o.GetSourceCities} - {o.GetDestinationCities}");
                ob.MiddleUpdate($"{o.payment}{LocalizationManager.GetText("euroSign")}  {(o.GetTotalAmount > 0 ? $"{LocalizationManager.GetText("orderAmountText")}: {o.GetTotalAmount}" : "")} {LocalizationManager.GetText("orderTransportPackage")}: {o.GetPackageMeans} {(o.GetCubics > 0 ? $"{LocalizationManager.GetText("cbmText")} {o.GetCubics.ToString("F2")}" : "")}");
                ob.LowerUpdate($"{LocalizationManager.GetText("orderRequirements")}: {o.GetCargoRequirements}");
                buttonObj.GetComponent<Button>().onClick.AddListener(() => LeftPanelToggle(o));
            }
            orderListText.text = LocalizationManager.GetText("playerOrdersText");
        }

    }
    void UpdateOrderDetails()
    {
        //orderDetails.text = "";
        if (selectedOrder != null)
        {
            orderDetails.text = //$"{LocalizationManager.GetText("orderText")}: {selectedOrder.OrderNumber}\n\n" +
                $"{LocalizationManager.GetText("orderLoadingText")}: {selectedOrder.GetSourceCities}\n" +
                $"{LocalizationManager.GetText("orderUnloadingText")}: {selectedOrder.GetDestinationCities}\n" +
                $"{LocalizationManager.GetText("orderDistanceText")}: {selectedOrder.totalDistance} {LocalizationManager.GetText("kmText")}\n\n" +
                $"{LocalizationManager.GetText("orderRateText")}: {selectedOrder.payment}{LocalizationManager.GetText("euroSign")} " +
                $"({selectedOrder.GetEuroPerKm}{LocalizationManager.GetText("euroPerKmSign")})\n\n" +
                $"{LocalizationManager.GetText("orderTransportPackage")}: {selectedOrder.GetPackageMeans}\n" +
                $"{LocalizationManager.GetText("orderAmountText")}: {selectedOrder.GetTotalAmount}\n" +
                $"{(selectedOrder.GetCubics > 0 ? $"{LocalizationManager.GetText("vehicleCargoCubics")}: {selectedOrder.GetCubics}\n\n" : "\n")}" +
                $"{LocalizationManager.GetText("orderRequirements")}: {selectedOrder.GetCargoRequirements}\n\n";


            if (cityOrders == false)
                orderDetails.text +=
                    $"{LocalizationManager.GetText("deliveriedText")}: {selectedOrder.GetDeliveriedCargosCount}/{selectedOrder.cargos.Count()}\n\n" +
                    $"{LocalizationManager.GetText("cargoLeftToDeliverText")}:";
            else
                orderDetails.text +=
                    $"{LocalizationManager.GetText("cargoText")}:";
            foreach (Cargo c in selectedOrder.cargos)
            {
                if ((cityOrders == false && c.delivered == false) || cityOrders)
                    orderDetails.text +=
                        $"\n{c.cargoNameKey}\n" +
                        $"{(cityOrders == false ? $"{LocalizationManager.GetText("vehicleText")}: {c.GetCargoLocation}\n" : "")}" +
                        $"{LocalizationManager.GetText("orderUnloadingText")}: {c.destinationCity.cityName}\n" +
                        $"{LocalizationManager.GetText("orderAmountText")}: {c.amount} {c.transportPackageKey} {(c.cargoCubics > 0 ? $" ({c.cargoCubics} {LocalizationManager.GetText("cbmText")})\n" : "\n")}" +
                        $"{LocalizationManager.GetText("packageSizeText")}: {c.packageSize.width.ToString("F2")}{LocalizationManager.GetText("mText")} x {c.packageSize.length.ToString("F2")}{LocalizationManager.GetText("mText")} x {c.packageSize.height.ToString("F2")}{LocalizationManager.GetText("mText")} ({c.Layering})\n" +
                        $"{LocalizationManager.GetText("weightText")}: {c.totalWeight} {LocalizationManager.GetText("tonnesText").ToLower()}\n" +
                        $"{LocalizationManager.GetText("loadingTimeText")}: {c.loadingTime} {LocalizationManager.GetText("hoursText").ToLower()}\n" +
                        $"{LocalizationManager.GetText("unloadingTimeText")}: {c.loadingTime} {LocalizationManager.GetText("hoursText").ToLower()}\n" +
                        $"{LocalizationManager.GetText("orderRequirements")}: {c.GetCargoRequirements}\n";
            }

        }
    }
    void SwitchOrdersToCity()
    {
        cityOrders = true;
        acceptOrderButton.interactable = true;
    }
    void SwitchOrdersToPlayer()
    {
        cityOrders = false;
        acceptOrderButton.interactable = false;
    }
    void AcceptOrder()
    {
        TransportOrderManager.CreateOrder(selectedOrder, city.country, DateTime.Now);
        player.transportOrders.Add(selectedOrder);
        selectedOrder.player = player;
        //selectedOrder = null;
        UpdateOrderList();
        UpdateCityCargos();
        if (!downPanelIsExpanded) DownPanelToggle();
    }
    #endregion
    #region Right tab (vehicles)
    IEnumerator RightPanelAnimateWidth(bool expand)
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
    void RightPanelToggle(Vehicle vehicle)
    {
        bool otherVehicleSelected = SelectedVehicle != null && SelectedVehicle != vehicle;
        if (SelectedVehicle != vehicle || SelectedVehicle == null)
        {
            SelectedVehicle = vehicle;
            UpdateVehicleDetails();
        }
        else
        {
            SelectedVehicle = null;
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
    void UpdateVehicleList()
    {
        // wyczyœæ stare przyciski
        foreach (Transform child in vehicleListContent)
        {
            Destroy(child.gameObject);
        }
        // stwórz przyciski dla wszystkich pojazdów
        foreach (Vehicle v in player.vehicles.Where(x => x.currentCity == city && x.Moving == false))
        {
            GameObject buttonObj = Instantiate(vehicleButton, vehicleListContent);
            var ob = buttonObj.GetComponent<UICityPanelVehicleButton>();

            ob.vehicleName.text = v.vehicleName;
            ob.cargoBaySize.text = $"{v.length.ToString("F2")}{LocalizationManager.GetText("mText")} x {v.width.ToString("F2")}{LocalizationManager.GetText("mText")} x {v.height.ToString("F2")}{LocalizationManager.GetText("mText")}";
            ob.status.text = v.cargos.Count > 0 ? $"{LocalizationManager.GetText("loadedInText")} {v.GetVehicleFullness}%" : LocalizationManager.GetText("noCargoText");

            buttonObj.GetComponent<Button>().onClick.AddListener(() => RightPanelToggle(v));
        }
        uiVehicleList.GenerateList();
    }
    void UpdateVehicleDetails()
    {
        if (SelectedVehicle != null)
        {
            var cargoLength = 0f;
            foreach (var x in SelectedVehicle.cargos)
            {
                cargoLength += SelectedVehicle.CheckCargoSizeRequired(x);
            }

            vehicleDetail.text = $"{LocalizationManager.GetText("selectedVehicleText")}: {SelectedVehicle.vehicleName}\n\n" +
                $"{LocalizationManager.GetText("vehicleCargoStatText")}:\n" +
                $"{LocalizationManager.GetText("vehicleCargoLength")}: {SelectedVehicle.length.ToString()} {LocalizationManager.GetText("mText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoWidth")}: {SelectedVehicle.width.ToString()} {LocalizationManager.GetText("mText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoHeight")}: {SelectedVehicle.height.ToString()} {LocalizationManager.GetText("mText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoTonnage")}: {SelectedVehicle.maxLoadWeight.ToString()} {LocalizationManager.GetText("kgText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoCubics")}:  {SelectedVehicle.Cubics.ToString("F2")} {LocalizationManager.GetText("m3Text").ToLower()}\n\n" +
                $"{LocalizationManager.GetText("vehicleCargoFreeLength")}: {(SelectedVehicle.length - cargoLength).ToString("F2")} {LocalizationManager.GetText("metersText").ToLower()}\n" +
                $"{LocalizationManager.GetText("vehicleCargoFreeWeight")}: {(SelectedVehicle.maxLoadWeight - SelectedVehicle.CargoWeight).ToString()} {LocalizationManager.GetText("kgText").ToLower()}\n";


            foreach (Cargo c in SelectedVehicle.cargos)
            {
                vehicleDetail.text +=
                    $"\n{c.cargoNameKey}\n" +
                    $"{LocalizationManager.GetText("orderUnloadingText")}: {c.destinationCity.cityName}\n" +
                    $"{LocalizationManager.GetText("orderAmountText")}: {c.amount} {c.transportPackageKey} {(c.cargoCubics > 0 ? $" ({c.cargoCubics} {LocalizationManager.GetText("cbmText")})\n" : "\n")}" +
                    $"{LocalizationManager.GetText("weightText")}: {c.totalWeight} {LocalizationManager.GetText("tonnesText").ToLower()}\n" +
                    $"{LocalizationManager.GetText("loadedCargoLengthText")}: {SelectedVehicle.CheckCargoSizeRequired(c)}{LocalizationManager.GetText("mText")}\n";
            }
        }
    }
    #endregion
    #region Down tab (cargo management)
    IEnumerator DownPanelAnimateHeight(bool expand)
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
    void DownPanelToggle()
    {
        UpdateCityCargos();
        UpdatePlayerCargos();
        downPanelIsExpanded = !downPanelIsExpanded;

        if (downPanelAnimRoutine != null)
            StopCoroutine(downPanelAnimRoutine);

        downPanelAnimRoutine = StartCoroutine(DownPanelAnimateHeight(downPanelIsExpanded));

        if (downExpandablePanelButton != null)
            downExpandablePanelButton.transform.rotation = Quaternion.Euler(0, 0, downPanelIsExpanded ? -90 : 90);
    }
    void UpdateCityCargos()
    {
        foreach (Transform child in cityCargosToLoad)
        {
            Destroy(child.gameObject);
        }
        foreach (TransportOrder to in city.orders.Where(x => x.player == player))
        {
            foreach (Cargo c in to.cargos.Where(x => x.sourceCity == city && x.vehicle == null))
            {
                GameObject buttonObj = Instantiate(cargoButton, cityCargosToLoad);
                var ob = buttonObj.GetComponent<TripleTextButton>();
                buttonObj.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.WhiteBox);
                ob.UpperUpdate($"{LocalizationManager.GetText("orderNumberShortText")}: {to.OrderNumber} {LocalizationManager.GetText("destText")} {c.destinationCity.cityName}");
                ob.MiddleUpdate($"{LocalizationManager.GetText("cargoText")}: {(c.amount > 0 ? $"{c.amount}" : $"{c.cargoCubics} {LocalizationManager.GetText("m3Text")}")} {c.transportPackageKey}");
                ob.LowerUpdate($"{LocalizationManager.GetText("loadingTimeText")}: {c.loadingTime}");
                buttonObj.GetComponent<Button>().onClick.AddListener(() => CityCargoClicked(c, buttonObj));
            }


        }
        UpdateCityCargosSprite();
    }
    void UpdateCityCargosSprite()
    {
        foreach (Transform child in cityCargosToLoad)
        {
            child.gameObject.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.WhiteBox);
        }
    }

    void UpdatePlayerCargosSprite()
    {
        foreach (Transform child in playerCargosToUnload)
        {
            child.gameObject.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.WhiteBox);
        }
    }
    void UpdatePlayerCargos()
    {
        // wyczyœæ stare przyciski
        foreach (Transform child in playerCargosToUnload)
        {
            Destroy(child.gameObject);
        }

        foreach (Vehicle v in player.vehicles.Where(x => x.currentCity == city))
        {
            foreach (Cargo c in v.cargos.Where(y => y.destinationCity == city && !y.delivered))
            {
                GameObject buttonObj = Instantiate(cargoButton, playerCargosToUnload);
                var ob = buttonObj.GetComponent<TripleTextButton>();
                buttonObj.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.WhiteBox);
                ob.UpperUpdate($"{LocalizationManager.GetText("vehicleText")}: {v.vehicleName}");
                ob.MiddleUpdate($"{LocalizationManager.GetText("cargoText")}: {(c.amount > 0 ? $"{c.amount}" : $"{c.cargoCubics} {LocalizationManager.GetText("m3Text")}")} {c.transportPackageKey}");
                ob.LowerUpdate($"{LocalizationManager.GetText("unloadingTimeText")}: {c.unloadingTime}");
                buttonObj.GetComponent<Button>().onClick.AddListener(() => PlayerCargoClicked(c, buttonObj));
            }
        }
        UpdatePlayerCargosSprite();
    }
    void LoadCargoAvailibility()
    {
        if (SelectedVehicle != null && SelectedCargo != null && SelectedCargo.sourceCity != null)
        {
            loadCargo.interactable = true;
        }
        else
        {
            loadCargo.interactable = false;
        }
    }
    void UnloadCargoAvailibility()
    {
        if (SelectedPlayerCargo != null)
        {
            unloadCargo.interactable = true;
        }
    }
    void CityCargoClicked(Cargo cargo, GameObject button)
    {
        UpdateCityCargosSprite();
        if (SelectedCargo == cargo)
        {
            SelectedCargo = null;
        }
        else
        {
            SelectedCargo = cargo;
            button.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ButtonFrame);
        }
    }
    void PlayerCargoClicked(Cargo cargo, GameObject button)
    {
        UpdatePlayerCargosSprite();
        UpdateVehicleDetails();
        if (cargo.vehicle != null) selectedVehicle = cargo.vehicle;
        if (SelectedPlayerCargo == cargo)
        {
            SelectedPlayerCargo = null;
            button.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.WhiteBox);
        }
        else
        {
            SelectedPlayerCargo = cargo;
            button.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ButtonFrame);
        }
    }

    void LoadCargo()
    {
        if (selectedCargo != null)
        {
            SelectedVehicle.LoadCargo(selectedCargo);
            selectedCargo = null;
        }
        UpdateCityCargos();
        UpdateVehicleDetails();
        UpdateVehicleList();
    }
    void UnloadCargo()
    {
        if (selectedPlayerCargo != null)
        {
            SelectedPlayerCargo.vehicle.UnloadCargo(selectedPlayerCargo);
        }
        UpdatePlayerCargos();
        UpdateVehicleDetails();
        UpdateVehicleList();
    }

    #endregion
}
