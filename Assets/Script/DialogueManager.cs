using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager Instance;
    public GameObject panel; //UI panel ou tout les dialogue apparait
    public TMP_Text nameText; 
    public TMP_Text dialogueText; 

    public Transform choiceContainer;
    public Button choiceButtonPrefab;

    public float typespeed = 0.67f;

    public bool isTalking {get; private set;}

    private DialoguesData current;
    private int index;
    private bool typing;
    private bool choosing;

    void Awake()
    {
        Instance = this;
        panel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (!isTalking || choosing)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            if (typing)
            {
                SkipTyping();
            }
            else
            {
                NextLine();
            }
        }
    }

    public void StartDialogue(DialoguesData data)
    {
        StopAllCoroutines();
        current = data;
        index = 0;
        isTalking = true;
        panel.SetActive(true);
        nameText.text = data.name;
        StartCoroutine(TypeLine());

    }

    IEnumerator TypeLine()
    {
        typing = true;
        dialogueText.text = "";

        foreach (char c in current.lines[index])
        {
            dialogueText.text += c;
            yield return new WaitForSeconds(typespeed);
        }

        FinishLine();
    }

    void FinishLine()
    {
        typing = false;
        if(index == current.lines.Length - 1)
        {
            ShowChoices();
        }
    }

    void SkipTyping()
    {
        StopAllCoroutines();
        dialogueText.text = current.lines[index];
        FinishLine();
    }

    void ShowChoices()
    {
        if(current.choices == null || current.choices.Length == 0)
        {
            return;
        }
        choosing = true; 
        foreach(Choice choice in current.choices)
        {
            Button button = Instantiate(choiceButtonPrefab, choiceContainer);
            button.GetComponentInChildren<TMP_Text>().text = choice.text;
            button.onClick.AddListener(() => PickChoice(choice));
        }
    }

    void PickChoice(Choice choice)
    {
        foreach (Transform child in choiceContainer)
        {
            Destroy(child.gameObject);
        }
        choosing = false;
        if (choice.text != null)
        {
            StartDialogue(choice.next);
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        isTalking = false;
        panel.SetActive(false);
    }

    void NextLine()
    {
        index++;
        if(index < current.lines.Length)
        {
            StartCoroutine(TypeLine());
        }
        else
        {
            EndDialogue();
        }
    }
}
