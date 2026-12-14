
using TMPro;
using UnityEngine;

public class AbilityPickup : MonoBehaviour
{
    [Header("Ability")]
    [SerializeField]
    private AbilityDefinition abilityDefinition;
    [Header("UI")]
    [SerializeField] private TMP_Text abilityNameText;
    public AbilityDefinition AbilityDefinition => abilityDefinition;

    public void SetAbility(AbilityDefinition definition)
    {
        abilityDefinition = definition;
        //abilityNameText.text = definition.displayName;
    }
}
