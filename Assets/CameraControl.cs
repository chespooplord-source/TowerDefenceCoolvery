using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float minZoom = 2f;
    public float maxZoom = 10f;
    public float zoomSensitivity = 2f;
    public float zoomSmoothing = 8f;

    [Header("Pan Settings")]
    public float panSensitivity = 1f;
    public float panSmoothing = 8f;

    [Header("Map Fixed Limits (Full Sprite Bounds)")]
    public float mapMinX = -15f;
    public float mapMaxX = 15f;
    public float mapMinY = -10f;
    public float mapMaxY = 10f;

    private Camera cam;
    private float targetZoom;
    private Vector3 targetPosition;
    private Vector3 lastMousePosition;

    void Start()
    {
        cam = GetComponent<Camera>();
        if (cam != null)
        {
            targetZoom = cam.orthographicSize;
        }
        targetPosition = transform.position;
    }

    void Update()
    {
        if (cam == null || !cam.orthographic) return;

        HandleZoom();
        HandlePan();
        ApplySmoothMovement();
    }

    private void HandleZoom()
    {
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scrollInput) > 0.01f)
        {
            targetZoom -= scrollInput * zoomSensitivity * targetZoom;
            targetZoom = Mathf.Clamp(targetZoom, minZoom, maxZoom);
        }
    }

    private void HandlePan()
    {
        if (Input.GetMouseButtonDown(1))
        {
            lastMousePosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(1))
        {
            Vector3 mouseDelta = Input.mousePosition - lastMousePosition;
            float screenFactor = cam.orthographicSize / Screen.height;

            float moveX = -mouseDelta.x * panSensitivity * screenFactor * 2f;
            float moveY = -mouseDelta.y * panSensitivity * screenFactor * 2f;

            targetPosition += new Vector3(moveX, moveY, 0f);
            lastMousePosition = Input.mousePosition;
        }
    }

    private void ApplySmoothMovement()
    {
        cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, targetZoom, Time.deltaTime * zoomSmoothing);

        float futureHeight = targetZoom;
        float futureWidth = futureHeight * cam.aspect;

        float validMinX = mapMinX + futureWidth;
        float validMaxX = mapMaxX - futureWidth;
        float validMinY = mapMinY + futureHeight;
        float validMaxY = mapMaxY - futureHeight;

        if (validMinX > validMaxX) targetPosition.x = (mapMinX + mapMaxX) / 2f;
        else targetPosition.x = Mathf.Clamp(targetPosition.x, validMinX, validMaxX);

        if (validMinY > validMaxY) targetPosition.y = (mapMinY + mapMaxY) / 2f;
        else targetPosition.y = Mathf.Clamp(targetPosition.y, validMinY, validMaxY);

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, new Vector3(targetPosition.x, targetPosition.y, transform.position.z), Time.deltaTime * panSmoothing);

        float currentHeight = cam.orthographicSize;
        float currentWidth = currentHeight * cam.aspect;

        float curMinX = mapMinX + currentWidth;
        float curMaxX = mapMaxX - currentWidth;
        float curMinY = mapMinY + currentHeight;
        float curMaxY = mapMaxY - currentHeight;

        if (curMinX <= curMaxX) smoothedPosition.x = Mathf.Clamp(smoothedPosition.x, curMinX, curMaxX);
        else smoothedPosition.x = (mapMinX + mapMaxX) / 2f;

        if (curMinY <= curMaxY) smoothedPosition.y = Mathf.Clamp(smoothedPosition.y, curMinY, curMaxY);
        else smoothedPosition.y = (mapMinY + mapMaxY) / 2f;

        transform.position = smoothedPosition;
    }
}
