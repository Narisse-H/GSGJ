using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Stream : MonoBehaviour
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
    private GameObject data_manager;
    private int m_level;
    private int m_score;
    private int single_score;
    private float[] tgt_meme_v;
    public float danmaku_spawn_interval = 3f;
    [SerializeField] private float waiting_time = 0f;
    [SerializeField] private RectTransform danmaku_area;
    public TMP_Text danmaku_prefab;
    //[SerializeField] private List<TMP_Text> chat_list = new();
    [SerializeField] private TextAsset danmaku_file;
    [System.Serializable] public class Danmaku_node
    {
        public string text;
        public float[] v;
    }
    [System.Serializable] public class DanmakuBank
    {
        public string version;
        public string metric;
        public string[] axes;
        public Danmaku_node[] danmaku;
    }
    private DanmakuBank danmaku_bank;
    public bool meme_moment = false;
    public float similarity_bar = 0.995f;

    [Header("梗弹幕爆发")]
    [Tooltip("爆发持续时间的随机范围（秒）")]
    public float meme_duration_min = 3f;
    public float meme_duration_max = 5f;
    [Tooltip("爆发期间的发弹幕间隔（秒），比平时密集")]
    public float meme_spawn_interval = 1f;

    private float CalculateVectorSimilarity(float[] vector_a, float[] vector_b)
    {
        float dot = 0f, na = 0f, nb = 0f;
        for (int i = 0; i < vector_a.Length; i++)
        {
            dot += vector_a[i] * vector_b[i];
            na  += vector_a[i] * vector_a[i];
            nb  += vector_b[i] * vector_b[i];
        }
        if (na <= 0f || nb <= 0f)
        {
            return 0f;
        }
        else
        {
            return dot / (Mathf.Sqrt(na) * Mathf.Sqrt(nb));
        }
    }

    private void LoadDanmaku()
    {
        danmaku_bank = JsonUtility.FromJson<DanmakuBank>(danmaku_file.text);
    }

    /// <summary>开始一段“梗”弹幕爆发：以指定向量随机生成相近弹幕，持续 3~5 秒（随机）</summary>
    public void StartMemeBurst(float[] vector, float duration = -1f)
    {
        tgt_meme_v = vector;
        meme_moment = true;

        if (duration <= 0f)
        {
            duration = Random.Range(meme_duration_min, meme_duration_max);
        }

        CancelInvoke(nameof(StopMemeBurst));
        Invoke(nameof(StopMemeBurst), duration);

        // 立刻先喷一批，不用等第一个间隔
        SpawnDanmaku();
        waiting_time = 0f;
    }

    private void StopMemeBurst()
    {
        meme_moment = false;
    }

    private void SpawnDanmaku()
    {
        Vector3 danmaku_spawn_position = new(Random.Range(11f, 12f), Random.Range(-6f, 6.3f), 0f);
        TMP_Text danmaku = Instantiate(danmaku_prefab, danmaku_area, false);
        danmaku.GetComponent<Danmaku>().danmaku_speed = 40;
        if (meme_moment)
        {
            danmaku.text = RandomSimilarDanmaku(danmaku_bank, tgt_meme_v);
        }
        else
        {
            danmaku.text = RandomChooseDanmaku(danmaku_bank);
        }
        Vector3 screenPos = Camera.main.WorldToScreenPoint(danmaku_spawn_position);
        danmaku.rectTransform.position = new Vector3(screenPos.x, screenPos.y, 0f);
        //chat_list.Add(danmaku);
    }

    private string RandomChooseDanmaku(DanmakuBank bank)
    {
        int i = Random.Range(0, bank.danmaku.Length);
        return danmaku_bank.danmaku[i].text;
    }

    private string RandomSimilarDanmaku(DanmakuBank bank, float[] vector)
    {
        if (bank == null || bank.danmaku == null || bank.danmaku.Length == 0)
        {
            return "...";
        }
        if (vector == null || vector.Length == 0)
        {
            return RandomChooseDanmaku(bank);
        }

        List<Danmaku_node> pool = new();
        Danmaku_node needle;
        for (int i = 0; i < bank.danmaku.Length; i++)
        {
            needle = bank.danmaku[i];
            if (needle == null || needle.v == null || needle.v.Length != vector.Length)
            {
                continue;
            }
            if (CalculateVectorSimilarity(needle.v, vector) > similarity_bar)
            {
                pool.Add(needle);
            }
        }

        if (pool.Count == 0)
        {
            return RandomChooseDanmaku(bank);
        }
        return pool[Random.Range(0, pool.Count)].text;
    }

    private void SetupDanmakuArea()
    {
        Camera cam = Camera.main;
        Vector3 bl = cam.WorldToScreenPoint(new Vector3(-17.16f, -7.34f, 0f));
        Vector3 tr = cam.WorldToScreenPoint(new Vector3( 7.99f,  6.77f, 0f));
        danmaku_area.anchorMin = Vector2.zero;
        danmaku_area.anchorMax = Vector2.zero;
        danmaku_area.pivot = Vector2.zero;
        danmaku_area.anchoredPosition = new Vector2(bl.x, bl.y);
        danmaku_area.sizeDelta = new Vector2(tr.x - bl.x, tr.y - bl.y);
    }

    private void InStreamBegin()
    {
        single_score = 0;
    }

    private void LoadStreamData()
    {
        m_level = data_manager.GetComponent<Save>().save_data.operating_days;
        m_score = data_manager.GetComponent<Save>().save_data.popularity_score;
    }

    private void DanmakuSpawnLoop()
    {
        float interval = meme_moment ? meme_spawn_interval : danmaku_spawn_interval;

        if (meme_moment)
        {
            if (waiting_time >= interval)
            {
                for (int i = 0; i < Random.Range(1, 5); i++)
                {
                    SpawnDanmaku();
                }
                waiting_time = 0f;
            }
            else
            {
                waiting_time += Time.deltaTime;
            }
            return;
        }

        if (waiting_time >= interval)
        {
            SpawnDanmaku();
            waiting_time = 0f;
        }
        else
        {
            waiting_time += Time.deltaTime;
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        SetupDanmakuArea();
        data_manager = GameObject.FindGameObjectWithTag("GameController");
        LoadStreamData();
        LoadDanmaku();

        //For testing purpose
        tgt_meme_v = danmaku_bank.danmaku[Random.Range(0, danmaku_bank.danmaku.Length)].v;
        //For testing purpose
    }

    // Update is called once per frame
    void Update()
    {
        //For testing purpose
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnDanmaku();
        }
        if (Input.GetKeyDown(KeyCode.M))
        {
            meme_moment = true;
        }
        DanmakuSpawnLoop();
        //For testing purpose
    }
}
