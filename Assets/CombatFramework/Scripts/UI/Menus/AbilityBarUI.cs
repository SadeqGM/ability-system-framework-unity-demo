using System.Linq;
using UnityEngine;

public class AbilityBarUI : MonoBehaviour
{
    [SerializeField] private AbilitySlotUI[] slots;

    private IAbility[] abilities;

    private void OnEnable()
    {
        GameEventsSystem.OnAbilityInitialized += InitAbilities;
        GameEventsSystem.OnPlayeSelectAbility += SetSelectedAbility;
        GameEventsSystem.OnPlayeAbilityUpdate += UpdateAbilities;
    }

    private void OnDisable()
    {
        GameEventsSystem.OnAbilityInitialized -= InitAbilities;
        GameEventsSystem.OnPlayeSelectAbility -= SetSelectedAbility;
        GameEventsSystem.OnPlayeAbilityUpdate -= UpdateAbilities;
    }

    void InitAbilities(AbilityManager AbilityManager)
    {
        Setup(AbilityManager.Abilities.ToArray<IAbility>());
    }

    public void Setup(IAbility[] abilities)
    {
        this.abilities = abilities;

        for (int i = 0; i < slots.Length; i++)
        {
            if (i < abilities.Length)
            {
                //slots[i].gameObject.SetActive(true);
                slots[i].Setup(abilities[i]);
            }
            else
            {
                slots[i].SetEmpty();
            }
        }
    }

    public void SetSelectedAbility(int index)
    {
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].SetSelected(i == index);
        }
    }

    public void UpdateAbilities(AbilityManager abilityManager)
    {
        Setup(abilityManager.Abilities.ToArray<IAbility>());
    }

    private void Update()
    {
        if (abilities == null)
            return;

        for (int i = 0; i < slots.Length; i++)
        {
            if (i < abilities.Length)
                slots[i].UpdateCooldown();
        }
    }
}