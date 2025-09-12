using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
    public float payment = 100f;

    public List<Vehicle> loadedVehicles = new List<Vehicle>();

    public string DestinationCities
    {
        get
        {
            if (cargos.Count() > 0) return string.Join(", ", cargos.Select(x => x.destinationCity.cityName));
            else return "";
        }
    }

}
