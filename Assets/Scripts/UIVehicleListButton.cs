using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIVehicleListButton : MonoBehaviour
{
    public Vehicle vehicle;
    private TextMeshProUGUI text;

    void Awake()
    {
        text = GetComponentInChildren<TextMeshProUGUI>();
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
        if (text == null || vehicle == null) return;

        text.text = vehicle.vehicleName;
        text.text += $"\n{LocalizationManager.GetText("cityText")}: " +
                     (vehicle.currentCity != null ? vehicle.currentCity.cityName : LocalizationManager.GetText("noCitySelectedText"));
        text.text += $"\n{LocalizationManager.GetText("cargoText")}: " +
                     (vehicle.cargos.Count > 0 ? vehicle.cargos[0].cargoName : LocalizationManager.GetText("noCargoText"));
    }
}
