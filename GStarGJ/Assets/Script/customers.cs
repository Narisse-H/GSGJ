using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.UI;

public class customers : MonoBehaviour
{
    public Vector3[] points;      // 坐标点列表
    public float speed = 2f;
    public Vector2[] wypt_list;
    private Vector2 target;
    public Vector2 pos1;
    public Vector2 pos2;
    public Vector2 pos3;
    public Vector2 pos4;
    public Vector2 pos5;
    public SpriteRenderer sr;
    public DialogueUI dialogueUI;
    public string dialogue;
    //public bool isbossTalk=false;
    public GameObject stream_logic;
    public Stream stream_script;

    public IEnumerator MoveThenStay(Vector2 pos, float stayTime, bool talk)
    {
        while (Vector2.Distance(transform.position, pos) > 0.05f)
        {
            sr.flipX = pos.x < transform.position.x;//翻转

            transform.position = Vector2.MoveTowards(
                transform.position, pos, speed * Time.deltaTime);
            yield return null;
        }//移动
        if (talk)
        {
            //stream_script.meme_moment = true;
            dialogueUI.Show(dialogue);

            while (!dialogueUI.isClosed)
                yield return new WaitForSeconds(stayTime);//点了按钮才弹员工对话框，等待n秒

            dialogueUI.Hide();
        }
        else
        {
            yield return new WaitForSeconds(stayTime);
        }
    }


    void Start()
    {
        //stream_logic = GameObject.FindGameObjectWithTag("Stream");
        //stream_script = stream_logic.GetComponent<Stream>();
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
        yield return MoveThenStay(target, 1f, false);
        yield return MoveThenStay(pos1, 0f, false);
        yield return MoveThenStay(pos2, 1f, true);//Talking Waypoint
        yield return MoveThenStay(pos3, 0f, false);
        yield return MoveThenStay(pos4, 0f, false);
        yield return MoveThenStay(pos5, 0f, false);
        Destroy(gameObject);
    }


}
