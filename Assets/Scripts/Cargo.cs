using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class Cargo  
{
    [System.NonSerialized]public TransportOrder transportOrder;

    public Vehicle vehicle;

    [Header("Cargo stats")]
    public string cargoName = "£adunek123";
    public string cargoType = "Testowy typ";//TO DO do zmiany na enum
    public float weight = 1f;

}
