using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class customers : MonoBehaviour
{
    public float speed = 2f;
    public SpriteRenderer sr;
    public DialogueUI dialogueUI;

    [Header("对话数据（Store 生成时随机填充）")]
    public string dialogue_text;
    public float[] dialogue_vector;

    [Header("路线（由 Store 在生成时填充）")]
    public List<WaypointNode> route = new List<WaypointNode>();
    private GameObject logic_store;
    private Store store;

    void Start()
    {
        logic_store = GameObject.FindGameObjectWithTag("Store");
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (dialogueUI == null) dialogueUI = FindObjectOfType<DialogueUI>();
        store = FindObjectOfType<Store>();

        StartCoroutine(Move());
    }

    IEnumerator Move()
    {
        // 按路点依次走：每个点用自己的 waiting / talk
        for (int i = 0; i < route.Count; i++)
        {
            WaypointNode node = route[i];
            yield return MoveThenStay(node.pos, node.waiting, node.talk);
        }

        logic_store.GetComponent<Store>().current_customers--;
        Destroy(gameObject);
    }

    public IEnumerator MoveThenStay(Vector2 pos, float stayTime, bool talk)
    {
        // 1) 走到目标点
        while (Vector2.Distance(transform.position, pos) > 0.05f)
        {
            if (sr != null) sr.flipX = pos.x < transform.position.x;

            transform.position = Vector2.MoveTowards(
                transform.position, pos, speed * Time.deltaTime);

            yield return null;
        }

        // 2) 到了之后：说话，或者单纯等一会儿
        if (talk && dialogueUI != null)
        {
            yield return Talk();
        }
        else if (stayTime > 0f)
        {
            yield return new WaitForSeconds(stayTime);
        }
    }

    /// <summary>在自己头顶弹字幕，通知 Store 进入对话，等 Staff 回复完再继续</summary>
    private IEnumerator Talk()
    {
        TMP_Text bubble = dialogueUI.Show(dialogue_text, transform.position + Vector3.up * 1.0f);

        if (store != null)
        {
            store.talking_vector = dialogue_vector;
            store.in_talking = true;

            // 等 Staff 回复并关闭字幕；最多等 15 秒，防止没有 Staff 时卡死
            float waited = 0f;
            while (store.in_talking && waited < 15f)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            store.in_talking = false;
        }
        else
        {
            yield return new WaitForSeconds(2f);
        }

        dialogueUI.Hide(bubble);
    }
}
