using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using UnityEngine.EventSystems;

public class StaminaStatDisplay : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameObject dialog;

    public void OnPointerEnter(PointerEventData eventData)
    {
        enableStamina();
        dialog.gameObject.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        dialog.gameObject.SetActive(false);
        disbleAll();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialog.gameObject.SetActive(false);
        disbleAll();
    }

    public void enableStamina()
    {
        dialog.GetComponent<StaminaStatsDialog>().enabled = true;
    }

    public void disbleAll()
    {
        dialog.GetComponent<StaminaStatsDialog>().enabled = false;
        dialog.GetComponent<HungerStatsDialog>().enabled = false;
        dialog.GetComponent<ThirstStatsDialog>().enabled = false;
        dialog.GetComponent<SpeedStatsDialog>().enabled = false;
    }
}


public class StatDisplay
{
    public float baseValue;
    public List<StatModifier> modifiers = new List<StatModifier>();
    public float total;
}

public class StatModifier
{
    public StatType statType;
    public float percentage;
}
public enum StatType
{
    Stamina,
    Hunger,
    Thirst,
    Speed
}