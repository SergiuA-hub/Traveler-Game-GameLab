using UnityEngine;
using UnityEngine.EventSystems;

public class ThirstStatDisplay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject dialog;

    public void OnPointerEnter(PointerEventData eventData)
    {
        dialog.gameObject.SetActive(true);
        enableThirst();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        dialog.gameObject.SetActive(false);
        disbleAll();
    }

    public void enableThirst()
    {
        dialog.GetComponent<ThirstStatsDialog>().enabled = true;
    }

    public void disbleAll()
    {
        dialog.GetComponent<StaminaStatsDialog>().enabled = false;
        dialog.GetComponent<HungerStatsDialog>().enabled = false;
        dialog.GetComponent<ThirstStatsDialog>().enabled = false;
        dialog.GetComponent<SpeedStatsDialog>().enabled = false;
    }
}
