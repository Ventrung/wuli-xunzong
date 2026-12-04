using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class LeverController : MonoBehaviour
{
    [Header("拉杆参数")]
    public Transform leverArm;          // 杆身的Transform
    public float activeAngle = -30f;     // 激活时的旋转角度
    public float animationDuration = 0.3f; // 动画时间

    [Header("机关控制")]
    public UnityEvent onActivate;        // 激活时触发的事件
    public UnityEvent onDeactivate;     // 关闭时触发的事件

    [Header("交互提示")]
    public GameObject interactPrompt;  // 拖入Canvas下的提示UI对象
    public float floatHeight = 1.5f;    // UI悬浮高度
    public float floatSpeed = 1f;       // 浮动速度

    private bool _isActive = false;
    private bool _playerInRange = false;
    private Quaternion _originalRotation;

    void Start()
    {
        _originalRotation = leverArm.localRotation;
    }

    void Update()
    {
        if (_playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ToggleLever();
        }
    }

    private void UpdatePromptPosition()
    {
        if (interactPrompt != null)
        {
            // 保持UI在拉杆上方
            Vector3 pos = transform.position + Vector3.up * floatHeight;

            // 添加浮动效果
            pos.y += Mathf.Sin(Time.time * floatSpeed) * 0.1f;

            interactPrompt.transform.position = pos;

            // 始终面向摄像机
            interactPrompt.transform.rotation = Camera.main.transform.rotation;
        }
    }

    private void HandlePromptVisibility()
    {
        if (interactPrompt != null)
        {
            // 根据玩家是否在范围内显示/隐藏
            interactPrompt.SetActive(_playerInRange && !_isActive);
        }
    }
    private void ToggleLever()
    {
        _isActive = !_isActive;
        StartCoroutine(AnimateLever());

        if (_isActive)
            onActivate.Invoke();
        else
            onDeactivate.Invoke();
    }

    private System.Collections.IEnumerator AnimateLever()
    {
        Quaternion targetRotation = _isActive ?
            Quaternion.Euler(0, 0, activeAngle) : _originalRotation;

        float elapsed = 0;
        while (elapsed < animationDuration)
        {
            leverArm.localRotation = Quaternion.Lerp(
                leverArm.localRotation,
                targetRotation,
                elapsed / animationDuration
            );
            elapsed += Time.deltaTime;
            yield return null;
        }
        leverArm.localRotation = targetRotation;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = true;
            // 显示提示
            if (interactPrompt != null)
                interactPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInRange = false;

            // 隐藏提示
            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }
    }
}
