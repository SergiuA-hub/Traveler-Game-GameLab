using Unity.VisualScripting;
using UnityEngine;

public class WildNpcMinigame : MonoBehaviour
{
    //zoom in camera 
    [Header("Camera")]
    [SerializeField] private float firstZoom = 3f;
    [SerializeField] private float targetZoom =2f;
    [SerializeField] private float zoomSpeed = 3f;
    [SerializeField] private float initialZoom =4;
    

    [Header("Components")]
    [SerializeField] private GameObject minigameUI;
   
    public void StartMinigame()
    {
        //Zoom in 
        GameServices.Instance.main_camera.orthographicSize = firstZoom;

        GameServices.Instance.main_camera.orthographicSize = 
        Mathf.Lerp(GameServices.Instance.main_camera.orthographicSize,targetZoom,zoomSpeed * Time.deltaTime);

        //Time
        Time.timeScale = 0.5f;
        
        //Set UI
        minigameUI.SetActive(true);

        //Change input 
        GameServices.Instance.gameInput.SetMappingForMinigame();
        //
    }
    public void StopMinigame()
    {
        GameServices.Instance.main_camera.orthographicSize = initialZoom;
        //Set UI
        minigameUI.SetActive(false);
        Time.timeScale = 1f;
        GameServices.Instance.gameInput.SetMappingForPlayer();
    }

    public bool DidReact()
    {
        if(GameServices.Instance.main_camera.orthographicSize == targetZoom)
        {
            return false;
        }
        return true;
    }
}
