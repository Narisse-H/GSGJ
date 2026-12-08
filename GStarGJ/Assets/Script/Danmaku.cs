using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;

public class Danmaku : MonoBehaviour
{
    /*
    Marked Point:
        Chat: 
            Left-top:       8.45, -7.63
            Right-bottom:   15, -8.53

        Back Main Menu: 
            Left-top:       -16.87, 9.49
            Right-bottom:   -14.88, 8.8

        X Button: 
            Left-top:       16.2, 9.39
            Right-bottom:   16.65, 8.86

        Streaming Space:
            Left-top:       -17.16, 6.77
            Right-bottom:   7.99, -7.34
    */
    private Rigidbody2D rb;
    public int danmaku_speed;
    private Vector3 destination;
    private void SelfControl()
    {
        destination = transform.position;
    }
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.velocity = Vector2.left * danmaku_speed;
    }

    // Update is called once per frame
    void Update()
    {
        SelfControl();
    }
}
