using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Trampoline : MonoBehaviour
{
    [SerializeField] private float bounceForce = 15f; // 弹力大小
    [SerializeField] private Animator animator;        // 动画控制器

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 检测碰撞对象是否为玩家
        if (collision.gameObject.CompareTag("Player"))
        {
            Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                // 施加垂直弹力
                rb.velocity = new Vector2(rb.velocity.x, bounceForce);

                // 播放动画（如果有动画）
                if (animator != null)
                    animator.SetTrigger("jump");

                // 播放音效（可选）
                // GetComponent<AudioSource>().Play();
            }
        }
    }
}