using System.Collections.Generic;
using UnityEngine;

public class BuyerNpc : MonoBehaviour, INpcInteraction
{
    public Npc npc;
    private float maxCoins;
    public float currenCoins;
    public float priceMultiplier;
    public void Interact()
    {
        Debug.Log("INTERACT WITH BUYER");
        if (!npc.interested)
        {
            npc.showNotCurious();
            return;
        }
        GameServices.Instance.buyerNpcUI.Open(this);
        // Open buyer screen
    }

    private void Start()
    {
        npc = GetComponent<Npc>();
        if (npc == null)
        {
            Debug.LogError(
                $"BuyerNpc de pe {name} nu are componenta Npc pe același GameObject.",
                this
            );
        }
        maxCoins = Random.Range(1, 100);
        priceMultiplier = Random.Range(0.8f, 1.2f);
        currenCoins = maxCoins;
    }
}