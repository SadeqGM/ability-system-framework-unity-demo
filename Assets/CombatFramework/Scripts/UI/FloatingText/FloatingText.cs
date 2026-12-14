using UnityEngine;
using TMPro;
using UnityEngine.UIElements;

public class FloatingText : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text text;

    [Header("Animation")]
    [SerializeField] private float lifetime = 0.8f;
    [SerializeField] private float moveDistance = 60f;
    [SerializeField] private float moveSpeed = 100f;

    private FloatingTextManager manager;

    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private float timer;
    private Vector3 worldPosition;
    private Vector2 startPosition;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Initialize(FloatingTextManager manager)
    {
        this.manager = manager;
    }

    public void Show(
        string message,
        Vector3 worldposition,
        FloatingTextStyle style)
    {
        gameObject.SetActive(true);

        text.text = message;

        ApplyStyle(style);

        
        this.worldPosition = worldposition;
        Vector2 screenPosition =
            manager.WorldCamera.WorldToScreenPoint(worldPosition);
        startPosition = screenPosition;
        rectTransform.anchoredPosition = screenPosition;


        timer = 0f;

        canvasGroup.alpha = 1f;
    }

    private void Update()
    {
        timer += Time.deltaTime;

        float normalizedTime = timer / lifetime;

        Vector2 screenPosition = manager.WorldCamera.WorldToScreenPoint(worldPosition);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            manager.PopupContainer,
            screenPosition,
            null,
            out startPosition
        );

        Move(normalizedTime);
        Fade(normalizedTime);

        if (timer >= lifetime)
        {
            manager.ReturnToPool(this);
        }
    }

    private void Move(float normalizedTime)
    {
        Vector2 position =
            startPosition +
            Vector2.up * moveDistance * normalizedTime;

        rectTransform.anchoredPosition = position;
    }

    private void Fade(float normalizedTime)
    {
        // Stay visible initially, then fade out.
        float fadeStart = 0.5f;

        if (normalizedTime < fadeStart)
        {
            canvasGroup.alpha = 1f;
            return;
        }

        float fadeTime =
            Mathf.InverseLerp(
                fadeStart,
                1f,
                normalizedTime
            );

        canvasGroup.alpha = 1f - fadeTime;
    }

    private void ApplyStyle(FloatingTextStyle style)
    {
        if (style == null)
            style = FloatingTextStyle.Default;

        text.fontSize = style.fontSize;
        text.color = style.color;
        text.fontStyle = style.fontStyle;
    }
}