using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// This script acts as a single point for all other scripts to get
// the current input from. It uses Unity's new Input System and
// functions should be mapped to their corresponding controls
// using a PlayerInput component with Unity Events.

[RequireComponent(typeof(PlayerInput))]
public class InputManager : MonoBehaviour
{
    private Vector2 moveDirection = Vector2.zero;
    private bool jumpPressed = false;
    private bool interactPressed = false;
    private bool submitPressed = false;
    private bool upPressed = false;
    private bool downPressed = false;

    private static InputManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Found more than one Input Manager in the scene.");
        }
        instance = this;
    }

    public static InputManager GetInstance() 
    {
        return instance;
    }

    public void MovePressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            moveDirection = context.ReadValue<Vector2>();
        }
        else if (context.canceled)
        {
            moveDirection = context.ReadValue<Vector2>();
        } 
    }

    public void JumpPressed(InputAction.CallbackContext context)
    {
        Debug.Log("Input Manager -> JumpPressed");
        if (context.performed)
        {
            Debug.Log("Input Manager -> JumpPressed -> PREFORMED");
            jumpPressed = true;
        }
        else if (context.canceled)
        {
            Debug.Log("Input Manager -> JumpPressed -> CANCELLED");
            jumpPressed = false;
        }
    }

    public void InteractButtonPressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            interactPressed = true;
            // Debug.Log("InteractButtonPressed->canceled");
        }
        else if (context.canceled)
        {
            interactPressed = false;
            // Debug.Log("InteractButtonPressed->canceled");
        } 
    }

    public void SubmitPressed(InputAction.CallbackContext context)
    {
        // Debug.Log("SubmitPressed");
        if (context.performed)
        {
            submitPressed = true;
            // Debug.Log("SubmitPressed->performed");
        }
        else if (context.canceled)
        {
            submitPressed = false;
            // Debug.Log("SubmitPressed->canceled");
        } 
    }

    public void UpPressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Debug.Log("UpPressed->performed");
            upPressed = true;
        }
        else if (context.canceled)
        {
            // Debug.Log("UpPressed->canceled");
            upPressed = false;
        } 
    }
    public void DownPressed(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Debug.Log("DownPressed->performed");
            downPressed = true;
        }
        else if (context.canceled)
        {
            // Debug.Log("DownPressed->canceled");
            downPressed = false;
        } 
    }

    public Vector2 GetMoveDirection() 
    {
        return moveDirection;
    }

    // for any of the below 'Get' methods, if we're getting it then we're also using it,
    // which means we should set it to false so that it can't be used again until actually
    // pressed again.

    public bool GetJumpPressed() 
    {
        bool result = jumpPressed;
        jumpPressed = false;
        return result;
    }

    public bool GetInteractPressed() 
    {
        bool result = interactPressed;
        interactPressed = false;
        return result;
    }

    public bool GetSubmitPressed() 
    {
        bool result = submitPressed;
        submitPressed = false;
        return result;
    }

    public bool GetUpPressed()
    {
        bool result = upPressed;
        upPressed = false;
        return result;
    }

    public bool GetDownPressed()
    {
        bool result = downPressed;
        downPressed = false;
        return result;
    }

    public void RegisterSubmitPressed() 
    {
        submitPressed = false;
    }

}
