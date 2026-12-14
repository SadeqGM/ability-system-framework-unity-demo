using UnityEngine;
using TMPro;

[System.Serializable]
public class FloatingTextStyle
{
    public Color color = Color.white;
    public float fontSize = 32f;
    public FontStyles fontStyle = FontStyles.Normal;

    public static FloatingTextStyle Default =>
        new FloatingTextStyle();

    public static FloatingTextStyle Damage =>
        new FloatingTextStyle
        {
            color = Color.white,
            fontSize = 32f,
            fontStyle = FontStyles.Bold
        };

    public static FloatingTextStyle FireDamage =>
        new FloatingTextStyle
        {
            color = Color.red,
            fontSize = 25f,
            fontStyle = FontStyles.Bold
        };

    public static FloatingTextStyle Critical =>
        new FloatingTextStyle
        {
            color = Color.yellow,
            fontSize = 42f,
            fontStyle = FontStyles.Bold
        };

    public static FloatingTextStyle Heal =>
        new FloatingTextStyle
        {
            color = Color.green,
            fontSize = 32f,
            fontStyle = FontStyles.Bold
        };

    public static FloatingTextStyle Miss =>
        new FloatingTextStyle
        {
            color = Color.gray,
            fontSize = 30f,
            fontStyle = FontStyles.Bold
        };
}