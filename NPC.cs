using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UIElements;
using Image = UnityEngine.UI.Image;

public class NPC : MonoBehaviour, IInteractable
{
    public static NPC CurrentActiveSpeaker { get; private set; }
    public static NPC PausedSpeaker { get; private set; }
    
    public NPC_Dialogue dialogueData;
    [SerializeField] private bool playerCanInteract;
    private Controller_Dialogue dialogueUI;
    private int dialogueIndex;
    private bool bIsTyping, bIsDialogueActive;
    private bool bIsPaused;
    private NPC_Dialogue pausedDialogueData;
    private int pausedDialogueIndex;
    private bool bLineFullyDisplayed;

    void Awake()
    {
        dialogueUI = Controller_Dialogue.Instance;
        Debug.Log(dialogueUI);
    }
    
    public bool bCanInteract()
    {
        return !bIsDialogueActive && playerCanInteract;
    }

    public void Interact()
    {
        if (CurrentActiveSpeaker != null && CurrentActiveSpeaker != this)
        {
            CurrentActiveSpeaker.Interact();
            return;
        }
        
        if (dialogueData == null)
            return;

        if (bIsDialogueActive)
        {
            if (bIsTyping)
            {
                CompleteCurrentLine();
            }
            else if (bLineFullyDisplayed)
            {
                if (dialogueData.startDialogueEvent.Length > dialogueIndex && dialogueData.startDialogueEvent[dialogueIndex])
                {
                    TriggerDialogueEvent(dialogueData.events[dialogueIndex]);
                }
                else
                {
                    NextLine();
                }
            }
        }
        else
        {
            StartDialogue();
        }
    }

    void StartDialogue()
    {
        StartDialogueAtIndex(dialogueData, 0);
    }

    public void StartDialogueAtIndex(NPC_Dialogue dialogue, int startIndex)
    {
        bIsDialogueActive = true;
        bIsPaused = false;
        dialogueData = dialogue;
        dialogueIndex = startIndex;
        
        CurrentActiveSpeaker = this;
        
        dialogueUI.SetNPCInfo(dialogueData.npcName, dialogueData.npcPortrait);
        dialogueUI.ShowDialogueUI(true);
        DisplayCurrentLine();
    }

    void CompleteCurrentLine()
    {
        StopAllCoroutines();
        dialogueUI.SetDialogueText(dialogueData.dialogueLines[dialogueIndex]);
        bIsTyping = false;
        bLineFullyDisplayed = true;
    }

    void NextLine()
    {
        dialogueUI.ClearChoices();
        
        if (dialogueData.endDialogueLines.Length > dialogueIndex && dialogueData.endDialogueLines[dialogueIndex])
        {
            EndDialogue();
            return;
        }

        foreach (DialogueChoice dialogueChoice in dialogueData.choices)
        {
            if (dialogueChoice.dialogueIndex == dialogueIndex)
            {
                DisplayChoices(dialogueChoice);
                return;
            }
        }
        
        if (++dialogueIndex < dialogueData.dialogueLines.Length)
        {
            DisplayCurrentLine();
        }
        else
        {
            EndDialogue();
        }
    }

    public void EndDialogue()
    {
        StopAllCoroutines();
        bIsDialogueActive = false;
        bLineFullyDisplayed = false;
        dialogueUI.SetDialogueText("");
        dialogueUI.ShowDialogueUI(false);
        
        if (CurrentActiveSpeaker == this)
        {
            CurrentActiveSpeaker = null;
        }
        
        if (PausedSpeaker != null)
        {
            NPC pausedNPC = PausedSpeaker;
            PausedSpeaker = null;
            pausedNPC.ResumeDialogue();
        }
    }

    void PauseDialogue()
    {
        pausedDialogueData = dialogueData;
        pausedDialogueIndex = dialogueIndex + 1;
        bIsPaused = true;
        
        PausedSpeaker = this;
        
        StopAllCoroutines();
        bIsDialogueActive = false;
        bIsTyping = false;
        bLineFullyDisplayed = false;
    }

    void ResumeDialogue()
    {
        StartDialogueAtIndex(pausedDialogueData, pausedDialogueIndex);
        pausedDialogueData = null;
        bIsPaused = false;
    }

    IEnumerator TypeLine()
    {
        bIsTyping = true;
        bLineFullyDisplayed = false;
        dialogueUI.SetDialogueText("");

        foreach (char letter in dialogueData.dialogueLines[dialogueIndex])
        {
            dialogueUI.SetDialogueText(dialogueUI.dialogueText.text += letter);
            yield return new WaitForSeconds(dialogueData.typingSpeed);
        }

        bIsTyping = false;
        bLineFullyDisplayed = true;

        if (dialogueData.startDialogueEvent.Length > dialogueIndex && dialogueData.startDialogueEvent[dialogueIndex])
        {
            TriggerDialogueEvent(dialogueData.events[dialogueIndex]);
            yield break;
        }

        if (dialogueData.autoProgressLines.Length > dialogueIndex && dialogueData.autoProgressLines[dialogueIndex])
        {
            yield return new WaitForSeconds(dialogueData.autoProgressDelay);
            NextLine();
        }
    }

    void TriggerDialogueEvent(DialogueEvent dialogueEvent)
    {
        if (string.IsNullOrEmpty(dialogueEvent.targetNPCName) || dialogueEvent.dialogueToPlay == null)
            return;

        NPC targetNPC = FindNPCByName(dialogueEvent.targetNPCName);
        
        if (targetNPC == null)
        {
            Debug.LogWarning($"Could not find NPC with name: {dialogueEvent.targetNPCName}");
            return;
        }

        if (dialogueEvent.bPauseCurrentDialogue)
        {
            PauseDialogue();
        }
        else
        {
            EndDialogue();
        }

        dialogueEvent.bHasBeenTriggered = true;

        targetNPC.StartDialogueAtIndex(dialogueEvent.dialogueToPlay, 0);
    }

    NPC FindNPCByName(string npcName)
    {
        NPC[] allNPCs = FindObjectsByType<NPC>(FindObjectsSortMode.None);
        
        foreach (NPC npc in allNPCs)
        {
            if (npc.gameObject.name == npcName)
            {
                return npc;
            }
        }
        
        return null;
    }

    void DisplayChoices(DialogueChoice choice)
    {
        for (int i = 0; i < choice.choices.Length; i++)
        {
            int nextIndex = choice.nextDialogueIndexes[i];
            dialogueUI.CreateChoiceButton(choice.choices[i], () => ChooseOption(nextIndex));
        }
    }

    void ChooseOption(int nextIndex)
    {
        dialogueIndex = nextIndex;
        dialogueUI.ClearChoices();
        DisplayCurrentLine();
    }

    void DisplayCurrentLine()
    {
        StopAllCoroutines();
        StartCoroutine(TypeLine());
    }

    public void SetInteractable(bool canInteract)
    {
        playerCanInteract = canInteract;
    }
}
