using System;
using UnityEngine;

public class SaboteurManager : MonoBehaviour
{
    public SaboteurDocumentSelectionUI documentSelectionUI;
    public SignatureLine forgedSignature;
    public float saboteurCost;
    public float documentSuccessRate;
    public float baseSuccessRate = 0.2f;
    public float maxSignatureSuccessRate = 0.7f;
    public GameObject saboteurIntroductionUI;
    public GameObject orderDocumentUI;
    private string orderSettlementName;
    private string orderResourceName;
    private string orderOperationName;
    public GameObject saboteurNpc;
    private bool firstInteraction = true;
    public AudioClip saboteurIntro;
    public int saboteurCooldown = 7;
    public int currentCooldown = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        saboteurCost = 1f;
        saboteurNpc.GetComponent<Npc>().setNpcManager(GameServices.Instance.npcManager, GameServices.Instance.timeManager);

        GameServices.Instance.timeManager.onDayChanged.AddListener(dayChanged);
    }

    private void OnDestroy()
    {
        GameServices.Instance.timeManager.onDayChanged.RemoveListener(dayChanged);
    }

    private void dayChanged(DateTime t)
    {
        if(saboteurNpc.GetComponent<Npc>().interested)
        {
            return;
        }

        if (currentCooldown > 0)
        {
            currentCooldown--;
        }
        else
        {
            saboteurNpc.GetComponent<Npc>().interested = true;
        }
    }
    public float getDocumentSuccessRate()
    {
        return Mathf.Clamp(
            baseSuccessRate + forgedSignature.signatureAuthenticity / 100f * maxSignatureSuccessRate,
            0f,
            1f
        );
    }

    public void setOrderDetails(string settlementName, string resourceName, string operationName)
    {
        orderSettlementName = settlementName;
        orderResourceName = resourceName;
        orderOperationName = operationName;
    }

    public void showSaboteurIntro()
    {
        if (firstInteraction)
        {
            GameServices.Instance.soundManager.playSound(saboteurIntro,GetComponent<AudioSource>());
        }
        firstInteraction = false;
        saboteurIntroductionUI.SetActive(true);
        orderDocumentUI.SetActive(false);
    }

    public void walkAway()
    {
        saboteurIntroductionUI.SetActive(false);
        orderDocumentUI.SetActive(false);
        GameServices.Instance.soundManager.stopSound(GetComponent<AudioSource>());
    }

    public void prepareContract()
    {
        orderSettlementName = "";
        orderResourceName = "";
        orderOperationName = "";

        saboteurIntroductionUI.SetActive(false);
        orderDocumentUI.SetActive(true);
        if (GameServices.Instance.player.invetory.CurrentCoins < saboteurCost)
            return;

        GameServices.Instance.player.invetory.CurrentCoins -= saboteurCost;
        GameServices.Instance.soundManager.stopSound(GetComponent<AudioSource>());
    }

    public void showFinalContract(SignatureLine signatureLine)
    {
        forgedSignature = signatureLine;
        documentSelectionUI.finalizeSignature();
    }

    public void finalizeContract()
    {
        float successRate = getDocumentSuccessRate();
        float randomValue = UnityEngine.Random.value;

        Debug.Log(
            $"Signature Authenticity: {forgedSignature.signatureAuthenticity:F1}% | " +
            $"Success Rate: {successRate:P1} | " +
            $"Random Roll: {randomValue:P1} | " +
            $"Result: {(randomValue <= successRate ? "SUCCESS" : "FAIL")}"
        );
        if (randomValue <= successRate)
        {
            Debug.Log("Order successful!");
            foreach (var settlement in GameServices.Instance.settlementManager.settlements)
            {
                if (settlement.settlementName != orderSettlementName)
                    continue;
                
                    if(orderOperationName == "Increase Stock")
                    {
                    settlement.operateStock(orderResourceName, 1.5f);
                    }
                    else if (orderOperationName == "Decrease Stock")
                    {
                        settlement.operateStock(orderResourceName, 0.5f);
                    }                
                Debug.Log($"Added {orderResourceName} to {orderSettlementName}");
            }
            saboteurNpc.GetComponent<Npc>().chatBubble.Show("Contract completed successfully! Check settlement to see the results.", 5f);
        }
        else
        {
            foreach (var settlement in GameServices.Instance.settlementManager.settlements)
            {
                settlement.reputation -= 25f;
                saboteurNpc.GetComponent<Npc>().chatBubble.Show("You have failed the contract! The settlement's reputation has decreased.", 5f);
            }
        }

        saboteurCost = 100f;
        saboteurNpc.GetComponent<Npc>().interested = false;
        currentCooldown = saboteurCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
