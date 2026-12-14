using AndroidShooter;
using UltimateArcadeShooter;
using UnityEngine;
using UnityEngine.Windows;
using static PlayerStateMachine;

public class PlayerCharacter : BaseCharacter
{
    [SerializeField] private Transform playerCastPoint;
    protected PlayerInput playerInput;
    public PlayerContext Context { get; private set; }

    public static PlayerCharacter Instance { get; private set; }

    public override Transform CastPoint => playerCastPoint;

    public override AnimationControl Animation => animationControl;

    private void Awake()
    {
        Instance = this;

        playerInput = GetComponent<PlayerInput>();
        InitComponents();

        Context = new PlayerContext(
            playerInput,
            stateMachine,
            abilityManager,
            abilityController,
            targetingController,
            abilityExecutor);

        abilityController.Initialize(Context);
        abilityExecutor.Initialize(Context);

        abilityExecutor.AbilityCompleted += OnAbilityCompleted;
    }

    private void Start()
    {
        GameEventsSystem.RaisePlayerCharacterStarted(this);
        GameEventsSystem.RaiseAbilityInitialized(abilityManager);
    }

    private void Reset()
    {
        playerInput = GetComponent<PlayerInput>();
        InitComponents();
    }

    private void OnEnable()
    {
        if (TryGetComponent(out Health health))
        {
            health.OnDamaged += HandlePlayerDamage;
            health.OnDie += HandlePlayerDead;
            health.OnUpdateHealth += HandleHealthChanged;
        }
    }

    private void OnDisable()
    {
        if (TryGetComponent(out Health health))
        {
            health.OnDamaged -= HandlePlayerDamage;
            health.OnDie -= HandlePlayerDead;
            health.OnUpdateHealth -= HandleHealthChanged;
        }
    }

    private void Update()
    {
        ProcessInput();
    }

    private void ProcessInput()
    {
        PlayerInputContext input = playerInput.Context;

        if (!stateMachine.IsGameplayInputAllowed())
            return;

        UpdateTargetingInput();

        switch (stateMachine.CurrentState)
        {
            case PlayerState.Normal:
                ProcessNormalInput(input);
                break;

            case PlayerState.Aiming:
                ProcessAimingInput(input);
                break;

            case PlayerState.Attacking:

                break;

            case PlayerState.Interacting:
                //ProcessInteractionInput(input);
                break;
        }
    }

    void UpdateTargetingInput()
    {
        if (targetingController == null) return;

        PlayerInputContext input = playerInput.Context;
        Vector3 dir = input.AimPoint - transform.position;
        targetingController.UpdateInput(new TargetingInputContext(input.AimPoint, dir, input.AimObject));

    }

    int GetAbilityNumberInput()
    {
        PlayerInputContext input = playerInput.Context;

        if (input.AbilityConfirmPressed)
            return 0;

        if (input.AbilitySelect[0])
            return 1;

        if (input.AbilitySelect[1])
            return 2;

        if (input.AbilitySelect[2])
            return 3;

        if (input.AbilitySelect[3])
            return 4;


        return -1;
    }

    bool HandleUseAbility(int abilityNum=0)
    {
        if (AbilityController == null) return false;

        int selectedAbility = abilityNum;
        if (selectedAbility == -1) return false;

        AbilityUseResult selectResult = abilityController.SelectAbility(selectedAbility);

        if (selectResult == AbilityUseResult.readyToUse)
        {
            GameEventsSystem.RaisePlayeSelectAbility(selectedAbility);
            AbilityUseResult useResult = abilityController.ConfirmTargetAndExecute();

            if (useResult == AbilityUseResult.execute)
            {
                stateMachine.TrySetState(PlayerState.Attacking);
                return true;
            }
        }

        return false;
    }

    bool HandleAbilitySelection(PlayerInputContext playerInput)
    {
        if (AbilityController == null) return false;

        int selectedAbility = GetAbilityNumberInput();
        if (selectedAbility == -1) return false;

        AbilityUseResult selectResult = abilityController.SelectAbility(selectedAbility);

        if (selectResult == AbilityUseResult.readyToUse)
        {
            GameEventsSystem.RaisePlayeSelectAbility(selectedAbility);
            AbilityUseResult useResult = abilityController.ConfirmTargetAndExecute();

            if (useResult == AbilityUseResult.execute)
            {
                stateMachine.TrySetState(PlayerState.Attacking);
                return true;
            }
        }
        else if (selectResult == AbilityUseResult.selected)
        {
            AbilityUseResult result = abilityController.TryUseAbility(selectedAbility);
            if (result == AbilityUseResult.targeting)
            {
                stateMachine.TrySetState(PlayerState.Aiming);
                return true;
            }
        }
        GameEventsSystem.RaisePlayeSelectAbility(selectedAbility);

        return false;

    }
    
    private void ProcessNormalInput(PlayerInputContext input)
    {
        Vector3 moveDirection = new Vector3(input.Movement.x, 0, input.Movement.y);
        characterMotor.Move(moveDirection);

        if (playerInput.Context.AbilityConfirmPressed)
        {
            HandleUseAbility(0);
            return;
        }

        if (playerInput.Context.AbilityConfirmSecondPressed)
        {
            HandleUseAbility(1);
            return;
        }

        if (playerInput.Context.AbilityPickPressedA)
        {
            if (TryGetComponent(out AbilityPickupController abilityPickup))
            {
                abilityPickup.TryInteract(0);
                return;
            }
        }

        if (playerInput.Context.AbilityPickPressedB)
        {
            if (TryGetComponent(out AbilityPickupController abilityPickup))
            {
                abilityPickup.TryInteract(1);
                return;
            }
        }

        if (HandleAbilitySelection(input)) return;
    }

    private void ProcessAimingInput(PlayerInputContext input)
    {
       
        //face target
        Vector3 dir = input.AimPoint-transform.position;
        dir.y = 0;
        transform.forward = dir;

        if (HandleAbilitySelection(input)) return;
        //
       

        if (input.AbilityConfirmPressed)
        {
            if (targetingController != null)
            {
                if (targetingController.ConfirmTarget())
                {
                    Debug.Log("Confirm Target");
                    AbilityUseResult result = AbilityController.ConfirmTargetAndExecute();

                    if (result == AbilityUseResult.execute)
                    {
                        stateMachine.TrySetState(PlayerState.Attacking);
                    }
                    targetingController.StopTargeting();
                }
            }

            return;
        }

        if (input.AbilityCancelPressed)
        {
            CancelAbility();
            return;
        }

    }

    public void HandlePlayerDead(DamageEvent damageEvent)
    {
        PlayerCameraControl.Instance.SetDeadCamera();
        GameEventsSystem.CallPlayerDead();
        gameObject.SetActive(false);
    }

    public void HandlePlayerDamage(DamageEvent damageEvent)
    {
        GameEventsSystem.CallPlayerDamaged(damageEvent);
    }

    public void HandleHealthChanged(float percent)
    {
        GameEventsSystem.OnPlayerHealthChanged?.Invoke(percent);
    }

    private void OnDestroy()
    {
        Context?.Dispose();
    }

    private void CancelAbility()
    {
        targetingController?.CancelTargeting();
        stateMachine.TrySetState(PlayerState.Normal);
        AbilityUseResult selectResult = abilityController.SelectAbility(0);
        if (selectResult == AbilityUseResult.selected)
            GameEventsSystem.RaisePlayeSelectAbility(0);
    }
    private void OnAbilityCompleted()
    {
        Debug.Log("On Ability Completed");
        stateMachine.TrySetState(PlayerState.Normal);
        Debug.Log($"New State : {stateMachine.CurrentState}");
        AbilityUseResult selectResult = abilityController.SelectAbility(0);
        if (selectResult == AbilityUseResult.selected)
            GameEventsSystem.RaisePlayeSelectAbility(0);
    }

  
}