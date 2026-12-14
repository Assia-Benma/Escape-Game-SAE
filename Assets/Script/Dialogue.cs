using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;

public class Dialogue : MonoBehaviour
{
    public TextMeshProUGUI textComponement;
    public string[] dialogues;
    public float textSpeed; //tah les visual novel
    private int index;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textComponement.text = string.Empty;
        startDialogue();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) //left mouse button
        {
            if(textComponement.text == dialogues[index])
            {
                nextLine();
            }
            else
            {
                StopAllCoroutines();
                textComponement.text = dialogues[index];
            }
        }
    }

    void startDialogue()
    {
        index = 0;
        StartCoroutine(TypeLine());
    }

    IEnumerator TypeLine()
    {
        foreach (char c in dialogues[index].ToCharArray())
        {
            textComponement.text += c;
            yield return new WaitForSeconds(textSpeed);
        }
    }

    void nextLine()
    {
        if (index < dialogues.Length - 1)
        {
            index++;
            textComponement.text = string.Empty;
            StartCoroutine(TypeLine());
        }
        else
        {
            gameObject.SetActive(false);
        }
    }
}
