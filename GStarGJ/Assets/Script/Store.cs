using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Store : MonoBehaviour
{
    public int max_customers;
    private int current_customers;

    public GameObject customerPrefab;
    public Vector2 spawn_pos;
    public Vector2 waypoints;

    private void SpawnCustomer(GameObject prefab, Vector2 pos)
    {
        GameObject customer = Instantiate(prefab);
        current_customers++;
        customer.transform.position = pos;
    }

    void Start()
    {
        current_customers = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (current_customers == 0)
        {
            SpawnCustomer(customerPrefab, spawn_pos);
        }
    }
}
