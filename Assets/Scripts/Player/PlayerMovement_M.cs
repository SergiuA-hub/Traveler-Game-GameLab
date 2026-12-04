using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement_M : MonoBehaviour
{
    private Player_M player;
    public Transform chatBubbleCanvas;
    public bool typing = false;
    private bool isMoving;
    private void Start()
    {
        player = GetComponent<Player_M>();
    }
    private void Update()
    {
        
    }
    private void FixedUpdate()
    {
        HandleMovement();
    }
    private void HandleMovement()
    {
        Vector2 moveInput = player.gameInput.GetMoveVectorNormalized();

        if (player.isRooted() || typing)
            moveInput = Vector2.zero;

        isMoving = moveInput.sqrMagnitude > 0.001f;

        // Base speed calculation
        if (!HasStamina())
        {
            player.stats.baseSpeed = player.stats.exhaustSpeed;
        }
        else if (isMoving)
        {
            player.stats.baseSpeed = Mathf.MoveTowards(player.stats.baseSpeed, player.stats.MaxSpeed, player.stats.acceleration * Time.fixedDeltaTime);
        }
        else
        {
            player.stats.baseSpeed = player.stats.startSpeed;
        }

        // Apply all modifiers
        float modifierSpeed = player.stats.staminaSpeedModifier * player.stats.consumableSpeedModifier * player.stats.terrainSpeedModifier * player.stats.currentWeightModifier * player.stats.WEATHER_SPEED_MODIFIER;
        
        player.stats.moveSpeed = Mathf.Max(0f, player.stats.baseSpeed * modifierSpeed);

        // Actual current speed (zero when stationary)
        player.stats.currentSpeed = isMoving ? player.stats.moveSpeed : 0f;
        isMoving = isMoving && player.stats.currentSpeed > 0.001f;
        // Apply movement
        player.rb.MovePosition(player.rb.position + moveInput * player.stats.currentSpeed * Time.fixedDeltaTime);

        if (moveInput.x < -0.01f)
        {
            player.transform.localScale = new Vector3(
                Mathf.Abs(player.transform.localScale.x),
                player.transform.localScale.y,
                player.transform.localScale.z
            );
        }
        else if (moveInput.x > 0.01f)
        {
            player.transform.localScale = new Vector3(
                -Mathf.Abs(player.transform.localScale.x),
                player.transform.localScale.y,
                player.transform.localScale.z
            );
        }

        // Compensate player flip for chat bubble
        Vector3 bubbleScale = chatBubbleCanvas.localScale;

        bubbleScale.x = Mathf.Abs(bubbleScale.x) *
                        Mathf.Sign(player.transform.localScale.x);

        chatBubbleCanvas.localScale = bubbleScale;

        if (isMoving)
        {
            player.sound.walk();
        }
        else
        {
            player.sound.stopWalk();
        }
    }

    public bool HasStamina()
    {
        if (player.stats.currentStamina <= 0)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    //Publics
    public bool IsMoving()
    {
        return isMoving;
    }
}
