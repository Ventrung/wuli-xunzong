using UnityEngine;

public class NPC_Interaction : MonoBehaviour
{
    [Header("对话数据")]
    public DialogueData dialogueData1; // 拖入之前创建的NPC_Dialogue
    public DialogueData dialogueData2;

    [Header("交互提示")]
    public GameObject interactPrompt; // 可选的提示图标

    private bool canInteract;

    void Start()
    {
        if (interactPrompt != null)
            interactPrompt.SetActive(false);
    }

    void Update()
    {
        if (canInteract && Input.GetKeyDown(KeyCode.E))
        {
            // 对于对话状态检查
            if (!DialogueManager.Instance.IsDialogueActive)
            {
                DialogueManager.Instance.StartDialogue(dialogueData1);
                if (interactPrompt != null)
                    interactPrompt.SetActive(false); // 交互后隐藏提示图标
            }
        }
    }

    void SomeMethod()
    {
        ChangeDialogueData(dialogueData2);
    }

    public void ChangeDialogueData(DialogueData newDialogueData)
    {
        dialogueData1 = newDialogueData;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = true;
            if (interactPrompt != null)
                interactPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            canInteract = false;
            if (interactPrompt != null)
                interactPrompt.SetActive(false);
        }
    }
}
