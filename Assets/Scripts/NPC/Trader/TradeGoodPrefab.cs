using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TradeGoodPrefab : MonoBehaviour, IPointerClickHandler
{
    public Image goodIcon;

    public TMP_Text resourceName;
    public TMP_Text amount;
    public TMP_Text price;

    public TradeGood tradeGood;
    private TraderNpcUI callbackA;
    private BuyerNpcUI callbackB;
    public void setup(TradeGood tg, TraderNpcUI cb)
    {
        tradeGood = tg;
        callbackA = cb;

        goodIcon.sprite = tradeGood.resource.sprite;
        
        resourceName.text = tradeGood.resource.itemName;
        amount.text = $"{tradeGood.amount}";
        price.text = $"{tradeGood.price:F1}";
    }

    public void setup(TradeGood tg, BuyerNpcUI cb)
    {
        tradeGood = tg;
        callbackB = cb;

        goodIcon.sprite = tradeGood.resource.sprite;

        resourceName.text = tradeGood.resource.itemName;
        amount.text = $"{tradeGood.amount}";
        price.text = $"{tradeGood.price:F1}";
    }

    public void updateQty()
    {
        amount.text = $"{tradeGood.amount}";
    }

    public void updatePrice()
    {
        price.text = $"{tradeGood.price:F1}";
    }

    public void goodSelected()
    {
        if(callbackA != null)
            callbackA.itemSelected(this);
        else if (callbackB != null)
            callbackB.itemSelected(this);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        goodSelected();
    }
}
