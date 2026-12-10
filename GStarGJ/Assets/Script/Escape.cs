using UnityEngine;
using UnityEngine.EventSystems;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class Escape : MonoBehaviour
{
    public bool esc = false;
    private bool quitting = false;

    private Save save;
    private SpriteRenderer sr;

    // Start is called before the first frame update
    void Start()
    {
        save = FindObjectOfType<Save>();
        sr = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!Input.GetMouseButtonDown(0)) return;

        // 点在 UI 上时不触发
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Camera cam = Camera.main;
        if (cam == null || sr == null) return;

        Vector3 wp = cam.ScreenToWorldPoint(Input.mousePosition);
        Bounds b = sr.bounds;

        if (wp.x < b.min.x || wp.x > b.max.x || wp.y < b.min.y || wp.y > b.max.y)
            return;

        SaveAndQuit();
    }

    /// <summary>点右上角 ×：保存分数并关闭游戏</summary>
    public void SaveAndQuit()
    {
        if (quitting) return;
        quitting = true;

        if (save == null) save = FindObjectOfType<Save>();
        if (save != null) save.SaveGame();

#if UNITY_EDITOR
        // 延迟到当前帧结束后再退出 Play，避免在 Update 里直接切状态导致编辑器卡在 Shutdown
        UnityEditor.EditorApplication.delayCall += () =>
        {
            if (UnityEditor.EditorApplication.isPlaying)
                UnityEditor.EditorApplication.isPlaying = false;
        };
#else
        Application.Quit();
#endif
    }
}
