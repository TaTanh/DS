using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Button))]
public class HoverButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [SerializeField] private MouseSelectionArrow mouseArrow;
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        
        // Tự động tìm MouseSelectionArrow trong scene nếu chưa gán
        if (mouseArrow == null)
        {
            mouseArrow = FindObjectOfType<MouseSelectionArrow>();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (mouseArrow != null)
            mouseArrow.SetTarget(rectTransform);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (mouseArrow != null)
            mouseArrow.HideArrow();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (mouseArrow != null)
            mouseArrow.PlayClickSound();
    }
}
