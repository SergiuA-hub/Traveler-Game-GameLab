using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class BuyerNpcUI : MonoBehaviour
{
    private BuyerNpc buyer;
    public GameObject tradeGoodList;
    public GameObject tradeGoodPrefab;
    public TMP_Text buyerCoins;
    private TradeGoodPrefab selectedTrageGood;

    public GameObject selectedItemPanel;
    public Image selectedGoodIcon;
    public TMP_Text selectedGoodBasePrice;
    public TMP_Text selectedGoodTraderPrice;
    public TMP_Text selectedGoodWeight;
    public TMP_Text selectedGoodSize;
    public Slider weightSlider;
    public TMP_Text weightValue;
    public Slider sizeSlider;
    public TMP_Text volumeValue;
    public TMP_Text traderCoins;
    public GameObject resourcesPanel;
    public Button sellButton;
    public void Open(BuyerNpc buyer)
    {
        Debug.Log("Open Buyer UI");
        this.buyer = buyer;

        buyer.npc.Root();
        GameServices.Instance.player.Root();

        refreshTradeGoods();
        
        resourcesPanel.SetActive(true);
        
        selectedItemPanel.SetActive(false);
        updateInventoryData();
        Debug.Log($"Buyer UI opened for multiplier: {buyer.priceMultiplier}");
        buyerCoins.text = $"{buyer.currenCoins:F1}";

        gameObject.SetActive(true);
    }

    public void OnDisable()
    {
        if(buyer != null)
            buyer.npc.UnRoot();
        
        if (GameServices.Instance.player == null)
            return;

        GameServices.Instance.player.UnRoot();
    }

    public void refreshTradeGoods()
    {
        clearGoodsList();

        foreach(var res in GameServices.Instance.player.invetory.Inventory)
        {
            GameObject go = Instantiate(tradeGoodPrefab, tradeGoodList.transform);
            float price = Mathf.Round(res.resourceSO.baseValue * buyer.priceMultiplier * 10f) / 10f;
            TradeGood good = new TradeGood(res.resourceSO, res.amount, price);
            go.GetComponent<TradeGoodPrefab>().setup(good, this);
        }
    }

    public void clearGoodsList()
    {
        foreach(Transform good in tradeGoodList.transform)
        {
            Destroy(good.gameObject);
        }
    }

    public void itemSelected(TradeGoodPrefab tradeGood)
    {
        selectedTrageGood = tradeGood;

        selectedGoodIcon.sprite = selectedTrageGood.tradeGood.resource.sprite;
        selectedGoodBasePrice.text = $"{selectedTrageGood.tradeGood.resource.baseValue}";
        selectedGoodTraderPrice.text = $"{selectedTrageGood.tradeGood.price}";
        selectedGoodWeight.text = $"{selectedTrageGood.tradeGood.resource.weight}";
        selectedGoodSize.text = $"{selectedTrageGood.tradeGood.resource.volume}";
        selectedItemPanel.SetActive(true);

        sellButton.interactable = selectedTrageGood.tradeGood.amount > 0 && buyer.currenCoins >= selectedTrageGood.tradeGood.price;
    }

    public void updateInventoryData()
    {
        if (GameServices.Instance.player == null)
            return;

        weightSlider.maxValue = GameServices.Instance.player.stats.maxWeight;
        sizeSlider.maxValue = GameServices.Instance.player.stats.maxVolume;

        weightSlider.value = GameServices.Instance.player.invetory.currentWeight;
        weightValue.text = $"{GameServices.Instance.player.invetory.currentWeight} / {GameServices.Instance.player.stats.maxWeight}";

        sizeSlider.value = GameServices.Instance.player.invetory.currentVolume;
        volumeValue.text = $"{GameServices.Instance.player.invetory.currentVolume} / {GameServices.Instance.player.stats.maxVolume}";
        traderCoins.text = $"{GameServices.Instance.player.invetory.CurrentCoins:F1}";
    }

    public void tradeSelectedItem()
    {
        if (selectedTrageGood.tradeGood.amount <= 0)
            return;

        if (GameServices.Instance.player.invetory.CurrentCoins < selectedTrageGood.tradeGood.price)
            return;

        if(GameServices.Instance.player.invetory.CanCarry(selectedTrageGood.tradeGood.resource.volume, selectedTrageGood.tradeGood.resource.weight))
        {
            GameServices.Instance.player.invetory.tradeIn(selectedTrageGood.tradeGood.resource, selectedTrageGood.tradeGood.price,1);
            selectedTrageGood.tradeGood.amount--;
            if(selectedTrageGood.tradeGood.amount <= 0)
            {
                selectedItemPanel.SetActive(false);                
                selectedTrageGood = null;

                refreshTradeGoods();
            }
            else selectedTrageGood.updateQty();
            buyer.npc.interested = false;
        }
        updateInventoryData();
    }

    public void updateTraderData()
    {
        buyerCoins.text = $"{buyer.currenCoins:F1}";
        sellButton.interactable = selectedTrageGood != null && selectedTrageGood.tradeGood.amount > 0 && buyer.currenCoins >= selectedTrageGood.tradeGood.price;

        foreach (Transform good in tradeGoodList.transform)
        {
            TradeGoodPrefab tradeGoodPrefab = good.GetComponent<TradeGoodPrefab>();
            if (tradeGoodPrefab != null)
            {
                tradeGoodPrefab.updatePrice();
                tradeGoodPrefab.updateQty();
            }
        }
    }

    public void sell()
    {
        buyer.npc.interested = false;

        GameServices.Instance.player.invetory.tradeOut(selectedTrageGood.tradeGood.resource, selectedTrageGood.tradeGood.price, 1);
        buyer.currenCoins -= selectedTrageGood.tradeGood.price;
        selectedTrageGood.tradeGood.amount--;
        selectedTrageGood.updateQty();

        buyerCoins.text = $"{buyer.currenCoins:F1}";
        sellButton.interactable = selectedTrageGood != null && selectedTrageGood.tradeGood.amount > 0 && buyer.currenCoins >= selectedTrageGood.tradeGood.price;

        //updateTraderData();
        updateInventoryData();
    }
}
