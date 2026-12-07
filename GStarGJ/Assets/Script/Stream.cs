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
    private GameObject canvas;
    public TMP_Text danmaku_prefab;
    [SerializeField] private List<TMP_Text> danmaku_list = new();
    private int m_level;
    private int m_score;
    private int single_score;
    private void SpawnDanmaku(string text)
    {
        Vector3 spawn_position = new Vector3(Random.Range(10f, 12f), Random.Range(-7.34f, 6.77f), -3);
        TMP_Text danmaku = Instantiate(danmaku_prefab, canvas.transform, false);
        danmaku.text = text;
        Vector3 screenPos = Camera.main.WorldToScreenPoint(spawn_position);
        danmaku.rectTransform.position = new Vector3(screenPos.x, screenPos.y, 0f);
        danmaku_list.Add(danmaku);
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
    // Start is called before the first frame update
    void Start()
    {
        data_manager = GameObject.FindGameObjectWithTag("GameController");
        canvas = GameObject.FindGameObjectWithTag("UI");
        LoadStreamData();
    }

    // Update is called once per frame
    void Update()
    {
        //For testing purpose
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnDanmaku("Hello World!");
        }
    }
}
