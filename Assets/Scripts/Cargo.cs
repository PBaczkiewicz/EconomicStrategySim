using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class Cargo
{
    //[System.NonSerialized]public TransportOrder transportOrder;

    public Vehicle vehicle;

    public City sourceCity;
    public City destinationCity;

    [Header("Cargo stats")]
    public string cargoName = "£adunek123";
    //public CargoType cargoType = CargoType.Pallet120x80;
    public int amount = 1; // iloœæ jednostek ³adunku (np. liczba palet, skrzynek itp.)
    public float cargoCubics = 0f; // objêtoœæ ³adunku w metrach szeœciennych
    public UnitSize packageSize = new UnitSize(0f, 0f, 0f); // customowy rozmiar pojedynczej sztuki ³adunku
    public List<Goods> goods = new List<Goods>();
    public float loadingTime = 1f;
    public float unloadingTime = 1f;
    public bool canBeLayered = false;
    public float TotalWeight
    {
        get
        {
            float sum = 0f;
            foreach (var x in goods)
            {
                sum += x.weight;
            }
            return sum;
        }

    }

    //public enum CargoType
    //{
    //    Pallet120x80,
    //    Pallet120x100,
    //    Box,
    //    Barrel
    //}

}

public class UnitSize
{
    public float height;
    public float width;
    public float length;
    public UnitSize(float width, float length, float height)
    {
        this.width = width;
        this.length = length;
        this.height = height;
    }
}
public class CargoSize
{
    public float cargoLength = 0f;
    public bool canFit;
    public CargoSize(Cargo cargo, Vehicle vehicle)
    {
        int amountInRow = (int)(vehicle.width / cargo.packageSize.width);
        int amountInLayer = 1;
        if (cargo.canBeLayered) amountInLayer = (int)(vehicle.height / cargo.packageSize.height);
        if (amountInRow == 0 || amountInLayer == 0)
        {
            canFit = false;
            return;
        }
        int amountGrouped = amountInRow * amountInLayer;
        for(int i=0; i<cargo.amount; i+=amountGrouped)
        {
            cargoLength += cargo.packageSize.length;
        }

    }
}


