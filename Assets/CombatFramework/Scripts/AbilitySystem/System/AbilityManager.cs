
using System.Collections.Generic;
using UnityEngine;

public class AbilityManager : MonoBehaviour
{
    [SerializeField]
    private List<AbilityDefinition> abilityDefinitions = new();
    [SerializeField]  private int maxAbilityCount = 2;

    private readonly List<AbilityInstance> abilities = new();

    public IReadOnlyList<AbilityInstance> Abilities => abilities;

    private void Awake()
    {
        CreateAbilities();
    }

    private void Update()
    {
        UpdateAbilities();
    }

    private void CreateAbilities()
    {
        abilities.Clear();

        foreach (AbilityDefinition definition in abilityDefinitions)
        {
            if (definition == null)
                continue;

            AbilityInstance ability =
                definition.CreateAbilityInstance(GetComponent<IAbilityUser>());

            if (ability == null)
                continue;

            abilities.Add(ability);
        }
    }

    public void AddAbility(AbilityDefinition definition)
    {
        if (definition == null)
            return;

        AbilityInstance ability =
            definition.CreateAbilityInstance(GetComponent<IAbilityUser>());

        if (ability == null)
            return;

        abilities.Add(ability);
        GameEventsSystem.RaisePlayeAbilityUpdate(this);
    }

    public AbilityDefinition ReplaceAbility(
        int index,
        AbilityDefinition newDefinition)
    {
        if (newDefinition == null)
            return null;

        if (index < 0 || index >= maxAbilityCount)
            return null;

        AbilityInstance newAbility =
            newDefinition.CreateAbilityInstance(GetComponent<IAbilityUser>());

        if (newAbility == null)
            return null;

        AbilityDefinition oldDefinition = null;

        if (index >= abilities.Count)
        {
            abilities.Add(newAbility);
        }
        else
        {
             oldDefinition = abilities[index].Definition;
            abilities[index] = newAbility;
        }

        GameEventsSystem.RaisePlayeAbilityUpdate(this);

        return oldDefinition;
    }

    private void UpdateAbilities()
    {
        float deltaTime = Time.deltaTime;

        foreach (AbilityInstance ability in abilities)
        {
            ability.Update(deltaTime);
        }
    }

    public AbilityInstance GetAbility(int index)
    {
        if (index < 0 || index >= abilities.Count)
            return null;

        return abilities[index];
    }
}
