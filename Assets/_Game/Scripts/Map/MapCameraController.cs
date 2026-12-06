using UnityEngine;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>Pan and zoom controls for a top-down operational map camera.</summary>
[RequireComponent(typeof(Camera))]
public sealed class MapCameraController : MonoBehaviour
{
    [Header("Zoom")]
    [Tooltip("Closest zoom. Smaller orthographic size means a closer view.")]
    [Min(0.1f)] public float minZoomSize = 4f;
    [Tooltip("Farthest zoom. Defaults to the current full-map overview.")]
    [Min(0.1f)] public float maxZoomSize = 16.8f;
    [Tooltip("Orthographic-size change per mouse-wheel notch.")]
    [Min(0f)] public float zoomSpeed = 2.4f;
    [Min(0f)] public float zoomSmoothing = 12f;

    [Header("Movement")]
    [Tooltip("WASD movement speed in map units per second.")]
    [Min(0f)] public float keyboardPanSpeed = 18f;
    public bool edgeScrolling = true;
    [Min(0f)] public float edgeMarginPixels = 24f;
    [Tooltip("Edge-scroll speed in map units per second.")]
    [Min(0f)] public float edgePanSpeed = 18f;

    [Header("Map bounds")]
    public bool clampToMapBounds = true;
    [Tooltip("X and Z coordinates of the southwest map corner.")]
    public Vector2 mapMin = new Vector2(-28f, -14f);
    [Tooltip("X and Z coordinates of the northeast map corner.")]
    public Vector2 mapMax = new Vector2(28f, 14f);

    private Camera mapCamera;
    private float targetZoomSize;

    private void Awake()
    {
        mapCamera = GetComponent<Camera>();
        if (mapCamera == null) return;
        mapCamera.orthographic = true;
        maxZoomSize = Mathf.Max(minZoomSize, maxZoomSize);
        targetZoomSize = Mathf.Clamp(mapCamera.orthographicSize, minZoomSize, maxZoomSize);
        mapCamera.orthographicSize = targetZoomSize;
        ClampPositionToMap();
    }

    private void Update()
    {
        if (mapCamera == null) mapCamera = GetComponent<Camera>();
        if (mapCamera == null) return;

        float deltaTime = Time.unscaledDeltaTime;
        bool pointerOverUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        ReadZoom(pointerOverUI);
        float smoothing = zoomSmoothing <= 0f ? 1f : 1f - Mathf.Exp(-zoomSmoothing * deltaTime);
        mapCamera.orthographicSize = Mathf.Lerp(mapCamera.orthographicSize, targetZoomSize, smoothing);

        Vector2 keyboardMovement = ReadKeyboardMovement();
        Vector2 edgeMovement = edgeScrolling && !pointerOverUI ? ReadEdgeMovement() : Vector2.zero;
        if (keyboardMovement.sqrMagnitude > 1f) keyboardMovement.Normalize();
        if (edgeMovement.sqrMagnitude > 1f) edgeMovement.Normalize();

        transform.position += new Vector3(keyboardMovement.x, 0f, keyboardMovement.y) * keyboardPanSpeed * deltaTime;
        transform.position += new Vector3(edgeMovement.x, 0f, edgeMovement.y) * edgePanSpeed * deltaTime;

        ClampPositionToMap();
    }

    private void ReadZoom(bool pointerOverUI)
    {
        if (pointerOverUI) return;
        float scrollY = 0f;
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null) scrollY = Mouse.current.scroll.ReadValue().y;
#elif ENABLE_LEGACY_INPUT_MANAGER
        scrollY = Input.mouseScrollDelta.y;
#endif
        if (Mathf.Abs(scrollY) < 0.001f) return;
        float notches = Mathf.Abs(scrollY) > 20f ? scrollY / 120f : scrollY;
        targetZoomSize = Mathf.Clamp(targetZoomSize - notches * zoomSpeed, minZoomSize, maxZoomSize);
    }

    private Vector2 ReadKeyboardMovement()
    {
        Vector2 movement = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) movement.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) movement.x += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) movement.y -= 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) movement.y += 1f;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
#endif
        return movement;
    }

    private Vector2 ReadEdgeMovement()
    {
        Vector2 movement = Vector2.zero;
        Vector2 pointerPosition;
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return movement;
        pointerPosition = Mouse.current.position.ReadValue();
#elif ENABLE_LEGACY_INPUT_MANAGER
        pointerPosition = Input.mousePosition;
#else
        return movement;
#endif
        if (pointerPosition.x <= edgeMarginPixels) movement.x -= 1f;
        else if (pointerPosition.x >= Screen.width - edgeMarginPixels) movement.x += 1f;
        if (pointerPosition.y <= edgeMarginPixels) movement.y -= 1f;
        else if (pointerPosition.y >= Screen.height - edgeMarginPixels) movement.y += 1f;
        return movement;
    }

    private void ClampPositionToMap()
    {
        if (!clampToMapBounds || mapCamera == null) return;
        float halfHeight = mapCamera.orthographicSize;
        float halfWidth = halfHeight * mapCamera.aspect;
        float minX = mapMin.x + halfWidth;
        float maxX = mapMax.x - halfWidth;
        float minZ = mapMin.y + halfHeight;
        float maxZ = mapMax.y - halfHeight;

        Vector3 position = transform.position;
        position.x = minX > maxX ? (mapMin.x + mapMax.x) * 0.5f : Mathf.Clamp(position.x, minX, maxX);
        position.z = minZ > maxZ ? (mapMin.y + mapMax.y) * 0.5f : Mathf.Clamp(position.z, minZ, maxZ);
        transform.position = position;
    }
}
