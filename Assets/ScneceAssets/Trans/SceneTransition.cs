using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(Collider2D))] // 确保附加碰撞体
public class SceneTransition : MonoBehaviour
{
    [Tooltip("输入目标场景的名称（确保在Build Settings中）")]
    public string targetSceneName;

    private void Start()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if(PlayerController.Instance != null)
            {
                // 禁用玩家控制
                other.GetComponent<PlayerController>().enabled = false;
            }

            if (PlayerController_02.Instance != null)
            {
                // 禁用玩家控制
                other.GetComponent<PlayerController_02>().enabled = false;
            }

            if (CharacterController2D.Instance != null)
            {
                // 禁用玩家控制
                other.GetComponent<CharacterController2D>().enabled = false;
            }

            LoadTargetScene();
        }
    }

    public void LoadTargetScene()
    {
        if (!string.IsNullOrEmpty(targetSceneName))
        {
            // 调用过渡效果
            SceneLoader.Instance.LoadScene(targetSceneName);
        }
        else
        {
            Debug.LogError("目标场景名称未设置！", this);
        }
    }
}
