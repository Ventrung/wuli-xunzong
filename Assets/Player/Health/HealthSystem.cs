using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class HealthSystem : MonoBehaviour
{
    [Header("生命值")]
    [SerializeField] public int maxHealth = 3;
    [SerializeField] public int currentHealth;
    [SerializeField] Heart heartPrefab;
    [SerializeField] Transform heartsContainer;

    [Header("死亡事件")]
    public UnityEvent OnDeath;

    void Start()
    {
        currentHealth = maxHealth;
        CreateHearts();
    }

    void Update()
    {
        //if (PlayerController.Instance!= null &&!PlayerController.Instance._canControl == false)
        //{ 
        //    heartsContainer.SetActive(false);
        //}

        if (Input.GetKeyDown(KeyCode.Y))
        {
            TakeDamage(1);
        }
        else if (Input.GetKeyDown(KeyCode.U))
        {
            Heal(1);
        }
    }

    void CreateHearts()
    {
        // 清空已有心形
        foreach (Transform child in heartsContainer)
        {
            Destroy(child.gameObject);
        }

        // 创建新心形
        for (int i = 0; i < maxHealth; i++)
        {
            Heart heart = Instantiate(heartPrefab, heartsContainer);
            heart.UpdateHealth(i < currentHealth);
        }
    }

    public void TakeDamage(int damage) => SetHealth(currentHealth - damage);
    public void Heal(int amount) => SetHealth(currentHealth + amount);

    void SetHealth(int newHealth)
    {
        currentHealth = Mathf.Clamp(newHealth, 0, maxHealth);
        UpdateHearts();

        // 新增死亡检测
        if (currentHealth <= 0 && OnDeath != null)
        {
            OnDeath.Invoke();
        }
    }

    void UpdateHearts()
    {
        for (int i = 0; i < heartsContainer.childCount; i++)
        {
            Heart heart = heartsContainer.GetChild(i).GetComponent<Heart>();
            heart.UpdateHealth(i < currentHealth);
        }
    }


}
