using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] HealthSystem healthSystem;
    [SerializeField] GameObject deathScreen;
    [SerializeField] float fadeDuration = 1f;

    [SerializeField] CanvasGroup blackScreen; // 新增黑屏引用
    [SerializeField] float blackHoldDuration = 0.5f; // 新增黑屏保持时间

    [Header("Player Control")]
    [SerializeField] MonoBehaviour[] componentsToDisable;

    private Coroutine activeRespawnCoroutine; // 跟踪当前激活的协程
    [SerializeField] private DeathWallController deathWall;

    void Start()
    {
        if (GameObject.Find("DeathWall") != null)
            deathWall = GameObject.Find("DeathWall").GetComponent<DeathWallController>();

        healthSystem.OnDeath.AddListener(HandleDeath);
        // 确保死亡界面初始隐藏
        if (deathScreen != null)
            deathScreen.SetActive(false);
        // 初始化黑屏为透明
        if (blackScreen != null)
            blackScreen.alpha = 0;
    }

    void HandleDeath()
    {
        // 禁用玩家控制
        foreach (var component in componentsToDisable)
        {
            component.enabled = false;
        }

        // 显示光标
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // 启动死亡动画
        StartCoroutine(ShowDeathScreen());
    }

    System.Collections.IEnumerator ShowDeathScreen()
    {
        // 暂停游戏逻辑（保持UI动画继续）
        Time.timeScale = 0;

        deathScreen.SetActive(true);
        CanvasGroup cg = deathScreen.GetComponent<CanvasGroup>();
        cg.alpha = 0;

        // 淡入效果
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            cg.alpha = Mathf.Lerp(0, 1, elapsed / fadeDuration);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        cg.alpha = 1;
    }

    private IEnumerator RespawnWithBlackFade()
    {
        // 第一阶段：淡入黑屏
        Time.timeScale = 0;
        float timer = 0;

        while (timer < fadeDuration)
        {
            blackScreen.alpha = Mathf.Lerp(0, 1, timer / fadeDuration);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        blackScreen.alpha = 1;

        // 执行核心复活逻辑
        ExecuteRespawnLogic();

        Time.timeScale = 1;
        // 第二阶段：保持黑屏
        yield return new WaitForSecondsRealtime(blackHoldDuration);

        // 第三阶段：淡出黑屏
        timer = 0;
        while (timer < fadeDuration)
        {
            blackScreen.alpha = Mathf.Lerp(1, 0, timer / fadeDuration);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        blackScreen.alpha = 0;
        activeRespawnCoroutine = null; // 重置引用
    }

    private void ExecuteRespawnLogic()
    {
        // 将原有RetryGame中的逻辑提取到这里
        Vector3 respawnPos = CheckpointManager.Instance.GetSpawnPosition();
        transform.position = respawnPos;
        healthSystem.Heal(healthSystem.maxHealth);

        foreach (var component in componentsToDisable)
        {
            component.enabled = true;
        }


        
        if (deathWall != null)
        deathWall.ResetToOriginal();
        
        deathScreen.SetActive(false);
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // 按钮点击方法
    public void RetryGame()
    {
        // 如果已有协程在运行，则停止执行
        if (activeRespawnCoroutine != null) return;

        activeRespawnCoroutine = StartCoroutine(RespawnWithBlackFade());
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GameStart");
    }
}
