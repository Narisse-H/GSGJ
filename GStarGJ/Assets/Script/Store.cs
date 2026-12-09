using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public class WaypointNode
{
    public Vector2 pos;
    public float waiting;
    public bool talk;
    public List<int> neighbors = new();
}

public class Store : MonoBehaviour
{
    /*
    Marked Points:
        Spawn/Quit point: -8, -7
        Points map:

            6(-11.8, 1) -- 5(-2.5, 2) - 4(3.6, 2)
            |                           |
            3(-8, -2)                   |
            |                           |
            0(-8, -5) -- 1(-2.5, -5) -- 2(3.6, -4.5)
    */
    public List<WaypointNode> waypoints = new();
    private List<int> GetRouteBetween(int start, int des)
    {
        List<int> route = new();
        if (start == des)
        {
            route.Add(start);
            return route;
        }
        Queue<int> line = new();
        HashSet<int> visited = new();
        Dictionary<int, int> prev = new();
        line.Enqueue(start);
        visited.Add(start);
        prev[start] = -1;
        bool found = false;
        while (line.Count > 0)
        {
            int needle = line.Dequeue();
            if (needle == des)
            {
                found = true;
                break;
            }
            foreach (int next in waypoints[needle].neighbors)
            {
                if (visited.Contains(next))
                {
                    continue;
                }
                visited.Add(next);
                prev[next] = needle;
                line.Enqueue(next);
            }
        }
        if (!found)
        {
            return route;
        }
        for (int cur = des; cur != -1; cur = prev[cur])
        {
            route.Add(cur);
        }
        route.Reverse();
        return route;
    }

    private List<int> GetRoute(int start, int pass, int des)
    {
        if (start == pass)
        {
            return GetRouteBetween(pass, des);
        }
        if (pass == des)
        {
            return GetRouteBetween(start, pass);
        }
        List<int> first = GetRouteBetween(start, pass);
        if (first.Count == 0)
        {
            return new List<int>();
        }
        List<int> second = GetRouteBetween(pass, des);
        if (second.Count == 0)
        {
            return new List<int>();
        }
        List<int> route = new(first);
        for (int i = 1; i < second.Count; i++)
        {
            route.Add(second[i]);
        }
        return route;
    }
    public int max_customers;
    private int current_customers;
    public GameObject customerPrefab;
    public Vector2 spawn_pos;

    private void SpawnCustomer(GameObject prefab, Vector2 pos)
    {
        GameObject customer = Instantiate(prefab);
        current_customers++;
        customer.transform.position = pos;
        int pass_point = Random.Range(1, 6);
        List<int> route_int = GetRoute(0, pass_point, 6);
        for (int i = 0; i < route_int.Count; i++)
        {
            customer.GetComponent<customers>().wypt_list.Add(waypoints[route_int[i]].pos);
        }
        customer.GetComponent<customers>().wypt_list.Add(waypoints[0].pos);
        customer.GetComponent<customers>().wypt_list.Add(spawn_pos);
    }

    void Start()
    {
        current_customers = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (current_customers <= max_customers)
        {
            SpawnCustomer(customerPrefab, spawn_pos);
        }
    }
}
