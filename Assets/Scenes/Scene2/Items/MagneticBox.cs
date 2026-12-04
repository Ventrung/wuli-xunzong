using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class MagneticBox : MonoBehaviour
{
    [Header("物理参数")]
    [SerializeField] private float pushFriction = 0.8f;    // 推动时的摩擦系数
    [SerializeField] private float staticFriction = 1.2f; // 静止时的摩擦系数
    [SerializeField] private float gravityScale = 3f;     // 重力缩放系数

    [Header("视觉效果")]
    [SerializeField] private Transform visualPart;        // 视觉部分
    //[SerializeField] private ParticleSystem flipEffect;   // 翻转特效

    [Header("防卡死设置")]
    [SerializeField] private float angularDrag = 5f;      // 增加旋转阻力
    [SerializeField] private float linearDrag = 0.5f;     // 增加移动阻力
    [SerializeField] private float friction = 0.3f;       // 降低摩擦力

    private Rigidbody2D _rb;
    private PhysicsMaterial2D _physicsMat;
    private bool _isGravityFlipped;
    private Vector2 _currentGravity;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _physicsMat = new PhysicsMaterial2D();
        GetComponent<Collider2D>().sharedMaterial = _physicsMat;

        // 初始获取玩家重力方向
        PlayerController_02.Instance.OnGravityFlipped.AddListener(UpdateGravity);
        UpdateGravity();

        GetComponent<Rigidbody2D>().angularDrag = angularDrag;
        GetComponent<Rigidbody2D>().drag = linearDrag;

        // 修改物理材质
        var col = GetComponent<Collider2D>();
        col.sharedMaterial.friction = friction;
        col.sharedMaterial.bounciness = 0.1f; // 降低弹性
    }
 
    void Update()
    {
        
    }

    private void UpdateGravity()
    {
        // 获取玩家当前重力方向
        bool playerFlipped = PlayerController_02.Instance.isGravityFlipped;

        // 反转自身重力
        _isGravityFlipped = playerFlipped;
        _currentGravity = Physics2D.gravity * (playerFlipped ? -1 : 1) * gravityScale;

        // 更新物理材质
        _physicsMat.friction = _rb.velocity.magnitude > 0.1f ? pushFriction : staticFriction;

        // 视觉旋转
        visualPart.Rotate(0, 0, 180);

        // 调整碰撞体方向（胶囊碰撞体示例）
        if (TryGetComponent<CapsuleCollider2D>(out var col))
        {
            col.direction = _isGravityFlipped ?
                CapsuleDirection2D.Horizontal :
                CapsuleDirection2D.Vertical;
        }
    }

    private void FixedUpdate()
    {
        // 只在空中施加重力
        if (!CheckGrounded())
        {
            _rb.AddForce(_currentGravity);
        }
    }

    private bool CheckGrounded()
    {
        Vector2 checkDir = _isGravityFlipped ? Vector2.up : Vector2.down;
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            checkDir,
            0.2f,
            LayerMask.GetMask("Ground")
        );

        return hit.collider != null;
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        // 检测玩家推动
        if (other.gameObject.CompareTag("Player"))
        {
            float inputX = Input.GetAxisRaw("Horizontal");
            Vector2 moveDirection = PlayerController_02.Instance.isGravityFlipped ?
            transform.right * -inputX :  // 倒立时使用局部右方向的反方向
            transform.right * inputX;    // 正常时使用局部右方向

            // 获取玩家输入方向
            float playerInput = moveDirection.x;

            // 计算推动力方向（考虑重力翻转）
            Vector2 pushDirection = _isGravityFlipped ?
                visualPart.right * -playerInput :
                visualPart.right * playerInput;

            // 施加渐变推力
            _rb.AddForce(pushDirection * 10f, ForceMode2D.Force);

            // 限制最大速度
            if (_rb.velocity.magnitude > 2f)
            {
                _rb.velocity = _rb.velocity.normalized * 2f;
            }
        }
    }
}
