using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 黄色区域里的三选一弹幕选项：一条和对话相近，两条不相干。
/// Panel / 按钮 / 文本都可以在 Inspector 里手动配；留空时会自动生成。
/// </summary>s
public class ChatChoiceUI : MonoBehaviour
{
    [Header("手动配置（可留空，留空则自动生成）")]
    public GameObject panel;
    public Button[] buttons = new Button[3];
    public TMP_Text[] labels = new TMP_Text[3];

    [Header("自动生成")]
    public bool auto_build_when_empty = true;
    [Tooltip("选项区在屏幕上的位置（0~1，左下为 0,0）——覆盖整个聊天记录区")]
    public Vector2 viewport_min = new Vector2(0.728f, 0.127f);
    public Vector2 viewport_max = new Vector2(0.986f, 0.726f);
    [Tooltip("按钮文字字号")]
    public float option_font_size = 40f;
    [Tooltip("按钮文字最多显示几行，超出用省略号")]
    public int option_max_lines = 2;
    [Tooltip("按钮文字用的 TMP 预制体，留空则借用 DialogueUI 的（带中文字体）")]
    public TMP_Text label_prefab;

    private Action<int> on_pick;
    private bool picked = false;

    void Awake()
    {
        if (panel == null && auto_build_when_empty)
        {
            BuildUI();
        }

        if (panel != null) panel.SetActive(false);

        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            if (buttons[i] != null)
            {
                buttons[i].onClick.AddListener(() => Pick(index));
            }
        }
    }

    /// <summary>显示三个选项，玩家点击后回调下标（0~2）</summary>
    public void Show(string[] options, Action<int> callback)
    {
        if (panel == null)
        {
            Debug.LogError("ChatChoiceUI: 没有可用的选项面板", this);
            return;
        }

        on_pick = callback;
        picked = false;

        panel.SetActive(true);

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] == null) continue;

            bool has_option = options != null && i < options.Length;
            buttons[i].gameObject.SetActive(has_option);
            if (!has_option) continue;

            if (i < labels.Length && labels[i] != null)
            {
                labels[i].text = options[i];
            }
            buttons[i].interactable = true;
        }
    }

    public void Hide()
    {
        if (panel != null) panel.SetActive(false);
        on_pick = null;
    }

    private void Pick(int index)
    {
        if (picked) return;
        picked = true;

        for (int i = 0; i < buttons.Length; i++)
        {
            if (buttons[i] != null) buttons[i].interactable = false;
        }

        Action<int> callback = on_pick;
        on_pick = null;
        callback?.Invoke(index);
    }

    // ---------------- 自动生成 ----------------

    private void BuildUI()
    {
        Canvas canvas = FindTargetCanvas();
        if (canvas == null)
        {
            Debug.LogError("ChatChoiceUI: 场景里找不到 Canvas", this);
            return;
        }

        if (label_prefab == null)
        {
            DialogueUI dlg = FindObjectOfType<DialogueUI>();
            if (dlg != null) label_prefab = dlg.dialogue_prefab;
        }

        // 面板
        panel = new GameObject("Chat Choices", typeof(RectTransform), typeof(Image));
        RectTransform prt = panel.GetComponent<RectTransform>();
        prt.SetParent(canvas.transform, false);
        prt.anchorMin = viewport_min;
        prt.anchorMax = viewport_max;
        prt.offsetMin = Vector2.zero;
        prt.offsetMax = Vector2.zero;

        Image bg = panel.GetComponent<Image>();
        bg.color = new Color(0.04f, 0.05f, 0.09f, 0.9f);

        VerticalLayoutGroup layout = panel.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(12, 12, 12, 12);
        layout.spacing = 10;
        layout.childControlWidth = true;
        layout.childControlHeight = true;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = true;

        buttons = new Button[3];
        labels = new TMP_Text[3];

        for (int i = 0; i < 3; i++)
        {
            GameObject b = new GameObject("Option " + (i + 1),
                typeof(RectTransform), typeof(Image), typeof(Button));
            b.transform.SetParent(panel.transform, false);

            Image img = b.GetComponent<Image>();
            img.color = new Color(0.16f, 0.19f, 0.28f, 1f);

            Button btn = b.GetComponent<Button>();
            btn.targetGraphic = img;
            btn.navigation = new Navigation { mode = Navigation.Mode.None };

            // 文字超出按钮范围时裁掉，不会盖到下一个按钮上
            b.AddComponent<RectMask2D>();

            TMP_Text label = CreateLabel(b.transform, i);
            label.raycastTarget = false;

            buttons[i] = btn;
            labels[i] = label;
        }

        panel.SetActive(false);
    }

    private TMP_Text CreateLabel(Transform parent, int index)
    {
        if (label_prefab != null)
        {
            TMP_Text t = Instantiate(label_prefab, parent, false);

            Danmaku mover = t.GetComponent<Danmaku>();
            if (mover != null) mover.enabled = false;

            RectTransform rt = t.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(6f, 2f);
            rt.offsetMax = new Vector2(-6f, -2f);

            t.alignment = TextAlignmentOptions.Center;
            t.enableAutoSizing = false;
            t.enableWordWrapping = true;
            t.overflowMode = TextOverflowModes.Ellipsis;
            t.maxVisibleLines = option_max_lines;
            t.fontSize = option_font_size;
            t.color = Color.white;
            t.text = "选项 " + (index + 1);
            return t;
        }

        // 没有预制体时退回默认 TMP（中文字体可能缺失）
        GameObject go = new GameObject("Text", typeof(RectTransform));
        go.transform.SetParent(parent, false);

        RectTransform trt = go.GetComponent<RectTransform>();
        trt.anchorMin = Vector2.zero;
        trt.anchorMax = Vector2.one;
        trt.offsetMin = new Vector2(6f, 2f);
        trt.offsetMax = new Vector2(-6f, -2f);

        TextMeshProUGUI tmp = go.AddComponent<TextMeshProUGUI>();
        tmp.font = TMP_Settings.defaultFontAsset;
        tmp.enableAutoSizing = false;
        tmp.enableWordWrapping = true;
        tmp.overflowMode = TextOverflowModes.Ellipsis;
        tmp.maxVisibleLines = option_max_lines;
        tmp.fontSize = option_font_size;
        tmp.color = Color.white;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.text = "选项 " + (index + 1);
        return tmp;
    }

    private Canvas FindTargetCanvas()
    {
        DialogueUI dlg = FindObjectOfType<DialogueUI>();
        if (dlg != null && dlg.dialogue_area != null)
        {
            Canvas c = dlg.dialogue_area.GetComponentInParent<Canvas>();
            if (c != null) return c;
        }

        Canvas fallback = FindObjectOfType<Canvas>();
        if (fallback != null) return fallback;

        return GetComponentInParent<Canvas>();
    }
}
