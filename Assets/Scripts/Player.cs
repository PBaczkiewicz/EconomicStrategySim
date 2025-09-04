using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public string playerName = "Gracz 1";
    public float money = 10000;

    public PlayerController playerController;
    public List<Vehicle> vehicles = new List<Vehicle>();

    public List<TransportOrder> transportOrders = new List<TransportOrder>();

    private void Start()
    {
        this.GetComponent<PlayerController>();

        foreach(Vehicle v in vehicles)
        {
            v.owner = this; // przypisanie w³aœciciela do pojazdu
            v.vehicleListUI = FindObjectOfType<VehicleListUI>(); // przypisanie UI pojazdów
        }
    }
}
