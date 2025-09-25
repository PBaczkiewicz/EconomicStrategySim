using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class Pathfinding
{
    public static List<Route> FindPath(City start, City goal)
    {

        var dist = new Dictionary<City, int>();
        var prev = new Dictionary<City, City>();
        var queue = new List<City>();

        // inicjalizacja
        foreach (var city in City.AllCities()) // musisz mieæ listê wszystkich miast
        {
            dist[city] = int.MaxValue;
            prev[city] = null;
            queue.Add(city);
        }

        dist[start] = 0;

        while (queue.Count > 0)
        {
            City u = queue.OrderBy(c => dist[c]).First();
            queue.Remove(u);

            if (u == goal) break;

            // sprawdŸ s¹siadów
            foreach (Route route in u.connections)
            {
                foreach (var cityObj in route.cities)
                {
                    City v = cityObj.GetComponent<City>();
                    int alt = dist[u] + route.distance;

                    //Podmiana trasy jeœli jest krótsza ni¿ poprzednio sprawdzana
                    if (alt < dist[v])
                    {
                        dist[v] = alt;
                        prev[v] = u;
                    }
                }
            }
        }

        // odtwórz œcie¿kê
        var path = new List<Route>();
        City current = goal;

        while (prev[current] != null)
        {
            City from = prev[current];
            City to = current;

            Route connectingRoute = from.connections.FirstOrDefault(r => r.cities.Contains(to.gameObject));

            if (connectingRoute == null)
            {
                Debug.LogError($"Brak trasy ³¹cz¹cej {from.CityName} i {to.CityName}");
                return null;


            }

            path.Insert(0, connectingRoute);
            current = from;
        }
        //while (current != null)
        //{
        //    path.Insert(0, current);
        //    current = prev[current];
        //}

        if (path.Count == 0 || path.First().cities.Contains(start.gameObject) == false)
            return null;

        return path;
    }
}
