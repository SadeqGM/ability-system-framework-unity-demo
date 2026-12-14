using TMPro;
using UnityEngine;

public class AbilityGiver : MonoBehaviour
{
    [SerializeField] private AbilityDefinition abilityDefinition;
    [SerializeField] private bool giveOnce = true;


    [Header("UI")]
    [SerializeField] private TMP_Text abilityNameText;

    private bool hasGiven;

    private void Start()
    {
        UpdateAbilityName();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (giveOnce && hasGiven)
            return;

        AbilityManager abilityManager = other.GetComponentInParent<AbilityManager>();

        if (abilityManager == null)
            return;

        if (abilityDefinition == null)
        {
            Debug.LogWarning($"{name}: No AbilityDefinition assigned.", this);
            return;
        }

        abilityManager.AddAbility(abilityDefinition);

        hasGiven = true;

        Destroy(gameObject);
    }

    private void UpdateAbilityName()
    {
        if (abilityNameText == null)
            return;

        if (abilityDefinition == null)
        {
            abilityNameText.text = "No Ability";
            return;
        }

        abilityNameText.text = abilityDefinition.displayName;
    }

    private void OnValidate()
    {
        UpdateAbilityName();
    }
}