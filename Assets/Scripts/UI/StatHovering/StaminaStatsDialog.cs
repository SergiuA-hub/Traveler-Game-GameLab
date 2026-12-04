using TMPro;
using UnityEngine;

public class StaminaStatsDialog : MonoBehaviour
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
        weatherStat.SetActive(true);
        hungerStat.SetActive(true);
        thirstStat.SetActive(true);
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
        statsTitle.text = "STAMINA";
        float baseDrain = 0f;
        float thirsP = GameServices.Instance.player.stats.currentThirst < GlobalSettingsManager.PLAYER_THIRST_THRESHOLD ? GameServices.Instance.player.stats.THIRST_PENALTY : 0f;
        thirsP = thirsP * 100f; // Convert to percentage
        float hungerP = GameServices.Instance.player.stats.currentHunger < GlobalSettingsManager.PLAYER_HUNGER_THRESHOLD ? GameServices.Instance.player.stats.HUNGER_PENALTY : 0f;
        hungerP = hungerP * 100f; // Convert to percentage

        float weatherP = (GameServices.Instance.player.stats.WEATHER_STAMINA_DRAIN_MODIFIER - 1f) * 100f;

        if (GameServices.Instance.player.move.IsMoving())
        {
            baseDrain = GameServices.Instance.player.stats.STAMINA_DRAIN_PER_H;
            baseStat = $"<b>BASE Walking:</b> {baseDrain:F2}";
            baseStatText.text = baseStat;
        }
        else
        {
            baseDrain = GameServices.Instance.player.stats.BASE_STAMINA_IDLE_DRAIN;
            baseStat = $"<b>BASE Idle:</b> {baseDrain:F2}";
            baseStatText.text = baseStat;
        }

        

        string sign = weatherP > 0f ? "+" : "";
        weatherStatValue.text = $"{sign}{weatherP:F0}%";
        weatherStatCondition.text = $"{GameServices.Instance.weatherManager.currentWeather.ToString().ToUpper()}";

        sign = hungerP > 0f ? "+" : "";
        hungerStatValue.text = $"{sign}{hungerP:F0}%";
        string hugnerState = GameServices.Instance.player.stats.currentHunger < GlobalSettingsManager.PLAYER_HUNGER_THRESHOLD ? "Hungry" : "Feed";
        hungerStatCondition.text = $"{hugnerState}";

        sign = thirsP > 0f ? "+" : "";
        thirstStatValue.text = $"{sign}{thirsP:F0}%";
        string thirstState = GameServices.Instance.player.stats.currentThirst < GlobalSettingsManager.PLAYER_THIRST_THRESHOLD ? "Thirsty" : "Hydrated";
        thirstStatCondition.text = $"{thirstState}";

        statTotal = $"<b>TOTAL DRAIN:</b> {GameServices.Instance.player.staminDropPerHour:F2}";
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
