using UnityEngine;
using UnityEngine.EventSystems;

public class VirtualJoystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background;
    public RectTransform handle;
    public float maxRadius = 85f;

    public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);

    public void OnDrag(PointerEventData eventData)
    {
        if (background == null || handle == null) return;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            background, eventData.position, eventData.pressEventCamera, out Vector2 localPos))
        {
            Vector2 norm = localPos / maxRadius;
            if (norm.magnitude > 1f) norm.Normalize();
            handle.anchoredPosition = norm * maxRadius;
            GameInput.TouchMove = norm;
        }
    }

    public void OnPointerUp(PointerEventData eventData) => ResetStick();
    void OnDisable() => ResetStick();

    void ResetStick()
    {
        if (handle != null) handle.anchoredPosition = Vector2.zero;
        GameInput.TouchMove = Vector2.zero;
    }
}
