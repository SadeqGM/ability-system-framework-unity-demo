using TMPro;
using UltimateArcadeShooter;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class CursorUI : MonoBehaviour
{
    public Image m_Cursor;

    public TMP_Text m_AimObjectText;

    public RectTransform MainCanvas;

    public static CursorUI Instance;

    [SerializeField] private InputActionReference mousePosition;

    private void Awake()
    {
        Instance = this; 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        DistableAimText();

        if (PlayerCharacter.Instance != null )
            PlayerCharacter.Instance.Context.Input.OnMouseAimUpdate += HandleMouseAim;
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 screenPos = mousePosition.action.ReadValue<Vector2>();
        //Vector3 screenPos = Input.mousePosition;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
                MainCanvas,
                screenPos,
                null,
                out Vector2 localPoint
            );

        m_Cursor.rectTransform.anchoredPosition = localPoint;
    }

    public void HandleMouseAim(GameObject aimObject)
    {
        if (aimObject == null)
        {
            DistableAimText();
            return;
        }

        if (aimObject.TryGetComponent(out TargetableObject targetable))
        {
            EnableAimText(targetable.displayTitle);
            return;
        }

        DistableAimText();
    }
    public void DistableAimText()
    {
        m_AimObjectText.gameObject.SetActive( false );
    }

    public void EnableAimText(string text)
    {
        m_AimObjectText.gameObject.SetActive(true);
        m_AimObjectText.text = text;
    }
}
