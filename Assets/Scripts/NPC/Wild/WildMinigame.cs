using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class WildMinigame : MonoBehaviour
{
    [Header("Minigame")]
    [SerializeField] private GameObject minigameVisual;
    [SerializeField] private Image fillBar;
   
    [SerializeField] private float currentFill;
   

    private void Start()
    {
        minigameVisual.gameObject.SetActive(false);
        GameServices.Instance.input.OnMinigame += Input_OnMinigame;
    }

    private void Input_OnMinigame(object sender, System.EventArgs e)
    {
       IncreaseFillBar();
    }

    public void StartMinigame()
    {
        minigameVisual.SetActive(true);
    }
    
    public void StopMinigame()
    {
        minigameVisual.SetActive(false);
        fillBar.fillAmount = 0;
       
    }

    public bool WinCondition()
    {
        
        if (currentFill >= 1)
        {
            currentFill = 0;
            return true;
           
        }
        
        return false;
    }

    

    private void IncreaseFillBar()
    {
        if (minigameVisual.gameObject.activeSelf)
        {

            float randomAmount = Random.Range(1, 3);
            fillBar.fillAmount += randomAmount / 15;
            currentFill = fillBar.fillAmount;
        }
    }
    
}
