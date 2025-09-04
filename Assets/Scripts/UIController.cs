using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public Vehicle selectedVehicle;
    public PlayerController playerController;
    public UIVehicleList vehicleListUI;

    public void Start()
    {
    }
    
    public void OnLoadButtonPressed()
    {
        
        //selectedVehicle = playerController.selectedVehicle;

        //if (selectedVehicle != null && selectedVehicle.currentCity != null)
        //{
        //    Cargo2 cargo = selectedVehicle.currentCity.GetCargo();
        //    if (cargo != null)
        //    {
        //        selectedVehicle.LoadCargo(cargo);
        //        selectedVehicle.currentCity.RemoveCargo(cargo);
        //    }
        //}
        //vehicleListUI.GenerateList();
    }

    public void OnUnloadButtonPressed()
    {
        //selectedVehicle = playerController.selectedVehicle;
        //if (selectedVehicle != null && selectedVehicle.currentCity != null)
        //{
        //    selectedVehicle.UnloadCargo(selectedVehicle.currentCity);
        //}
        //vehicleListUI.GenerateList();
    }
}
