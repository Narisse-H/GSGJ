using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public TMP_Text dialogue_prefab;
    public RectTransform dialogue_area;
    public Vector2 anchored_pos = new(0f, -200f);
    public bool closeOnAnyClick = true;
    public bool isClosed = true;
    private TMP_Text current;
    public void Show(string content) => Show(content, null);
    public void Show(string content, Vector3? worldPos)
    {
        CloseCurrent();
        isClosed = true;

        if (dialogue_prefab == null || dialogue_area == null)
        {
            Debug.LogError("DialogueUI: 请在 Inspector 配置 dialogue_prefab 和 dialogue_area", this);
            return;
        }
        current = Instantiate(dialogue_prefab, dialogue_area, false);
        current.text = content;
        Danmaku mover = current.GetComponent<Danmaku>();
        if (mover != null) mover.enabled = false;
        Button button = current.GetComponentInChildren<Button>();
        if (button != null) button.onClick.AddListener(Close);
        if (worldPos.HasValue && Camera.main != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(worldPos.Value);
            current.rectTransform.position = new Vector3(screenPos.x, screenPos.y, 0f);
        }
        else
        {
            current.rectTransform.anchoredPosition = anchored_pos;
        }
        isClosed = false;
    }

    public void Hide()
    {
        CloseCurrent();
        isClosed = true;
    }

    public void Close()
    {
        CloseCurrent();
        isClosed = true;
    }

    private void CloseCurrent()
    {
        if (current != null)
        {
            Destroy(current.gameObject);
            current = null;
        }
    }

    private void Update()
    {
        if (isClosed || !closeOnAnyClick) return;

        Button button = current != null ? current.GetComponentInChildren<Button>() : null;
        if (button == null && Input.GetMouseButtonDown(0))
            Close();
    }
}
