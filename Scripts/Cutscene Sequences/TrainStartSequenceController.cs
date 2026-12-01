using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TrainStartSequenceController : MonoBehaviour
{
    [SerializeField] private GlobalHelper globalHelper;
    [Header("Player References")]
    [SerializeField] private GameObject player;
    [SerializeField] private Player_InputManager playerInputManager;
    [SerializeField] private Player_BasicMovement playerMovement;
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private SpriteRenderer playerSpriteRenderer;

    [Header("Characters")] 
    [SerializeField] private TrainCharacterEntry[] characters;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float delayBetweenCharacters;
    [SerializeField] private NPC lucyNPC;
    
    [Header("UI")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 1.5f;
    
    [Header("Walk Settings")]
    [SerializeField] private float walkSpeed = 2f;
    [SerializeField] private float roomReachDistance = 0.15f;


    void Awake()
    {
        globalHelper = GlobalHelper.Instance;
        player = globalHelper.player;
        playerInputManager = globalHelper.playerInputManager;
        playerMovement = globalHelper.playerMovement;
        playerRb = globalHelper.playerRb;
    }
    
    void Start()
    {
        globalHelper.DisablePlayerControl();
        HideAllCharacters();
        StartCoroutine(FullSequence());
    }

    void HideAllCharacters()
    {
        player.SetActive(false);
        foreach (TrainCharacterEntry character in characters)
        {
            if (character.characterData.transform != null)
            {
                character.characterData.transform.gameObject.SetActive(false);
            }
        }
    }

    IEnumerator FullSequence()
    {
        if (fadeImage != null)
        {
            fadeImage.color = new Color(0, 0, 0, 1);
        }

        yield return StartCoroutine(globalHelper.FadeIn());

        yield return StartCoroutine(SpawnCharacters());
        
        player.SetActive(true);
        globalHelper.EnablePlayerControl();
        SetPlayerIdle("Right");
    }

    IEnumerator SpawnCharacters()
    {
        for (int i = 0; i < characters.Length; ++i)
        {
            StartCoroutine(WalkToRoom(characters[i]));
            yield return new WaitForSeconds(delayBetweenCharacters);
        }
    }

    IEnumerator WalkToRoom(TrainCharacterEntry character)
    {
        if (character.characterData.transform == null || character.roomEntryPoint == null)
        {
            Debug.LogWarning("Character entry is missing transform or room destination.");
            yield break;
        }

        GameObject characterGO = character.characterData.transform.gameObject;
        characterGO.transform.position = spawnPoint.position;
        characterGO.SetActive(true);

        Vector3 destination = character.roomEntryPoint.position;

        while (Vector2.Distance(characterGO.transform.position, destination) > roomReachDistance)
        {
            Vector3 direction = (destination - characterGO.transform.position).normalized;

            // MoveTowards prevents overshoot regardless of frame rate
            characterGO.transform.position = Vector3.MoveTowards(
                characterGO.transform.position,
                destination,
                walkSpeed * Time.deltaTime
            );

            UpdateCharacterAnimation(character.characterData, direction);

            yield return null;
        }
        
        characterGO.transform.position = destination;
        
        NPC npc = characterGO.GetComponent<NPC>();
        if (lucyNPC != null && npc == lucyNPC)
        {
            SetCharacterIdleDown(character.characterData);
            lucyNPC.SetInteractable(true);
            StartCoroutine(WaitForLucyAndDeactivate(characterGO));
        }
        else
        {
            characterGO.SetActive(false);
            Debug.Log($"{characterGO.name} reached their room.");
        }

        Debug.Log($"{characterGO.name} reached their room.");
    }
    
    IEnumerator WaitForLucyAndDeactivate(GameObject lucyGO)
    {
        yield return new WaitUntil(() => NPC.CurrentActiveSpeaker == lucyNPC);
        yield return new WaitUntil(() => NPC.CurrentActiveSpeaker == null);

        lucyNPC.SetInteractable(false);
        lucyGO.SetActive(false);

        Debug.Log("Lucy entered her room.");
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
    
    void SetCharacterIdleDown(CharacterAnimationData character)
    {
        if (character.animator != null)
        {
            character.animator.SetFloat("Speed", 0f);
            character.animator.SetFloat("MoveX", 0f);
            character.animator.SetFloat("MoveY", 0f);
            character.animator.SetFloat("LastMoveX", .01f);
            character.animator.SetFloat("LastMoveY", -1f);
        }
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
}

[System.Serializable]
public class TrainCharacterEntry
{
    public CharacterAnimationData characterData;
    public Transform roomEntryPoint;
}
