using System.Collections.Generic;
using UnityEngine;

public static class Pathfinding
{
    public static List<City> FindPath(City start, City target)
    {
        Queue<City> queue = new Queue<City>();
        Dictionary<City, City> cameFrom = new Dictionary<City, City>();

        queue.Enqueue(start);
        cameFrom[start] = null;

        while (queue.Count > 0)
        {
            City current = queue.Dequeue();

            if (current == target)
            {
                // Odbuduj trasê
                List<City> path = new List<City>();
                while (current != null)
                {
                    path.Insert(0, current);
                    current = cameFrom[current];
                }
                return path;
            }

            foreach (Route route in current.connections)
            {
                foreach (GameObject obj in route.cities)
                {
                    City neighbor = obj.GetComponent<City>();
                    if (neighbor != null && !cameFrom.ContainsKey(neighbor))
                    {
                        cameFrom[neighbor] = current;
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }
        return null; // brak trasy
    }
}
