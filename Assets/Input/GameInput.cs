using UnityEngine;
using System;

public class GameInput : MonoBehaviour
{
    private PlayerInputAction inputs;

    //Player Events
    public event EventHandler OnInteract;
    public event EventHandler OnInventory;
    public event EventHandler OnPauseGame;

    //Wild Npc Minigame
    public event EventHandler OnRightPressed;
    public event EventHandler OnLeftPressed;

    
    //Nota -> use this for testing inputs
    public event EventHandler OnTesting;
    private void Start()
    {
        inputs =new PlayerInputAction();
        inputs.Enable();
        inputs.Player.Enable();
        inputs.AnimalAttack.Disable();

        //Player Actions
        inputs.Player.Interact.performed += Interact_performed;
        inputs.Player.Invetory.performed += Invetory_performed;
        inputs.Player.Pause.performed += Pause_performed;
        inputs.Player.TestingG.performed += TestingG_performed;

        //Minigame
        inputs.AnimalAttack.Left.performed += Left_performed;
        inputs.AnimalAttack.Right.performed += Right_performed;
    }

    private void Right_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnRightPressed?.Invoke(this, EventArgs.Empty);
    }

    private void Left_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnLeftPressed?.Invoke(this, EventArgs.Empty);
    }

    private void Invetory_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInventory?.Invoke(this, EventArgs.Empty);
    }

    private void Interact_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnInteract?.Invoke(this, EventArgs.Empty);
    }

    public Vector2 GetMoveVectorNormalized()
    {
        Vector2 input = inputs.Player.Move.ReadValue<Vector2>();
        return input;
    }

    //Pause Game
    private void Pause_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnPauseGame?.Invoke(this, EventArgs.Empty);
    }

    //G For testing 
    private void TestingG_performed(UnityEngine.InputSystem.InputAction.CallbackContext obj)
    {
        OnTesting?.Invoke(this, EventArgs.Empty);
    }

    //Set the mapping 

    public void SetMappingForMinigame()
    {
        inputs.Player.Disable();
        inputs.AnimalAttack.Enable();
    }

    public void SetMappingForPlayer()
    {
        inputs.Player.Enable();
        inputs.AnimalAttack.Disable();
    }
}

