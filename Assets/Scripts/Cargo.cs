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
    public CargoType cargoType = CargoType.Pallet120x80;
    public int amount = 1; // iloœæ jednostek ³adunku (np. liczba palet, skrzynek itp.)
    public float cargoCubics = 0f; // objêtoœæ ³adunku w metrach szeœciennych
    public UnitSize packageSize = new UnitSize(0f, 0f, 0f); // customowy rozmiar pojedynczej sztuki ³adunku
    public List<Goods> goods = new List<Goods>();
    public float loadTime = 1f;
    public float unloadTime = 1f;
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

    public enum CargoType
    {
        Pallet120x80,
        Pallet120x100,
        Box,
        Barrel
    }

}

public class UnitSize
{
    public float height;
    public float x;
    public float y;
    public UnitSize(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.height = z;
    }
}
public class CargoSize
{
    public float width = 2.45f;
    public float length;

    public CargoSize(Cargo cargo)
    {
        switch (cargo.cargoType)
        {
            case Cargo.CargoType.Pallet120x80:
                length = (cargo.amount / 3) * 1.2f;
                if (cargo.amount % 3 != 0) length += 0.8f;
                break;
            case Cargo.CargoType.Pallet120x100:
                length = cargo.amount / 2;
                if (cargo.amount % 2 != 0) length += 1.0f;
                break;
            case Cargo.CargoType.Box:
                width = 1.0f;
                length = 1.0f;
                break;
            case Cargo.CargoType.Barrel:
                width = 0.6f;
                length = 0.6f;
                break;
            default:
                width = 1.2f;
                length = 0.8f;
                break;
        }

    }
}


