using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemUI : MonoBehaviour
{
    [Header("UI配置")]
    public GameObject uiPrefab;       // UI预制体
    public Vector3 uiOffset = new Vector3(0, 1f, 0); // UI相对位置

    private GameObject _uiInstance;   // 生成的UI实例
    private bool _isPickedUp = false; // 是否被拾取

    void Start()
    {
        // 初始化时创建UI
        _uiInstance = Instantiate(uiPrefab, transform.position, Quaternion.identity);
        _uiInstance.transform.SetParent(transform); // 设置为子物体
        _uiInstance.SetActive(false); // 初始隐藏
    }

    // 显示/隐藏UI
    public void SetUIVisible(bool visible)
    {
        if (!_isPickedUp)
            _uiInstance.SetActive(visible);
    }

    // 当被拾取时调用
    public void OnPickup()
    {
        _isPickedUp = true;
        _uiInstance.SetActive(false);
    }

    // 当被丢弃时调用
    public void OnDrop()
    {
        _isPickedUp = false;
    }

    // 每帧更新UI位置和朝向
    void LateUpdate()
    {
        if (_uiInstance.activeSelf)
        {
            // 保持UI在物体上方
            _uiInstance.transform.position =
                transform.position + uiOffset;

            // 始终面向摄像机（2D可省略）
            _uiInstance.transform.rotation =
                Quaternion.LookRotation(Vector3.forward, Vector3.up);
        }
    }
}
