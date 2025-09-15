using System;
using System.Collections;
using System.Collections.Generic;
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

    [Header("Left panel")]
    [SerializeField] private RectTransform leftExpandablePanel; // panel do rozwijania
    [SerializeField] private Button leftExpandablePanelButton;           // przycisk do otwierania/zamykania
    [SerializeField] private float leftPanelStandardWidth = 200f;   // standardowa szerokoœæ w px
    [SerializeField] private float leftPanelExpandedWidth = 300f;    // docelowa szerokoœæ w px
    private bool leftPanelIsExpanded = false;
    private Coroutine leftPanelAnimRoutine;

    [Header("Right panel")]
    [SerializeField] private RectTransform rightExpandablePanel; // panel do rozwijania
    [SerializeField] private Button rightExpandablePanelButton;           // przycisk do otwierania/zamykania
    [SerializeField] private float rightPanelStandardWidth = 200f;   // standardowa szerokoœæ w px
    [SerializeField] private float rightPanelExpandedWidth = 300f;    // docelowa szerokoœæ w px
    private bool rightPanelIsExpanded = false;
    private Coroutine rightPanelAnimRoutine;
    //public Transform arrow; // strza³ka do wskazania stanu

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

    [Header("Left panel (Orders)")]
    public Transform orderListContent;
    public TextMeshProUGUI orderDetails;
    [SerializeField] private TransportOrder selectedOrder = null;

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
    }

    public void HideCityPanel()
    {
        DefaultPanel();
        gameObject.SetActive(false);
    }

    public void ShowCityPanel(City city)
    {

        this.city = city;
        DefaultPanel();
        UpdateTabs();
        gameObject.SetActive(true);
    }
    private void Awake()
    {
        LocalizationManager.OnLanguageChanged += UpdateTabs;
        //if (leftExpandablePanelButton != null)
        //    leftExpandablePanelButton.onClick.AddListener(LeftPanelToggle);

        //if (rightExpandablePanelButton != null)
        //    rightExpandablePanelButton.onClick.AddListener(RightPanelToggle);

        DefaultPanel();
        HideCityPanel();
    }

    private void OnDestroy()
    {
        LocalizationManager.OnLanguageChanged -= UpdateTabs;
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
        // wyczyœæ stare przyciski
        foreach (Transform child in orderListContent)
        {
            Destroy(child.gameObject);
        }
        // stwórz przyciski dla wszystkich pojazdów
        foreach (TransportOrder o in city.orders)
        {
            GameObject buttonObj = Instantiate(transportOrderButton, orderListContent);
            var ob = buttonObj.GetComponent<UICityPanelTransportOrderButton>();
            ob.UpperUpdate($"{o.GetSourceCities} - {o.GetDestinationCities}");
            ob.MiddleUpdate($"{o.payment}{LocalizationManager.GetText("euroSign")}  {(o.GetTotalAmount > 0 ? $"{LocalizationManager.GetText("orderAmountText")}: {o.GetTotalAmount}" : "")} {LocalizationManager.GetText("orderTransportPackage")}: {o.GetPackageMeans} {(o.GetCubics > 0 ? $"{LocalizationManager.GetText("cbmText")} {o.GetCubics.ToString("F2")}" : "")}");
            ob.LowerUpdate($"{LocalizationManager.GetText("orderRequirements")}: {o.GetCargoRequirements}");
            buttonObj.GetComponent<Button>().onClick.AddListener(() => LeftPanelToggle(o));
        }
    }

    private void LeftPanelToggle(TransportOrder order)
    {


        //orderDetails.text = order.orderName;
        if (selectedOrder != order)
        {
            selectedOrder = order;
            LocalizationManager.OnLanguageChanged += UpdateOrderDetails;
            UpdateOrderDetails();
        }
        else
        {
            selectedOrder = null;
            LocalizationManager.OnLanguageChanged -= UpdateOrderDetails;
        }
        if (selectedOrder == order || selectedOrder == null)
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
        orderDetails.text = "";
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
                    $"{LocalizationManager.GetText("packageSizeText")}: {c.packageSize.width}{LocalizationManager.GetText("mText")}x{c.packageSize.length}{LocalizationManager.GetText("mText")}x{c.packageSize.height}{LocalizationManager.GetText("mText")} ({c.Layering})\n" +
                    $"{LocalizationManager.GetText("weightText")}: {c.totalWeight} {LocalizationManager.GetText("tonnesText").ToLower()}\n" +
                    $"{LocalizationManager.GetText("loadingTimeText")}: {c.loadingTime} {LocalizationManager.GetText("hoursText").ToLower()}\n" +
                    $"{LocalizationManager.GetText("unloadingTimeText")}: {c.loadingTime} {LocalizationManager.GetText("hoursText").ToLower()}\n" +
                    $"{LocalizationManager.GetText("orderRequirements")}: {c.GetCargoRequirements}";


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
    private void RightPanelToggle()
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
}