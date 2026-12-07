using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SaboteurDocumentSelectionUI : MonoBehaviour
{
    public TMP_Dropdown settlementsList;
    public TMP_Dropdown resourcesList;
    public TMP_Dropdown operationList;
    public GameObject forgetyStatus;
    public Button forgeSignature;
    public GameObject UnsignedSignaturePanel;
    public GameObject signaturePanel;
    public GameObject orderSuccessRatePanel;
    public TMP_Text orderSuccessRateText;
    //public SignatureLine finalSignature;
    public GameObject arrowSequencePanel;
    public SignatureManager signatureManager;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Start()
    {
        resetDocument();
    }

    public void resetDocument()
    {
        UnsignedSignaturePanel.SetActive(true);
        signaturePanel.SetActive(false);
        forgeSignature.gameObject.SetActive(true);
        arrowSequencePanel.SetActive(false);
        forgetyStatus.SetActive(false);
        orderSuccessRatePanel.SetActive(false);
        forgeSignature.interactable = false;

        settlementsList.ClearOptions();

        settlementsList.options.Add(
            new TMP_Dropdown.OptionData("Select Settlement")
        );

        foreach (var settlement in GameServices.Instance.settlementManager.settlements)
        {
            settlementsList.options.Add(new TMP_Dropdown.OptionData(settlement.settlementName));
        }

        settlementsList.value = 0;
        settlementsList.RefreshShownValue();

        settlementsList.value = 0;
        resourcesList.value = 0;
        operationList.value = 0;

        settlementsList.interactable = true;
        resourcesList.interactable = true;
        operationList.interactable = true;
    }

    private void OnEnable()
    {
        resetDocument();
    }

    public void settlementSelected()
    {
        int selectedIndex = settlementsList.value;
        string selectedSettlement = settlementsList.options[selectedIndex].text;

        resourcesList.ClearOptions();
        resourcesList.options.Add(new TMP_Dropdown.OptionData("Select Resource"));

        foreach (var settlement in GameServices.Instance.settlementManager.settlements)
        {
            if (settlement.settlementName != selectedSettlement)
                continue;
            Debug.Log($"SHOULD SHOW DATA FOR {selectedSettlement}");
            
            foreach(var res in settlement.defaultSettlementData.production)
            {
                resourcesList.options.Add(new TMP_Dropdown.OptionData(res.resource.itemName));
            }

            foreach (var res in settlement.defaultSettlementData.consumption)
            {
                resourcesList.options.Add(new TMP_Dropdown.OptionData(res.resource.itemName));
            }
            break;
        }

        resourcesList.value = 0;
        operationList.value = 0;
        resourcesList.RefreshShownValue();
    }

    public void resourceDropdownSelected()
    {
        forgeSignature.interactable = resourcesList.value != 0 && operationList.value != 0;
        operationList.value = 0;
    }

    public void operationDropdownSelected()
    {
        forgeSignature.interactable = resourcesList.value != 0 && operationList.value != 0;
    }

    public void startForgeSignature()
    {
        forgeSignature.gameObject.SetActive(false);
        UnsignedSignaturePanel.SetActive(false);
        forgetyStatus.SetActive(true);
        signaturePanel.SetActive(true);
        arrowSequencePanel.SetActive(true);
        signatureManager.StartSignature();

        settlementsList.interactable = false;
        resourcesList.interactable = false;
        operationList.interactable = false;

        string selectedSettlement = settlementsList.options[settlementsList.value].text;
        string selectedResource = resourcesList.options[resourcesList.value].text;
        string selectedOperation = operationList.options[operationList.value].text;
        GameServices.Instance.saboteurManager.setOrderDetails(selectedSettlement, selectedResource, selectedOperation);
    }

    public void finalizeSignature()
    {
        arrowSequencePanel.SetActive(false);
        forgeSignature.gameObject.SetActive(false);
        orderSuccessRatePanel.SetActive(true);
        forgetyStatus.SetActive(false);

        orderSuccessRateText.text = $"Document Success Rate: {GameServices.Instance.saboteurManager.getDocumentSuccessRate() * 100f:F0}%";
    }

    public void submitorder()
    {
        this.gameObject.SetActive(false);
        GameServices.Instance.saboteurManager.finalizeContract();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
