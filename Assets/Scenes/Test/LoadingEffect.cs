using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LoadingEffect : MonoBehaviour
{
    public static LoadingEffect Instance;

    [Header("黑屏设置")]
    public CanvasGroup blackOverlay;
    public float fadeDuration = 0.5f;
    public float minBlackTime = 0.5f;

    [Header("摄像机配置")]
    public CinemachineConfiner2D cineConfiner;

    void Start()
    {
        // 初始化时自动查找初始Confiner
        FindAndSetInitialConfiner();
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(transform.root.gameObject);
            blackOverlay.alpha = 0;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void FindAndSetInitialConfiner()
    {
        // 查找场景中第一个带有RoomConfinerTag的碰撞体
        RoomConfinerTag initialConfiner = FindFirstObjectByType<RoomConfinerTag>();
        if (initialConfiner != null)
        {
            PolygonCollider2D confinerCollider = initialConfiner.GetComponent<PolygonCollider2D>();
            if (confinerCollider != null)
            {
                cineConfiner.m_BoundingShape2D = confinerCollider;
                cineConfiner.InvalidateCache();
                Debug.Log("已自动绑定初始房间Confiner");
            }
        }
        else
        {
            Debug.LogError("未找到初始房间Confiner，请检查房间预制体");
        }
    }

    public void StartScreenTransition(System.Action onBlackCallback)
    {
        StartCoroutine(ScreenTransition(onBlackCallback));
    }

    IEnumerator ScreenTransition(System.Action onBlackCallback)
    {
        // ==== 第一阶段：强制淡出到全黑 ====
        float timer = 0;
        while (timer < fadeDuration)
        {
            blackOverlay.alpha = Mathf.Lerp(0, 1, timer / fadeDuration);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        blackOverlay.alpha = 1;

        // ==== 第二阶段：执行回调并捕获异常 ====
        bool hasError = false;
        try
        {
            onBlackCallback?.Invoke();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"加载回调异常: {e.Message}");
            hasError = true;
        }


        // ==== 第三阶段：强制最低黑屏时间 ====
        yield return new WaitForSecondsRealtime(minBlackTime);

        // ==== 第四阶段：淡入恢复 ====
        timer = 0;
        while (timer < fadeDuration)
        {
            blackOverlay.alpha = Mathf.Lerp(1, 0, timer / fadeDuration);
            timer += Time.unscaledDeltaTime;
            yield return null;
        }
        blackOverlay.alpha = 0;

        // ==== 最终保障：无论是否出错都恢复控制 ====
        if (PlayerController.Instance != null)
        {
            PlayerController.Instance.SetControl(true);
            Debug.Log("最终恢复玩家控制");
        }

        if (PlayerController_02.Instance != null)
        {
            PlayerController_02.Instance.SetControl(true);
            Debug.Log("最终恢复玩家控制");
        }

        // 如果发生错误，重新抛出
        if (hasError) throw new System.Exception("ScreenTransition Error");
    }
}