using System.Collections.Generic;

public class Stat
{
    public float BaseValue;

    private List<float> modifiers = new();

    public float Value
    {
        get
        {
            float result = BaseValue;

            foreach (var mod in modifiers)
                result += mod;

            return result;
        }
    }

    public void AddModifier(float value)
    {
        modifiers.Add(value);
    }

    public void RemoveModifier(float value)
    {
        modifiers.Remove(value);
    }
}
