using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class InventoryDisplayUI : MonoBehaviour
{
    public TraderNotesUI traderNotesUI;

    public GameObject ItemPrefab;
    public GameObject ItemList;
    public Slider weightSlider;
    public Slider capSlider;
    public TextMeshProUGUI weightTxt; 
    public TextMeshProUGUI capTxt;
    public TextMeshProUGUI moneyDisplay;

    //Current Item Display
    public InventoryItem currentInventoryItem;
    public GameObject currentSelectedItemPanel;
    public Image currentItemIcon;
    public TextMeshProUGUI currentItemName;
    public TextMeshProUGUI currrntItemWeight;
    public TextMeshProUGUI currrntItemVolume;
    public TextMeshProUGUI currrntItemAveragePrice;
    public TextMeshProUGUI currentItemTextAmount;
    [SerializeField] private int currentItemAmount=1;



    private void OnEnable()
    {
        currentSelectedItemPanel.SetActive(false);

        GameServices.Instance.player.invetory.HandleWeightAndVolume();
        foreach (var item in GameServices.Instance.player.invetory.Inventory)
        {
            GameObject go = Instantiate(ItemPrefab, ItemList.transform);
            go.GetComponent<DisplayInventoryItem>().Setup(item,this);
            SetCurrentIventoryItem(item, false);
        }
        weightTxt.text = GameServices.Instance.player.invetory.currentWeight.ToString() + "/" + GameServices.Instance.player.stats.maxWeight.ToString();
        weightSlider.maxValue = GameServices.Instance.player.stats.maxWeight;
        weightSlider.minValue = 0;
        weightSlider.value = GameServices.Instance.player.invetory.currentWeight;
        

        capTxt.text = GameServices.Instance.player.invetory.currentVolume.ToString() + "/" + GameServices.Instance.player.stats.maxVolume.ToString();
        capSlider.value = GameServices.Instance.player.invetory.currentVolume;
        capSlider.maxValue = GameServices.Instance.player.stats.maxVolume;
        capSlider.minValue = 0;

        moneyDisplay.text = GameServices.Instance.player.invetory.CurrentCoins.ToString();
    }

    void Start()
    {
        if (GameServices.Instance.player == null)
            Debug.LogError("ERROR");

        GameServices.Instance.player = GameServices.Instance.player;
        GameServices.Instance.player.invetory = GameServices.Instance.player.invetory;
    }
    
    
    private void OnDisable()
    {
        foreach (Transform go in ItemList.transform)
        {
            Destroy(go.gameObject);
        }
    }
    public void SetCurrentIventoryItem(InventoryItem inventoryItem, bool updateNotes = true)
    {
        currentItemIcon.sprite =inventoryItem.resourceSO.sprite;
        currentItemName.text = inventoryItem.resourceSO.itemName;
        
        //Values Display
        currrntItemVolume.text = (inventoryItem.resourceSO.volume * currentItemAmount).ToString();
        currrntItemWeight.text = (inventoryItem.resourceSO.weight * currentItemAmount).ToString();
        currrntItemAveragePrice.text = inventoryItem.averageValue.ToString();
        currentInventoryItem = inventoryItem;
        currentSelectedItemPanel.SetActive(true);

        if(updateNotes)
        {
            traderNotesUI.applyResourceFilter(inventoryItem.resourceSO.itemName);
        }
    }
    

    public void ChangeCurrentItemAmount()
    {
        if (currentItemAmount ==1)
        {
            
            currentItemAmount = currentInventoryItem.amount;
            currentItemTextAmount.text = currentInventoryItem.amount.ToString();
        }
        else
        {
            currentItemAmount = 1;
            currentItemTextAmount.text = "1";
        }
        SetCurrentIventoryItem(currentInventoryItem);

    }
 
    
    public void ExitInventory()
    {
        currentInventoryItem = null;
        currentItemIcon.sprite = null;
        currentItemName.text ="";
        currrntItemWeight.text = "";
        currrntItemVolume.text = "";
        currrntItemAveragePrice.text = "";
        currentItemTextAmount.text = "1";
}
}
