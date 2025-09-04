using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Goods
{
    public string cargoName = "£adunek";
    public CargoType cargoType;
    public float weight=0f;


    public enum CargoType
    {
        Food,
        Resources,
        BuildingMaterials,
        Fuel,
        LuxuryGoods,
        Electronics,
        Medicines

    }
}
