using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController_02 : MonoBehaviour
{
    // 核心参数
    [Header("移动参数")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float acceleration = 35f;
    [SerializeField] private float airControlMultiplier = 0.6f;

    [Header("跳跃参数")]
    [SerializeField] private float jumpForce = 12f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    [SerializeField] private float jumpBufferTime = 0.2f;


    //[Header("方向控制")]
    //[SerializeField] private bool invertMoveWhenFlipped = true;

    [Header("重力系统")]
    [SerializeField] private Transform visuals;          // 角色视觉部分
    [SerializeField] private Transform groundChecker;    // 地面检测点
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float gravitySwitchCooldown = 0.5f;

    [Header("拾取配置")]
    public float pickupRadius = 1f;       // 拾取检测半径
    public Transform itemAnchor;          // 拖入头顶挂点
    public LayerMask itemLayer;           // 道具所在层级
    private GameObject _currentItem;      // 当前持有的道具
    private bool _isCarrying = false;     // 是否持有道具

    // 组件引用
    private Rigidbody2D rb;
    private Animator anim;
    private DialogueManager dialogueManager;

    [Header("地面检测")]
    [SerializeField] private Transform groundCheckPivot; // 用于位置翻转的空物体
    [SerializeField] private float groundCheckDistance = 0.2f;
    private bool isGrounded;
    private Vector2 originalGroundCheckPos;

    [Header("脚步声配置")]
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float footstepInterval = 0.2f;
    private float footstepTimer;

    // 状态参数
    private bool isFacingRight = true;
    public bool isGravityFlipped;
    private float jumpBufferCounter;
    private float lastGravitySwitch;
    private float originalGravityScale;

    [SerializeField] private DeathWallController deathWall;


    // 外部系统接口
    public UnityEvent OnGravityFlipped; // 重力翻转事件
    //public bool IsControllable { get; private set; } = true;

    public static PlayerController_02 Instance;

    [SerializeField] public bool _canControl = true;

    void Awake()
    {
        // 单例冲突时，新玩家替代旧实例
        if (Instance != null)
        {
            Destroy(Instance.gameObject);
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);

        // 记录初始位置
        originalGroundCheckPos = groundCheckPivot.localPosition;

        footstepAudio = GetComponent<AudioSource>();
        if (footstepAudio == null)
            footstepAudio = gameObject.AddComponent<AudioSource>();

        dialogueManager = DialogueManager.Instance;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        originalGravityScale = rb.gravityScale;
    }

    void Update()
    {
        if (!_canControl) return;

        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (!_isCarrying)
            {
                TryPickupItem();
            }
            else
            {
                DropItem();
            }
        }

        if (DialogueManager.Instance.IsDialogueActive)
        {
            return;
        }

        HandleJumpInput();
        HandleGravityFlipInput();
    }

    void FixedUpdate()
    {
        CheckGrounded();
        HandleMovement();
        ApplyJumpPhysics();
    }

    #region 核心控制系统
    private void HandleMovement()
    {
        float inputX = Input.GetAxisRaw("Horizontal");

        // 核心修改：根据重力方向转换移动坐标系
        Vector2 moveDirection = isGravityFlipped ?
            transform.right * -inputX :  // 倒立时使用局部右方向的反方向
            transform.right * inputX;    // 正常时使用局部右方向

        float targetSpeed = moveDirection.x * moveSpeed;
        float speedDifference = targetSpeed - rb.velocity.x;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : acceleration * 0.5f;

        if (!isGrounded) accelRate *= airControlMultiplier;

        rb.AddForce(Vector2.right * speedDifference * accelRate);

        // 更新转向逻辑（基于处理后的输入）
        if (Mathf.Abs(inputX) > 0.1f)
        {
            bool wantRight = inputX > 0;
            bool actualRight = visuals.localScale.x > 0;

            // 倒立时反转转向判断
            if (isGravityFlipped) wantRight = !wantRight;

            if (wantRight != actualRight)
            {
                FlipVisuals();
            }
        }
    }

    private void HandleJumpInput()
    {
        // 跳跃输入缓冲
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // 执行跳跃
        if (jumpBufferCounter > 0 && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce * (isGravityFlipped ? -1 : 1));
            jumpBufferCounter = 0;
            anim.SetTrigger("Jump");
        }
    }

    private void ApplyJumpPhysics()
    {
        float gravityDirection = isGravityFlipped ? -1 : 1;
        float velocityY = rb.velocity.y * gravityDirection;

        if (velocityY < 0) // 下落
        {
            rb.velocity += Vector2.up * gravityDirection * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (velocityY > 0 && !Input.GetButton("Jump")) // 短按跳跃
        {
            rb.velocity += Vector2.up * gravityDirection * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }



    #endregion

    #region 重力翻转系统
    private void HandleGravityFlipInput()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            if (Time.time > lastGravitySwitch + gravitySwitchCooldown)
            {
                FlipGravity();
            }
        }
    }

    public void FlipGravity()
    {
        isGravityFlipped = !isGravityFlipped;
        lastGravitySwitch = Time.time;

        // 物理参数调整
        rb.gravityScale *= -1;
        rb.velocity = new Vector2(rb.velocity.x, -rb.velocity.y);


        // 视觉翻转
        visuals.Rotate(0, 0, 180);
        UpdateGroundCheckPosition();

        // 翻转碰撞体（如果有胶囊碰撞体需要调整方向）
        if (TryGetComponent<CapsuleCollider2D>(out var col))
        {
            // 保持垂直方向，仅调整偏移量
            col.offset = new Vector2(
                col.offset.x,
                isGravityFlipped ? -Mathf.Abs(col.offset.y) : Mathf.Abs(col.offset.y)
            );
        }

        if (!isGrounded)
        {
            // 如果翻转时在空中，立即切换下落动画
            anim.SetBool("IsFalling", true);
            anim.Play("Player_jumping");
        }
        else
        {
            // 如果在地面，触发过渡动画
            anim.SetTrigger("OnFlip");
        }

        // 触发事件
        OnGravityFlipped?.Invoke();
    }

    private void FlipVisuals()
    {
        // 只翻转视觉部分，保持物理碰撞体方向
        Vector3 newScale = visuals.localScale;
        newScale.x *= -1;
        visuals.localScale = newScale;
    }

    #endregion

    #region 辅助系统
    private void UpdateGroundCheckPosition()
    {
        // 根据重力方向调整检测点位置
        groundCheckPivot.localPosition = isGravityFlipped ?
            new Vector2(originalGroundCheckPos.x, -originalGroundCheckPos.y) :
            originalGroundCheckPos;
    }

    private void CheckGrounded()
    {
        Vector2 checkDirection = isGravityFlipped ? Vector2.up : Vector2.down;
        RaycastHit2D hit = Physics2D.Raycast(
            groundCheckPivot.position,
            checkDirection,
            groundCheckDistance,
            groundLayer
        );

        isGrounded = hit.collider != null;
        anim.SetBool("IsGrounded", isGrounded);

        // 可视化调试
        Debug.DrawRay(groundCheckPivot.position, checkDirection * groundCheckDistance,
                     isGrounded ? Color.green : Color.red);
    }

    private void FlipCharacter()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    public void SetControl(bool enable)
    {
        _canControl = enable;
        // 强制停止物理运动
        if (enable == false)
        {
            // 添加空值检查
            if (anim != null)
            {
                anim.SetBool("IsMoving", false);
                anim.Play("Player_Idle");
            }

            if (rb != null) rb.velocity = Vector2.zero;

            this.enabled = false;      // 禁用整个控制脚本
        }
        else
        {
            this.enabled = true;       // 恢复控制
        }
        Debug.Log($"玩家控制状态: {enable}");
    }
    #endregion

    #region 动画系统
    private void LateUpdate()
    {
        UpdateAnimations();
    }

    private void UpdateAnimations()
    {
        // 移动动画
        bool isMoving = Mathf.Abs(rb.velocity.x) > 0.1f;
        anim.SetBool("IsMoving", isMoving);

        // 跳跃/下落状态
        float verticalSpeed = rb.velocity.y * (isGravityFlipped ? -1 : 1);
        anim.SetFloat("VerticalSpeed", verticalSpeed);

        // 重力翻转动画状态控制
        UpdateFallAnimation();

        if (isGrounded && Mathf.Abs(rb.velocity.x) > 0.1f)
        {
            footstepTimer += Time.deltaTime;
            if (footstepTimer >= footstepInterval)
            {
                PlayRandomFootstep();
                footstepTimer = 0;
            }
        }
        else
        {
            footstepTimer = 0; // 重置计时器
        }
    }

    private void PlayRandomFootstep()
    {
        if (footstepClips.Length == 0) return;
        int index = Random.Range(0, footstepClips.Length);
        footstepAudio.PlayOneShot(footstepClips[index]);
    }

    private void UpdateFallAnimation()
    {
        // 当不在地面且在下落时触发Fall动画
        if (!isGrounded)
        {
            float fallThreshold = 0.1f;
            bool isFalling = (isGravityFlipped && rb.velocity.y > fallThreshold) ||
                            (!isGravityFlipped && rb.velocity.y < -fallThreshold);

            anim.SetBool("IsFalling", isFalling);
        }
        else
        {
            anim.SetBool("IsFalling", false);
        }
    }

    #endregion

    #region 调试工具
    private void OnDrawGizmos()
    {
        if (groundChecker == null) return;

        Gizmos.color = Color.red;
        Vector2 direction = isGravityFlipped ? Vector2.up : Vector2.down;
        Gizmos.DrawLine(groundChecker.position, groundChecker.position + (Vector3)direction * 0.2f);
    }
    #endregion

    #region 拾取系统
    // 尝试拾取道具
    void TryPickupItem()
    {
        Collider2D[] hitItems = Physics2D.OverlapCircleAll(
            transform.position,
            pickupRadius,
            itemLayer
        );

        if (hitItems.Length > 0)
        {
            // 选取第一个检测到的道具
            _currentItem = hitItems[0].gameObject;
            PickupItem();
        }
    }

    // 拾取逻辑
    void PickupItem()
    {
        _isCarrying = true;

        // 禁用物理组件
        _currentItem.GetComponent<Rigidbody2D>().simulated = false;
        _currentItem.GetComponent<Collider2D>().enabled = false;

        // 设置父子关系
        _currentItem.transform.SetParent(itemAnchor);
        _currentItem.transform.localPosition = Vector3.zero; // 对齐到挂点中心
        _currentItem.transform.localRotation = Quaternion.identity;
    }

    // 丢弃逻辑
    void DropItem()
    {
        _isCarrying = false;

        // 解除父子关系
        _currentItem.transform.SetParent(null);

        // 计算丢弃位置（角色面朝方向）
        if (isFacingRight)
        {
            _currentItem.transform.position = itemAnchor.position + Vector3.right * 1f;
        }
        else
        {
            _currentItem.transform.position = itemAnchor.position - Vector3.right * 1f;
        }
        /*Vector3 dropPos = transform.position + transform.right * 1f;*/
        //_currentItem.transform.position = dropPos;

        // 启用物理组件
        _currentItem.GetComponent<Rigidbody2D>().simulated = true;
        _currentItem.GetComponent<Collider2D>().enabled = true;

        _currentItem = null;
    }
    #endregion

    #region 对话系统
    public void SetDialogueFreeze(bool isFrozen)
    {
        if (isFrozen)
        {
            anim.SetBool("IsMoving", false);
            rb.velocity = Vector2.zero; // 立即停止物理移动
            anim.Play("Player_Idle");      // 强制播放Idle动画
            this.enabled = false;      // 禁用整个控制脚本
        }
        else
        {
            this.enabled = true;       // 恢复控制
        }
    }
    #endregion
}