using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum CampItem
{
    None,
    CookingPot,
    SleepingBag,
    Backpack,
    Cart,
    FireCamp,
    Guest,
    Shelter
}

[Serializable]
public class CampStats
{
    [Header("Fire")]
    [Range(1, 5)]
    public int fireLevel = 1;

    [Header("Shelter")]
    [Range(1, 5)]
    public int shelterLevel = 1;    

    [Header("Cargo Safety")]
    [Range(1, 5)]
    public int cargoSafetyLevel = 1;

    [Range(1, 5)]
    public int traderWellbeingLevel = 1;

    public float sleepQuality;
    public float staminaRestoreRatio;
    public const int MIN_FIRE_LEVEL = 1;
    public const int MAX_FIRE_LEVEL = 5;
    
    public const int MIN_SHELTER_LEVEL = 1;
    public const int MAX_SHELTER_LEVEL = 5;

    public const int MIN_CARGO_SAFETY_LEVEL = 1;
    public const int MAX_CARGO_SAFETY_LEVEL = 5;

    public const int MIN_TRADER_WELLBEING_LEVEL = 1;
    public const int MAX_TRADER_WELLBEING_LEVEL = 5;

    public void resetStats()
    {
        fireLevel = MIN_FIRE_LEVEL;
        shelterLevel = MIN_SHELTER_LEVEL;
        cargoSafetyLevel = MIN_CARGO_SAFETY_LEVEL;
        traderWellbeingLevel = MIN_TRADER_WELLBEING_LEVEL;
        sleepQuality = 0;
        staminaRestoreRatio = 1;
    }

    public void IncreaseFire(int amount = 1)
    {
        fireLevel = Mathf.Clamp(
            fireLevel + amount,
            MIN_FIRE_LEVEL,
            MAX_FIRE_LEVEL
        );
    }

    public void DecreaseFire(int amount = 1)
    {
        fireLevel = Mathf.Clamp(
            fireLevel - amount,
            MIN_FIRE_LEVEL,
            MAX_FIRE_LEVEL
        );
    }

    public void IncreaseShelter(int amount = 1)
    {
        shelterLevel = Mathf.Clamp(
            shelterLevel + amount,
            MIN_SHELTER_LEVEL,
            MAX_SHELTER_LEVEL
        );
    }

    public void DecreaseShelter(int amount = 1)
    {
        shelterLevel = Mathf.Clamp(
            shelterLevel - amount,
            MIN_SHELTER_LEVEL,
            MAX_SHELTER_LEVEL
        );
    }
    public void IncreaseCargoSafety(int amount = 1)
    {
        cargoSafetyLevel = Mathf.Clamp(
            cargoSafetyLevel + amount,
            MIN_CARGO_SAFETY_LEVEL,
            MAX_CARGO_SAFETY_LEVEL
        );
    }

    public void DecreaseCargoSafety(int amount = 1)
    {
        cargoSafetyLevel = Mathf.Clamp(
            cargoSafetyLevel - amount,
            MIN_CARGO_SAFETY_LEVEL,
            MAX_CARGO_SAFETY_LEVEL
        );
    }

    public void IncreaseTraderWellbeing(int amount = 1)
    {
        traderWellbeingLevel = Mathf.Clamp(
            traderWellbeingLevel + amount,
            MIN_TRADER_WELLBEING_LEVEL,
            MAX_TRADER_WELLBEING_LEVEL
        );
    }

    public void DecreaseTraderWellbeing(int amount = 1)
    {
        traderWellbeingLevel = Mathf.Clamp(
            traderWellbeingLevel - amount,
            MIN_TRADER_WELLBEING_LEVEL,
            MAX_TRADER_WELLBEING_LEVEL
        );
    }
}

[System.Serializable]
public class ResourceAmount
{
    public ResourceSO resourceSO;
    public int amount;
    public ResourceAmount(ResourceSO resourceSO, int amount)
    {
        this.resourceSO = resourceSO;
        this.amount = amount;
    }
}

public class NewCampManager : MonoBehaviour
{
    public Button campButton;
    private Player_M player;
    private NpcManager npcManager;
    private EnvironmentManager envManager;
    public CampStats campStats = new CampStats();
    private int restTimeCounter = 0;
    private int restDuration = 0;
    public TimeManager timeManager;
    public GameObject playerCaravan;
    public GameObject playerCamp;

    public TMP_Text restScreenText;
    public GameObject restScreenPanel;
    public CanvasGroup restScreenCanvasGroup;
    public float fadeDuration = 1f;
    private Coroutine fadeCoroutine;
    public Camera playerCam;
    public float caravanCameraSize;
    public float CampCamerSize;
    public GameObject campingPanelUI;
    
    public CookingPotUI cookingPotPanel;
    public SleepingBagUI sleepingBagPanel;    
    public FireCampUI fireCampPanel;
    public ShelterCampUI shelterPanel;
    public CargoCampUI cargoCampPanel;

    public GameObject campResPanel;
    public GameObject campResList;
    public GameObject campResPrefab;
    public GameObject introText;

    public GameObject WorldStatsCampPreconditionScreen;
    public GameObject roadsObject;
    public GameObject staticNPCsList;
    public GameObject interactableObjects;

    //public List<ResourceAmount> campSupplies = new List<ResourceAmount>();
    public List<ResourceAmount> welnessSupplies = new List<ResourceAmount>();
    public List<ResourceAmount> fuelSpplies = new List<ResourceAmount>();
    public List<ResourceAmount> cargoSupplies = new List<ResourceAmount>();
    public List<ResourceAmount> shelterSupplies = new List<ResourceAmount>();
    public CampResolutionScreen campResloution;
    private void Start()
    {
        player = GameServices.Instance.player;
        npcManager = GameServices.Instance.npcManager;
        envManager = GameServices.Instance.environmentManager;

        caravanCameraSize = playerCam.orthographicSize;
    }

    public void startCamping()
    {
        player.Root();
        
        startFadeIn("Preparing camp...");
    }

    public void startFadeIn(string textToShow)
    {
        restScreenText.text = textToShow;
        restScreenPanel.SetActive(true);

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(fadeIn());
    }

    private IEnumerator fadeIn()
    {
        float elapsed = 0f;

        restScreenCanvasGroup.alpha = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            restScreenCanvasGroup.alpha =
                Mathf.Lerp(0f, 1f, elapsed / fadeDuration);

            yield return null;
        }

        restScreenCanvasGroup.alpha = 1f;

        fadeCoroutine = null;

        // Fade IN completed
        setupCamp();
    }

    private void setupCamp()
    {
        //campSupplies.Clear();
        welnessSupplies.Clear();
        fuelSpplies.Clear();
        shelterSupplies.Clear();
        cargoSupplies.Clear();
        welnessSupplies.Clear();

        campStats.resetStats();

        player.isCamping = true;
        npcManager.hideAllNPC();

        campButton.interactable = false;
        playerCaravan.SetActive(false);
        playerCamp.SetActive(true);
        WorldStatsCampPreconditionScreen.SetActive(false);

        //map setup
        interactableObjects.SetActive(false);
        roadsObject.SetActive(false);
        staticNPCsList.SetActive(false);

        timeManager.pause();
        campResPanel.SetActive(true);

        Debug.Log("Camp setup");
        moveCameraToCamp();
        
        startFadeOut();
    }

    public void dismissCamp()
    {
        //campSupplies.Clear();
        welnessSupplies.Clear();
        fuelSpplies.Clear();
        shelterSupplies.Clear();
        cargoSupplies.Clear();
        welnessSupplies.Clear();

        updateTempResList();
        campResPanel.SetActive(false);
        WorldStatsCampPreconditionScreen.SetActive(false);

        playerCaravan.SetActive(true);
        playerCamp.SetActive(false);
        timeManager.resume();
        campButton.interactable = true;
        
        //map setup back
        interactableObjects.SetActive(true);
        roadsObject.SetActive(true);
        staticNPCsList.SetActive(true);

        player.isCamping = false;
        npcManager.restoreNPCVizibility();

        Debug.Log("Camp dismissed");
        moveCameraToCaravan();
    }

    public void startFadeOut()
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(fadeOut());
    }

    private IEnumerator fadeOut()
    {
        float elapsed = 0f;

        restScreenCanvasGroup.alpha = 1f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            restScreenCanvasGroup.alpha =
                Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

            yield return null;
        }

        restScreenCanvasGroup.alpha = 0f;

        restScreenPanel.SetActive(false);

        fadeCoroutine = null;

    }

    public void moveCameraToCamp()
    {
        playerCam.orthographicSize = CampCamerSize;
    }

    public void moveCameraToCaravan()
    {
        playerCam.orthographicSize = caravanCameraSize;
    }

    public void campElementSelected(CampItem campElement)
    {
        if (campElement == CampItem.CookingPot)
            ShowCookingPot();

        if(campElement == CampItem.SleepingBag)
        {
            ShowSleepingBag();
        }

        if(campElement == CampItem.FireCamp)
        {
            ShowFireCamp();
        }

        if(campElement == CampItem.Shelter)
        {
            ShowShelter();
        }

        if(campElement == CampItem.Backpack)
        {
            Debug.Log("Backpack selected");
            GameServices.Instance.uiManager.toggleInventory();
        }

        if(campElement == CampItem.Cart)
        {
            ShowCargo();
        }
    }

    public void ShowCookingPot()
    {
        campingPanelUI.SetActive(true);

        cookingPotPanel.setup();

        cookingPotPanel.gameObject.SetActive(true);
    }    

    public void dismissCookingPot()
    {
        cookingPotPanel.gameObject.SetActive(false);

        campingPanelUI.SetActive(false);
    }

    public void ShowSleepingBag()
    {
        campingPanelUI.SetActive(true);
        
        sleepingBagPanel.setup();

        sleepingBagPanel.gameObject.SetActive(true);
    }

    public void dismissSleepingBag()
    {
        sleepingBagPanel.gameObject.SetActive(false);        
        campingPanelUI.SetActive(false);
    }

    public void ShowFireCamp()
    {
        campingPanelUI.SetActive(true);

        fireCampPanel.setup();

        fireCampPanel.gameObject.SetActive(true);
    }

    public void dismissFireCamp()
    {
        fireCampPanel.gameObject.SetActive(false);
        campingPanelUI.SetActive(false);
    }

    public void ShowShelter()
    {
        campingPanelUI.SetActive(true);
        shelterPanel.setup();
        shelterPanel.gameObject.SetActive(true);
    }

    public void dismissShelter()
    {
        shelterPanel.gameObject.SetActive(false);
        campingPanelUI.SetActive(false);
    }

    public void ShowCargo()
    {
        campingPanelUI.SetActive(true);
        cargoCampPanel.setup();
        cargoCampPanel.gameObject.SetActive(true);
    }

    public void dismissCargo()
    {
        cargoCampPanel.gameObject.SetActive(false);
        campingPanelUI.SetActive(false);
    }
    public int getRestForHours(int hours)
    {
        int currentStamina = Mathf.FloorToInt(player.stats.currentStamina);
        int maxStamina = Mathf.FloorToInt(player.stats.maxStamina);

        int staminaNeeded = maxStamina - currentStamina;

        if (staminaNeeded <= 0)
            return 0;

        //one stamina per hour => hours == stamina restoure
        return Mathf.Min(hours, staminaNeeded);
    }

    public int getRestHoursUntillFull()
    {
        float missingStamina = player.stats.maxStamina - player.stats.currentStamina;
        float staminaPerHour = player.stats.maxStamina / 8f;

        return Mathf.Clamp(
            Mathf.CeilToInt(missingStamina / staminaPerHour), 0, 8);
    }

    public void doResting(int staminaIncrease)
    {
        campingPanelUI.SetActive(false);
        sleepingBagPanel.gameObject.SetActive(false);

        calculateCampStats();

        
        //staminaIncrease means hours because the restore is 1/h
        Debug.Log($"Rest for {staminaIncrease}");

        player.isResting = true;
        restDuration = staminaIncrease;

        campResloution.gameObject.SetActive(true);
        resumeRestingAfterResolution();
        //campResloution.launchCampResolution();
    }

    public void calculateCampStats()
    {
        consumeFood();
        consumeDrink();
        consumeFuel();
        consumeShelter();
        consumeCargo();
        
        campStats.traderWellbeingLevel = Mathf.Clamp(Mathf.CeilToInt(((player.stats.currentHunger / player.stats.maxHunger) +(player.stats.currentThirst / player.stats.maxThirst)) / 2f * 5f),1,5);

        int resultingFire = CalculateProtection(campStats.fireLevel,(int)envManager.temperatureCondition);

        int resultingShelter = CalculateProtection(campStats.shelterLevel,(int)envManager.weatherCondition);

        int resultingCargo = CalculateProtection(campStats.cargoSafetyLevel,(int)envManager.safetyCondition);

        int resultingWellbeing = Mathf.Clamp(campStats.traderWellbeingLevel, 1, 5) * 20;

        // Final weighted average (0–100%)
        float sleepQuality = resultingFire * 0.35f + resultingShelter * 0.25f + resultingCargo * 0.30f + resultingWellbeing * 0.10f;

        campStats.sleepQuality = sleepQuality;
        campStats.staminaRestoreRatio = campStats.staminaRestoreRatio = Mathf.Clamp01(sleepQuality / 100f);
    }
    private int CalculateProtection(int campLevel, int worldCondition)
    {
        int worldLevel = worldCondition + 1;

        int effectiveLevel = Mathf.Clamp(
            5 + campLevel - worldLevel,
            1,
            5
        );

        return effectiveLevel * 20;
    }
    public void consumeFood()
    {
        foreach(var res in welnessSupplies)
        {
            if (res.resourceSO.resourceType.Contains(ResourceType.Eat))
            {
                player.Eat(res.resourceSO, res.amount);
                player.invetory.Remove(res.resourceSO, res.amount);
            }

            if (player.stats.currentHunger >= player.stats.maxHunger && player.stats.currentHp >= player.stats.maxHp)
                return;
        }
    }

    public void consumeDrink()
    {
        foreach (var res in welnessSupplies)
        {
            if (res.resourceSO.resourceType.Contains(ResourceType.Drink))
            {
                player.Drink(res.resourceSO, res.amount);
                player.invetory.Remove(res.resourceSO, res.amount);
            }

            if (player.stats.currentThirst >= player.stats.maxThirst)
                return;
        }
    }

    public void consumeFuel()
    {
        foreach (var res in fuelSpplies)
        {
            if (!res.resourceSO.resourceType.Contains(ResourceType.Fuel))
                continue;

            while (campStats.fireLevel < CampStats.MAX_FIRE_LEVEL && res.amount > 0)
            {
                int restore = Mathf.CeilToInt(res.resourceSO.stat_restore);

                if (restore <= 0)
                    break;

                campStats.IncreaseFire(restore);

                res.amount--;
                player.invetory.Remove(res.resourceSO,1);
            }

            // Fire is full, no need to check other resources
            if (campStats.fireLevel >= CampStats.MAX_FIRE_LEVEL)
                break;
        }
    }

    public void consumeShelter()
    {
        foreach (var res in shelterSupplies)
        {
            if (!res.resourceSO.resourceType.Contains(ResourceType.Reinforcement))
                continue;

            while (campStats.shelterLevel < CampStats.MAX_SHELTER_LEVEL && res.amount > 0)
            {
                int restore = Mathf.CeilToInt(res.resourceSO.stat_restore);

                if (restore <= 0)
                    break;

                campStats.IncreaseShelter(restore);

                res.amount--;
                player.invetory.Remove(res.resourceSO, 1);
            }

            // Fire is full, no need to check other resources
            if (campStats.shelterLevel >= CampStats.MAX_SHELTER_LEVEL)
                break;
        }
    }

    public void consumeCargo()
    {
        foreach (var res in cargoSupplies)
        {
            if (!res.resourceSO.resourceType.Contains(ResourceType.Security))
                continue;

            while (campStats.cargoSafetyLevel < CampStats.MAX_CARGO_SAFETY_LEVEL && res.amount > 0)
            {
                int restore = Mathf.CeilToInt(res.resourceSO.stat_restore);

                if (restore <= 0)
                    break;

                campStats.IncreaseCargoSafety(restore);

                res.amount--;
                player.invetory.Remove(res.resourceSO, 1);
            }

            // Fire is full, no need to check other resources
            if (campStats.cargoSafetyLevel >= CampStats.MAX_CARGO_SAFETY_LEVEL)
                break;
        }
    }

    public void resumeRestingAfterResolution()
    {
        campResloution.gameObject.SetActive(false);

        timeManager.fastForwardTime();
        restTimeCounter = 0;

        restScreenPanel.SetActive(true);

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeRestScreen(0f, 1f, false));
        restScreenPanel.GetComponent<RestingUI>().showRestingMessage();

        consumeFood();
        consumeDrink();

        float staminaToRest = player.stats.maxStamina - player.stats.currentStamina;

        float hungerRatio = player.stats.currentHunger / player.stats.maxHunger;
        float thirstRatio = player.stats.currentThirst / player.stats.maxThirst;

        // Minimum 50% recovery no matter what.
        // Remaining 50%:
        // 25% from hunger
        // 25% from thirst
        float recoveryRatio =
            0.5f +
            (hungerRatio * 0.25f) +
            (thirstRatio * 0.25f);

        float baseStaminaPerHour = staminaToRest / getRestHoursUntillFull();

        float staminaPerHour = baseStaminaPerHour * recoveryRatio;

        campStats.staminaRestoreRatio = staminaPerHour;

        Debug.Log($"Resting started with Food: {getFoodAmount()} and drink {getDrinkAmount()} and hp: {getHPAmount()} and restore stamina/h {staminaPerHour}");

        GameServices.Instance.soundManager.playSleepSound();

        timeManager.onHourChanged.AddListener(hourlyUpdate);
    }
    
    public void hourlyUpdate(DateTime t)
    {
        Debug.Log("HOURLY");
        int remainingHours = restDuration - restTimeCounter;
        
        if (remainingHours > 0)
        {            
            player.stats.currentStamina = Mathf.Min(player.stats.currentStamina + campStats.staminaRestoreRatio, player.stats.maxStamina);
            restScreenText.text = $"{remainingHours} hours remaining and restored {player.stats.currentStamina:F1} / {player.stats.maxStamina:F1}";
        }
        else
        {
            restScreenText.text = $"Preparing to wake up...";
        }
        
        if (restTimeCounter >= restDuration)
        {
            timeManager.onHourChanged.RemoveListener(hourlyUpdate);
            StopRest();
        }
        restTimeCounter++;
    }

    public void StopRest()
    {
        GameServices.Instance.soundManager.stopPlayerSounds();

        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);        

        fadeCoroutine = StartCoroutine(FadeRestScreen(1f, 0f, true));
        restScreenPanel.GetComponent<RestingUI>().hideRestingMessage();        

        timeManager.normalTime();

        player.isResting = false;
        dismissCamp();
        player.UnRoot();
    }
    
    private IEnumerator FadeRestScreen(float from, float to, bool disableAtEnd)
    {
        float elapsed = 0f;
        restScreenCanvasGroup.alpha = from;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;

            restScreenCanvasGroup.alpha =
                Mathf.Lerp(from, to, elapsed / fadeDuration);

            yield return null;
        }

        restScreenCanvasGroup.alpha = to;

        if (disableAtEnd)
            restScreenPanel.SetActive(false);

        fadeCoroutine = null;
    }

    public void updateTempResList()
    {
        foreach (Transform child in campResList.transform)
        {
            Destroy(child.gameObject);
        }
        
        if (fuelSpplies.Count == 0 && shelterSupplies.Count == 0 && cargoSupplies.Count == 0 && welnessSupplies.Count == 0)
        {
            introText.SetActive(true);
            return;
        }else introText.SetActive(false);

        addSupliesToTempListUI(fuelSpplies);
        addSupliesToTempListUI(shelterSupplies);
        addSupliesToTempListUI(cargoSupplies);
        addSupliesToTempListUI(welnessSupplies);
    }

    private void addSupliesToTempListUI(List<ResourceAmount> campSupplies)
    {
        foreach (var res in campSupplies)
        {
            Debug.Log($"Adding {res.resourceSO.itemName} x {res.amount} to camp temp list");
            GameObject go = Instantiate(campResPrefab, campResList.transform);
            go.GetComponent<ResourceDropPrefab>().setup(res);
        }
    }

    public void addResourceToCampUsage(ResourceSO res)
    {
        if(res.resourceType.Contains(ResourceType.Eat) || res.resourceType.Contains(ResourceType.Drink))
            addToList(res, welnessSupplies);

        if (res.resourceType.Contains(ResourceType.Fuel))
            addToList(res, fuelSpplies);
        
        if (res.resourceType.Contains(ResourceType.Reinforcement))
            addToList(res, shelterSupplies);

        if (res.resourceType.Contains(ResourceType.Security))
            addToList(res, cargoSupplies);

        updateTempResList();
    }

    private void addToList(ResourceSO res, List<ResourceAmount> campSupplies)
    {
        foreach (ResourceAmount resA in campSupplies)
        {
            if (resA.resourceSO == res)
            {
                resA.amount++;
                updateTempResList();
                return;
            }
        }

        campSupplies.Add(new ResourceAmount(res, 1));
    }

    public int getTempAmount(ResourceSO res)
    {
        if(res.resourceType.Contains(ResourceType.Eat) || res.resourceType.Contains(ResourceType.Drink))
        {
            return getTempCampSupplies(res, welnessSupplies);
        }

        if (res.resourceType.Contains(ResourceType.Fuel))
        {
            return getTempCampSupplies(res, fuelSpplies);
        }

        if (res.resourceType.Contains(ResourceType.Reinforcement))
        {
            return getTempCampSupplies(res, shelterSupplies);
        }

        if (res.resourceType.Contains(ResourceType.Security))
        {
            return getTempCampSupplies(res, cargoSupplies);
        }

        return 0;
    }

    private int getTempCampSupplies(ResourceSO res, List<ResourceAmount> campSupplies)
    {
        foreach (ResourceAmount resA in campSupplies)
        {
            if (resA.resourceSO == res)
            {
                return resA.amount;
            }
        }
        return 0;
    }

    public float getFuelAmount()
    {
        float totalFuel = 0;
        foreach (ResourceAmount resA in fuelSpplies)
        {
            if (resA.resourceSO.resourceType.Contains(ResourceType.Fuel))
            {
                totalFuel += resA.resourceSO.stat_restore * resA.amount;
            }
        }
        return totalFuel;
    }

    public float getReinforcementAmount()
    {
        float totalReinforcement = 0;
        foreach (ResourceAmount resA in shelterSupplies)
        {
            if (resA.resourceSO.resourceType.Contains(ResourceType.Reinforcement))
            {
                totalReinforcement += resA.resourceSO.stat_restore * resA.amount;
            }
        }
        return totalReinforcement;
    }

    public float getSecuringAmount()
    {
        float totalSecuring = 0;
        foreach (ResourceAmount resA in cargoSupplies)
        {
            if (resA.resourceSO.resourceType.Contains(ResourceType.Security))
            {
                totalSecuring += resA.resourceSO.stat_restore * resA.amount;
            }
        }
        return totalSecuring;
    }

    public float getFoodAmount()
    {
        float totalFood = 0;
        foreach (ResourceAmount resA in welnessSupplies)
        {
            if (resA.resourceSO.resourceType.Contains(ResourceType.Eat))
            {
                totalFood += resA.resourceSO.stat_restore * resA.amount;
            }
        }
        return totalFood;
    }

    public float getDrinkAmount()
    {
        float totalDrink = 0;
        foreach (ResourceAmount resA in welnessSupplies)
        {
            if (resA.resourceSO.resourceType.Contains(ResourceType.Drink))
            {
                totalDrink += resA.resourceSO.stat_restore * resA.amount;
            }
        }
        return totalDrink;
    }

    public float getHPAmount()
    {
        float totalHP = 0;
        foreach (ResourceAmount resA in welnessSupplies)
        {
            if (resA.resourceSO.HP_restore > 0)
            {
                totalHP += resA.resourceSO.HP_restore * resA.amount;
            }
        }
        return totalHP;
    }

    public void tentSleep()
    {

        if (player.stats.currentStamina >= player.stats.maxStamina)
        {
            Debug.Log("Player is already at full stamina. No need to rest.");
            return;
        }
        GameServices.Instance.uiManager.sleepButton.gameObject.SetActive(false);
        GameServices.Instance.player.stats.currentHunger = GameServices.Instance.player.stats.maxHunger;
        GameServices.Instance.player.stats.currentThirst = GameServices.Instance.player.stats.maxThirst;

        doResting(8);

    }

    public void allowCamp(bool sw)
    {
        campButton.interactable = sw;
    }
}