using UnityEngine;
using System.Collections;

public class TimedDoorRLController : MonoBehaviour
{
    [Header("目标声波Tag")]
    public string targetTag = "SoundWave05";

    [Header("移动参数")]
    public float moveSpeed = 2f;          // 门移动速度
    public float targetWidth = 3f;       // 目标宽度
    public float openDuration = 5f;       // 每次触发后保持开启的时长

    [Header("组件绑定")]
    public Transform movingDoor;          // 拖入MovingDoor对象

    private Vector3 _originalPosition;
    private float _closeTime;             // 计划关闭的时间戳
    private bool _isMoving;               // 是否正在移动
    private Coroutine _currentAction;     // 当前动作协程

    void Start()
    {
        _originalPosition = movingDoor.position;
        _closeTime = -1f;
    }

    // 触发检测声波Tag
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag(targetTag))
        {
            RefreshDoorTimer();
        }
    }

    public void ActivateDoor() { RefreshDoorTimer(); }

    // 刷新关闭时间并控制门状态
    void RefreshDoorTimer()
    {
        // 延长关闭时间（当前时间 + 保持时间）
        _closeTime = Time.time + openDuration;

        // 如果门未完全开启则立即开门
        if (!IsDoorFullyOpen() && !_isMoving)
        {
            if (_currentAction != null)
                StopCoroutine(_currentAction);
            _currentAction = StartCoroutine(DoorAction(true));
        }
    }

    void Update()
    {
        // 自动关闭检测
        if (Time.time > _closeTime && !_isMoving && IsDoorFullyOpen())
        {
            _currentAction = StartCoroutine(DoorAction(false));
        }
    }

    // 通用门运动协程
    IEnumerator DoorAction(bool isOpening)
    {
        _isMoving = true;
        Vector3 targetPos = isOpening ?
            _originalPosition + Vector3.left * targetWidth :
            _originalPosition;

        while (Vector3.Distance(movingDoor.position, targetPos) > 0.01f)
        {
            movingDoor.position = Vector3.Lerp(
                movingDoor.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }
        movingDoor.position = targetPos;
        _isMoving = false;
    }

    // 判断门是否完全开启
    bool IsDoorFullyOpen()
    {
        return Vector3.Distance(movingDoor.position,
            _originalPosition + Vector3.left * targetWidth) < 0.1f;
    }
}
