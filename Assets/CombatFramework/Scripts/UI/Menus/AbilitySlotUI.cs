using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class AbilitySlotUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image abilityIcon;
    [SerializeField] private Image cooldownFill;
    [SerializeField] private GameObject selectedIndicator;
    [SerializeField] private TMP_Text cooldownText;

    private IAbility ability;

    public void Setup(IAbility ability)
    {
        this.ability = ability;

        abilityIcon.sprite = ability.Icon;
        abilityIcon.color = Color.white;
        cooldownFill.sprite = ability.Icon;

        SetSelected(false);
        UpdateCooldown();
    }

    public void SetEmpty()
    {
        abilityIcon.sprite = null;
        cooldownFill.sprite = null;

        abilityIcon.color = Color.black;
        cooldownFill.fillAmount = 0;

        cooldownText.gameObject.SetActive(false);
        selectedIndicator.SetActive(false);
    }

    public void SetSelected(bool selected)
    {
        selectedIndicator.SetActive(selected);
    }

    public void UpdateCooldown()
    {
        if (ability == null)
            return;

        if (!ability.IsOnCooldown)
        {
            cooldownFill.fillAmount = 0f;

            if (cooldownText != null)
                cooldownText.text = string.Empty;

            return;
        }

        float normalizedCooldown =
            ability.RemainingCooldown / ability.CooldownDuration;

        cooldownFill.fillAmount = normalizedCooldown;

        if (cooldownText != null)
        {
            cooldownText.text =
                Mathf.CeilToInt(ability.RemainingCooldown).ToString();
        }
    }
}