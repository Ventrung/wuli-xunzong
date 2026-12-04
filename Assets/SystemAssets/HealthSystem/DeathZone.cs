using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathZone : MonoBehaviour
{
    [Header("死亡效果")]
    [SerializeField] private AudioClip deathSound;
    [SerializeField] private ParticleSystem deathEffect;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 仅检测玩家标签
        if (!other.CompareTag("Player")) return;

        // 触发死亡逻辑
        HandlePlayerDeath(other.gameObject);
    }

    private void HandlePlayerDeath(GameObject player)
    {
        // 播放音效
        if (deathSound != null)
            AudioSource.PlayClipAtPoint(deathSound, transform.position);

        // 播放粒子效果
        if (deathEffect != null)
            Instantiate(deathEffect, player.transform.position, Quaternion.identity);

        // 调用玩家死亡处理
        player.GetComponent<HealthSystem>().TakeDamage(player.GetComponent<HealthSystem>().maxHealth);

        player.GetComponent<HealthSystem>().OnDeath.Invoke();
    }
}