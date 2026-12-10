using System.Collections;
using TMPro;
using UnityEngine;

public class Staff : MonoBehaviour
{
    [Header("回复节奏")]
    [Tooltip("顾客开口后，Staff 隔多久再回复（秒）")]
    [SerializeField] private float reply_delay = 0.6f;
    [Tooltip("回复字幕停留多久（秒）")]
    [SerializeField] private float reply_duration = 2f;
    [Tooltip("玩家没点选项时，最多等多久（秒）")]
    [SerializeField] private float choice_timeout = 5f;
    [Tooltip("答对一次加多少分")]
    [SerializeField] private int score_per_correct = 10;

    private Store store;
    private DialogueUI dialogueUI;
    private ChatChoiceUI chatChoiceUI;
    private Stream stream;
    private Save save;
    private bool replying = false;

    private bool StaffStby()
    {
        if (store == null) return false;
        return store.current_customers > 0;
    }

    // Start is called before the first frame update
    void Start()
    {
        GameObject logic_store = GameObject.FindGameObjectWithTag("Store");
        if (logic_store != null)
        {
            store = logic_store.GetComponent<Store>();
        }

        dialogueUI = FindObjectOfType<DialogueUI>();
        chatChoiceUI = FindObjectOfType<ChatChoiceUI>();
        if (chatChoiceUI == null)
        {
            // 场景里没配的话自动补一个，它会自己生成黄色区域的选项面板
            chatChoiceUI = gameObject.AddComponent<ChatChoiceUI>();
        }
        stream = FindObjectOfType<Stream>();
        save = FindObjectOfType<Save>();
    }

    // Update is called once per frame
    void Update()
    {
        // 顾客在说话，且 Staff 空闲 -> 出选项 + 回复
        if (store == null || replying) return;
        if (!StaffStby()) return;
        if (!store.in_talking) return;

        StartCoroutine(Reply());
    }

    /// <summary>先出三选一，玩家点完（或超时）后回复，2 秒后收场</summary>
    private IEnumerator Reply()
    {
        replying = true;

        // 1) 黄色区域出三个弹幕选项
        bool picked = false;
        int correct_index = -1;

        if (chatChoiceUI != null)
        {
            string[] options = store.MakeChoices(store.talking_vector, out correct_index);

            chatChoiceUI.Show(options, index =>
            {
                picked = true;

                // 点对 -> 加分 + 让 Stream 以这个向量开始生成相近弹幕
                if (index == correct_index)
                {
                    if (stream != null) stream.StartMemeBurst(store.talking_vector);
                    if (save != null) save.AddScore(score_per_correct);
                }
            });

            float waited = 0f;
            while (!picked && waited < choice_timeout)
            {
                waited += Time.deltaTime;
                yield return null;
            }

            chatChoiceUI.Hide();
        }

        // 2) 稍等一下再回复
        yield return new WaitForSeconds(reply_delay);

        if (store == null || !store.in_talking)
        {
            replying = false;
            yield break;
        }

        string line = store.SimilarTalkText(store.talking_vector);
        TMP_Text bubble = dialogueUI.Show(line, transform.position + Vector3.up * 3.0f);

        // 3) 回复字幕停留 2 秒
        yield return new WaitForSeconds(reply_duration);

        // 4) 双方字幕消失，顾客继续走
        dialogueUI.Hide(bubble);
        store.in_talking = false;

        replying = false;
    }
}
