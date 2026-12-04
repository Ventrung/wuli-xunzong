using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartMenu : MonoBehaviour
{
    [System.Serializable]
    public class LevelInfo
    {
        public string levelName;
        [TextArea] public string description;
        public Sprite levelImage;
        public string sceneName;
    }

    [Header("UI References")]
    [SerializeField] private Button startButton;
    [SerializeField] private Button levelSelectButton;
    [SerializeField] private Button backButton;
    [SerializeField] private RectTransform background;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject levelSelectPanel;
    [SerializeField] private LevelButton[] levelButtons;

    [Header("Background Movement")]
    [SerializeField] private float moveSpeed = 0.5f;
    [SerializeField] private float moveAmount = 50f;

    [Header("Level Settings")]
    [SerializeField] private LevelInfo[] levels;

    private Vector2 originalPosition;
    private bool isLoading = false;

    void Start()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        originalPosition = background.anchoredPosition;
        InitializeLevelSelect();
        ShowMainMenu();
    }

    void Update()
    {
        // 保留原有的背景动画
        float offsetX = Mathf.Sin(Time.time * moveSpeed) * moveAmount;
        float offsetY = Mathf.Cos(Time.time * moveSpeed * 0.8f) * moveAmount * 0.5f;
        background.anchoredPosition = originalPosition + new Vector2(offsetX, offsetY);
    }

    // 初始化关卡选择界面
    private void InitializeLevelSelect()
    {
        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (i < levels.Length)
            {
                int index = i; // 闭包需要局部变量
                LevelInfo level = levels[index];
                levelButtons[index].Initialize(
                    level.levelName,
                    level.description,
                    level.levelImage,
                    () => LoadLevel(level.sceneName)
                );
            }
            else
            {
                levelButtons[i].gameObject.SetActive(false);
            }
        }
    }

    // 原有开始游戏功能（带剧情）
    public void StartGame()
    {
        if (isLoading) return;
        isLoading = true;
        startButton.interactable = false;

        // 标记为正常流程
        SceneLoader.IsNormalFlow = true;
        SceneLoader.Instance.LoadScene("AnimScene_New");
    }

    // 直接加载关卡（跳过剧情）
    private void LoadLevel(string sceneName)
    {
        if (isLoading) return;
        isLoading = true;

        // 标记为选关流程
        SceneLoader.IsNormalFlow = false;

        if (SceneLoader.Instance != null)
        {
            SceneLoader.Instance.LoadStartGame(sceneName);
        }
        else
        {
            SceneManager.LoadScene(sceneName);
        }
    }

    // 界面切换控制
    public void ShowLevelSelect()
    {
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
        startButton.interactable = true;
        isLoading = false;
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}