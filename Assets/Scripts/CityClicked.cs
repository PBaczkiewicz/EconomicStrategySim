using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CityClicked : MonoBehaviour
{
    public SpriteRenderer cityDot;
    public TextMeshPro cityName;
    public City city;

    public Color defaultDotColor;
    public Color defaultTextColor;

    public Color highlightedColor = Color.white;


    //public UIOrders uiOrders;

    void Start()
    {
        try { city = GetComponent<City>(); } catch { Debug.LogError("Nie znaleziono komponentu City na obiekcie " + gameObject.name); }
        if (cityDot != null) defaultDotColor = cityDot.color; else Debug.Log("Nie znaleziono cityDot w " + gameObject.name);
        if (cityName != null)
        {
            defaultTextColor = cityName.fontMaterial.GetColor("_FaceColor");
            cityName.fontMaterial = new Material(cityName.fontMaterial); 
        }
        else Debug.Log("Nie znaleziono cityName w " + gameObject.name);
    }

    public void MouseDown()
    {
        Debug.Log("Klikniêto miasto: " + city.cityName);
        //uiOrders.city = city;
        //uiOrders.ShowOrders(city);
        
    }

    void OnMouseEnter()
    {
        if (cityDot != null)
            cityDot.color = highlightedColor;

        if (cityName != null)
            cityName.fontMaterial.SetColor("_FaceColor", highlightedColor);

        //if(city!=null)
        //{
        //    foreach(var route in city.connections)
        //    {
        //        route.HighlightLine(Color.white);
        //    }
        //}
    }

    void OnMouseExit()
    {
        if (cityDot != null)
            cityDot.color = defaultDotColor;

        if (cityName != null)
            cityName.fontMaterial.SetColor("_FaceColor", defaultTextColor);

        if (city != null)
        {
            foreach (var route in city.connections)
            {
                foreach (Route routes in GameObject.FindObjectsOfType<Route>())
                    routes.ResetLine();
            }
        }
    }
}
