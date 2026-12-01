using UnityEngine;
using Unity.Cinemachine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using UnityEngine.UI;

public class TrainStationSequenceManager : MonoBehaviour
{
    [Header("Camera References")]
    [SerializeField] private CinemachineCamera dollyCam;
    [SerializeField] private CinemachineCamera playerCam;
    [SerializeField] private CinemachineSplineDolly dollyComponent;
    
    [Header("Player References")]
    [SerializeField] private GameObject player;
    [SerializeField] private Player_InputManager playerInputManager;
    [SerializeField] private Player_BasicMovement playerMovement;
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private SpriteRenderer playerSpriteRenderer;
    
    [Header("NPC References")]
    [SerializeField] private NPC lucyNPC;

    [SerializeField] private SpriteRenderer lunaSpriteRenderer;
    [SerializeField] private CharacterAnimationData[] queuedCharacters;
    
    [Header("Boarding References")]
    [SerializeField] private Transform trainDoor;
    [SerializeField] private float doorReachDistance = 0.5f;
    
    [Header("Intro Sequence")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private TMP_Text introText;
    [SerializeField] private string introMessage = "Chapter 1: The Station";
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private string time = "7:00 PM";
    [SerializeField] private float typewriterSpeed = 0.05f;
    [SerializeField] private float introTextDisplayDuration = 2f;
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 1.5f;
    
    [Header("Sequence Settings")]
    [SerializeField] private float cameraAnimationDuration = 5f;
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private string nextSceneName = "NextScene";
    
    private bool isInSequence = false;
    private bool dialogueCompleted = false;
    private bool isMonitoringDialogue = false;

    void Start()
    {
        InitializeCharacterStates();
        StartCoroutine(FullIntroSequence());
    }
    
    IEnumerator FullIntroSequence()
    {
        DisablePlayerControl();
        if (fadeImage != null)
        {
            fadeImage.color = new Color(0, 0, 0, 1);
        }
        
        if (introText != null)
        {
            introText.text = "";
            introText.gameObject.SetActive(true);
        }
        
        yield return StartCoroutine(TypewriterEffect(introText, introMessage));
        yield return StartCoroutine(TypewriterEffect(timeText, time));
        
        yield return new WaitForSeconds(introTextDisplayDuration);
        
        if (introText != null && timeText != null)
        {
            introText.gameObject.SetActive(false);
            timeText.gameObject.SetActive(false);
        }
        
        StartOpeningSequence();
        
        yield return StartCoroutine(FadeIn());
    }
    
    IEnumerator TypewriterEffect(TMP_Text textBox, string text)
    {
        if (textBox == null || string.IsNullOrEmpty(text))
        {
            yield break;
        }
        
        textBox.text = "";
        
        foreach (char letter in text)
        {
            textBox.text += letter;
            yield return new WaitForSeconds(typewriterSpeed);
        }
        
        Debug.Log("Typewriter effect complete");
    }
    
    IEnumerator FadeIn()
    {
        if (fadeImage == null)
        {
            yield break;
        }
        
        float elapsedTime = 0f;
        Color fadeColor = fadeImage.color;
        
        while (elapsedTime < fadeInDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsedTime / fadeInDuration);
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha);
            yield return null;
        }
        
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 0f);
        Debug.Log("Fade in complete");
    }
    
    IEnumerator FadeOut()
    {
        if (fadeImage == null)
        {
            yield break;
        }
        
        float elapsedTime = 0f;
        Color fadeColor = fadeImage.color;
        
        while (elapsedTime < fadeOutDuration)
        {
            elapsedTime += Time.deltaTime;
            float alpha = Mathf.Lerp(0f, 1f, elapsedTime / fadeOutDuration);
            fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, alpha);
            yield return null;
        }
        
        fadeImage.color = new Color(fadeColor.r, fadeColor.g, fadeColor.b, 1f);
        Debug.Log("Fade out complete");
    }

    void InitializeCharacterStates()
    {
        SetPlayerIdle("Up");
        
        foreach (CharacterAnimationData character in queuedCharacters)
        {
            SetCharacterIdleRight(character);
        }
        
        Debug.Log("All characters initialized to idle facing right");
    }

    void SetPlayerIdle(string direction)
    {
        if (playerAnimator != null && playerSpriteRenderer != null)
        {
            switch(direction)
            {
                case "Right":
                    playerAnimator.SetFloat("Speed", 0f);
                    playerAnimator.SetFloat("MoveX", 0f);
                    playerAnimator.SetFloat("MoveY", 0f);
                    playerAnimator.SetFloat("LastMoveX", 1f);
                    playerAnimator.SetFloat("LastMoveY", 0f);
                            
                    playerSpriteRenderer.flipX = false;
                    break;
                
                case "Left":
                    playerAnimator.SetFloat("Speed", 0f);
                    playerAnimator.SetFloat("MoveX", 0f);
                    playerAnimator.SetFloat("MoveY", 0f);
                    playerAnimator.SetFloat("LastMoveX", -1f);
                    playerAnimator.SetFloat("LastMoveY", 0f);
                            
                    playerSpriteRenderer.flipX = true;
                    break;
                
                case "Up":
                    playerAnimator.SetFloat("Speed", 0f);
                    playerAnimator.SetFloat("MoveX", 0f);
                    playerAnimator.SetFloat("MoveY", 0f);
                    playerAnimator.SetFloat("LastMoveX", 0f);
                    playerAnimator.SetFloat("LastMoveY", 1f);
                            
                    playerSpriteRenderer.flipX = false;
                    break;
                
                case "Down":
                    playerAnimator.SetFloat("Speed", 0f);
                    playerAnimator.SetFloat("MoveX", 0f);
                    playerAnimator.SetFloat("MoveY", 0f);
                    playerAnimator.SetFloat("LastMoveX", 0f);
                    playerAnimator.SetFloat("LastMoveY", -1f);
                            
                    playerSpriteRenderer.flipX = false;
                    break;
                        
            }
        }
    }
    
    void SetCharacterIdleRight(CharacterAnimationData character)
    {
        if (character.animator != null)
        {
            character.animator.SetFloat("Speed", 0f);
            character.animator.SetFloat("MoveX", 0f);
            character.animator.SetFloat("MoveY", 0f);
            character.animator.SetFloat("LastMoveX", 1f);
            character.animator.SetFloat("LastMoveY", 0f);
        }
        
        if (character.spriteRenderer != null)
        {
            character.spriteRenderer.flipX = false;
        }
    }

    void StartOpeningSequence()
    {
        isInSequence = true;
        
        dollyCam.Priority.Value = 10;
        playerCam.Priority.Value = 0;
        
        StartCoroutine(DollyCameraSequence());
    }

    IEnumerator DollyCameraSequence()
    {
        if (dollyComponent != null)
        {
            dollyComponent.CameraPosition = 0f;
            
            float elapsedTime = 0f;
            while (elapsedTime < cameraAnimationDuration)
            {
                elapsedTime += Time.deltaTime;
                dollyComponent.CameraPosition = Mathf.Lerp(0f, 1f, elapsedTime / cameraAnimationDuration);
                yield return null;
            }
            
            dollyComponent.CameraPosition = 1f;
        }
        else
        {
            yield return new WaitForSeconds(cameraAnimationDuration);
        }
        
        dollyCam.Priority.Value = 0;
        playerCam.Priority.Value = 10;
        
        yield return new WaitForSeconds(0.5f);
        
        EnablePlayerControl();
        isInSequence = false;
        
        SubscribeToLunaDialogue();
    }

    void SubscribeToLunaDialogue()
    {
        isMonitoringDialogue = true;
        StartCoroutine(WaitForLucyDialogueEnd());
    }

    IEnumerator WaitForLucyDialogueEnd()
    {
        if (lucyNPC != null)
        {
            Debug.Log($"Lucy NPC GameObject name: {lucyNPC.gameObject.name}");
        }
        
        bool dialogueStarted = false;
        
        while (!dialogueCompleted)
        {
            if (NPC.CurrentActiveSpeaker == lucyNPC && !dialogueStarted)
            {
                Debug.Log("Lucy dialogue detected as started!");
                dialogueStarted = true;
            }
            
            if (dialogueStarted && NPC.CurrentActiveSpeaker == null)
            {
                Debug.Log("Lucy dialogue ended! Starting boarding sequence...");
                OnLunaDialogueComplete();
                yield break;
            }
            
            yield return null;
        }
    }

    private void OnLunaDialogueComplete()
    {
        if (!dialogueCompleted)
        {
            dialogueCompleted = true;
            isMonitoringDialogue = false;
            StartBoardingSequence();
        }
    }

    void StartBoardingSequence()
    {
        Debug.Log("Boarding sequence initiated!");
        
        isInSequence = true;
        DisablePlayerControl();
        
        StartCoroutine(BoardingWalkSequence());
    }

    IEnumerator BoardingWalkSequence()
    {
        if (trainDoor == null)
        {
            Debug.LogError("CRITICAL: Train door not assigned! Please assign the Door GameObject in the Inspector.");
            yield break;
        }
        
        Debug.Log($"Walking to door at position: {trainDoor.position}. Characters count: {queuedCharacters.Length}");
        
        yield return new WaitForSeconds(0.5f);
        
        bool[] characterReachedDoor = new bool[queuedCharacters.Length];
        bool playerReachedDoor = false;
        
        SetAllCharactersWalking(true);
        
        bool allReachedDoor = false;
        while (!allReachedDoor)
        {
            allReachedDoor = true;
            
            for (int i = 0; i < queuedCharacters.Length; i++)
            {
                if (!characterReachedDoor[i])
                {
                    float distance = Vector3.Distance(queuedCharacters[i].transform.position, trainDoor.position);
                    
                    if (distance > doorReachDistance)
                    {
                        Vector3 direction = (trainDoor.position - queuedCharacters[i].transform.position).normalized;
                        queuedCharacters[i].transform.position += direction * walkSpeed * Time.deltaTime;
                        
                        UpdateCharacterAnimation(queuedCharacters[i], direction);
                        
                        allReachedDoor = false;
                    }
                    else
                    {
                        characterReachedDoor[i] = true;
                        Debug.Log($"Character {i} ({queuedCharacters[i].transform.name}) reached door and deactivated");
                        if (queuedCharacters[i].animator != null)
                        {
                            queuedCharacters[i].animator.SetFloat("Speed", 0f);
                        }
                        queuedCharacters[i].transform.gameObject.SetActive(false);
                    }
                }
            }
            
            if (!playerReachedDoor)
            {
                float distance = Vector3.Distance(player.transform.position, trainDoor.position);
                
                if (distance > doorReachDistance)
                {
                    Vector3 direction = (trainDoor.position - player.transform.position).normalized;
                    player.transform.position += direction * walkSpeed * Time.deltaTime;
                    
                    UpdatePlayerAnimation(direction);
                    
                    allReachedDoor = false;
                }
                else
                {
                    playerReachedDoor = true;
                    Debug.Log("Player reached door and deactivated");
                    if (playerAnimator != null)
                    {
                        playerAnimator.SetFloat("Speed", 0f);
                    }
                    player.SetActive(false);
                }
            }
            
            yield return null;
        }
        
        Debug.Log("All characters reached the door! Starting fade...");
        
        yield return new WaitForSeconds(0.5f);
        
        yield return StartCoroutine(FadeOut());
        
        yield return new WaitForSeconds(0.5f);
        
        LoadNextScene();
    }
    
    void UpdatePlayerAnimation(Vector3 direction)
    {
        if (playerAnimator == null) return;
        
        float absX = Mathf.Abs(direction.x);
        float absY = Mathf.Abs(direction.y);
        
        playerAnimator.SetFloat("MoveX", absX);
        playerAnimator.SetFloat("MoveY", direction.y);
        playerAnimator.SetFloat("Speed", 1f);
        playerAnimator.SetFloat("LastMoveX", absX);
        playerAnimator.SetFloat("LastMoveY", direction.y);
        
        if (playerSpriteRenderer != null && direction.x != 0)
        {
            playerSpriteRenderer.flipX = direction.x < 0;
        }
    }
    
    void UpdateCharacterAnimation(CharacterAnimationData character, Vector3 direction)
    {
        if (character.animator == null) return;
        
        float absX = Mathf.Abs(direction.x);
        float absY = Mathf.Abs(direction.y);
        
        character.animator.SetFloat("MoveX", absX);
        character.animator.SetFloat("MoveY", direction.y);
        character.animator.SetFloat("Speed", 1f);
        character.animator.SetFloat("LastMoveX", absX);
        character.animator.SetFloat("LastMoveY", direction.y);
        
        if (character.spriteRenderer != null && direction.x != 0)
        {
            character.spriteRenderer.flipX = direction.x < 0;
        }
    }

    void SetAllCharactersWalking(bool isWalking)
    {
        if (playerAnimator != null)
        {
            playerAnimator.SetFloat("Speed", isWalking ? 1f : 0f);
        }
        
        foreach (CharacterAnimationData character in queuedCharacters)
        {
            if (character.animator != null)
            {
                character.animator.SetFloat("Speed", isWalking ? 1f : 0f);
            }
        }
    }

    void LoadNextScene()
    {
        Debug.Log($"Loading next scene: {nextSceneName}");
        SceneManager.LoadScene(nextSceneName);
    }

    void DisablePlayerControl()
    {
        if (playerInputManager != null)
        {
            playerInputManager.enabled = false;
        }
        
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
        }
    }

    void EnablePlayerControl()
    {
        if (playerInputManager != null)
        {
            playerInputManager.enabled = true;
        }
    }
}
