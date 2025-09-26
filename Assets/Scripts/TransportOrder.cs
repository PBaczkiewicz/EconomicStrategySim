using System;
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
    //public string OrderNumber = $"Transport Order";
    //public int transportId = 0;
    public Player player;
    public List<Cargo> cargos = new List<Cargo>();
    public float payment = 100f;
    public int totalDistance = 100;
    public bool taken = false;
    public List<Vehicle> loadedVehicles = new List<Vehicle>();

    [SerializeField] public int OrderId { get; private set; }   // numer w danym dniu
    [SerializeField] public string CountryCode { get; private set; } // np. "PL"
    [SerializeField] public DateTime OrderDate { get; private set; }  // data w grze

    [SerializeField] public string OrderNumber => $"{CountryCode}/{OrderId}/{OrderDate.ToString("MM\\/yy")}";

    public void SetOrderNumber(int dailyId, string countryCode, DateTime date)
    {
        OrderId = dailyId;
        CountryCode = countryCode;
        OrderDate = date;
    }
    public TransportOrder()
    {

    }

    public string GetSourceCities
    {
        get
        {
            if (cargos.Count() > 0) return string.Join(", ", cargos.Select(x => x.sourceCity.cityName).Distinct());
            else return "";
        }
    }
    public string GetDestinationCities
    {
        get
        {
            if (cargos.Count() > 0) return string.Join(", ", cargos.Select(x => x.destinationCity.cityName).Distinct());
            else return "";
        }
    }
    public int GetDeliveriedCargosCount
    {
        get
        {
            return cargos.Where(x => x.delivered == true).Count();
        }
    }
    public float GetEuroPerKm
    {
        get
        {
            if (totalDistance > 0) return payment / totalDistance;
            else return 0f;
        }
    }
    public int GetTotalAmount
    {
        get
        {
            if (cargos.Count() > 0) return cargos.Sum(x => x.amount);
            else return 0;
        }
    }
    public float GetCubics
    {
        get
        {
            if (cargos.Count() > 0) return cargos.Sum(x => x.cargoCubics * x.amount);
            else return 0f;
        }
    }
    public string GetPackageMeans
    {
        get
        {
            if (cargos.Count() > 0) return string.Join(", ", cargos.Select(x => x.transportPackageKey).Distinct());
            else return "";
        }
    }
    public string GetCargoRequirements
    {
        get
        {
            if (cargos.Count() > 0)
            {
                HashSet<string> reqs = new HashSet<string>();
                foreach (var cargo in cargos)
                {
                    foreach (var req in cargo.requirements)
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
                }
                if (reqs.Count == 0) return LocalizationManager.GetText("requirementsNone");
                return string.Join(", ", reqs);
            }
            else return "";
        }
    }

}
