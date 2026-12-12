using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class GameServices : MonoBehaviour
{
    public static GameServices Instance { get; private set; }
    public bool internalTesting;
    public bool shadowsEnabled;
    public Light2D playerLight;

    [Header("Managers")]
    public TimeManager timeManager;
    public GameInput input;
    public NpcManager npcManager;
    public WeatherManager weatherManager;
    public NewCampManager campManager;
    public SettlementsManager settlementManager;
    public LicenseManager licenseManager;
    public ContractManager contractManager;
    public EnvironmentManager environmentManager;
    public WizardManager wizardManager;
    public CargoManager cargoManager;
    public OrchardManager orchadManager;
    public SoundManager soundManager;
    public WeatherVisualManager weatherVisual;
    public SaboteurManager saboteurManager;
    [Header("Wild NPC")]
    public FightStarter fightStarter;

    public WildMinigame wildMinigame;
    


    [Header("UI")]
    public UiManager uiManager;
    public HUDScript HUD;
    public TraderNpcUI traderNpcUI;
    public BarterNpcUI barterNpcUI;
    public InformerNpcUI informerNpcUI;
    public BuyerNpcUI buyerNpcUI;
    public CityUI cityUI;

    [Header("Player")]
    public Player_M player;

    [Header("Tools")]
    public Teleporter teleport;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        playerLight.shadowsEnabled = shadowsEnabled;
    }

    private void Start()
    {
        if(!internalTesting)
            timeManager.pause();
    }
}