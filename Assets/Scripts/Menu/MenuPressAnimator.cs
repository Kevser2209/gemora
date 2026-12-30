using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
public sealed class MenuPressAnimator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private float pressedScale = 0.96f;
    private Vector3 restScale = Vector3.one;
    private bool captured;

    private void Awake()
    {
        Capture();
    }

    private void OnEnable()
    {
        Capture();
        transform.localScale = restScale;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Capture();
        transform.localScale = restScale * pressedScale;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        transform.localScale = restScale;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = restScale;
    }

    private void Capture()
    {
        if (!captured)
        {
            restScale = transform.localScale == Vector3.zero ? Vector3.one : transform.localScale;
            captured = true;
        }
    }
}
