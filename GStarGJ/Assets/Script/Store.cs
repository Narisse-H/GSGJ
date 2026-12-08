using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Store : MonoBehaviour
{
    public int max_customers;
    private int current_customers;

    public GameObject customerPrefab;

    public Vector2 refresh;

    void Start()
    {
        current_customers = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if (current_customers >= max_customers) return;
        if (current_customers == 0)
        {
            GameObject c = Instantiate(customerPrefab);
            current_customers++;
            c.transform.position = refresh;
        }

    }
}
