using AndroidShooter;
using UnityEngine;

public abstract class BaseCharacter : MonoBehaviour,IAbilityUser
{
    protected AbilityManager abilityManager;
    protected AbilityController abilityController;
    protected TargetingController targetingController;
    protected AbilityExecutor abilityExecutor;
    protected PlayerStateMachine stateMachine;
    protected AnimationControl animationControl;
    protected CharacterMotor characterMotor;
    protected Health health;

    [SerializeField] protected GameObject deathFXPrefab;
    [SerializeField] protected Transform deathFXPoint;

    public Transform Transform => transform;

    public GameObject GameObject => gameObject;

    public virtual Transform CastPoint => transform;



    public AbilityManager Abilities => abilityManager;

    public AbilityController AbilityController => abilityController;

    public TargetingController Targeting => targetingController;

    public AbilityExecutor Executor => abilityExecutor;

    public virtual AnimationControl Animation => animationControl;

    protected virtual void InitComponents()
    {
        abilityManager = GetComponent<AbilityManager>();
        abilityController = GetComponent<AbilityController>();
        targetingController = GetComponent<TargetingController>();
        abilityExecutor = GetComponent<AbilityExecutor>();
        animationControl = GetComponent<AnimationControl>();
        stateMachine = new PlayerStateMachine();
        characterMotor = GetComponent<CharacterMotor>();
    }
    public virtual void HandleDeath(DamageEvent damage)
    {

    }

    public void OnAbilityExecuted(AbilityInstance ability)
    {
        throw new System.NotImplementedException();
    }

    public void OnAbilityFailed(AbilityInstance ability, string reason)
    {
        throw new System.NotImplementedException();
    }

    public void OnAbilityStarted(AbilityInstance ability)
    {
        throw new System.NotImplementedException();
    }

    public void SetRotation(Vector3 direction)
    {
        CharacterMotor characterMotor = GetComponent<CharacterMotor>();
        if (characterMotor != null)
        {
            characterMotor.SetRotation(direction);
        }
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created

}
