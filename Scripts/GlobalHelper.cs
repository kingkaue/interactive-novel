using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;

public class GlobalHelper : MonoBehaviour
{
    public static GlobalHelper Instance { get; private set; }
    
    [Header("Player References")]
    public GameObject player;
    public Player_InputManager playerInputManager;
    public Rigidbody2D playerRb;
    public Player_BasicMovement playerMovement;
    
    [Header("Fade UI")]
    [SerializeField] private Image fadeImage;
    [SerializeField] private float fadeInDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 1.5f;
    
    [Header("Camera")]
    public CinemachineCamera playerCam; // assign PlayerCam here
    private CinemachineCamera currentCam;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else 
            Destroy(gameObject);
    }
    
    void Start()
    {
        currentCam = playerCam;
    }
    
    public void DisablePlayerControl()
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

    public void EnablePlayerControl()
    {
        if (playerInputManager != null)
        {
            playerInputManager.enabled = true;
        }
    }
    
    public IEnumerator FadeIn()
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
    
    public IEnumerator FadeOut()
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
    
    public void SwitchToCamera(CinemachineCamera newCam)
    {
        if (newCam == null || newCam == currentCam) return;

        if (currentCam != null)
            currentCam.enabled = false;

        newCam.enabled = true;
        currentCam = newCam;
    }
}
