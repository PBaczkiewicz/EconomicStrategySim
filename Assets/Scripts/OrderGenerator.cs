using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class OrderGenerator : MonoBehaviour
{
    [Header("Generator settings")]
    public int ordersPerTick = 5; // ile zleceñ tworzyæ na jedno wywo³anie
    public float generationInterval = 60f; // czas w sekundach realnych miêdzy generacj¹
    private float timer;
    public List<City> cityList;

    private void Start()
    {
        cityList = FindObjectsOfType<City>().ToList();
    }

    private void GenerateOrders()
    {
        
    }
}
