using UnityEngine;

public class SaboteurManager : MonoBehaviour
{
    public float saboteurCost;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        saboteurCost = 100f;   
    }

    public void prepareContract()
    {
        if(GameServices.Instance.player.invetory.CurrentCoins < saboteurCost)
            return;

        GameServices.Instance.player.invetory.CurrentCoins -= saboteurCost;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
