using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SabotorIntroductionUI : MonoBehaviour
{
    public TMP_Text costText;
    public Button payButton;

    private void OnEnable()
    {
        costText.text = $"{GameServices.Instance.saboteurManager.saboteurCost:F1}";
        payButton.interactable = GameServices.Instance.player.invetory.CurrentCoins >= GameServices.Instance.saboteurManager.saboteurCost;
    }

    public void paySaboteurCost()
    {
        GameServices.Instance.saboteurManager.prepareContract();
        gameObject.SetActive(false);
    }

    public void walkAway()
    {
        gameObject.SetActive(false);
        GameServices.Instance.saboteurManager.walkAway();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
