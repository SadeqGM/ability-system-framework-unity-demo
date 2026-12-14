using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class FloatingTextManager : MonoBehaviour
{
    public static FloatingTextManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private FloatingText popupPrefab;
    [SerializeField] private RectTransform popupContainer;
    [SerializeField] private Camera worldCamera;

    public Camera WorldCamera => worldCamera;
    public RectTransform PopupContainer => popupContainer;

    [Header("Pooling")]
    [SerializeField] private int initialPoolSize = 20;

    private readonly Queue<FloatingText> pool = new();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (worldCamera == null)
            worldCamera = Camera.main;

        CreatePool();
    }

    private void OnEnable()
    {
        GameEventsSystem.OnEffectAppliedOnObject += HandleEffectEvent;
    }

    private void OnDisable()
    {
        GameEventsSystem.OnEffectAppliedOnObject -= HandleEffectEvent;
    }
    private void CreatePool()
    {
        for (int i = 0; i < initialPoolSize; i++)
        {
            FloatingText popup = CreatePopup();
            ReturnToPool(popup);
        }
    }

    private FloatingText CreatePopup()
    {
        FloatingText popup = Instantiate(
            popupPrefab,
            popupContainer
        );

        popup.Initialize(this);

        return popup;
    }

    public void Show(
        string text,
        Vector3 worldPosition,
        FloatingTextStyle style = null)
    {
        FloatingText popup = GetFromPool();

        popup.Show(text, worldPosition, style);
    }

    public void ShowDamage(
        float damage,
        Vector3 worldPosition,
        bool critical = false)
    {
        string text = Mathf.RoundToInt(damage).ToString();

        FloatingTextStyle style = critical
            ? FloatingTextStyle.Critical
            : FloatingTextStyle.Damage;

        Show(text, worldPosition, style);
    }

    public void ShowHeal(
        float amount,
        Vector3 worldPosition)
    {
        Show(
            "+" + Mathf.RoundToInt(amount),
            worldPosition,
            FloatingTextStyle.Heal
        );
    }

    public void ShowMiss(Vector3 worldPosition)
    {
        Show(
            "MISS",
            worldPosition,
            FloatingTextStyle.Miss
        );
    }

    private FloatingText GetFromPool()
    {
        if (pool.Count == 0)
            return CreatePopup();

        return pool.Dequeue();
    }

    public void ReturnToPool(FloatingText popup)
    {
        popup.gameObject.SetActive(false);
        pool.Enqueue(popup);
    }

    public void HandleEffectEvent(EffectApplyEvent effectApply)
    {
        string text = $"{effectApply.EffectTitle} {effectApply.EffectAmount}";
        Vector3 position = effectApply.TargetGameObject.transform.position + new Vector3(0, 4f, 0)
            + 2 * Random.insideUnitSphere;
        Show(text, position, effectApply.EffectDef.textStyle);
    }
}