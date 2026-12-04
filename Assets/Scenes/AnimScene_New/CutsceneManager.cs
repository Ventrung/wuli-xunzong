using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CutsceneManager : MonoBehaviour
{
    [System.Serializable]
    public class CutsceneStep
    {
        public AnimationClip animationClip; // 动画片段
        public string dialogueText;        // 对话内容
        public float duration;             // 动画持续时间（若无需手动控制）

        [Header("表情包设置")]
        public bool showEmojiPopup;       // 是否显示表情包
        public Sprite emojiSprite;        // 表情包图片
        public float emojiDuration = 1f;  // 表情显示时间
        public Vector2 emojiPosition;     // 屏幕坐标偏移（0,0为中心）
        public EmojiAnimationType emojiAnimation = EmojiAnimationType.ScaleBounce; // 动画类型

        [Header("打字机设置")]
        public bool useTypewriter = true;          // 是否启用打字机
        [Tooltip("是否覆盖全局打字速度设置")]
        public bool overrideGlobalTextSpeed = false;
        public float textSpeed = 0.05f;            // 字符显示间隔（仅当overrideGlobalTextSpeed为true时生效）

        [Header("黑场过渡设置")]
        [Tooltip("是否在该步骤结束后添加黑场过渡")]
        public bool enableBlackTransition;
        [Tooltip("是否覆盖全局黑场过渡时间")]
        public bool overrideGlobalTransitionTime = false;
        public float transitionTime = 0.5f;        // 黑场过渡时间（仅当overrideGlobalTransitionTime为true时生效）

        [Tooltip("是否覆盖全局黑屏持续时间")]
        public bool overrideGlobalBlackDuration = false;
        public float blackDuration = 1.0f;         // 黑屏持续时间（仅当overrideGlobalBlackDuration为true时生效）
    }

    public List<CutsceneStep> steps = new List<CutsceneStep>();
    public Image animationDisplay;         // 动画显示的Image/RawImage
    public TextMeshProUGUI dialogueText;   // 对话文本
    public GameObject playerObject;        // 玩家控制对象
    public GameObject background;          // 静态背景

    [Header("黑场过渡全局设置")]
    public Image blackScreen; // 绑定到BlackScreen的Image组件
    [SerializeField] private float globalBlackTransitionDuration = 0.5f; // 全局黑场淡入淡出时间
    [SerializeField] private float globalBlackDuration = 1.0f;           // 全局黑屏持续时间

    [Header("打字机全局设置")]
    [SerializeField] private float globalTextSpeed = 0.05f; // 全局打字速度
    [SerializeField] private AudioClip globalTypeSound;     // 全局共享音效
    [SerializeField] private float globalPitchVariation = 0.1f; // 全局音调变化
    public AudioSource typeAudioSource;            // 打字音效专用AudioSource
    private Coroutine typingCoroutine;             // 当前打字协程
    private bool isTextComplete = true;            // 当前文本是否显示完成
    private int currentStepIndex = 0;              // 当前步骤索引

    public EmojiPopupController emojiController; // 绑定EmojiPopup对象

    private CanvasGroup blackScreenCanvasGroup; // 用于控制透明度
    private Animator animator;

    void Start()
    {
        animator = animationDisplay.GetComponent<Animator>();
        blackScreenCanvasGroup = blackScreen.GetComponent<CanvasGroup>();
        blackScreenCanvasGroup.alpha = 0; // 初始透明
        StartCoroutine(PlayCutscene());
    }

    IEnumerator PlayCutscene()
    {
        playerObject.SetActive(false);
        background.SetActive(false);
        emojiController.StopEmoji(); // 确保初始隐藏

        while (currentStepIndex < steps.Count)
        {
            CutsceneStep currentStep = steps[currentStepIndex];
            CutsceneStep previousStep = (currentStepIndex > 0) ? steps[currentStepIndex - 1] : null;

            // 播放当前动画
            animator.Play(currentStep.animationClip.name);

            float typingSpeed = currentStep.overrideGlobalTextSpeed ?
                currentStep.textSpeed :
                globalTextSpeed;

            if (currentStep.useTypewriter)
            {
                isTextComplete = false;
                typingCoroutine = StartCoroutine(TypeText(
                    currentStep.dialogueText,
                    typingSpeed
                ));
            }
            else
            {
                dialogueText.text = currentStep.dialogueText;
                isTextComplete = true;
            }

            // 播放表情包动画
            if (currentStep.showEmojiPopup)
            {
                emojiController.PlayEmoji(
                    currentStep.emojiSprite,
                    currentStep.emojiAnimation,
                    currentStep.emojiDuration,
                    currentStep.emojiPosition
                );
            }

            // 如果是第2步及之后，检查前一步是否需要淡出黑屏
            if (previousStep != null && previousStep.enableBlackTransition)
            {
                // 获取前一步骤的过渡时间
                float transitionDuration = previousStep.overrideGlobalTransitionTime ?
                    previousStep.transitionTime :
                    globalBlackTransitionDuration;

                // 从前一步的黑屏淡出
                yield return StartCoroutine(FadeBlackScreen(0, transitionDuration));
            }

            // 等待动画完成（根据实际需求选择等待方式）
            yield return new WaitForSeconds(currentStep.duration);

            // 如果当前步骤需要黑屏过渡，淡入黑屏
            if (currentStep.enableBlackTransition)
            {
                // 获取当前步骤的过渡时间
                float transitionDuration = currentStep.overrideGlobalTransitionTime ?
                    currentStep.transitionTime :
                    globalBlackTransitionDuration;

                // 淡入黑屏
                yield return StartCoroutine(FadeBlackScreen(1, transitionDuration));

                // 获取当前步骤的黑屏持续时间
                float blackDuration = currentStep.overrideGlobalBlackDuration ?
                    currentStep.blackDuration :
                    globalBlackDuration;

                // 等待黑屏持续时间
                yield return new WaitForSeconds(blackDuration);
            }

            currentStepIndex++;
        }

        // 最后一个步骤结束后淡出黑屏（如果开启）
        if (steps.Count > 0 && steps[steps.Count - 1].enableBlackTransition)
        {
            float transitionDuration = steps[steps.Count - 1].overrideGlobalTransitionTime ?
                steps[steps.Count - 1].transitionTime :
                globalBlackTransitionDuration;

            yield return StartCoroutine(FadeBlackScreen(0, transitionDuration));
        }

        EndCutscene();
    }

    void EndCutscene()
    {
        // 隐藏动画和对话UI
        animationDisplay.gameObject.SetActive(false);
        dialogueText.gameObject.SetActive(false);

        // 显示静态背景，启用玩家操作
        background.SetActive(true);
        playerObject.SetActive(true);
    }

    private IEnumerator FadeBlackScreen(float targetAlpha, float duration)
    {
        float startAlpha = blackScreenCanvasGroup.alpha;
        float time = 0;

        while (time < duration)
        {
            time += Time.deltaTime;
            blackScreenCanvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, time / duration);
            yield return null;
        }
        blackScreenCanvasGroup.alpha = targetAlpha;
    }

    private IEnumerator TypeText(string text, float speed)
    {
        dialogueText.text = "";
        foreach (char letter in text.ToCharArray())
        {
            dialogueText.text += letter;

            // 播放全局音效（排除空格）
            if (!char.IsWhiteSpace(letter))
            {
                PlayGlobalTypeSound();
            }

            yield return new WaitForSeconds(speed);
        }
        isTextComplete = true;
    }

    private void PlayGlobalTypeSound()
    {
        if (typeAudioSource != null && globalTypeSound != null)
        {
            typeAudioSource.pitch = 1f + Random.Range(
                -globalPitchVariation,
                globalPitchVariation
            );
            typeAudioSource.PlayOneShot(globalTypeSound);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isTextComplete)
            {
                currentStepIndex++;
                if (currentStepIndex < steps.Count)
                {
                    StopAllCoroutines();
                    StartCoroutine(PlayCutscene());
                }
            }
            else
            {
                if (typingCoroutine != null)
                {
                    StopCoroutine(typingCoroutine);
                }
                dialogueText.text = steps[currentStepIndex].dialogueText;
                isTextComplete = true;
            }
        }
    }
}