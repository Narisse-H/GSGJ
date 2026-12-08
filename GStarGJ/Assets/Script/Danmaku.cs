using System.Collections;
using System.Collections.Generic;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UIElements;

public class Danmaku : MonoBehaviour
{
    /*
    Marked Point:
        Streaming Space:
            Left-top:       -17.16, 6.77
            Right-bottom:   7.99, -7.34
    */
    private Rigidbody2D rb;
    public int danmaku_speed;
    private void SelfControl()
    {
        if (transform.position.x < -17.5)
        {
            Destroy(gameObject);
        }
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
