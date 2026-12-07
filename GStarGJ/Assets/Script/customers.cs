using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;

public class customers : MonoBehaviour
{
    public Vector3[] points;      // 坐标点列表
    public float speed = 2f;

    
    private Vector3 target;
    public Vector3 pos1;
    public Vector3 pos2;


    public IEnumerator MoveThenStay(Vector3 pos, float stayTime)
    {
        while (Vector3.Distance(transform.position, pos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position, pos, speed * Time.deltaTime);
            yield return null;
        }
        yield return new WaitForSeconds(stayTime);
    }


    void Start()
    {
        target = points[Random.Range(0, points.Length)];
        StartCoroutine(Move());
    }
    void Update()
    { 
       
    }
    IEnumerator Move()
    {
        yield return MoveThenStay(target, 1f);   
        yield return MoveThenStay(pos1, 0f); 
        yield return MoveThenStay(pos2, 1f);

        //Destroy(gameObject);
    }


}
