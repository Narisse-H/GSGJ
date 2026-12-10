using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Save : MonoBehaviour
{
    [Serializable] public class SaveData
    {
        public int popularity_score;
        public int operating_days;
    }
    public SaveData save_data = new();
    private static readonly string Game_root = Path.GetDirectoryName(Application.dataPath);
    public static string Save_Path => Path.Combine(Game_root, "gamedata_save.json");

    public void SaveGame()
    {
        string json = JsonUtility.ToJson(save_data, true);
        try
        {
            File.WriteAllText(Save_Path, json);
        }
        catch (Exception e)
        {
            Debug.LogError($"{e.Message}");
        }
    }

    public void LoadGame()
    {
        bool unload = false;
        if (!HasSave())
        {
            unload = true;
        }
        else
        {
            try
            {
                string data = File.ReadAllText(Save_Path);
                SaveData loaded = JsonUtility.FromJson<SaveData>(data);
                if (loaded == null)
                {
                    unload = true;
                }
                else
                {
                    save_data = loaded;
                }
            }
            catch (Exception)
            {
                unload = true;
            }
        }
        if (unload)
        {
            save_data.popularity_score = 0;
            save_data.operating_days = 0;
        }
    }

    public bool HasSave() => File.Exists(Save_Path);

    /// <summary>加分（计分板会自动刷新）</summary>
    public void AddScore(int amount)
    {
        save_data.popularity_score += amount;
    }

    public void DeleteSave()
    {
        if (HasSave()) File.Delete(Save_Path);
    }

    public void LoadGameFromButton() => LoadGame();

    private void OnApplicationQuit() => SaveGame();
    // Start is called before the first frame update
    void Start()
    {
        LoadGame();

        // 场景里没有计分板就自动补一个（显示在底部黄色区域）
        if (FindObjectOfType<ScoreboardUI>() == null)
        {
            gameObject.AddComponent<ScoreboardUI>();
        }
    }

    // Update is called once per frame
    void Update()
    {

    }
}
