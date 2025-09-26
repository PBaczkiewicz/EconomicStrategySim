using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class Route : MonoBehaviour
{
    [Header("Cities")]
    public List<GameObject> cities = new List<GameObject>();

    [Header("Route Settings")]
    public LineRenderer lineRenderer;
    [Range(0f, 1f)] public float alpha = 0.5f;
    public Color baseColor = Color.black;
    public Color highlightColor = Color.yellow;


    [Header("Route stats")]
    public int distance = 0; // odleg³oœæ w km
    public float fuelUsageModifier = 1f; // modyfikator spalania paliwa (np. 1.1 = +10% spalania)
    public float maximumSpeedModifier = 1f; // modyfikator maksymalnej prêdkoœci (np. 0.9 = -10% prêdkoœci)
    public int speedLimit = 90; // ograniczenie prêdkoœci na trasie w km/h
    private void Start()
    {
        //lineRenderer = gameObject.AddComponent<LineRenderer>();

        if (cities.Count > 1)
        {
            GetLineRendererReady();
            UpdateLine();
        }

        RandomizeLength();
    }

    //TO DO usun¹æ po testach i ustawieniu d³ugoœci
    void RandomizeLength()
    {
        distance = Random.Range(1, 500); // przyk³adowa losowa odleg³oœæ
    }

    void GetLineRendererReady()
    {
        if (lineRenderer.sharedMaterial == null)
        {
            lineRenderer.startWidth = 0.1f;
            lineRenderer.endWidth = 0.1f;
            lineRenderer.positionCount = cities.Count;

            lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
            lineRenderer.material.renderQueue = 9000;
            Color c = baseColor;
            c.a = alpha;

            lineRenderer.material.SetColor("_Color", c);

            lineRenderer.numCapVertices = 10;
            lineRenderer.numCornerVertices = 10;
        }
    }

    private void OnValidate()
    {
#if UNITY_EDITOR
        if (PrefabUtility.IsPartOfPrefabAsset(gameObject)) return;
#endif
        if (cities.Count > 1)
        {
            UpdateName();
            GetLineRendererReady();
            UpdateLine();
        }

    }

    void UpdateName()
    {
        gameObject.name = "Route_";
        foreach (var city in cities)
        {
            if (city != null)
            {
                City cityComponent = city.GetComponent<City>();
                if (cityComponent != null)
                {
                    gameObject.name += cityComponent.CityName + "-";
                }
                else
                {
                    Debug.LogWarning("City component not found on " + city.name);
                }
            }
            //else
            //{
            //    Debug.LogWarning("City is null in route " + gameObject.name);
            //}
        }
        gameObject.name = gameObject.name.Trim('-');
    }
    void UpdateLine()
    {
        if (cities.Count > 1)
        {
            if (lineRenderer.positionCount > 2)  return; 
            for (int i = 0; i < cities.Count; i++)
            {
                if (cities[i] != null)
                {
                    lineRenderer.SetPosition(i, cities[i].transform.position);
                }
                else
                {
                    Debug.LogWarning("City at index " + i + " is null in route " + gameObject.name);
                }
            }
        }
    }

    public void HighlightLine(Color c)
    {
        if (lineRenderer != null)
        {
            c.a = 1f;
            lineRenderer.material.color = c;
        }
    }

    public void ResetLine()
    {
        if (lineRenderer != null)
        {
            Color c = Color.black;
            c.a = 0.5f;
            lineRenderer.material.color = c;
        }
    }
}
