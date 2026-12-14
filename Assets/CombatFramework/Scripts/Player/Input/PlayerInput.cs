using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInput : MonoBehaviour
{
    [SerializeField] private InputActionReference mousePositionAction;
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private InputActionReference attackAction;
    [SerializeField] private InputActionReference attackActionSecond;
    [SerializeField] private InputActionReference attackCancelAction;
    [SerializeField] private InputActionReference jumpAction;

    [SerializeField] private InputActionReference PickAAction;
    [SerializeField] private InputActionReference PickBAction;

    [SerializeField] private InputActionReference abilityActionA;
    [SerializeField] private InputActionReference abilityActionB;
    [SerializeField] private InputActionReference abilityActionC;
    [SerializeField] private InputActionReference abilityActionD;
    [SerializeField] private InputActionReference abilityActionE;
    [SerializeField] private InputActionReference abilityActionF;
    public LayerMask MouseAimLayerMask;

    [Header("Camera")]
    [SerializeField] private Transform playerCamera;

    [Header("Movement Settings")]
    public bool analogMovement;

    public PlayerInputContext Context { get; } = new PlayerInputContext();

    MouseAimControl MouseAimControl { get; set; }

    public event Action<GameObject> OnMouseAimUpdate;


    [Header("Mouse Cursor Settings")]
    public bool cursorLocked = true;
    public bool cursorInputForLook = true;

    private void Awake()
    {
        MouseAimControl=new MouseAimControl();
        Context.Reset();

        moveAction.action.Enable();
    }

    private void Update()
    {
        MouseAimControl.Update();
        ReadInput();
    }

    private void ReadInput()
    {
        // Movement
        Context.Movement = moveAction.action.ReadValue<Vector2>();
        Context.Movement = TranslateMovementDirections(Context.Movement);
        // Looking / aiming
        Context.Look = lookAction.action.ReadValue<Vector2>();
        Context.MousePosition = mousePositionAction.action.ReadValue<Vector2>();
        // Aim point
        Vector3 hitPoint;
        GameObject tempObject;
        if (MouseAimControl.GetMouseAim(Context.MousePosition,out hitPoint, out tempObject, MouseAimLayerMask))
        {
            Context.AimPoint = hitPoint;
            if (Context.AimObject != tempObject)
            {
                
            }
            Context.AimObject = tempObject;
        }
        else
        {
            Context.AimObject = null;
        }
        OnMouseAimUpdate?.Invoke(Context.AimObject);
        // Ability selection
        //Context.AbilitySelect = new Vector2(
        //    Input.GetAxisRaw(abilitySelectHorizontalAxis),
        //    Input.GetAxisRaw(abilitySelectVerticalAxis)
        //);
        Context.JumpPressed = jumpAction.action.IsPressed();

        Context.AbilityConfirmPressed = attackAction.action.IsPressed();
        Context.AbilityConfirmSecondPressed = attackActionSecond.action.IsPressed();
        Context.AbilityCancelPressed = attackCancelAction.action.IsPressed();

        Context.AbilityPickPressedA = PickAAction.action.WasPressedThisFrame();
        Context.AbilityPickPressedB = PickBAction.action.WasPressedThisFrame();

        Context.AbilitySelect=new bool[6];

        Context.AbilitySelect[0] = abilityActionA.action.IsPressed();
        Context.AbilitySelect[1] = abilityActionB.action.IsPressed();
        Context.AbilitySelect[2] = abilityActionC.action.IsPressed();
        Context.AbilitySelect[3] = abilityActionD.action.IsPressed();
        Context.AbilitySelect[4] = abilityActionE.action.IsPressed();
        Context.AbilitySelect[5] = abilityActionF.action.IsPressed();
        // Player actions
        //Context.InteractPressed =
        //Input.GetButtonDown(interactButton);

        //Context.JumpPressed =
        //Input.GetButtonDown(jumpButton);
    }

    private void OnDisable()
    {
        Context.Reset();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        SetCursorState(cursorLocked);
    }

    private void SetCursorState(bool newState)
    {
        //Cursor.lockState = newState ? CursorLockMode.Locked : CursorLockMode.None;
    }

    private Vector2 TranslateMovementDirections(Vector2 input)
    {
        
        if (playerCamera == null)
        {
            //return new Vector2(0,0);
        }

        Vector3 cameraForward = playerCamera.forward;
        Vector3 cameraRight = playerCamera.right;

        // Keep movement on the horizontal plane.
        cameraForward.y = 0f;
        cameraRight.y = 0f;

        cameraForward.Normalize();
        cameraRight.Normalize();

        Vector3 movement = cameraRight * input.x +
            cameraForward * input.y;
        Vector2 output = new Vector2(movement.x, movement.z);
        return output;
    }
}