using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseHandler : MonoBehaviour
{
    public static PauseHandler Instance;

    [Header("界面引用")]
    public GameObject pauseMenu;
    public GameObject settingsMenu;
    public GameObject confirmMenu; // 确认界面

    [Header("玩家控制")]
    [SerializeField] MonoBehaviour[] playerComponents;

    public bool isPaused = false;

    private PlayerController player;

    private PlayerController_02 player02;


    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        


        Cursor.visible = false;

        player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        player02 = GameObject.FindWithTag("Player").GetComponent<PlayerController_02>();

        if (player == null && player02 == null)
        {
            Debug.LogError("未找到PlayerController对象！");
        }

        
    }

    void Update()
    {
        // 当确认界面激活时禁用ESC键检测
        if (confirmMenu.activeSelf) return;
        if (DialogueManager.Instance != null && DialogueManager.Instance.IsDialogueActive) return;

        // 严格检测面板物理状态和时间缩放状态
        bool isNoticeActive = MultiPageNoticeBoard.Instance != null
                            && MultiPageNoticeBoard.Instance.infoPanel.gameObject.activeSelf
                            && MultiPageUIController.Instance != null;

        if (isNoticeActive)
        {
            Debug.Log("拦截暂停：信息面板已激活");
            return;
        }

        // 调试输出各个条件状态
        //Debug.Log($"PlayerControl: {PlayerController_02.Instance?._canControl}, InfoPanelOpen: {MultiPageNoticeBoard.Instance?.isInfoPanelOpen}");
        if (PlayerController.Instance != null && PlayerController.Instance._canControl == false) return;
        if(PlayerController_02.Instance != null && PlayerController_02.Instance._canControl == false) return;

        if (Time.timeScale > 0 && Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        // 切换时间流动
        Time.timeScale = isPaused ? 0 : 1;

        // 切换界面显示
        pauseMenu.SetActive(isPaused);

        // 切换玩家控制
        foreach (var component in playerComponents)
        {
            component.enabled = !isPaused;
        }

        // 切换光标状态
        Cursor.visible = isPaused;
        Cursor.lockState = isPaused ? CursorLockMode.None : CursorLockMode.Locked;
        Debug.Log($"暂停状态：{isPaused}, 光标可见：{Cursor.visible}");
    }

    // === 按钮点击事件 ===
    public void ResumeGame()
    {
        TogglePause();
    }

    // 重置游戏状态（类似重生逻辑）
    //直接使用DeathHandler的RetryGame()方法
    public void RestartGame() {
        DeathHandler deathHandler = GameObject.FindWithTag("Player").GetComponent<DeathHandler>();

        if (deathHandler != null)
        {
            TogglePause();
            deathHandler.RetryGame();
        }
        else
        {
            Debug.LogError("未找到DeathHandler对象！");
        }
    }

    public void OpenSettings()
    {
        pauseMenu.SetActive(false);
        settingsMenu.SetActive(true);
    }

    public void ReturnToMainMenu()
    {
        ShowConfirmMenu();
    }

    // === 新增确认界面相关方法 ===
    public void ShowConfirmMenu()
    {
        // 隐藏暂停主菜单，显示确认界面
        pauseMenu.SetActive(false);
        confirmMenu.SetActive(true);
    }

    public void ConfirmReturnToMainMenu()
    {
        // 强制重置流程状态
        GameFlowManager.IsNormalFlow = true;

        // 确保对象立即销毁（避免场景切换延迟）
        KnowSystem knowSystem = FindObjectOfType<KnowSystem>();
        if (knowSystem != null)
        {
            Destroy(knowSystem.gameObject);
        }

        Time.timeScale = 1;
        SceneLoader.Instance.LoadScene("GameStart");
    }

    public void CancelReturnToMainMenu()
    {
        // 取消操作，返回暂停菜单
        confirmMenu.SetActive(false);
        pauseMenu.SetActive(true);
    }
}
