using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public class SpeedStatsDialog : MonoBehaviour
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
        
        backpackStat.SetActive(true);
        roadStat.SetActive(true);
        weatherStat.SetActive(true);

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
        statsTitle.text = "SPEED";
        
        float weatherP = (GameServices.Instance.player.stats.WEATHER_SPEED_MODIFIER - 1f) * 100f;

        float baseDrain = GlobalSettingsManager.PLAYER_BASE_SPEED;
        if (GameServices.Instance.player.stats.currentStamina < 0.01f)
        {
            baseDrain = GameServices.Instance.player.stats.exhaustSpeed;
        }
        else
        {
            //baseDrain = GlobalSettingsManager.PLAYER_BASE_SPEED;
            baseDrain = GameServices.Instance.player.stats.maxBaseSpeed;
        }

        

        baseStat = $"<b>BASE Speed:</b> {baseDrain:F2}";
        baseStatText.text = baseStat;

        float heavyCondition = (GameServices.Instance.player.stats.currentWeightModifier -1f) * 100f;
        string sign = heavyCondition > 0f ? "+" : "";
        backpackStatValue.text = $"{sign}{heavyCondition:F0}%";

        string roadConditon = GameServices.Instance.player.stats.terrainSpeedModifier != 1f ? "OFF ROAD" : "ON ROAD";
        roadStatCondition.text = $"{roadConditon}";
        float roadP = (GameServices.Instance.player.stats.terrainSpeedModifier - 1f) * 100f;
        sign = roadP > 0f ? "+" : "";
        roadStatValue.text = $"{sign}{roadP:F0}%";


        string heavyConditionText;

        if (Mathf.Approximately(GameServices.Instance.player.stats.currentWeightModifier, GameServices.Instance.player.stats.TierIMoveModifier))
        {
            heavyConditionText = "NORMAL";
        }
        else if (Mathf.Approximately(GameServices.Instance.player.stats.currentWeightModifier, GameServices.Instance.player.stats.TierIIMoveModifier))
        {
            heavyConditionText = "LIGHT";
        }
        else
        {
            heavyConditionText = "HEAVY";
        }

        backpackStatCondition.text = heavyConditionText;

        sign = weatherP > 0f ? "+" : "";
        weatherStatValue.text = $"{sign}{weatherP:F0}%";
        weatherStatCondition.text = $"{GameServices.Instance.environmentManager.currentWeather.ToString().ToUpper()}";

        float speed = GameServices.Instance.player.stats.MaxSpeed * GameServices.Instance.player.stats.terrainSpeedModifier * GameServices.Instance.player.stats.currentWeightModifier * GameServices.Instance.player.stats.WEATHER_SPEED_MODIFIER;
        statTotal = $"<b>Max Speed:</b> {speed:F2}";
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
