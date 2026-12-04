using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    // 组件引用
    private Rigidbody2D rb;
    private Animator anim;
    private DialogueManager dialogueManager;

    [Header("移动参数")]
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float acceleration = 35f;
    [SerializeField] private float deceleration = 40f;
    [SerializeField] private float airControlMultiplier = 0.6f;

    [Header("跳跃参数")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;


    [Header("地面检测")]
    [SerializeField] private Transform groundCheck;
    //[SerializeField] private float sideCheckOffset = 0.2f; // 左右偏移量
    [SerializeField] private LayerMask groundLayer;

    //private bool jumpTriggered = false;

    [Header("动画参数")]
    [SerializeField] float walkThreshold = 0.1f; // 移动判定阈值
    [SerializeField] float animationSmoothTime = 0.1f; // 动画过渡平滑时间


    [Header("输入缓冲")]
    [SerializeField] private float jumpBufferTime = 0.2f;
    private float jumpBufferCounter;

    [Header("拾取配置")]
    public float pickupRadius = 1f;       // 拾取检测半径
    public Transform itemAnchor;          // 拖入头顶挂点
    public LayerMask itemLayer;           // 道具所在层级
    private GameObject _currentItem;      // 当前持有的道具
    private bool _isCarrying = false;     // 是否持有道具

    [Header("脚步声配置")]
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] private AudioClip[] footstepClips;
    [SerializeField] private float footstepInterval = 0.2f;
    private float footstepTimer;

    // 状态参数
    private bool isGrounded;
    private bool wasGrounded;
    //private bool isJumping;
    private float moveInput;
    private bool facingRight = true;

    public static PlayerController Instance;

    [SerializeField] public bool _canControl = true;

    public void SetControl(bool enable)
    {
        _canControl = enable;
        // 强制停止物理运动
        if (!enable)
        {
            // 添加空值检查
            if (anim != null)
            {
                anim.SetBool("isWalk", false);
                anim.Play("Player_Idle");
            }

            if (rb != null)
            {
                moveInput = 0;
                jumpBufferCounter = 0;
                rb.velocity = Vector2.zero;
            }
        }
        else
        {
            // 恢复时重置物理状态
            if (rb != null) rb.velocity = Vector2.zero;
        }
        Debug.Log($"玩家控制状态: {enable}");
    }

    void Start() 
    {
        //gameObject.layer = LayerMask.NameToLayer("Amplifiers");

    }

    void Awake()
    {
        // 单例冲突时，新玩家替代旧实例
        if (Instance != null)
        {
            Destroy(Instance.gameObject);
        }
        Instance = this;
        //DontDestroyOnLoad(gameObject);

        footstepAudio = GetComponent<AudioSource>();
        if (footstepAudio == null)
            footstepAudio = gameObject.AddComponent<AudioSource>();

        dialogueManager = DialogueManager.Instance;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    void Update()
    {
        if (DialogueManager.Instance.IsDialogueActive) return;

        if (!_canControl)
        {
            // 禁用所有输入处理
            moveInput = 0;
            jumpBufferCounter = 0;
            return;
        }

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

        GetInput();
        HandleJumpBuffer();
        UpdateAnimations();
        HandleJumpAnim();
        CheckGround();
    }

    void FixedUpdate()
    {
        //if (!_canControl)
        //{
        //    // 强制保持静止状态
        //    rb.velocity = Vector2.zero;
        //    return;
        //}

        CheckGround();
        HandleMovement();
        HandleJumpPhysics();
    }

    private void CheckGround()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.2f,groundLayer);

        if (isGrounded && rb.velocity.y <= 0)
        {
            anim.SetBool("isGrounded", isGrounded);
        }
    }

    private void GetInput()
    {
        // 使用GetAxisRaw获取即时输入响应
        moveInput = Input.GetAxisRaw("Horizontal");

        // 跳跃输入缓冲
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime; 
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }
    }

    private void HandleJumpAnim()
    {
        // 按下跳跃键时触发
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            anim.SetTrigger("jump");
            anim.ResetTrigger("Land"); // 重置落地触发器
        }

        // 添加下落状态强制检测
        if (!isGrounded && rb.velocity.y < 0)
        {
            anim.Play("Player_jumping");
        }

        // 落地检测
        if (!wasGrounded && isGrounded)
        {
            anim.SetTrigger("Land");
        }
        wasGrounded = isGrounded;

    }


    private void HandleMovement()
    {
        float targetSpeed = moveInput * maxSpeed;
        float speedDifference = targetSpeed - rb.velocity.x;
        float accelerationRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;

        // 空中控制衰减
        if (!isGrounded)
        {
            accelerationRate *= airControlMultiplier;
        }

        float movement = speedDifference * accelerationRate;
        rb.AddForce(Vector2.right * movement);

        // 转向控制
        if ((moveInput > 0 && !facingRight) || (moveInput < 0 && facingRight))
        {
            Flip();
        }
    }


    private void HandleJumpPhysics()
    {
        // 跳跃手感优化
        if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.deltaTime;
        }
        else if (rb.velocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.deltaTime;
        }
    }

    private void HandleJumpBuffer()
    {
        if (jumpBufferCounter > 0 && isGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
            //isJumping = true;
            jumpBufferCounter = 0;
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void UpdateAnimations()
    {
        if (anim == null) return;

        // 检测是否在移动（考虑地面和空中状态）
        bool isWalking = Mathf.Abs(rb.velocity.x) > 0.1f && isGrounded;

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

        anim.SetBool("isWalk", isWalking);

    }

    private void PlayRandomFootstep()
    {
        if (footstepClips.Length == 0) return;
        int index = Random.Range(0, footstepClips.Length);
        footstepAudio.PlayOneShot(footstepClips[index]);
    }

    private void HandleAnimations()
    {
        // 精确移动状态检测
        bool isActuallyMoving = Mathf.Abs(moveInput) > 0.1f;
        bool isSliding = Mathf.Abs(rb.velocity.x) > walkThreshold && !isGrounded;

        // 优先级系统：落地状态 > 移动状态
        anim.SetBool("isWalk", isGrounded && isActuallyMoving);

        // 添加动画混合平滑
        anim.SetFloat("moveSpeed", Mathf.Abs(rb.velocity.x),
            animationSmoothTime, Time.deltaTime);
    }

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
        if (facingRight)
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
    public void SetDialogueFreeze(bool isFrozen)
    {
        if (isFrozen)
        {
            anim.SetBool("isWalk", false);
            rb.velocity = Vector2.zero; // 立即停止物理移动
            anim.Play("Player_Idle");      // 强制播放Idle动画
            this.enabled = false;      // 禁用整个控制脚本
        }
        else
        {
            this.enabled = true;       // 恢复控制
        }
    }
}