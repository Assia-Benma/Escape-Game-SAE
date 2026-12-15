using UnityEngine;

[CreateAssetMenu(menuName = "Dialogue")]
public class DialoguesData : ScriptableObject
{
    public string npcName;
    [TextArea] public string[] lines;
    public Choice[] choices;


}

[System.Serializable]
public class Choice
{
    public string text;
    public DialoguesData next;
}
