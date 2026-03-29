using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class DragHandler : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public RectTransform targetSlot;
    public float snapDistance = 80f;
    public UnityEvent OnSnapped = new UnityEvent();

    private RectTransform rectTransform;
    private Canvas canvas;
    private Vector2 originalPosition;
    private bool isSnapped = false;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
        originalPosition = rectTransform.anchoredPosition;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (isSnapped) return;
        rectTransform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isSnapped) return;
        rectTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (isSnapped) return;

        if (targetSlot != null)
        {
            float distance = Vector2.Distance(rectTransform.anchoredPosition, targetSlot.anchoredPosition);
            if (distance < snapDistance)
            {
                rectTransform.anchoredPosition = targetSlot.anchoredPosition;
                isSnapped = true;
                OnSnapped.Invoke();
                return;
            }
        }

        rectTransform.anchoredPosition = originalPosition;
    }

    public bool IsSnapped => isSnapped;

    public void ResetPosition()
    {
        isSnapped = false;
        rectTransform.anchoredPosition = originalPosition;
    }
}
