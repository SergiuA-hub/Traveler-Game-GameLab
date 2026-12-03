using Unity.VisualScripting;
using UnityEngine;

public class WildNpcMinigame : MonoBehaviour
{
    //zoom in camera 
    [Header("Camera")]
    [SerializeField] private float targetZoom =2f;
    [SerializeField] private float zoomSpeed = 0.2f;
    //UI for   'A' and  'D'

    [Header("Components")]
    [SerializeField] private GameObject minigameUI;
    

    private void Awake()
    {
    }
    public void StartMinigame()
    {
        //Zoom in 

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

        //Set UI
        minigameUI.SetActive(false);
        Time.timeScale = 0.5f;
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
