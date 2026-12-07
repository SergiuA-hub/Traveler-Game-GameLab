using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;


public class PlayerVisual_M : MonoBehaviour
{
    public Player_M player;
    private PlayerMovement_M playerMovement;
    public TimeManager timeManager;
    public SpriteRenderer backpackSprite; 

    public Volume vignetteVol;
    public float timerCriticalValue = 10f;

    Animator anim;
    int currentState; // 0: idle, 1: moving

    public GameObject Lamp;
    [Header("DangerLight")]
    [SerializeField] private Light2D DangerLight;
    [SerializeField] private float maxLightIntensity;
    [SerializeField] private float minLightIntensity;
    [SerializeField] private float pulseSpeed;
    [SerializeField] private float pulseOffset;
    
    private void Start()
    {
      //  player = GetComponent<Player_M>();
        playerMovement = player.gameObject.GetComponent<PlayerMovement_M>();
        currentState = 0;
        anim = GetComponent<Animator>();
        //      vignetteVol = GetComponent<Volume>();

        GameServices.Instance.timeManager.onEvening.AddListener(turnOnLight);
        GameServices.Instance.timeManager.onMorning.AddListener(turnOffLight);
    }

    public void turnOnLight(DateTime t)
    {
        Lamp.SetActive(true);
    }

    public void turnOffLight(DateTime t)
    {
        Lamp.SetActive(false);
    }

    private void Update()
    {
        bool isMoving = playerMovement.IsMoving() && !playerMovement.typing;

        if (isMoving && currentState != 1)
        {
            anim.SetTrigger("IsWalking");
            currentState = 1;
        }
        else if (!isMoving && currentState != 0)
        {
            anim.SetTrigger("IsIdle");
            currentState = 0;
        }

       
    }
    public void ChangeBackpack(CargoSO currentBackpack)
    {
        backpackSprite.sprite = currentBackpack.sprite;
    }

    public void DangerLightHandler(float distance)
    {
        

        //Change the pulse speed based on distance from enemy
        if (distance <= 10)
        {
            pulseSpeed = 3f;
            Pulse();
        }
        else if (distance <= 15)
        {
            pulseSpeed = 2f;
            Pulse();
        }
        else if (distance <= 18)
        {
            pulseSpeed = 1f;
            Pulse();
        }
        else
        {
            DangerLight.gameObject.SetActive(false);
        }
        
    }

    private void Pulse()
    {
        DangerLight.gameObject.SetActive(true);
        float t = (Mathf.Sin((Time.time + pulseOffset) * pulseSpeed * Mathf.PI * 2f) + 1f) * 0.5f;
        DangerLight.intensity = Mathf.Lerp(minLightIntensity, maxLightIntensity, t);
    }

}
