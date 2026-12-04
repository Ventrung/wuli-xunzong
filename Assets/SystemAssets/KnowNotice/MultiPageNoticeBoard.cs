using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MultiPageNoticeBoard : MonoBehaviour
{
    public static MultiPageNoticeBoard Instance { get; private set; }

    [Header("配置")]
    public KnowledgeData[] pages;  // 多个页面数据
    public KeyCode interactKey = KeyCode.E;
    public CanvasGroup infoPanel;

    [Header("引用")]
    public MultiPageUIController uiController;
    //public KnowledgeItem[] containedKnowledge;

    [Header("交互提示")]
    public GameObject interactPrompt; // 可选的提示图标

    private bool isPlayerInRange;

    public bool isInfoPanelOpen = false;

    void Start()
    {
        // 初始隐藏面板
        infoPanel.gameObject.SetActive(false);
        infoPanel.alpha = 0;
        infoPanel.blocksRaycasts = false;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(interactKey))
        {
            ToggleInfoPanel();
            
        }
    }

    void Awake()
    {
        // 强制单例初始化
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void ToggleInfoPanel()
    {
        bool willOpen = !infoPanel.gameObject.activeSelf;

        infoPanel.gameObject.SetActive(willOpen);
        infoPanel.alpha = willOpen ? 1 : 0;
        infoPanel.blocksRaycasts = willOpen;

        // 时间缩放控制
        if (willOpen)
        {
            Time.timeScale = 0;
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
        else
        {
            Time.timeScale = 1;
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        // 状态变量与物理状态同步
        isInfoPanelOpen = willOpen;

        // 调试日志
        Debug.Log($"NoticePanel: willOpen={willOpen}, activeSelf={infoPanel.gameObject.activeSelf}, TimeScale={Time.timeScale}");

        if (willOpen)
        {
            uiController.Initialize(pages);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = true;

            if (interactPrompt != null)
                interactPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) { 
            isPlayerInRange = false;

            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }
    }
}
