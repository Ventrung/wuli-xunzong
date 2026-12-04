using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPotion : MonoBehaviour
{
    [SerializeField] int healAmount = 1; // 不同药水设置不同数值
    [SerializeField] AudioClip pickupSound;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            HealthSystem health = other.GetComponent<HealthSystem>();
            if (health != null && health.currentHealth < health.maxHealth)
            {
                health.Heal(healAmount);
                PlayPickupEffect();
                Destroy(gameObject);
            }
        }
    }

    void PlayPickupEffect()
    {
        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        // 可以添加粒子效果
    }
}
