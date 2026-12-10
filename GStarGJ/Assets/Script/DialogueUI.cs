using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    [Header("字幕预制体 / 父节点")]
    public TMP_Text dialogue_prefab;
    public RectTransform dialogue_area;
    public Vector2 anchored_pos = new Vector2(0f, -200f);

    [Header("字幕样式（与弹幕区分）")]
    [Tooltip("0 表示沿用预制体的字号")]
    public float font_size = 20f;
    public Color text_color = new Color(1f, 0.95f, 0.75f);
    [Tooltip("描边宽度，0 表示不加描边")]
    public float outline_width = 0.2f;
    public Color outline_color = Color.black;
    [Tooltip("字幕框大小，设为 0 则沿用预制体")]
    public Vector2 bubble_size = new Vector2(380f, 120f);
    public bool center_alignment = true;

    private readonly List<TMP_Text> bubbles = new List<TMP_Text>();
    private readonly Dictionary<TMP_Text, Material> cloned_materials = new Dictionary<TMP_Text, Material>();

    /// <summary>在固定位置弹一条字幕，返回这条字幕，可用来单独关闭</summary>
    public TMP_Text Show(string content)
    {
        TMP_Text bubble = Spawn(content);
        if (bubble != null)
            bubble.rectTransform.anchoredPosition = anchored_pos;
        return bubble;
    }

    /// <summary>在世界坐标处弹一条字幕（比如角色头顶）</summary>
    public TMP_Text Show(string content, Vector3 worldPos)
    {
        TMP_Text bubble = Spawn(content);
        if (bubble != null && Camera.main != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos);
            bubble.rectTransform.position = new Vector3(screenPos.x, screenPos.y, 0f);
        }
        return bubble;
    }

    private TMP_Text Spawn(string content)
    {
        if (dialogue_prefab == null || dialogue_area == null)
        {
            Debug.LogError("DialogueUI: 请在 Inspector 配置 dialogue_prefab 和 dialogue_area", this);
            return null;
        }

        TMP_Text bubble = Instantiate(dialogue_prefab, dialogue_area, false);
        bubble.text = content;

        // 复用了 Stream 的弹幕预制体时，禁用它的移动脚本
        Danmaku mover = bubble.GetComponent<Danmaku>();
        if (mover != null) mover.enabled = false;

        ApplyStyle(bubble);

        bubbles.Add(bubble);
        return bubble;
    }

    /// <summary>把字幕和弹幕在视觉上区分开</summary>
    private void ApplyStyle(TMP_Text bubble)
    {
        if (font_size > 0f)
        {
            bubble.enableAutoSizing = false;   // 关掉自动缩放，避免长句被压得忽大忽小
            bubble.fontSize = font_size;
        }

        bubble.color = text_color;

        // 长句换行，不要溢出成一团
        bubble.enableWordWrapping = true;
        bubble.overflowMode = TextOverflowModes.Overflow;

        if (bubble_size.x > 0f && bubble_size.y > 0f)
            bubble.rectTransform.sizeDelta = bubble_size;

        if (center_alignment)
            bubble.alignment = TextAlignmentOptions.Center;

        if (outline_width > 0f)
        {
            // 克隆一份材质，避免改到弹幕共用的那份
            Material mat = new Material(bubble.fontMaterial);
            bubble.fontMaterial = mat;
            bubble.outlineWidth = outline_width;
            bubble.outlineColor = outline_color;

            cloned_materials[bubble] = mat;
        }
    }

    /// <summary>关闭指定的一条字幕</summary>
    public void Hide(TMP_Text bubble)
    {
        if (bubble == null) return;

        bubbles.Remove(bubble);
        DestroyBubble(bubble);
    }

    /// <summary>关闭所有字幕</summary>
    public void HideAll()
    {
        for (int i = 0; i < bubbles.Count; i++)
        {
            if (bubbles[i] != null)
                DestroyBubble(bubbles[i]);
        }
        bubbles.Clear();
    }

    private void DestroyBubble(TMP_Text bubble)
    {
        if (cloned_materials.TryGetValue(bubble, out Material mat))
        {
            cloned_materials.Remove(bubble);
            if (mat != null) Destroy(mat);
        }

        Destroy(bubble.gameObject);
    }
}
