using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class customers : MonoBehaviour
{
    public Vector3[] points;      // 坐标点列表
    public float speed = 2f;

    
    private Vector3 target;
    public Vector3 pos1;
    public Vector3 pos2;
    public Vector3 pos3;
    public Vector3 pos4;
    public Vector3 pos5;
    public SpriteRenderer sr;

    public DialogueUI dialogueUI;
    public string dialogue;

    public IEnumerator MoveThenStay(Vector3 pos, float stayTime, bool talk)
    {
        while (Vector3.Distance(transform.position, pos) > 0.05f)
        {
            sr.flipX = pos.x < transform.position.x;//翻转

            transform.position = Vector3.MoveTowards(
                transform.position, pos, speed * Time.deltaTime);
            yield return null;
        }//移动
        if (talk)//对话
        {
            dialogueUI.Show(dialogue);

            while (!dialogueUI.isClosed)
                yield return null;

            dialogueUI.Hide();
        }
        else
        {
            yield return new WaitForSeconds(stayTime);
        }
    }

    
    void Start()
    {
            // 自动在场景里找到 DialogueUI 脚本
            if (dialogueUI == null)
            {
                dialogueUI = FindObjectOfType<DialogueUI>();
            }
        target = points[Random.Range(0, points.Length)];
        StartCoroutine(Move());
    }
    void Update()
    { 
       
    }
    IEnumerator Move()
    {
        yield return MoveThenStay(target, 1f,false);   
        yield return MoveThenStay(pos1, 0f,false); 
        yield return MoveThenStay(pos2, 1f,true);
        yield return MoveThenStay(pos3, 0f, false);
        yield return MoveThenStay(pos4, 0f, false);
        yield return MoveThenStay(pos5, 0f, false);
        Destroy(gameObject);
    }


}
