using System.Collections;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    public RectTransform menuPanel;
    public float slideTime = 0.6f;

    public void StartGame()
    {
        if (menuPanel == null)
        {
            Debug.LogError("MainMenu: menuPanel is not assigned.");
            return;
        }
        StartCoroutine(SlideDown());
    }

    IEnumerator SlideDown()
    {
        Vector2 from = menuPanel.anchoredPosition;
        float distance = menuPanel.rect.height + 400f;
        Vector2 to = from + Vector2.down * distance;
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / slideTime;
            menuPanel.anchoredPosition = Vector2.Lerp(from, to, Mathf.Clamp01(t));
            yield return null;
        }
        menuPanel.gameObject.SetActive(false);
    }
}
