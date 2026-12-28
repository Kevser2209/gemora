using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public sealed class BoardInput : MonoBehaviour
{
    [SerializeField] private BoardManager boardManager;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private float swipeThresholdPixels = 48f;
    [SerializeField] private float tapSlopPixels = 18f;

    private bool gestureActive;
    private bool swipeConsumed;
    private int activePointerId = int.MinValue;
    private Vector2 pointerDownScreenPosition;
    private Gem pointerDownGem;

    public void Bind(BoardManager board, Camera camera)
    {
        boardManager = board;
        worldCamera = camera;
    }

    private void Awake()
    {
        if (boardManager == null)
        {
            boardManager = GetComponent<BoardManager>();
        }

        if (worldCamera == null)
        {
            worldCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (boardManager == null || worldCamera == null)
        {
            return;
        }

        if (boardManager.IsBusy || !boardManager.CanAcceptInput)
        {
            ResetGesture();
            return;
        }

        if (!TryReadPointer(out Vector2 screenPosition, out bool pressedThisFrame, out bool releasedThisFrame, out bool isPressed, out int pointerId))
        {
            return;
        }

        if (pressedThisFrame)
        {
            BeginGesture(screenPosition, pointerId);
            return;
        }

        if (!gestureActive || pointerId != activePointerId)
        {
            return;
        }

        if (isPressed)
        {
            TryConsumeSwipe(screenPosition);
        }

        if (releasedThisFrame)
        {
            EndGesture(screenPosition);
        }
    }

    private void BeginGesture(Vector2 screenPosition, int pointerId)
    {
        if (IsPointerOverUI(pointerId))
        {
            ResetGesture();
            return;
        }

        boardManager.NotifyPlayerInteraction();

        gestureActive = true;
        swipeConsumed = false;
        activePointerId = pointerId;
        pointerDownScreenPosition = screenPosition;
        pointerDownGem = RaycastGem(screenPosition);

        if (pointerDownGem != null)
        {
            boardManager.SelectGem(pointerDownGem);
        }
    }

    private void TryConsumeSwipe(Vector2 screenPosition)
    {
        if (swipeConsumed || pointerDownGem == null)
        {
            return;
        }

        Vector2 delta = screenPosition - pointerDownScreenPosition;
        if (delta.magnitude < swipeThresholdPixels)
        {
            return;
        }

        Vector2Int direction = GetDominantDirection(delta);
        if (direction == Vector2Int.zero)
        {
            return;
        }

        swipeConsumed = true;
        boardManager.TrySwipeSwap(pointerDownGem, direction);
    }

    private void EndGesture(Vector2 screenPosition)
    {
        if (!swipeConsumed && pointerDownGem != null)
        {
            float travel = (screenPosition - pointerDownScreenPosition).magnitude;
            if (travel > tapSlopPixels && travel < swipeThresholdPixels)
            {
                boardManager.ClearSelection();
            }
        }

        ResetGesture();
    }

    private void ResetGesture()
    {
        gestureActive = false;
        swipeConsumed = false;
        activePointerId = int.MinValue;
        pointerDownGem = null;
    }

    private Gem RaycastGem(Vector2 screenPosition)
    {
        float depth = Mathf.Abs(worldCamera.transform.position.z);
        Vector3 world = worldCamera.ScreenToWorldPoint(new Vector3(screenPosition.x, screenPosition.y, depth));
        world.z = 0f;

        Collider2D hit = Physics2D.OverlapPoint(world);
        return hit != null ? hit.GetComponentInParent<Gem>() : null;
    }

    private static Vector2Int GetDominantDirection(Vector2 delta)
    {
        if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y))
        {
            return delta.x >= 0f ? Vector2Int.right : Vector2Int.left;
        }

        return delta.y >= 0f ? Vector2Int.up : Vector2Int.down;
    }

    private static bool TryReadPointer(
        out Vector2 screenPosition,
        out bool pressedThisFrame,
        out bool releasedThisFrame,
        out bool isPressed,
        out int pointerId)
    {
        screenPosition = default;
        pressedThisFrame = false;
        releasedThisFrame = false;
        isPressed = false;
        pointerId = -1;

        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen != null)
        {
            var touch = touchscreen.primaryTouch;
            bool touchActive = touch.press.isPressed ||
                               touch.press.wasPressedThisFrame ||
                               touch.press.wasReleasedThisFrame;
            if (touchActive)
            {
                screenPosition = touch.position.ReadValue();
                pressedThisFrame = touch.press.wasPressedThisFrame;
                releasedThisFrame = touch.press.wasReleasedThisFrame;
                isPressed = touch.press.isPressed;
                pointerId = touch.touchId.ReadValue();
                return true;
            }
        }

        Mouse mouse = Mouse.current;
        if (mouse == null)
        {
            Pointer pointer = Pointer.current;
            if (pointer == null)
            {
                return false;
            }

            screenPosition = pointer.position.ReadValue();
            pressedThisFrame = pointer.press.wasPressedThisFrame;
            releasedThisFrame = pointer.press.wasReleasedThisFrame;
            isPressed = pointer.press.isPressed;
            pointerId = pointer.deviceId;
            return pressedThisFrame || releasedThisFrame || isPressed;
        }

        screenPosition = mouse.position.ReadValue();
        pressedThisFrame = mouse.leftButton.wasPressedThisFrame;
        releasedThisFrame = mouse.leftButton.wasReleasedThisFrame;
        isPressed = mouse.leftButton.isPressed;
        pointerId = mouse.deviceId;
        return pressedThisFrame || releasedThisFrame || isPressed;
    }

    private static bool IsPointerOverUI(int pointerId)
    {
        if (EventSystem.current == null)
        {
            return false;
        }

        if (pointerId >= 0 && Touchscreen.current != null)
        {
            return EventSystem.current.IsPointerOverGameObject(pointerId);
        }

        return EventSystem.current.IsPointerOverGameObject();
    }
}
