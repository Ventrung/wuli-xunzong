using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance { get; private set; }

    // 对话状态标识
    public bool IsDialogueActive { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private Image characterPortrait;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Settings")]
    [SerializeField] private float textSpeed = 0.05f;

    [Header("自动播放设置")]
    [SerializeField] private float autoPlayDelay = 5f; // 每句话间隔时间
    private bool isAutoPlaying; // 是否处于自动播放模式
    public System.Action OnDialogueEnd;
    private Coroutine autoDialogueRoutine;

    [Header("音效设置")]
    [SerializeField] private AudioClip typeSound;      // 打字音效
    [SerializeField] private AudioSource audioSource;  // 音频源组件
    [SerializeField] private float pitchVariation = 0.1f; // 音调随机变化幅度

    [SerializeField] private PlayerController player;
    [SerializeField] private PlayerController_02 player02;

    private bool canAdvance; // 是否可以继续按空格进行翻页，关键控制变量

    private DialogueData currentDialogue;
    private int currentLine;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(transform.root.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // 新增自动播放方法
    public void StartAutoDialogue(DialogueData dialogue)
    {
        isAutoPlaying = true;
        StartDialogue(dialogue);
    }

    private void PlayTypeSound()
    {
        if (audioSource != null && typeSound != null)
        {
            // 添加随机音调变化避免单调
            audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
            audioSource.PlayOneShot(typeSound);
        }
    }

    public void StartDialogue(DialogueData dialogue)
    {
        if (player != null)
        {
            player.SetDialogueFreeze(true);
            Debug.LogWarning("Player enable.");
        }
        else if (player02 != null)
        {
            player02.SetDialogueFreeze(true);
            Debug.LogWarning("Player02 enable.");
        }
        else
        {
            Debug.LogWarning("No player to unfreeze.");
        }

        currentDialogue = dialogue;
        currentLine = 0;
        canAdvance = true; // 初始允许第一句输入
        IsDialogueActive = true;
        dialogueBox.SetActive(true);
        DisplayNextLine(); // 自动显示第一句
    }

    void Update()
    {
        if (!IsDialogueActive || !canAdvance || isAutoPlaying) return;

        // 仅在允许推进时检测输入
        if (Input.GetKeyDown(KeyCode.Space))
        {
            canAdvance = false; // 立即锁定输入
            DisplayNextLine();
        }
    }

    System.Collections.IEnumerator TypeText(string text)
    {
        dialogueText.text = "";
        foreach (char letter in text.ToCharArray())
        {
            dialogueText.text += letter;

            // 播放打字音效（排除空格）
            if (!char.IsWhiteSpace(letter))
            {
                PlayTypeSound();
            }

            yield return new WaitForSeconds(textSpeed);
        }

        GameObject nextSceneObject = GameObject.FindWithTag("NextSceneTag"); // 替换为实际的标签名称

        if (currentDialogue.npcName == "神秘老者001" && currentLine == 5)
        {
            if (nextSceneObject != null)
            {
                nextSceneObject.SetActive(true);
                nextSceneObject.GetComponent<HouseDoorCon>().OpenDoorToNextScene();
            }
            else
            {
                Debug.LogError("GameObject with tag 'NextSceneTag' not found!");
            }
        }

        canAdvance = true; // 文本完全显示后才允许推进
    }

    void DisplayNextLine()
    {
        // 安全边界检查
        if (currentLine >= currentDialogue.dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        // 重置音调
        if (audioSource != null)
        {
            audioSource.pitch = 1f;
        }
        // 显示当前行
        DialogueLine line = currentDialogue.dialogueLines[currentLine];
        characterPortrait.sprite = line.characterPortrait;
        nameText.text = line.characterName;
        StartCoroutine(TypeText(line.dialogueText));

        currentLine++;

        // 自动播放逻辑
        if (isAutoPlaying)
        {
            StartCoroutine(AutoAdvance());
        } 
    }


    void EndDialogue()
    {
        if(player!= null)
        {
            player.SetDialogueFreeze(false);
        }
        else {
            player02.SetDialogueFreeze(false);
        }

        IsDialogueActive = false; // 状态标记

        canAdvance = false;

        isAutoPlaying = false;

        dialogueBox.SetActive(false);
    }

    // 自动推进协程
    System.Collections.IEnumerator AutoAdvance()
    {
        yield return new WaitForSeconds(autoPlayDelay);
        //currentLine++;
        if (currentLine < currentDialogue.dialogueLines.Length)
        {
            DisplayNextLine();
        }
        else
        {
            EndDialogue();
        }
    }
}
