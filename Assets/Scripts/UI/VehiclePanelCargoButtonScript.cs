using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class VehiclePanelCargoButtonScript : MonoBehaviour
{
    public TextMeshProUGUI upperText;
    public TextMeshProUGUI lowerText;

    public void UpperUpdate(string text) => upperText?.SetText(text);
    public void LowerUpdate(string text) => lowerText?.SetText(text);
}
