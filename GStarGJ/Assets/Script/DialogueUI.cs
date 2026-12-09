using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    public GameObject panel;        // 整个对话框面板
    public GameObject bosspanel;
    public TextMeshProUGUI text;               // 文本
    public TextMeshProUGUI bosstext;
    public Button closeButton;      // 关闭按钮

    public bool isClosed = true;    // 默认关闭状态

    void Awake()
    {
        panel.SetActive(false);
        closeButton.onClick.AddListener(OnCloseClick);
    }

    public void Show(string content)
    {
        text.text = content;
        panel.SetActive(true);
        isClosed = false;
    }

    public void Hide()
    {
        panel.SetActive(false);
        bosspanel.SetActive(false);
    }

    void OnCloseClick()
    {
        bosspanel.SetActive(true);
        isClosed = true;
    }

}
