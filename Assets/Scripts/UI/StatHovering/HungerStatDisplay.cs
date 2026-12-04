using UnityEngine;
using UnityEngine.EventSystems;

public class HungerStatDisplay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject dialog;
    public void OnPointerEnter(PointerEventData eventData)
    {
        dialog.gameObject.SetActive(true);
        enableHunger();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        dialog.gameObject.SetActive(false);
        disbleAll();
    }
    public void enableHunger()
    {
        dialog.GetComponent<HungerStatsDialog>().enabled = true;
    }

    public void disbleAll()
    {
        dialog.GetComponent<StaminaStatsDialog>().enabled = false;
        dialog.GetComponent<HungerStatsDialog>().enabled = false;
        dialog.GetComponent<ThirstStatsDialog>().enabled = false;
        dialog.GetComponent<SpeedStatsDialog>().enabled = false;
    }
}
