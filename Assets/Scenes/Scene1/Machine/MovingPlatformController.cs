using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatformController : MonoBehaviour
{
    [Header("移动参数")]
    public Transform[] waypoints;       // 移动路径点数组
    public float moveSpeed = 3f;        // 移动速度
    public float waitTime = 0.5f;       // 到达后的等待时间

    [Header("调试信息")]
    [SerializeField] private int _currentTarget = 0;
    [SerializeField] private bool _isMoving = false;

    void Start()
    {
        // 确保平台初始位置在第一个路径点
        if (waypoints.Length > 0)
            transform.position = waypoints[0].position;
    }

    //玩家跟随移动平台
    void OnCollisionEnter2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            col.transform.SetParent(transform);
    }

    void OnCollisionExit2D(Collision2D col)
    {
        if (col.gameObject.CompareTag("Player"))
            col.transform.SetParent(null);
    }

    // 外部调用的移动方法
    public void MoveToNextTarget()
    {
        if (!_isMoving)
            StartCoroutine(MoveRoutine());
    }

    private System.Collections.IEnumerator MoveRoutine()
    {
        _isMoving = true;

        // 计算下一个目标点
        _currentTarget = (_currentTarget + 1) % waypoints.Length;
        Vector3 targetPos = waypoints[_currentTarget].position;

        // 移动过程
        while (Vector3.Distance(transform.position, targetPos) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPos,
                moveSpeed * Time.deltaTime
            );
            yield return null;
        }

        // 到达后等待
        yield return new WaitForSeconds(waitTime);
        _isMoving = false;
    }
}
