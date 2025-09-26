using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIVehiclePanelController : MonoBehaviour
{
    [Header("Main info")]
    public TextMeshProUGUI vehicleNameText;
    public TextMeshProUGUI currentCityText;
    public TextMeshProUGUI vehicleStateText;

    [Header("Tabs")]
    public Button infoTabButton;
    public Button cargoTabButton;
    public Button extraTabButton;

    [Header("Tab Contents")]
    public GameObject cargoTabContent;
    public GameObject extraTabContent;
    [Header("Info tab content")]
    public GameObject infoTabContent;
    public TextMeshProUGUI infoTabVehicleStats;
    //public TextMeshProUGUI infoTabVehicleStatus1;
    public List<TextMeshProUGUI> infoTabVehicleStatusList;
    public List<TextMeshProUGUI> infoTabVehicleStatusDamageList;

    public List<TextMeshProUGUI> infoTabVehicleStatsList;
    public List<TextMeshProUGUI> infoTabVehicleStatsValueList;

    [Header("Cargo tab content")]
    public GameObject cargoTabCargoPrefab;
    public Transform cargoListContent;

    public List<TextMeshProUGUI> cargoTabCargoStatsList;
    public List<TextMeshProUGUI> cargoTabCargoStatsValueList;
    //public TextMeshProUGUI infoTabVehicleStatus1_Damage;
    //public TextMeshProUGUI infoTabVehicleStatus2;
    //public TextMeshProUGUI infoTabVehicleStatus2_Damage;
    [Header("Options")]
    [SerializeField] private SpriteManager sM;
    private Coroutine slideRoutine;

    [Header("Animation options")]
    [SerializeField] private float slideDistance = 300f;
    [SerializeField] private float animationTime = 0.3f;
    private Vector2 targetPosition;
    private Vector2 startPosition;

    private Vehicle currentVehicle;

    void Start()
    {
        // Zakładki
        infoTabButton.onClick.AddListener(() => ShowTab(infoTabContent));
        cargoTabButton.onClick.AddListener(() => ShowTab(cargoTabContent));
        extraTabButton.onClick.AddListener(() => ShowTab(extraTabContent));

        // Domyślnie pierwsza zakładka
        ShowTab(infoTabContent);
        this.gameObject.SetActive(false);
    }
    void OnEnable()
    {
        LocalizationManager.OnLanguageChanged += UpdateTabs;

        targetPosition = new Vector2(0, 0);//this.GetComponent<RectTransform>().anchoredPosition;

        // startowa pozycja – np. poza ekranem z lewej strony
        startPosition = targetPosition + new Vector2(0, -slideDistance);
        this.GetComponent<RectTransform>().anchoredPosition = startPosition;

        StartCoroutine(SlideIn(animationTime));
    }

    private IEnumerator SlideIn(float animationTime)
    {
        float elapsed = 0f;
        while (elapsed < animationTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / animationTime));
            this.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(startPosition, targetPosition, t);
            yield return null;
        }
        this.GetComponent<RectTransform>().anchoredPosition = targetPosition;
    }

    
    private IEnumerator SlideOut(float animationTime, bool deactivate = true)
    {
        float elapsed = 0f;
        while (elapsed < animationTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / animationTime));
            this.GetComponent<RectTransform>().anchoredPosition = Vector2.Lerp(targetPosition, startPosition, t);
            yield return null;
        }
        this.GetComponent<RectTransform>().anchoredPosition = startPosition;

        if (deactivate) // 🔴 CHANGED: tylko przy pełnym zamknięciu
            gameObject.SetActive(false);
    }

    public void HidePanel()
    {
        if (slideRoutine != null)
            StopCoroutine(slideRoutine);

        slideRoutine = StartCoroutine(SlideOut(animationTime));
        currentVehicle = null;
    }
    private void OnDisable()
    {
        LocalizationManager.OnLanguageChanged -= UpdateTabs;
    }

    public void ShowVehicle(Vehicle vehicle)
    {
        if (vehicle == null || vehicle==currentVehicle)
        {
            HidePanel();
            return;
        }
        if (currentVehicle != null && vehicle != currentVehicle)
        {
            if (slideRoutine != null) StopCoroutine(slideRoutine);
            slideRoutine = StartCoroutine(SwitchVehicle(vehicle));
        }
        else
        {
            ApplyVehicle(vehicle);
            if (slideRoutine != null) StopCoroutine(slideRoutine);
            slideRoutine = StartCoroutine(SlideIn(animationTime));
        }
    }

    IEnumerator SwitchVehicle(Vehicle vehicle)
    {
        yield return StartCoroutine(SlideOut(animationTime/2, false));

        ApplyVehicle(vehicle);

        yield return StartCoroutine(SlideIn(animationTime/2));
    }
    void ApplyVehicle(Vehicle vehicle)
    {
        currentVehicle = vehicle;
        vehicleNameText.text = vehicle.vehicleName;
        currentCityText.text = vehicle.currentCity != null ? vehicle.currentCity.cityName : "Brak miasta";
        ShowTab(infoTabContent);
        // Aktualizacja zakładek
        UpdateTabs();
        vehicleNameText.color = Color.white; // można dodać kolor lub styl zależny od stanu
    }

    public void UpdateTabs()
    {
        if (currentVehicle == null) return;
        //Main text
        vehicleNameText.text = $"{LocalizationManager.GetText("selectedVehicleText")}:\n";
        vehicleNameText.text += currentVehicle.vehicleName;
        vehicleStateText.text = $"{LocalizationManager.GetText("stateVehicleText")}:\n";
        vehicleStateText.text += currentVehicle.cargos.Count > 0 ? LocalizationManager.GetText("loadedText") + $" ({currentVehicle.GetVehicleFullness}%)" : LocalizationManager.GetText("emptyVehicleText");

        currentCityText.text = $"{LocalizationManager.GetText("selectedVehicleLocationText")}:\n";
        currentCityText.text += currentVehicle.moving == false ? currentVehicle.currentCity.cityName : (LocalizationManager.GetText("inTransitText") + $" {currentVehicle.currentCity.cityName} - {currentVehicle.nextCity?.cityName ?? ""}");

        //Info tab

        foreach (var item in infoTabVehicleStatsList) item.text = "";
        foreach (var item in infoTabVehicleStatsValueList) item.text = "";

        infoTabVehicleStatsList[0].text = $"{LocalizationManager.GetText("vehicleStatText")}:";
        infoTabVehicleStatsList[1].text = $"{LocalizationManager.GetText("vehicleStatMileage")}"; infoTabVehicleStatsValueList[1].text = currentVehicle.mileage.ToString() + $" {LocalizationManager.GetText("kmText")}";
        infoTabVehicleStatsList[2].text = $"{LocalizationManager.GetText("vehicleStatMaximumSpeed")}"; infoTabVehicleStatsValueList[2].text = currentVehicle.currentMaximumSpeed.ToString() + $" {LocalizationManager.GetText("kmHText").ToLower()}";
        infoTabVehicleStatsList[3].text = $"{LocalizationManager.GetText("vehicleStatCurrentSpeed")}"; infoTabVehicleStatsValueList[3].text = currentVehicle.currentSpeed.ToString() + $" {LocalizationManager.GetText("kmHText").ToLower()}";
        infoTabVehicleStatsList[4].text = $"{LocalizationManager.GetText("vehicleStatFuelUsage")}"; infoTabVehicleStatsValueList[4].text = currentVehicle.currentFuelUsage.ToString() + $" {LocalizationManager.GetText("LPer100KmText").ToLower()}";
        infoTabVehicleStatsList[5].text = $"{LocalizationManager.GetText("vehicleStatMaximumFuelCapacity")}"; infoTabVehicleStatsValueList[5].text = currentVehicle.maximumFuelTank.ToString() + $" {LocalizationManager.GetText("litersText").ToLower()}";
        infoTabVehicleStatsList[6].text = $"{LocalizationManager.GetText("vehicleStatCurrentFuel")}"; infoTabVehicleStatsValueList[6].text = currentVehicle.currentFuel.ToString() + $" {LocalizationManager.GetText("litersText").ToLower()}";
        infoTabVehicleStatsList[7].text = $"{LocalizationManager.GetText("vehicleStatFailure")}"; infoTabVehicleStatsValueList[7].text = ((currentVehicle.currentFailureRate) * 100).ToString() + "%";
        foreach (var item in infoTabVehicleStatusList) item.text = "";
        foreach (var item in infoTabVehicleStatusDamageList) item.text = "";
        infoTabVehicleStatusList[0].text = $"{LocalizationManager.GetText("malfunctionStatus")}:";

        for (int i = 1; i <= currentVehicle.malfunctions.Count(); i++)
        {
            infoTabVehicleStatusList[i].text += $"{LocalizationManager.GetText(currentVehicle.malfunctions[i - 1].nameKey)}\n";

            switch (currentVehicle.malfunctions[i - 1].severity)
            {
                case Malfunction.Severity.Hidden:
                    infoTabVehicleStatusDamageList[i].text = $"<color=green>{LocalizationManager.GetText("malfunctionNoDamage")}\n";
                    break;
                case Malfunction.Severity.Minor:
                    infoTabVehicleStatusDamageList[i].text = $"<color=yellow>{LocalizationManager.GetText("malfunctionMinorDamage")}\n";
                    break;
                case Malfunction.Severity.Average:
                    infoTabVehicleStatusDamageList[i].text = $"<color=orange>{LocalizationManager.GetText("malfunctionAverageDamage")}\n";
                    break;
                case Malfunction.Severity.Major:
                    infoTabVehicleStatusDamageList[i].text = $"<color=red>{LocalizationManager.GetText("malfunctionMajorDamage")}\n";
                    break;
                default:
                    infoTabVehicleStatusDamageList[i].text = "error\n";
                    break;

            }
        }

        //Cargo tab
        foreach (var item in cargoTabCargoStatsList) item.text = "";
        foreach (var item in cargoTabCargoStatsValueList) item.text = "";

        cargoTabCargoStatsList[0].text = $"{LocalizationManager.GetText("vehicleCargoStatText")}:";
        cargoTabCargoStatsList[1].text = $"{LocalizationManager.GetText("vehicleCargoLength")}"; cargoTabCargoStatsValueList[1].text = currentVehicle.length.ToString() + $" {LocalizationManager.GetText("metersText").ToLower()}";
        cargoTabCargoStatsList[2].text = $"{LocalizationManager.GetText("vehicleCargoWidth")}"; cargoTabCargoStatsValueList[2].text = currentVehicle.width.ToString() + $" {LocalizationManager.GetText("metersText").ToLower()}"; ;
        cargoTabCargoStatsList[3].text = $"{LocalizationManager.GetText("vehicleCargoHeight")}"; cargoTabCargoStatsValueList[3].text = currentVehicle.height.ToString() + $" {LocalizationManager.GetText("metersText").ToLower()}"; ;
        cargoTabCargoStatsList[4].text = $"{LocalizationManager.GetText("vehicleCargoTonnage")}"; cargoTabCargoStatsValueList[4].text = currentVehicle.maxLoadWeight.ToString() + $" {LocalizationManager.GetText("kgText").ToLower()}";
        cargoTabCargoStatsList[5].text = $"{LocalizationManager.GetText("vehicleCargoCubics")}"; cargoTabCargoStatsValueList[5].text = currentVehicle.Cubics.ToString("F2") + $" {LocalizationManager.GetText("m3Text").ToLower()}";
        cargoTabCargoStatsList[6].text = $"{LocalizationManager.GetText("vehicleCargoFreeWeight")}"; cargoTabCargoStatsValueList[6].text = (currentVehicle.maxLoadWeight - currentVehicle.CargoWeight).ToString() + $" {LocalizationManager.GetText("kgText").ToLower()}";
        var cargoLength = 0f;
        foreach (var x in currentVehicle.cargos)
        {
            cargoLength += currentVehicle.CheckCargoSizeRequired(x);
        }
        cargoTabCargoStatsList[7].text = $"{LocalizationManager.GetText("vehicleCargoFreeLength")}"; cargoTabCargoStatsValueList[7].text = (currentVehicle.length - cargoLength).ToString("F2") + $" {LocalizationManager.GetText("metersText").ToLower()}"; ;

        UpdateCargoList();
    }

    void UpdateCargoList()
    {
        foreach (Transform child in cargoListContent)
        {
            Destroy(child.gameObject);
        }
        foreach (var cargo in currentVehicle.cargos)
        {
            var buttonObj = Instantiate(cargoTabCargoPrefab, cargoListContent);
            var txt = buttonObj.GetComponent<VehiclePanelCargoButtonScript>();
            txt.UpperUpdate($"{LocalizationManager.GetText(cargo.cargoNameKey)} {LocalizationManager.GetText("cargoDestination")} {cargo.destinationCity}");
            txt.LowerUpdate($"{LocalizationManager.GetText("weightText")}: {cargo.totalWeight} kg, {LocalizationManager.GetText("lengthText")}: {cargo.CheckLength(cargo, cargo.vehicle).ToString()} {LocalizationManager.GetText("mText")}");
        }
    }

    private void ShowTab(GameObject tabContent)
    {
        infoTabContent.SetActive(tabContent == infoTabContent);
        cargoTabContent.SetActive(tabContent == cargoTabContent);
        extraTabContent.SetActive(tabContent == extraTabContent);

        if (tabContent == infoTabContent)
        {
            infoTabButton.interactable = false;
            cargoTabButton.interactable = true;
            extraTabButton.interactable = true;
            infoTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ExtendedTab);
            cargoTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
            extraTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
            infoTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Middle;
            cargoTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;
            extraTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;
        }
        else if (tabContent == cargoTabContent)
        {
            infoTabButton.interactable = true;
            cargoTabButton.interactable = false;
            extraTabButton.interactable = true;
            infoTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
            cargoTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ExtendedTab);
            extraTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
            infoTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;
            cargoTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Middle;
            extraTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;
        }
        else
        {
            infoTabButton.interactable = true;
            cargoTabButton.interactable = true;
            extraTabButton.interactable = false;
            infoTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
            cargoTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ShortenedTab);
            extraTabButton.GetComponent<Image>().sprite = sM.Get(SpriteManager.SpriteId.ExtendedTab);
            infoTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;
            cargoTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Bottom;
            extraTabButton.GetComponentInChildren<TextMeshProUGUI>().verticalAlignment = VerticalAlignmentOptions.Middle;

        }
    }
}