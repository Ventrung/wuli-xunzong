using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CollectionPopup : MonoBehaviour
{
    public static CollectionPopup Instance;

    [SerializeField] private CanvasGroup popupCanvas;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private Image iconImage;
    [SerializeField] private float showDuration = 2f;

    // 添加安全访问属性
    private bool IsValid => iconImage != null && iconImage.gameObject != null;

    void Awake()
    {
        // 单例安全初始化
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        // 初始隐藏
        if (popupCanvas != null)
        {
            popupCanvas.alpha = 0;
        }
    }

    public void Show(KnowledgeItem item)
    {
        // 关键修复：添加完整的有效性检查
        if (!IsValid || item == null)
        {
            Debug.LogWarning("无法显示收集弹窗：组件或数据无效");
            return;
        }

        // 确保在UI线程安全设置
        UnityMainThreadDispatcher.Instance.Enqueue(() =>
        {
            titleText.text = "新知识：" + item.title;
            iconImage.sprite = item.icon;
            StartCoroutine(ShowRoutine());
        });
    }

    private System.Collections.IEnumerator ShowRoutine()
    {
        // 添加运行时检查
        if (!IsValid) yield break;

        // 渐入
        float fadeInTime = 0.3f;
        for (float t = 0; t < fadeInTime; t += Time.unscaledDeltaTime)
        {
            if (!IsValid) yield break; // 每个帧都检查

            popupCanvas.alpha = t / fadeInTime;
            yield return null;
        }

        yield return new WaitForSecondsRealtime(showDuration);

        // 渐出
        float fadeOutTime = 0.5f;
        for (float t = fadeOutTime; t > 0; t -= Time.unscaledDeltaTime)
        {
            if (!IsValid) yield break;

            popupCanvas.alpha = t / fadeOutTime;
            yield return null;
        }

        if (IsValid) popupCanvas.alpha = 0;
    }

    // 添加场景加载时的重置
    public void OnSceneLoaded()
    {
        if (!IsValid && iconImage != null)
        {
            // 尝试重新获取组件
            iconImage = GetComponentInChildren<Image>();
        }
    }
}