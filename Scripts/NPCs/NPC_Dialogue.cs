using UnityEngine;

[CreateAssetMenu(fileName = "NewNPC_Dialogue", menuName = "NPC Dialogue")]
public class NPC_Dialogue : ScriptableObject
{
    public string npcName;
    public Sprite npcPortrait;
    public string[] dialogueLines;
    public bool[] autoProgressLines;
    public bool[] endDialogueLines;
    public bool[] startDialogueEvent;
    public float typingSpeed = 0.05f;
    public AudioClip voiceSound;
    public float voicePitch = 1f;
    public float autoProgressDelay = 1.5f;

    public DialogueChoice[] choices;
    public DialogueEvent[] events;
}

[System.Serializable]
public class DialogueChoice
{
    public int dialogueIndex;           // Line where choices appear
    public string[] choices;            // Player response options
    public int[] nextDialogueIndexes;   // Where the choice leads
}

[System.Serializable]
public class DialogueEvent
{
    public string targetNPCName;
    public NPC_Dialogue dialogueToPlay;
    public bool bPauseCurrentDialogue;
    public bool bHasBeenTriggered;
}