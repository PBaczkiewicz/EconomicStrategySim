using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class Cargo
{
    public Vehicle vehicle;

    public City sourceCity;

    [System.NonSerialized]
    public TransportOrder transportOrder;
    //public City destinationCity;

    [Header("Cargo stats")]
    public string cargoNameKey = "£adunek123";
    //public CargoType cargoType = CargoType.Pallet120x80;
    public int amount = 1; // iloœæ jednostek ³adunku (np. liczba palet, skrzynek itp.)
    public string transportPackageKey = "Pallet120x80"; // typ opakowania transportowego (np. paleta, skrzynka itp.)
    public float cargoCubics = 0f; // objêtoœæ ³adunku w metrach szeœciennych
    public UnitSize packageSize = new UnitSize(0f, 0f, 0f); // customowy rozmiar pojedynczej sztuki ³adunku
    public List<CargoRequirement> requirements = new List<CargoRequirement>();
    //public List<Goods> goods = new List<Goods>();
    public float loadingTime = 1f;
    public float unloadingTime = 1f;
    public bool canBeLayered = false;
    public City destinationCity;
    public bool delivered = false;
    public float totalWeight = 0f;

    public string GetCargoLocation
    {
        get
        {
            if (vehicle != null) return vehicle.vehicleName;
            else if (sourceCity != null) return sourceCity.cityName;
            else
            {
                Debug.Log($"Error: Location of {this} is null");
                return "";
            }
        }
    }
    public string Layering
    {
        get
        {
            if (canBeLayered) return LocalizationManager.GetText("canBeLayeredText");
            else return LocalizationManager.GetText("cannotBeLayeredText");
        }
    }
    public string GetCargoRequirements
    {
        get
        {
            HashSet<string> reqs = new HashSet<string>();
            foreach (var req in requirements)
            {
                switch (req)
                {
                    case Cargo.CargoRequirement.Covered:
                        reqs.Add(LocalizationManager.GetText("requirementCovered"));
                        break;
                    case Cargo.CargoRequirement.Curtain:
                        reqs.Add(LocalizationManager.GetText("requirementCurtain"));
                        break;
                    case Cargo.CargoRequirement.Container:
                        reqs.Add(LocalizationManager.GetText("requirementContainer"));
                        break;
                    case Cargo.CargoRequirement.Isolated:
                        reqs.Add(LocalizationManager.GetText("requirementIsolated"));
                        break;
                    case Cargo.CargoRequirement.Cooler:
                        reqs.Add(LocalizationManager.GetText("requirementCooler"));
                        break;
                    case Cargo.CargoRequirement.Freezer:
                        reqs.Add(LocalizationManager.GetText("requirementFreezer"));
                        break;
                    case Cargo.CargoRequirement.Dumper:
                        reqs.Add(LocalizationManager.GetText("requirementDumper"));
                        break;
                }
            }
            if (reqs.Count == 0) return LocalizationManager.GetText("requirementsNone");
            return string.Join(", ", reqs);
        }
    }

    public float CheckLength(Cargo cargo, Vehicle vehicle)
    {
        float cargoLength = 0f;
        int amountInRow = (int)(vehicle.width / cargo.packageSize.width);
        int amountInLayer = 1;
        if (cargo.canBeLayered) amountInLayer = (int)(vehicle.height / cargo.packageSize.height);
        if (amountInRow == 0 || amountInLayer == 0)
        {
            return -1;
        }
        int amountGrouped = amountInRow * amountInLayer;
        for (int i = 0; i < cargo.amount; i += amountGrouped)
        {
            cargoLength += cargo.packageSize.length;
        }
        return cargoLength;

    }
    public CargoType cargoType;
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
    public enum CargoRequirement
    {
        Covered,
        Curtain,
        Container,
        Isolated,
        Cooler,
        Freezer,
        Dumper,

    }


    //public enum CargoType
    //{
    //    Pallet120x80,
    //    Pallet120x100,
    //    Box,
    //    Barrel
    //}

}

[System.Serializable]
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
//public class CargoSize
//{

//    public CargoSize(Cargo cargo, Vehicle vehicle)
//    {
//        int amountInRow = (int)(vehicle.width / cargo.packageSize.width);
//        int amountInLayer = 1;
//        if (cargo.canBeLayered) amountInLayer = (int)(vehicle.height / cargo.packageSize.height);
//        if (amountInRow == 0 || amountInLayer == 0)
//        {
//            canFit = false;
//            return;
//        }
//        int amountGrouped = amountInRow * amountInLayer;
//        for (int i = 0; i < cargo.amount; i += amountGrouped)
//        {
//            cargoLength += cargo.packageSize.length;
//        }

//    }
//}


