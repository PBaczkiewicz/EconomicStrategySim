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
        if (vehicle.moving == false)
        {
            cityText.text = $"{LocalizationManager.GetText("cityText")}: " +
                         (vehicle.currentCity != null ? vehicle.currentCity.cityName : LocalizationManager.GetText("noCitySelectedText"));
        }
        else
        {

            //cityText.text = (LocalizationManager.GetText("inTransitText") + $" {vehicle.currentCity.cityName} -> {vehicle.nextCity?.cityName ?? ""} >| {vehicle.finalDestinationCity.cityName}");
            cityText.text = $"{vehicle.currentCity.cityName} -> {vehicle.nextCity?.cityName ?? ""} {(vehicle.nextCity==vehicle.finalDestinationCity? "": $" >|{vehicle.finalDestinationCity.cityName}")}";

        }
        cargoText.text = vehicle.cargos.Count > 0 ? $"{LocalizationManager.GetText("loadedInText")} {vehicle.GetVehicleFullness}%\n{LocalizationManager.GetText("placeOfDeliveryText")}: {vehicle.GetDestinationCities}" : LocalizationManager.GetText("noCargoText");
    }
}
