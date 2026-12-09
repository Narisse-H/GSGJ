using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Store : MonoBehaviour
{
    public int max_customers;
    private int current_customers;

    public GameObject customerPrefab;
    public Vector2 spawn_pos;
    public Vector2[] io_wypt;
    public Vector2[] passed_wypt;
    [SerializeField] private bool[] passed_wypt_occupy;
    public Vector2[] waiting_wypt;
    [SerializeField] private bool[] waiting_wypt_occupy;

    private void SpawnCustomer(GameObject prefab, Vector2 pos)
    {
        GameObject customer = Instantiate(prefab);
        current_customers++;
        customer.transform.position = pos;
        //customer.GetComponent<customers>().wypt_list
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
