using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class VNManager : MonoBehaviour
{
    [Header("图片与文字")]
    public List<Sprite> images;
    public string[] dialogues;

    [Header("UI 引用")]
    public Image backgroundImage;
    public TextMeshProUGUI dialogueText;
    public Image fadeImage;
    public AudioSource vocalAudio;
    public AudioSource backgroundMusic;

    [Header("速度参数")]
    public float textSpeed = 0.05f;
    public float fadeDuration = 2f;
    public float autoPlayInterval = 1.5f;

    [Header("打字机音效")]
    [SerializeField] private AudioClip typeSound;      // 打字音效
    [SerializeField] private AudioSource typeAudio;    // 打字机音效专用音频源
    [SerializeField] private float pitchRange = 0.1f; // 音调随机变化范围
    [SerializeField] private float minSoundInterval = 0.05f; // 最小音效间隔
    private float _lastTypeTime; // 记录上次播放时间

    private int currentImageIndex = 0;
    //private bool isTyping = false;
    private bool isSkipping = false;

    void Start()
    {
        InitializeDialogues();
        InitializeUI();
        StartCoroutine(AutoPlaySequence());
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            TrySkipCurrentProcess();
        }
    }

    void InitializeDialogues()
    {
        if (images.Count != dialogues.Length)
        {
            dialogues = new string[] {
                "……","……","……","……","……","……","……","……",
                "……","……","……","升入高三快一个月了，数学、英语都还行。",
                "唯独物理学不进去，好难啊……",
                "还剩三道物理题就做完作业了。",
                "来吧。",
                "题一：\"击石鸣金\"之声，若以驻波模型分析，钟体壁厚L如何影响主频f？请推导f=n·v/2L的来源。",
                "简直动不起笔……",
                "（翻了半天物理课本后。）",
                "驻波条件 λ = 2L / n，然后 f = v / λ，合一起就是 f = n·v / 2L，这样就解出来了吗，我怎么就想不出来呢",
                "题二：文言\"钟鸣于野，声振九野\"，若改变挂孔位置，声阻抗Z该如何匹配，才能让声音传得更远？",
                "Z = ρc / A，只记得这个公式了……",
                "好难啊。",
                "先空着吧……",
                "做物理题脑子感觉像在被砂纸摩擦。",
                "题三：载于《诗经》“钟鼓其鸣”，若敲出两种主频 f₁=440Hz 和 f₂=444Hz，求拍频 f_b=|f₂−f₁|，并判断每分钟能听到几次拍。",
                "这些公式写起来像画圈，学不明白章法……",
                "真不想做了……",
                "（打哈欠）",
                "（笔记上的关键点乱作一团。）",
                "看着这些物理题就头晕。",
                "至少把眼下这几题做完……。",
                "好困……",
                "（手中的笔停下了）",
                "钟体厚度……频率……。",
                "（困意难以抑止）",
                "Z……",
                "ZZZ……",
            };
        }
    }

    void InitializeUI()
    {
        dialogueText.gameObject.SetActive(false);
        fadeImage.color = Color.clear;
        backgroundImage.sprite = images[0];

        // 初始化音效参数
        if (typeAudio != null)
        {
            typeAudio.playOnAwake = false;
            typeAudio.loop = false;
        }
    }

    void TrySkipCurrentProcess()
    {
        isSkipping = true;
    }

    IEnumerator AutoPlaySequence()
    {
        // 阶段1：自动播放前11张图片
        while (currentImageIndex < 10 && currentImageIndex < images.Count - 1)
        {
            yield return InterruptibleWait(autoPlayInterval);
            if (isSkipping) break;
            UpdateBackgroundImage(++currentImageIndex);
        }

        // 阶段2：显示对话
        dialogueText.gameObject.SetActive(true);
        currentImageIndex = Mathf.Clamp(currentImageIndex, 0, images.Count - 1);

        // 阶段3：播放剩余内容
        while (currentImageIndex < images.Count)
        {
            if (currentImageIndex == 24)
            {
                yield return BlackTransitionShowDialogue();
            }
            else
            {
                yield return PlaySingleDialogue(currentImageIndex);
            }
            currentImageIndex++;
        }

        // 阶段4：结束过渡
        yield return FinalTransition();
    }

    IEnumerator PlaySingleDialogue(int index)
    {
        UpdateBackgroundImage(index);
        yield return TypeText(dialogues[index]);
        PlayVocalAudio(dialogues[index]);
        yield return InterruptibleWait(autoPlayInterval);
    }

    IEnumerator TypeText(string text)
    {
        //isTyping = true;
        dialogueText.text = "";
        _lastTypeTime = Time.time - minSoundInterval; // 初始化时间

        foreach (char c in text)
        {
            if (isSkipping)
            {
                dialogueText.text = text;
                break;
            }

            dialogueText.text += c;
            PlayTypeSound(c);
            yield return new WaitForSeconds(textSpeed);
        }

        //isTyping = false;
        isSkipping = false;
    }

    private void PlayTypeSound(char c)
    {
        // 排除空格和标点
        if (char.IsWhiteSpace(c) || char.IsPunctuation(c)) return;

        // 控制播放频率
        if (Time.time - _lastTypeTime < minSoundInterval) return;

        // 播放逻辑
        if (typeAudio != null && typeSound != null)
        {
            typeAudio.pitch = 1f + Random.Range(-pitchRange, pitchRange);
            typeAudio.PlayOneShot(typeSound);
            _lastTypeTime = Time.time;
        }
    }

    IEnumerator BlackTransitionShowDialogue()
    {
        yield return Fade(1f); // 淡出
        UpdateBackgroundImage(currentImageIndex);
        yield return TypeText(dialogues[currentImageIndex]);
        yield return Fade(0f); // 淡入
        yield return InterruptibleWait(autoPlayInterval);
    }

    IEnumerator FinalTransition()
    {
        dialogueText.text = "";
        yield return Fade(1f);
        LoadNextScene();
    }

    IEnumerator Fade(float targetAlpha)
    {
        float startAlpha = fadeImage.color.a;
        float duration = fadeDuration * Mathf.Abs(targetAlpha - startAlpha);
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (isSkipping)
            {
                fadeImage.color = new Color(0, 0, 0, targetAlpha);
                break;
            }

            elapsed += Time.deltaTime * (Input.GetKey(KeyCode.Space) ? 3f : 1f);
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, elapsed / duration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        isSkipping = false;
    }

    IEnumerator InterruptibleWait(float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (isSkipping) break;
            elapsed += Time.deltaTime;
            yield return null;
        }
        isSkipping = false;
    }

    void UpdateBackgroundImage(int index)
    {
        if (index < images.Count)
        {
            backgroundImage.sprite = images[index];
        }
    }

    void PlayVocalAudio(string fileName)
    {
        if (vocalAudio == null) return;
        var clip = Resources.Load<AudioClip>($"Audio/Vocals/{fileName}");
        if (clip != null)
        {
            vocalAudio.clip = clip;
            vocalAudio.Play();
        }
    }

    void LoadNextScene()
    {
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene("Scene00");
        else
            SceneManager.LoadScene("Scene00");
    }
}