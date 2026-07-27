using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour, InputControll.IPlayerActions
{
    // Primeiro Passo Aula -
    // 1- Definir uso do namespace UnityEngine.InputSystem
    // 2- Incorporar herança de InputControll.IPlayerActions (Interface)
    //---------------------------------------------------------------------------------------------------------------

    // nº? Declarar variaveis que recebem valores das actions do InputControll
    private InputControll Input;

    public event Action Fire;
    public event Action DashEvent;
    public event Action Scroll;
    public event Action JumpEvent;

    [SerializeField] public Vector2 MoveInput { get; private set; } = Vector2.zero;
    [SerializeField] public Vector2 LookInput { get; private set; } = Vector2.zero;


    public bool Mouse1IsPressed = false;
    public bool Mouse2IsPressed = false;
    public bool Mouse3IsPressed = false;
    public bool ScrollIsPressed = false;
    public float ScrollY = 0.0f;

    public bool Action1IsPressed = false;
    public bool MovePressed = false;
    public bool RunIsPressed = false;
    public bool WalkIsPressed = false;
    public bool JumpIsPressed = false;

    //---------------------------------------------------------------------------------------------------------------

    private void OnEnable()
    {
        Input = new InputControll();
        Input.Player.SetCallbacks(this);
        Input.Player.Enable();
    }

    private void OnDisable()
    {
        if (Input == null)
            return;

        Input.Player.SetCallbacks(null);
        Input.Player.Disable();
        Input.Dispose();
        Input = null;
    }

    // 2- Incorporar herança de InputControll.IPlayerActions (Interface)
    //---------------------------------------------------------------------------------------------------------------
    public void OnMouse1(InputAction.CallbackContext context)
    {
        if (context.started) Mouse1IsPressed = true;
        if (context.performed) Mouse1IsPressed = true;
        if (context.canceled) Mouse1IsPressed = false;
    }

    public void OnMouse2(InputAction.CallbackContext context)
    {
        if (context.started) Mouse2IsPressed = true;
        if (context.performed) Mouse2IsPressed = true;
        if (context.canceled) Mouse2IsPressed = false;
    }

    public void OnMouse3(InputAction.CallbackContext context)
    {
        if (context.started) Mouse3IsPressed = true;
        if (context.performed) Mouse3IsPressed = true;
        if (context.canceled) Mouse3IsPressed = false;
    }

    public void OnScroll(InputAction.CallbackContext context)
    {
        ScrollIsPressed = context.performed;
        ScrollY = context.canceled ? 0.0f : context.ReadValue<float>();
    }

    public void RegisterCallback(Action callback)
    {
        Fire += callback;
    }

    public void OnFire()
    {
        Fire?.Invoke();
    }

    public void OnMove(InputAction.CallbackContext context)
    {
        MoveInput = context.ReadValue<Vector2>();
        MovePressed = MoveInput != Vector2.zero;
    }

    public void OnLook(InputAction.CallbackContext context)
    {
        LookInput = context.ReadValue<Vector2>();
    }

    public void OnRun(InputAction.CallbackContext context)
    {
        RunIsPressed = context.ReadValueAsButton();
    }

    public void OnWalk(InputAction.CallbackContext context)
    {
        WalkIsPressed = context.ReadValueAsButton();
    }

    public void OnAction1(InputAction.CallbackContext context)
    {
        Action1IsPressed = context.ReadValueAsButton();
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        JumpIsPressed = context.performed;
        if (context.performed) JumpEvent?.Invoke();
    }

    public void OnTButton(InputAction.CallbackContext context)
    {
        
    }
}
