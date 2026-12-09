using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class customers : MonoBehaviour
{
    public float speed = 2f;
    public List<Vector2> wypt_list = new List<Vector2>();
    public SpriteRenderer sr;
    public DialogueUI dialogueUI;
    public string dialogue;

    void Start()
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        if (dialogueUI == null) dialogueUI = FindObjectOfType<DialogueUI>();

        StartCoroutine(Move());
    }

    IEnumerator Move()
    {
        Vector2[] route = wypt_list.ToArray();

        for (int i = 0; i < route.Length; i++)
            yield return MoveThenStay(route[i], 0f, false);

        Destroy(gameObject);
    }

    public IEnumerator MoveThenStay(Vector2 pos, float stayTime, bool talk)
    {
        while (Vector2.Distance(transform.position, pos) > 0.05f)
        {
            if (sr != null) sr.flipX = pos.x < transform.position.x;

            transform.position = Vector2.MoveTowards(
                transform.position, pos, speed * Time.deltaTime);

            yield return null;
        }

        // 2) 停留 / 对话
        if (talk && dialogueUI != null)
        {
            dialogueUI.Show(dialogue);

            while (!dialogueUI.isClosed)
                yield return null;

            dialogueUI.Hide();
        }
        else if (stayTime > 0f)
        {
            yield return new WaitForSeconds(stayTime);
        }
    }

}
