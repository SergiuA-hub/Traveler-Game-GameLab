using System.Net.Mail;
using Unity.VisualScripting;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;


public class Player_M : MonoBehaviour
{

    public bool isResting = false;
    public bool isCamping = false;
    public bool rooted = false;

    //Components
    public PlayerStats_M stats;
    public PlayerMovement_M move;
    public PlayerInventory_M invetory;
    public PlayerAttachments_M attachments;
    public Talk talk;
    public TraderNotes notes;
    public PlayerVisual_M visual;
    public PlayerSound sound;
    public Rigidbody2D rb;
    public GameInput gameInput;
    public TimeManager timeManager;
    public GameObject spriteContainer;
    
    public float moveCounter = 0;
    public float stationaryCounter = 0;

    //for UI only
    public float staminDropPerHour = 0f;
    public float hungerDropPerHour = 0f;
    public float thirstDropPerHour = 0f;

    private void Awake()
    {
        //Player Components
        stats = GetComponent<PlayerStats_M>();
        move = GetComponent<PlayerMovement_M>();
        invetory = GetComponent<PlayerInventory_M>();
        attachments = GetComponent<PlayerAttachments_M>();
        notes = GetComponent<TraderNotes>();
        

        //visual = GetComponent<PlayerVisual_M>();
        talk = GetComponent<Talk>();
        sound = GetComponent<PlayerSound>();
        //OtherComponents
        rb = GetComponent<Rigidbody2D>();

        if(attachments.carryCargo == null)
        {
            attachments.carryCargo = GameServices.Instance.cargoManager.defaultCargoEqupment;
        }
        calculateInventorySize();

    }


    public void calculateInventorySize()
    {
        stats.maxWeight = attachments.GetTotalWeight();
        stats.maxVolume = attachments.GetTotalVolume();
    }

    private void Update()
    {
        
        
        if (timeManager.time_stopped)
            return;

        if (isResting)
        {
            return;
        }
            

        if (move.IsMoving() && !rooted)
        {
            stats.currentStamina -= (stats.BASE_STAMINA_DROP_PER_H * stats.currentStaminaDrainMultiplier * stats.WEATHER_STAMINA_DRAIN_MODIFIER / timeManager.getHourDuration()) * Time.deltaTime;            
            stats.currentThirst -= (stats.THIRST_DRAIN_PER_H * stats.SEASON_THIRST_MODIFIER / timeManager.getHourDuration()) * Time.deltaTime;
            
            staminDropPerHour = stats.BASE_STAMINA_DROP_PER_H * stats.currentStaminaDrainMultiplier * stats.WEATHER_STAMINA_DRAIN_MODIFIER;
            thirstDropPerHour = stats.THIRST_DRAIN_PER_H * stats.SEASON_THIRST_MODIFIER;
        }
        else
        {
            stats.currentStamina -= (stats.BASE_STAMINA_IDLE_DRAIN * stats.currentStaminaDrainMultiplier * stats.WEATHER_STAMINA_DRAIN_MODIFIER / timeManager.getHourDuration()) * Time.deltaTime;
            stats.currentThirst -= (stats.BASE_THIRST_IDLE_DRAIN * stats.SEASON_THIRST_MODIFIER / timeManager.getHourDuration()) * Time.deltaTime;

            staminDropPerHour = stats.BASE_STAMINA_IDLE_DRAIN * stats.currentStaminaDrainMultiplier;
            thirstDropPerHour = stats.BASE_THIRST_IDLE_DRAIN * stats.SEASON_THIRST_MODIFIER;
        }

        //not related to movement, but still needs to be updated
        stats.currentHunger -= (stats.HUNGER_DRAIN_PER_H * stats.SEASON_HUNGER_MODIFIER / timeManager.getHourDuration()) * Time.deltaTime;
        hungerDropPerHour = stats.HUNGER_DRAIN_PER_H * stats.SEASON_HUNGER_MODIFIER;

        //update stamina drain multiplier based on hunger and thirst thresholds
        if (stats.currentThirst < GlobalSettingsManager.PLAYER_THIRST_THRESHOLD || stats.currentHunger < GlobalSettingsManager.PLAYER_HUNGER_THRESHOLD)
        {
            float thirsP = stats.currentThirst < GlobalSettingsManager.PLAYER_THIRST_THRESHOLD ? stats.THIRST_PENALTY : 0f;
            float hungerP = stats.currentHunger < GlobalSettingsManager.PLAYER_HUNGER_THRESHOLD ? stats.HUNGER_PENALTY : 0f;

            stats.currentStaminaDrainMultiplier = stats.STAMINA_DRAIN_MULTIPLIER + thirsP + hungerP;
        }else stats.currentStaminaDrainMultiplier = stats.STAMINA_DRAIN_MULTIPLIER;

        stats.currentStamina = Mathf.Max(0, stats.currentStamina);
        stats.currentHunger = Mathf.Max(0, stats.currentHunger);
        stats.currentThirst = Mathf.Max(0, stats.currentThirst);
        
        float hpDrop = 0f;
        
        if (stats.currentThirst <= 0)
        {
            hpDrop += GlobalSettingsManager.PLAYER_HUNGER_THIRST_DAMAGE_PENALTY;
        }
        if (stats.currentHunger <= 0)
        {
            hpDrop += GlobalSettingsManager.PLAYER_HUNGER_THIRST_DAMAGE_PENALTY;
        }
        TakeDamage(hpDrop * Time.deltaTime);
    }

    public void LateUpdate()
    {
        invetory.HandleWeightAndVolume();
    }
    //Publics 
 

    // ------HP------ 
    public void TakeDamage(float damage)
    {
        stats.currentHp -= damage;
        if (stats.currentHp <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        GameServices.Instance.HUD.DeathScreen.gameObject.SetActive(true);         
    }

    // ------STATS------ 

    public void Eat(ResourceSO res, int amount = 1)
    {
        if (!res.resourceType.Contains(ResourceType.Eat))
            return;

        stats.currentHunger += res.stat_restore * amount;
        stats.currentHunger = Mathf.Min(stats.currentHunger, stats.maxHunger);

        stats.currentHp += res.HP_restore * amount;
        stats.currentHp = Mathf.Min(stats.currentHp, stats.maxHp);
    }

    public void Drink(ResourceSO res, int amount = 1)
    {
        if (!res.resourceType.Contains(ResourceType.Drink))
            return;
        
        stats.currentThirst += res.stat_restore * amount;
        stats.currentThirst = Mathf.Min(stats.currentThirst, stats.maxThirst);
    }

    public void Heal(float amount)
    {
        stats.currentHp += amount;
    }

    public void Root()
    {
        rooted = true;
    }

    public bool isRooted()
    {
        return rooted;
    }

    public void UnRoot()
    {
        rooted = false;
    }
}
