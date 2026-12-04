using UnityEngine;

public class AutoDialogueTrigger : MonoBehaviour
{
    [SerializeField] private DialogueData autoDialogue;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            DialogueManager.Instance.StartAutoDialogue(autoDialogue);
            GetComponent<Collider2D>().enabled = false; // ∑¿÷π÷ÿ∏¥¥•∑¢
        }
    }
}