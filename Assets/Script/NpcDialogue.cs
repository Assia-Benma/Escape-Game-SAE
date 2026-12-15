using UnityEngine;
using UnityEngine.InputSystem;

public class NpcDialogue : MonoBehaviour
{
    public DialoguesData dialogue;
    public GameObject prompt;

    private bool playerNear;

    // Update is called once per frame
    void Update()
    {
        bool canTalk = !DialogueManager.Instance.isTalking && playerNear;
        if (prompt)
        {
            prompt.SetActive(canTalk);
        }

        if(canTalk && Mouse.current.leftButton.wasPressedThisFrame)
        {
            DialogueManager.Instance.StartDialogue(dialogue);
        }
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true; 
        }
    }

    private void OriggerExit2D(Collider2D other)
    {   
        if (other.CompareTag("Player"))
        {
            playerNear = false; 
        }
    }
}
