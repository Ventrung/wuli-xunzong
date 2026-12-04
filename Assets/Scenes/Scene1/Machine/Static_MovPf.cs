using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Static_MovPf : MonoBehaviour
{
    public enum StartDirection { Left, Right, Up, Down }
    public StartDirection startDirection = StartDirection.Right;
    public float moveDistance = 3f;
    public float speed = 2f;
    public float waitTime = 2f;  // 新增停留时间参数

    private Vector3 startPos;
    private Vector3 endPos;
    private bool isMovingForward = true;
    private bool isWaiting = false;
    private float waitTimer;

    void Start()
    {
        startPos = transform.position;

        // 根据初始方向计算终点位置
        Vector3 direction = GetDirectionVector(startDirection);
        endPos = startPos + direction * moveDistance;
    }

    void Update()
    {
        if (isWaiting)
        {
            // 停留计时
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTime)
            {
                isWaiting = false;
                waitTimer = 0f;
                isMovingForward = !isMovingForward; // 切换方向
            }
            return;
        }

        // 计算当前目标位置
        Vector3 targetPosition = isMovingForward ? endPos : startPos;

        // 向目标位置移动
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        // 到达目标位置时触发等待
        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            isWaiting = true;
        }
    }

    // 将枚举方向转换为向量
    private Vector3 GetDirectionVector(StartDirection dir)
    {
        switch (dir)
        {
            case StartDirection.Left: return Vector3.left;
            case StartDirection.Right: return Vector3.right;
            case StartDirection.Up: return Vector3.up;
            case StartDirection.Down: return Vector3.down;
            default: return Vector3.right;
        }
    }

    // 玩家跟随逻辑（保持不变）
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}
