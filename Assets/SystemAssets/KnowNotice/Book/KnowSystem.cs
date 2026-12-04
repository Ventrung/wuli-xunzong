using UnityEngine;
using UnityEngine.SceneManagement;

public class KnowSystem : MonoBehaviour
{
    private static KnowSystem instance;

    // 移除 Inspector 手动配置的标记
    private bool isNormalFlowInstance;

    void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;

        // 根据全局状态设置实例类型
        isNormalFlowInstance = GameFlowManager.IsNormalFlow;

        // 单例冲突逻辑（保留原有优先级）
        if (instance != null && instance != this)
        {
            if (!instance.isNormalFlowInstance && isNormalFlowInstance)
            {
                Destroy(instance.gameObject);
                instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // 新增主菜单场景检测
        if (scene.name == "GameStart")
        {
            // 返回主菜单时，所有实例自毁
            Destroy(gameObject);
        }
        // 原有选关流程实例销毁逻辑
        else if (!isNormalFlowInstance && scene.name == "AnimScene_New")
        {
            Destroy(gameObject);
        }
    }
}