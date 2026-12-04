using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("目标声波Tag")]
    public string targetTag = "SoundWave01";

    [Header("门移动参数")]
    public float moveSpeed = 2f;          // 上升速度
    public float targetHeight = 3f;       // 目标高度
    public Transform movingDoor;          // 拖入MovingDoor对象

    public float targetWidth = 0f;        // 目标宽度（沿X轴）

    private Vector3 _originalPosition;
    private bool _isActivated = false;

    void Start()
    {
        _originalPosition = movingDoor.position;
    }

    // 触发检测声波Tag
    void OnTriggerEnter2D(Collider2D other)
    {
        if (!_isActivated && other.CompareTag(targetTag))
        {
            _isActivated = true;
            StartCoroutine(MoveDoorUp());
            StartCoroutine(MoveDoorRight());
        }
    }

    // 新增公共方法
    public void Activate()
    {
        if (!_isActivated)
        {
            _isActivated = true;
            StartCoroutine(MoveDoorUp());
        }
    }

    public void ActivateRight()
    {
        if (!_isActivated)
        {
            _isActivated = true;
            StartCoroutine(MoveDoorRight());
        }
    }


    // 协程实现平滑上升
    System.Collections.IEnumerator MoveDoorUp()
    {
        Vector3 targetPos = _originalPosition + Vector3.up * targetHeight;
        while (Vector3.Distance(movingDoor.position, targetPos) > 0.01f)
        {
            movingDoor.position = Vector3.Lerp(
                movingDoor.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }
        movingDoor.position = targetPos; // 确保精确到达终点
        //Debug.Log("门已完全开启！");
    }

    // 协程实现平滑向右移动
    System.Collections.IEnumerator MoveDoorRight()
    {
        Vector3 targetPos = _originalPosition + Vector3.right * targetWidth;
        while (Vector3.Distance(movingDoor.position, targetPos) > 0.01f)
        {
            movingDoor.position = Vector3.Lerp(
                movingDoor.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }
        movingDoor.position = targetPos; // 确保精确到达终点
        //Debug.Log("门已完全开启！");
    }
}
