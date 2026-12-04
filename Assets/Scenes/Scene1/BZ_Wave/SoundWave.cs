using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundWave : MonoBehaviour
{
    public Animator animator;
    public CircleCollider2D circleCollider;

    // 动画的总帧数
    public int totalFrames = 30;
    // 碰撞体的初始半径
    public float initialRadius = 0.1f;
    // 碰撞体的最大半径
    public float maxRadius = 5f;

    private int currentFrame = 0;

    // 原有字段保持不变...
    [Header("碰撞检测")]
    public string mechanismTag = "Mechanism"; // 通用机关标签

    private List<GameObject> _targetMechanisms;

    void Start()
    {
        // 初始化碰撞体半径
        circleCollider.radius = initialRadius;
    }

    void Update()
    {
        // 获取当前动画帧
        currentFrame = (int)(animator.GetCurrentAnimatorStateInfo(0).normalizedTime * totalFrames);

        // 根据当前帧计算碰撞体半径
        float radius = Mathf.Lerp(initialRadius, maxRadius, (float)currentFrame / totalFrames);
        circleCollider.radius = radius;

        // 检查动画是否播放完毕
        if (animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f)
        {
            // 动画播放完毕，销毁对象
            Destroy(gameObject);
        }
    }

    // 新增：接收目标机关
    public void SetTargetMechanisms(List<GameObject> mechanisms)
    {
        _targetMechanisms = mechanisms;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // 优先触发指定机关
        if (_targetMechanisms != null && _targetMechanisms.Contains(other.gameObject))
        {
            other.SendMessage("Activate", SendMessageOptions.DontRequireReceiver);
        }
        // 备用：触发标签匹配的机关
        /*else if (other.CompareTag(mechanismTag))
        {
            other.SendMessage("Activate", SendMessageOptions.DontRequireReceiver);
        }*/
    }
}
