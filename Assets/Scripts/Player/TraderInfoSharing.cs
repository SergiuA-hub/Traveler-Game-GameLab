using System.Collections.Generic;
using UnityEngine;

public class TraderInfoSharing : MonoBehaviour
{
    public NpcStatBubble npcStatsBubble;

    public Sprite hungerStatInfo;
    public Sprite thirstStatInfo;
    public Sprite hpStatInfo;

    [SerializeField] private float checkInterval = 10f;
    [SerializeField] private float bubbleCooldown = 30f;
    [SerializeField] private float bubbleDuration = 2f;

    private float nextCheckTime;
    private float nextBubbleTime;

    private readonly List<Sprite> availableStatInfos = new();

    void Start()
    {
        nextCheckTime = Time.time + checkInterval;
    }

    void Update()
    {
        if (Time.time < nextCheckTime)
            return;

        nextCheckTime = Time.time + checkInterval;

        if (Time.time < nextBubbleTime)
            return;

        CheckStats();
    }

    private void CheckStats()
    {
        var stats = GameServices.Instance.player.stats;

        availableStatInfos.Clear();

        // Hunger
        if (stats.currentHunger <=
            GlobalSettingsManager.PLAYER_HUNGER_THRESHOLD)
        {
            availableStatInfos.Add(hungerStatInfo);
        }

        // Thirst
        if (stats.currentThirst <=
            GlobalSettingsManager.PLAYER_THIRST_THRESHOLD)
        {
            availableStatInfos.Add(thirstStatInfo);
        }

        // Health
        if (stats.currentHp < stats.maxHp * 0.9f)
        {
            availableStatInfos.Add(hpStatInfo);
        }

        if (availableStatInfos.Count == 0)
            return;

        Sprite selectedStat = availableStatInfos[
            Random.Range(0, availableStatInfos.Count)
        ];

        npcStatsBubble.Show(selectedStat, bubbleDuration);

        nextBubbleTime = Time.time + bubbleCooldown;
    }
}