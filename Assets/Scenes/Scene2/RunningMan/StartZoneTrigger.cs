using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartZoneTrigger : MonoBehaviour
{
    [Header("参考对象")]
    [SerializeField] private DeathWallController deathWall;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            deathWall.ActivateWall();

            // 调用你的提示显示方法（示例）
            // HUD.ShowWarning(warningText, displayTime);

            // 可选：触发紧张音乐
            // AudioManager.PlayBGM("ChaseTheme");

            // 禁用触发器防止重复触发
            GetComponent<Collider2D>().enabled = false;
        }
    }
}
