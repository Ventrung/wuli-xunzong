using System.Collections;
using System.Collections.Generic;
// TrapDamage.cs
using UnityEngine;

public class TrapDamage : MonoBehaviour
{
    [SerializeField] int damageAmount = 1;
    [SerializeField] float damageCooldown = 1f; // ∑¿÷π¡¨–¯…À∫¶

    bool canDamage = true;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (canDamage && other.CompareTag("Player"))
        {
            HealthSystem health = other.GetComponent<HealthSystem>();
            if (health != null)
            {
                health.TakeDamage(damageAmount);
                StartCoroutine(DamageCooldown());
            }
        }
    }

    System.Collections.IEnumerator DamageCooldown()
    {
        canDamage = false;
        yield return new WaitForSeconds(damageCooldown);
        canDamage = true;
    }
}
