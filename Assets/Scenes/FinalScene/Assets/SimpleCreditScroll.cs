using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SimpleCreditScroll : MonoBehaviour
{
    [Header("滚动设置")]
    public float scrollSpeed = 60f;    // 推荐60像素/秒
    public string mainMenuScene = "MainMenu";

    private RectTransform content;
    private float contentHeight;
    private Vector2 startPos;

    void Start()
    {
        content = GetComponent<RectTransform>();
        startPos = content.anchoredPosition;
        contentHeight = content.sizeDelta.y;
    }

    void Update()
    {
        // 持续向上滚动
        content.anchoredPosition += Vector2.up * scrollSpeed * Time.deltaTime;

        //// 任意键跳过
        //if (Input.anyKeyDown)
        //{
        //    SceneManager.LoadScene(mainMenuScene);
        //}

        // 滚动结束后自动跳转
        if (content.anchoredPosition.y > contentHeight + Screen.height)
        {
            SceneManager.LoadScene(mainMenuScene);
        }
    }
}