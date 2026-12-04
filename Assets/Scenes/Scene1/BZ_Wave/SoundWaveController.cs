using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CircleCollider2D))]
public class SoundWaveController : MonoBehaviour
{
    [Header("碰撞体配置")]
    public float baseRadius = 0.5f; // 当Scale为1时的基础半径
    private CircleCollider2D circleCollider;


    void Start()
    {
        circleCollider = GetComponent<CircleCollider2D>();
        circleCollider.isTrigger = true;
        circleCollider.radius = baseRadius * transform.localScale.x; // 初始半径
    }

    void Update()
    {
        // 根据当前缩放更新碰撞体半径
        float currentScale = transform.lossyScale.x; // 使用lossyScale避免父物体缩放影响
        circleCollider.radius = baseRadius * currentScale;
    }
}