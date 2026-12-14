using UnityEngine;
using UnityEngine.UI;

public class ResourceBarUI : MonoBehaviour
{
    [SerializeField] private Image fillImage;

    private float maxValue;

    public void Initialize(float maxValue)
    {
        this.maxValue = maxValue;
        SetValue(maxValue);
    }

    public void SetValue(float currentValue)
    {
        if (maxValue <= 0f)
        {
            fillImage.fillAmount = 0f;
            return;
        }

        fillImage.fillAmount = Mathf.Clamp01(currentValue / maxValue);
    }

    public void SetPercent(float currentValue)
    {
        if (maxValue <= 0f)
        {
            fillImage.fillAmount = 0f;
            return;
        }

        fillImage.fillAmount = currentValue;
    }

    public void SetValue(float currentValue, float maxValue)
    {
        this.maxValue = maxValue;
        SetValue(currentValue);
    }
}