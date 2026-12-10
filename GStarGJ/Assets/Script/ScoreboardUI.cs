using TMPro;
using UnityEngine;

/// <summary>
/// 计分板：显示在底部黄色区域，实时读取 Save 里的分数。
/// 没有手动配置时会自动生成一个 TMP 文本。
/// </summary>
public class ScoreboardUI : MonoBehaviour
{
    [Header("位置（0~1，左下角为原点）")]
    public Vector2 viewport_min = new Vector2(0.2585f, 0.016f);
    public Vector2 viewport_max = new Vector2(0.5026f, 0.083f);

    [Header("样式")]
    public string prefix = "分数：";
    public float font_size = 24f;
    public Color text_color = new Color(1f, 0.92f, 0.55f);
    public float outline_width = 0.2f;
    public Color outline_color = Color.black;

    [Tooltip("留空则借用 DialogueUI 的预制体（中文字体）")]
    public TMP_Text label_prefab;

    private TMP_Text label;
    private Save save;
    private Material cloned_mat;

    void Start()
    {
        save = FindObjectOfType<Save>();
        Build();
        Refresh();
    }

    void Update()
    {
        Refresh();
    }

    private void Refresh()
    {
        if (label == null || save == null) return;
        label.text = prefix + save.save_data.popularity_score;
    }

    private void Build()
    {
        Canvas canvas = FindCanvas();
        if (canvas == null)
        {
            Debug.LogError("ScoreboardUI: 找不到 Canvas", this);
            return;
        }

        if (label_prefab == null)
        {
            DialogueUI dlg = FindObjectOfType<DialogueUI>();
            if (dlg != null) label_prefab = dlg.dialogue_prefab;
        }

        if (label_prefab != null)
        {
            label = Instantiate(label_prefab, canvas.transform, false);

            Danmaku mover = label.GetComponent<Danmaku>();
            if (mover != null) mover.enabled = false;
        }
        else
        {
            GameObject go = new GameObject("Score", typeof(RectTransform));
            go.transform.SetParent(canvas.transform, false);
            label = go.AddComponent<TextMeshProUGUI>();
            label.font = TMP_Settings.defaultFontAsset;
        }

        RectTransform rt = label.rectTransform;
        rt.anchorMin = viewport_min;
        rt.anchorMax = viewport_max;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = false;
        label.enableWordWrapping = false;
        label.overflowMode = TextOverflowModes.Overflow;
        label.fontSize = font_size;
        label.color = text_color;
        label.raycastTarget = false;

        if (outline_width > 0f)
        {
            cloned_mat = new Material(label.fontMaterial);
            label.fontMaterial = cloned_mat;
            label.outlineWidth = outline_width;
            label.outlineColor = outline_color;
        }
    }

    private Canvas FindCanvas()
    {
        DialogueUI dlg = FindObjectOfType<DialogueUI>();
        if (dlg != null && dlg.dialogue_area != null)
        {
            Canvas c = dlg.dialogue_area.GetComponentInParent<Canvas>();
            if (c != null) return c;
        }

        return FindObjectOfType<Canvas>();
    }

    private void OnDestroy()
    {
        if (cloned_mat != null) Destroy(cloned_mat);
    }
}
