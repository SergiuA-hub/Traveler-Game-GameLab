using UnityEngine;

public class SleepingTent : MonoBehaviour
{
    public float sleepCost;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Handle player entering the sleeping tent
            if(GameServices.Instance.uiManager.sleepButton != null)
            {
                GameServices.Instance.uiManager.sleepButton.gameObject.SetActive(true);
                GameServices.Instance.uiManager.sleepButton.interactable = GameServices.Instance.player.invetory.CurrentCoins > sleepCost;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (GameServices.Instance.uiManager.sleepButton != null)
            {
                GameServices.Instance.uiManager.sleepButton.gameObject.SetActive(false);
            }
        }
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sleepCost = 10f; // Set the sleep cost to 10 coins
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
