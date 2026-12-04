using UnityEngine;

public class SoundVolumeController : MonoBehaviour
{
    [Header("范围参数")]
    public float innerRadius = 2f;    // 内半径：区域内音量最大
    public float outerRadius = 5f;    // 外半径：超过后无声

    private AudioSource audioSource;
    private Transform playerTransform; // 自动绑定的玩家Transform

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.Play();

        // 自动查找带有 "Player" 标签的对象
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogError("未找到带有 'Player' 标签的对象！请检查场景中的玩家是否设置了正确标签。");
            enabled = false; // 禁用脚本
        }
    }

    void Update()
    {
        if (playerTransform == null) return; // 确保玩家对象存在

        // 计算2D平面上的距离（忽略Z轴）
        Vector2 soundPos = transform.position;
        Vector2 playerPos = playerTransform.position;
        float distance = Vector2.Distance(soundPos, playerPos);

        // 计算音量
        if (distance <= innerRadius)
        {
            audioSource.volume = 1f;
        }
        else if (distance >= outerRadius)
        {
            audioSource.volume = 0f;
        }
        else
        {
            // 线性过渡区域
            float t = (distance - innerRadius) / (outerRadius - innerRadius);
            audioSource.volume = Mathf.Lerp(1f, 0f, t);
        }
    }

    // 可视化范围（仅在编辑器生效）
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, innerRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, outerRadius);
    }
}