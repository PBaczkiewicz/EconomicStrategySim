using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class TransportOrderManager
{

    private static Dictionary<(City.Country, int, int), int> orderCounters
        = new Dictionary<(City.Country, int, int), int>();

    public static void CreateOrder(TransportOrder transportOrder, City.Country countryCode, DateTime gameDate)
    {
        var key = (countryCode, gameDate.Year, gameDate.Month);

        if (!orderCounters.ContainsKey(key))
            orderCounters[key] = 1;

        int orderId = orderCounters[key];
        transportOrder.SetOrderNumber(orderId, countryCode.ToString(), gameDate);
        transportOrder.taken = true;
        orderCounters[key]++;
    }

    public static void ResetAll() => orderCounters.Clear();

    public static void ResetFor(City.Country country, int year, int month)
        => orderCounters.Remove((country, year, month));
}
