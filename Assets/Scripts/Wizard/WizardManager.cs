using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public class WizardTimeAnnouncement
{
    public int minute;
    public AudioClip clip;
}

public class WizardManager : MonoBehaviour
{
    [Header("Player Condition Remarks")]
    [SerializeField] private float remarkCheckInterval = 10f;
    [SerializeField] private float remarkCooldown = 60f;
    [SerializeField] private float remarkChance = 0.25f;

    private float nextRemarkCheck = 0f;
    private AudioClip lastConditionRemark;
    public AudioSource wizardAudioSource;

    public Button InteractionButton;
    public GameObject WizardInteractionUI;

    public List<AudioClip> wizardBuffReplica;
    public List<WizardTimeAnnouncement> wizardTimeAnnouncements;

    public List<AudioClip> hungerRemarks;
    public List<AudioClip> thirstyRemarks;
    public List<AudioClip> hpLoseRemarks;
    private bool pendingReplica;
    private bool pendingSpell;
    private int lastReplicaIndex = -1;
    public void Start()
    {
        GameServices.Instance.timeManager.onWizardTime.AddListener(perMinuteUpdate);
    }

    public void perMinuteUpdate(float minutesLeft)
    {
        var announcement = wizardTimeAnnouncements.Find(
            x => x.minute == Mathf.RoundToInt(minutesLeft)
        );

        if (announcement == null || announcement.clip == null)
            return;

        wizardAudioSource.Stop();
        wizardAudioSource.loop = false;
        wizardAudioSource.clip = announcement.clip;
        wizardAudioSource.Play();

        pendingReplica = minutesLeft > 0;
        pendingSpell = minutesLeft <= 0;
    }

    //called by WizardInteraction button
    public void interactWithWizard()
    {
        GameServices.Instance.player.Root();
        WizardInteractionUI.gameObject.SetActive(true);
    }

    public void finalizeInteractionWithWizard()
    {
        GameServices.Instance.player.UnRoot();
    }

    public void showInteractionButton()
    {
        InteractionButton.gameObject.SetActive(true);
    }

    public float getBuffCost(int timeValue)
    {
        return 10f;
    }

    public void hideInteractionButton()
    {
        InteractionButton.gameObject.SetActive(false);
    }

    private void playRandomReplica()
    {
        if (wizardBuffReplica.Count == 0)
            return;

        int index;

        do
        {
            index = UnityEngine.Random.Range(
                0, wizardBuffReplica.Count);
        }
        while (index == lastReplicaIndex &&
               wizardBuffReplica.Count > 1);

        lastReplicaIndex = index;

        wizardAudioSource.loop = false;
        wizardAudioSource.clip = wizardBuffReplica[index];
        wizardAudioSource.Play();
    }

    public void stopWizardSound()
    {
        pendingReplica = false;
        pendingSpell = false;

        wizardAudioSource.Stop();
        wizardAudioSource.loop = false;
    }

    private void Update()
    {
        if (!pendingReplica && !pendingSpell)
            return;

        if (!Application.isFocused)
            return;

        if (wizardAudioSource.isPlaying)
            return;

        playRandomReplica();

    }
    private void playConditionRemark(List<AudioClip> remarks)
    {
        remarks.RemoveAll(clip => clip == null);

        if (remarks.Count == 0)
            return;

        if (remarks.Count > 1)
            remarks.RemoveAll(clip => clip == lastConditionRemark);

        if (remarks.Count == 0)
            return;

        int index = UnityEngine.Random.Range(0, remarks.Count);

        AudioClip selectedClip = remarks[index];

        lastConditionRemark = selectedClip;

        wizardAudioSource.loop = false;
        wizardAudioSource.clip = selectedClip;
        wizardAudioSource.Play();
    }
    private void FixedUpdate()
    {
        if (Time.time < nextRemarkCheck)
            return;

        nextRemarkCheck = Time.time + remarkCheckInterval;

        if (!Application.isFocused)
            return;

        if (wizardAudioSource.isPlaying)
            return;

        if (pendingReplica || pendingSpell)
            return;

        if (WizardInteractionUI.activeInHierarchy)
            return;

        var stats = GameServices.Instance.player.stats;

        List<AudioClip> availableRemarks = new List<AudioClip>();

        // Hunger
        if (stats.currentHunger <=
            GlobalSettingsManager.PLAYER_HUNGER_THRESHOLD)
        {
            availableRemarks.AddRange(hungerRemarks);
        }

        // Thirst
        if (stats.currentThirst <=
            GlobalSettingsManager.PLAYER_THIRST_THRESHOLD)
        {
            availableRemarks.AddRange(thirstyRemarks);
        }

        // Health
        if (stats.currentHp < stats.maxHp * 0.9f)
        {
            availableRemarks.AddRange(hpLoseRemarks);
        }

        if (availableRemarks.Count == 0)
            return;

        if (UnityEngine.Random.value >= remarkChance)
            return;

        playConditionRemark(availableRemarks);

        nextRemarkCheck = Time.time + remarkCooldown;
    }
}