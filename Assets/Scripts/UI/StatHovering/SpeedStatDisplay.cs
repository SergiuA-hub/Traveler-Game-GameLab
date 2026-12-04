using UnityEngine;
using UnityEngine.EventSystems;

public class SpeedStatDisplay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject dialog;
    public void OnPointerEnter(PointerEventData eventData)
    {
        dialog.gameObject.SetActive(true);
        enableSpeed();
        //dialog.showStats("Speed", "This stat represents how fast your character can move. Higher speed allows for quicker travel and evasion.");
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        dialog.gameObject.SetActive(false);
        disbleAll();
    }

    public void enableSpeed()
    {
        dialog.GetComponent<SpeedStatsDialog>().enabled = true;
    }

    public void disbleAll()
    {
        dialog.GetComponent<StaminaStatsDialog>().enabled = false;
        dialog.GetComponent<HungerStatsDialog>().enabled = false;
        dialog.GetComponent<ThirstStatsDialog>().enabled = false;
        dialog.GetComponent<SpeedStatsDialog>().enabled = false;
    }
}
