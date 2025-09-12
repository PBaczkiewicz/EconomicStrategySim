using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UICityPanelTransportOrderButton : MonoBehaviour
{
    public TextMeshProUGUI upperText;
    public TextMeshProUGUI middleText;
    public TextMeshProUGUI lowerText;

    public void UpperUpdate(string text) => upperText?.SetText(text);
    public void MiddleUpdate(string text) => middleText?.SetText(text);
    public void LowerUpdate(string text) => lowerText?.SetText(text);
}
