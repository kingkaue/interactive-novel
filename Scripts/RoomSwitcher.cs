using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Unity.Cinemachine;

public class RoomSwitcher : MonoBehaviour, IInteractable
{

    [SerializeField] private Transform destinationRoom;
    [SerializeField] private bool bCanEnterRoom;
    [SerializeField] private Collider2D roomCameraBounds;
    [SerializeField] private CinemachineCamera newRoomCam;
    private GlobalHelper globalHelper;

    void Awake()
    {
        globalHelper = GlobalHelper.Instance;
    }
    
    public void Interact()
    {
        if (destinationRoom != null)
        {
            StartCoroutine(MovePlayer());
        }
    }

    public bool bCanInteract()
    {
        return bCanEnterRoom;
    }

    IEnumerator MovePlayer()
    {
        globalHelper.DisablePlayerControl();
        yield return StartCoroutine(globalHelper.FadeOut());

        globalHelper.player.transform.position = destinationRoom.position;
        globalHelper.SwitchToCamera(newRoomCam);
        yield return new WaitForSeconds(2.0f);
        
        yield return StartCoroutine(globalHelper.FadeIn());
        globalHelper.EnablePlayerControl();
    }
}
