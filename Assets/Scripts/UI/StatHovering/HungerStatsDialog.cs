using TMPro;
using UnityEngine;

public class HungerStatsDialog : MonoBehaviour
{
    public TMP_Text statsTitle;
    public TMP_Text baseStatText;

    public GameObject backpackStat;
    public TMP_Text backpackStatCondition;
    public TMP_Text backpackStatValue;

    public GameObject roadStat;
    public TMP_Text roadStatCondition;
    public TMP_Text roadStatValue;

    public GameObject weatherStat;
    public TMP_Text weatherStatCondition;
    public TMP_Text weatherStatValue;

    public GameObject seasonStat;
    public TMP_Text seasonStatCondition;
    public TMP_Text seasonStatValue;

    public GameObject hungerStat;
    public TMP_Text hungerStatCondition;
    public TMP_Text hungerStatValue;

    public GameObject thirstStat;
    public TMP_Text thirstStatCondition;
    public TMP_Text thirstStatValue;

    public TMP_Text statTotalText;
    private string title = "Stamina";
    private string baseStat = "";
    private string details = "";
    private string statTotal = "";
    private bool isShowing;

    private void OnEnable()
    {
        enableStats();
        updateStatDetails();
        isShowing = true;
    }

    public void disbleAll()
    {
        backpackStat.SetActive(false);
        roadStat.SetActive(false);
        weatherStat.SetActive(false);
        seasonStat.SetActive(false);
        hungerStat.SetActive(false);
        thirstStat.SetActive(false);
    }

    public void enableStats()
    {
        disbleAll();

        seasonStat.SetActive(true);
    }

    private void OnDisable()
    {
        disbleAll();
        isShowing = false;
    }

    public void updateStatDetails()
    {
        baseStat = "";
        details = "";
        statTotal = "";
        statsTitle.text = "HUNGER";
        float baseDrain = 0f;

        float weatherP = (GameServices.Instance.player.stats.WEATHER_STAMINA_DRAIN_MODIFIER - 1f) * 100f;
        float seasonP = (GameServices.Instance.player.stats.SEASON_HUNGER_MODIFIER - 1f) * 100f;

        //if (GameServices.Instance.player.move.IsMoving())
        //{
        //    baseDrain = 1f;
        //}
        //else
        //{
        //    baseDrain = 0.1f;
        //}
        baseDrain = GameServices.Instance.player.stats.HUNGER_DRAIN_PER_H;
        baseStat = $"<b>BASE:</b> {baseDrain:F2}";
        baseStatText.text = baseStat;

        string sign = seasonP > 0f ? "+" : "";
        seasonStatValue.text = $"{sign}{seasonP:F0}%";
        seasonStatCondition.text = $"{GameServices.Instance.weatherManager.currentSeason.ToString().ToUpper()}";

        statTotal = $"<b>TOTAL DRAIN:</b> {GameServices.Instance.player.hungerDropPerHour:F2}";
        statTotalText.text = statTotal;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!isShowing)
        {
            return;
        }

        updateStatDetails();
    }
}
