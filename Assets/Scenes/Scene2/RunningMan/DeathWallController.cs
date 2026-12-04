using UnityEngine;

public class DeathWallController : MonoBehaviour
{
    [Header("移动参数")]
    [SerializeField] private float startSpeed = 2f;    // 初始速度
    [SerializeField] private float maxSpeed = 8f;     // 最大速度
    [SerializeField] private float acceleration = 0.1f;// 加速度
    [SerializeField] private float stopDistance = 5f;  // 终点停止距离

    [Header("目标参考")]
    [SerializeField] private Transform finishLine;    // 拖入终点位置

    private StartZoneTrigger trigger;

    private Vector3 _initialPosition; // 初始位置
    private bool _isOriginalActiveState;


    private bool isActive;
    private float currentSpeed;
    private Vector3 originalPos;

    void Start()
    {
        originalPos = transform.position; // 记录初始位置用于重置
        _initialPosition = transform.position;
        _isOriginalActiveState = isActive;
    }

    // 外部调用启动尖刺墙
    public void ActivateWall()
    {
        isActive = true;
        currentSpeed = startSpeed;
    }

    public void ResetToOriginal()
    {
        // 重置位置和状态
        transform.position = _initialPosition;
        isActive = _isOriginalActiveState;
        currentSpeed = 0;

        trigger = GameObject.FindGameObjectWithTag("StartZone").GetComponent<StartZoneTrigger>();

        trigger.GetComponent<BoxCollider2D>().enabled = true;
    }

    void FixedUpdate()
    {
        if (!isActive) return;

        // 动态调整速度
        float distanceToFinish = Vector3.Distance(transform.position, finishLine.position);
        if (distanceToFinish < stopDistance)
        {
            currentSpeed = Mathf.Lerp(currentSpeed, 0, Time.deltaTime * 2);
        }
        else
        {
            currentSpeed = Mathf.Min(currentSpeed + acceleration * Time.deltaTime, maxSpeed);
        }

        // 水平移动（根据你的游戏坐标系调整方向）
        transform.Translate(Vector2.right * currentSpeed * Time.deltaTime);
    }

    // 当玩家通过检查点
    // 在玩家被追上时调用（添加到碰撞检测中） //有伤害代码，直接死亡
    //private void OnTriggerEnter2D(Collider2D other)
    //{
    //    if (other.CompareTag("Player"))
    //    {
    //        // 调用你的黑屏代码（示例）
    //        // ScreenFader.Instance.FadeToBlack(1f);

    //        // 调用游戏结束逻辑（示例）
    //        // GameManager.Instance.GameOver();
    //    }
    //}
}