using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(BoxCollider2D))]
public class MagneticBoxInverted : MonoBehaviour
{
    [Header("物理参数")]
    //[SerializeField] private float pushFriction = 0.8f;
    //[SerializeField] private float staticFriction = 1.2f;
    [SerializeField] private float gravityScale = 3f;

    [Header("视觉效果")]
    [SerializeField] private Transform visualPart;

    [Header("防卡死设置")]
    [SerializeField] private float angularDrag = 5f;
    [SerializeField] private float linearDrag = 0.5f;
    [SerializeField] private float friction = 0.3f;

    private Rigidbody2D _rb;
    private PhysicsMaterial2D _physicsMat;
    private bool _isGravityFlipped;
    private Vector2 _currentGravity;

    void Start()
    {
        InitializeComponents();
        PlayerController_02.Instance.OnGravityFlipped.AddListener(UpdateGravity);
        UpdateGravity(); // 初始调用确保方向正确
    }

    void InitializeComponents()
    {
        _rb = GetComponent<Rigidbody2D>();
        _physicsMat = new PhysicsMaterial2D();
        GetComponent<Collider2D>().sharedMaterial = _physicsMat;

        _rb.angularDrag = angularDrag;
        _rb.drag = linearDrag;

        var col = GetComponent<Collider2D>();
        col.sharedMaterial.friction = friction;
        col.sharedMaterial.bounciness = 0.1f;
    }

    private void UpdateGravity()
    {
        // 强制反转玩家重力方向
        bool playerFlipped = !PlayerController_02.Instance.isGravityFlipped;

        _isGravityFlipped = playerFlipped;
        _currentGravity = Physics2D.gravity * (playerFlipped ? -1 : 1) * gravityScale;

        // 更新视觉方向
        visualPart.rotation = Quaternion.Euler(0, 0, playerFlipped ? 180 : 0);

        // 调整碰撞体方向
        if (TryGetComponent<CapsuleCollider2D>(out var col))
        {
            col.direction = _isGravityFlipped ?
                CapsuleDirection2D.Horizontal :
                CapsuleDirection2D.Vertical;
        }
    }

    private void FixedUpdate()
    {
        if (!CheckGrounded())
        {
            _rb.AddForce(_currentGravity);
        }
    }

    private bool CheckGrounded()
    {
        Vector2 checkDir = _isGravityFlipped ? Vector2.down : Vector2.up; // 反转检测方向
        return Physics2D.Raycast(transform.position, checkDir, 0.2f, LayerMask.GetMask("Ground"));
    }

    private void OnCollisionStay2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // 反转推动方向计算
            float inputX = Input.GetAxisRaw("Horizontal");
            Vector2 moveDirection = _isGravityFlipped ?
                transform.right * inputX :  // 反转时保持正常方向
                transform.right * -inputX; // 正常时反转方向

            Vector2 pushDirection = moveDirection.normalized;
            _rb.AddForce(pushDirection * 10f, ForceMode2D.Force);

            if (_rb.velocity.magnitude > 2f)
            {
                _rb.velocity = _rb.velocity.normalized * 2f;
            }
        }
    }

    void OnDestroy()
    {
        PlayerController_02.Instance.OnGravityFlipped.RemoveListener(UpdateGravity);
    }
}