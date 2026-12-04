using UnityEngine;

public class CharacterController2D : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isMoving = false;

    // 新增：脚步声相关组件
    [Header("脚步声设置")]
    public AudioSource footstepAudioSource;
    public AudioClip[] footstepClips;
    public float footstepVolume = 0.5f;
    public float footstepPitchMin = 0.9f;
    public float footstepPitchMax = 1.1f;
    private float footstepTimer = 0f;
    public float footstepInterval = 0.3f; // 脚步声音频播放间隔

    public static CharacterController2D Instance;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // 新增：初始化音频源
        if (footstepAudioSource == null)
        {
            footstepAudioSource = gameObject.AddComponent<AudioSource>();
            footstepAudioSource.loop = false;
            footstepAudioSource.playOnAwake = false;
        }
    }

    void Update()
    {
        float moveInput = Input.GetAxis("Horizontal");
        Vector2 movement = new Vector2(moveInput * moveSpeed, rb.velocity.y);
        rb.velocity = movement;

        // 检查是否在移动
        if (moveInput != 0)
        {
            isMoving = true;
            // 翻转角色朝向
            if (moveInput > 0)
            {
                transform.localScale = new Vector3(1f, 1f, 1f);
            }
            else
            {
                transform.localScale = new Vector3(-1f, 1f, 1f);
            }

            // 新增：处理脚步声逻辑
            HandleFootsteps();
        }
        else
        {
            isMoving = false;
            footstepTimer = 0f; // 重置计时器
        }

        // 更新动画状态
        animator.SetBool("IsMoving", isMoving);
    }

    // 新增：脚步声处理方法
    private void HandleFootsteps()
    {
        footstepTimer += Time.deltaTime;

        // 每隔一定时间播放一次脚步声
        if (footstepTimer >= footstepInterval)
        {
            footstepTimer = 0f;

            // 随机选择脚步声，避免重复
            if (footstepClips.Length > 0)
            {
                int randomIndex = Random.Range(0, footstepClips.Length);
                footstepAudioSource.clip = footstepClips[randomIndex];

                // 随机音高，增加真实感
                footstepAudioSource.pitch = Random.Range(footstepPitchMin, footstepPitchMax);
                footstepAudioSource.volume = footstepVolume;

                // 播放脚步声
                footstepAudioSource.Play();
            }
        }
    }
}