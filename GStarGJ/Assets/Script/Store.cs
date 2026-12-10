using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable] public class WaypointNode
{
    public Vector2 pos;
    public float waiting;
    public bool talk;
    public List<int> neighbors = new();
}

public class Store : MonoBehaviour
{
    /*
    Marked Points:
        Spawn/Quit point: -8, -7
        Points map:

            6(-11.8, 1) -- 5(-2.5, 2) - 4(3.6, 2)
            |                           |
            3(-8, -2)                   |
            |                           |
            0(-8, -5) -- 1(-2.5, -5) -- 2(3.6, -4.5)
    */
    public List<WaypointNode> waypoints = new();
    private List<int> GetRouteBetween(int start, int des)
    {
        List<int> route = new();
        if (start == des)
        {
            route.Add(start);
            return route;
        }
        Queue<int> line = new();
        HashSet<int> visited = new();
        Dictionary<int, int> prev = new();
        line.Enqueue(start);
        visited.Add(start);
        prev[start] = -1;
        bool found = false;
        while (line.Count > 0)
        {
            int needle = line.Dequeue();
            if (needle == des)
            {
                found = true;
                break;
            }
            foreach (int next in waypoints[needle].neighbors)
            {
                if (visited.Contains(next))
                {
                    continue;
                }
                visited.Add(next);
                prev[next] = needle;
                line.Enqueue(next);
            }
        }
        if (!found)
        {
            return route;
        }
        for (int cur = des; cur != -1; cur = prev[cur])
        {
            route.Add(cur);
        }
        route.Reverse();
        return route;
    }

    private List<int> GetRoute(int start, int pass, int des)
    {
        if (start == pass)
        {
            return GetRouteBetween(pass, des);
        }
        if (pass == des)
        {
            return GetRouteBetween(start, pass);
        }
        List<int> first = GetRouteBetween(start, pass);
        if (first.Count == 0)
        {
            return new List<int>();
        }
        List<int> second = GetRouteBetween(pass, des);
        if (second.Count == 0)
        {
            return new List<int>();
        }
        List<int> route = new(first);
        for (int i = 1; i < second.Count; i++)
        {
            route.Add(second[i]);
        }
        return route;
    }
    public int max_customers;
    public int current_customers;
    [SerializeField] private float spawn_interval;
    private float waiting_time = 0f;
    public GameObject customerPrefab;
    public Vector2 spawn_pos;
    public bool in_talking = false;
    public float[] talking_vector;      // 顾客当前台词的向量，Staff 用来找相近回复
    [SerializeField] private TextAsset talk_resource;
    private WordBank word_pool;
    [System.Serializable] public class Word_node
    {
        public string text;
        public float[] v;
    }
    [System.Serializable] public class WordBank
    {
        public string version;
        public string metric;
        public string[] axes;
        public Word_node[] danmaku;
    }

    private void LoadTalkResource()
    {
        if (talk_resource == null)
        {
            Debug.LogError("Store: 没有配置 talk_resource（Danmaku.json）", this);
            return;
        }

        word_pool = JsonUtility.FromJson<WordBank>(talk_resource.text);
        if (word_pool == null || word_pool.danmaku == null || word_pool.danmaku.Length == 0)
        {
            Debug.LogError("Store: talk_resource 解析失败，或里面没有 danmaku 数据", this);
        }
    }

    /// <summary>随机抽一条词条（带文本和向量）</summary>
    private Word_node RandomTalkNode()
    {
        if (word_pool == null || word_pool.danmaku == null || word_pool.danmaku.Length == 0)
        {
            return null;
        }
        return word_pool.danmaku[Random.Range(0, word_pool.danmaku.Length)];
    }

    /// <summary>从词库里随机抽一条文本</summary>
    private string RandomTalkText()
    {
        Word_node node = RandomTalkNode();
        return node != null ? node.text : "...";
    }

    /// <summary>找一条和给定向量最相近的文本（给 Staff 回复用）</summary>
    public string SimilarTalkText(float[] v)
    {
        if (word_pool == null || word_pool.danmaku == null || word_pool.danmaku.Length == 0)
        {
            return "...";
        }

        if (v == null || v.Length == 0)
        {
            return RandomTalkText();
        }

        Word_node best = null;
        float best_sim = -2f;

        foreach (Word_node node in word_pool.danmaku)
        {
            if (node == null || node.v == null || node.v.Length != v.Length)
            {
                continue;
            }

            float sim = Similarity(v, node.v);
            if (sim > best_sim)
            {
                best_sim = sim;
                best = node;
            }
        }

        return best != null ? best.text : RandomTalkText();
    }

    /// <summary>生成三选一：1 条相近 + 2 条不相干，并返回正确项下标</summary>
    public string[] MakeChoices(float[] v, out int correct_index)
    {
        string correct = SimilarTalkText(v);
        List<string> wrong = new List<string>();

        if (word_pool != null && word_pool.danmaku != null && word_pool.danmaku.Length > 0)
        {
            int guard = 0;
            while (wrong.Count < 2 && guard < 200)
            {
                guard++;
                Word_node node = word_pool.danmaku[Random.Range(0, word_pool.danmaku.Length)];
                if (node == null || string.IsNullOrEmpty(node.text)) continue;
                if (node.text == correct) continue;
                if (wrong.Contains(node.text)) continue;

                // 和对话太像的不要，保证是“不相干”
                if (v != null && node.v != null && node.v.Length == v.Length &&
                    Similarity(v, node.v) >= 0.5f)
                {
                    continue;
                }

                wrong.Add(node.text);
            }
        }

        while (wrong.Count < 2)
        {
            wrong.Add("...");
        }

        List<string> options = new List<string> { correct, wrong[0], wrong[1] };

        // 打乱顺序，避免正确项总在第一个
        for (int i = options.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            string tmp = options[i];
            options[i] = options[j];
            options[j] = tmp;
        }

        correct_index = options.IndexOf(correct);
        return options.ToArray();
    }

    /// <summary>余弦相似度</summary>
    private static float Similarity(float[] a, float[] b)
    {
        float dot = 0f, na = 0f, nb = 0f;
        for (int i = 0; i < a.Length; i++)
        {
            dot += a[i] * b[i];
            na += a[i] * a[i];
            nb += b[i] * b[i];
        }

        if (na <= 0f || nb <= 0f)
        {
            return 0f;
        }
        return dot / (Mathf.Sqrt(na) * Mathf.Sqrt(nb));
    }

    private void SpawnCustomer(GameObject prefab, Vector2 pos)
    {
        GameObject customer = Instantiate(prefab);
        customers c = customer.GetComponent<customers>();

        if (c == null)
        {
            Debug.LogError("customerPrefab 上没有 customers 组件", prefab);
            Destroy(customer);
            return;
        }

        current_customers++;
        customer.transform.position = pos;
        Word_node talk = RandomTalkNode();
        c.dialogue_text = talk != null ? talk.text : "...";   // 随机选一条对话文本
        c.dialogue_vector = talk != null ? talk.v : null;

        int pass_point = Random.Range(1, 6);
        List<int> route_int = GetRoute(0, pass_point, 6);
        if (route_int.Count == 0)
        {
            Debug.LogError($"没有 0 → {pass_point} → 6 的路线");
            Destroy(customer);
            current_customers--;
            return;
        }

        if (c.route == null) c.route = new List<WaypointNode>();
        c.route.Clear();

        for (int i = 0; i < route_int.Count; i++)
        {
            c.route.Add(waypoints[route_int[i]]);   // 连 waiting / talk 一起交给顾客
        }
        c.route.Add(waypoints[0]);                  // 逛完回到 0 号点（出门）
        c.route.Add(new WaypointNode { pos = spawn_pos, waiting = 0f, talk = false });
    }

    void Start()
    {
        current_customers = 0;
        waiting_time = spawn_interval;
        LoadTalkResource();
    }

    // Update is called once per frame
    void Update()
    {
        if (current_customers < max_customers && waiting_time >= spawn_interval)
        {
            SpawnCustomer(customerPrefab, spawn_pos);
            waiting_time = 0f;
        }
        else
        {
            waiting_time += Time.deltaTime;
        }
    }
}
