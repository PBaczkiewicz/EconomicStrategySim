using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class TransportOrder
{
    [Header("Transport Order")]
    //public City sourceCity;
    //public City destinationCity;
    public string orderName = "Transport Order";
    public int transportId = 0;
    public List<Cargo> cargos = new List<Cargo>();
    public float payment=100f;

    public List<Vehicle> loadedVehicles = new List<Vehicle>();

}
