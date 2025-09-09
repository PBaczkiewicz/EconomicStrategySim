using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIVehicleListButton : MonoBehaviour
{
    public Vehicle vehicle;
    public TextMeshProUGUI vehicleText;
    public TextMeshProUGUI cityText;
    public TextMeshProUGUI cargoText;

    void Awake()
    {
        UpdateText();

        // subskrybuj zmianê jêzyka
        LocalizationManager.OnLanguageChanged += UpdateText;
    }

    void OnDestroy()
    {
        LocalizationManager.OnLanguageChanged -= UpdateText;
    }

    public void UpdateText()
    {
        if (vehicle == null) return;

        vehicleText.text = vehicle.vehicleName;
        cityText.text = $"{LocalizationManager.GetText("cityText")}: " +
                     (vehicle.currentCity != null ? vehicle.currentCity.cityName : LocalizationManager.GetText("noCitySelectedText"));
        cargoText.text = $"{LocalizationManager.GetText("cargoText")}: " +
                     (vehicle.cargos.Count > 0 ? vehicle.cargos[0].cargoName : LocalizationManager.GetText("noCargoText"));
    }
}
