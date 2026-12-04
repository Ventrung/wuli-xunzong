using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NoticeBoard : MonoBehaviour
{
    //public static NoticeBoard Instance { get; private set; }

    [Header("配置")]
    public KnowledgeItem[] pages;  // 修改为KnowledgeItem类型
    public KeyCode interactKey = KeyCode.E;
    public CanvasGroup infoPanel;

    [Header("引用")]
    public NoticeBoardUICotroller uiController;

    [Header("交互提示")]
    public GameObject interactPrompt;

    [Header("知识收集")]
    public bool autoCollectOnOpen = true; // 新增配置选项

    private bool isPlayerInRange;
    private bool isInfoPanelOpen;

    // 添加公共只读属性供其他脚本访问
    public bool IsOpen => isInfoPanelOpen;


    void Start()
    {
        isInfoPanelOpen = false;
        // 初始隐藏面板
        infoPanel.gameObject.SetActive(false);
        infoPanel.alpha = 0;
        infoPanel.blocksRaycasts = false;

        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (isPlayerInRange && Input.GetKeyDown(interactKey) && !isInfoPanelOpen)
        {
            ToggleInfoPanel();
        }
    }


    void ToggleInfoPanel()
    {
        bool willOpen = !infoPanel.gameObject.activeSelf;

        isInfoPanelOpen = willOpen;

        infoPanel.gameObject.SetActive(willOpen);
        infoPanel.alpha = willOpen ? 1 : 0;
        infoPanel.blocksRaycasts = willOpen;

        // 修改时间缩放控制 - 仅影响物理，不停止游戏逻辑
        if (willOpen)
        {
            // 只停止物理时间，不停止游戏逻辑时间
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

        // 知识收集逻辑
        if (willOpen && autoCollectOnOpen)
        {
            foreach (var page in pages)
            {
                KnowledgeManager.Instance.CollectKnowledge(page.knowledgeID);
            }
        }

        // 调试日志
        Debug.Log($"NoticePanel: willOpen={willOpen}, activeSelf={infoPanel.gameObject.activeSelf}, TimeScale={Time.timeScale}");

        if (willOpen)
        {
            uiController.Initialize(pages);
        }

    }

    private IEnumerator DelayedCollection()
    {
        // 等待一帧确保UI完全初始化
        yield return null;

        foreach (var page in pages)
        {
            KnowledgeManager.Instance.CollectKnowledge(page.knowledgeID);
        }
    }

    public void ClosePanel()
    {
        if (!isInfoPanelOpen) return;

        // 直接设置关闭状态
        isInfoPanelOpen = false;

        infoPanel.gameObject.SetActive(false);
        infoPanel.alpha = 0;
        infoPanel.blocksRaycasts = false;

        Time.timeScale = 1;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        Debug.Log("NoticeBoard: Panel force closed");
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
        if (other.CompareTag("Player"))
        {
            isPlayerInRange = false;

            // 关键修复：离开区域时强制关闭面板
            if (isInfoPanelOpen)
            {
                ClosePanel();
            }

            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }
    }
}