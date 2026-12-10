using UnityEngine;
using UnityEngine.InputSystem;

public class CameraDragZoom : MonoBehaviour
{
    public float zoomSpeed = 0.01f;
    public float minZoom = 1f;
    public float maxZoom = 25f;
    public float targetAspect = 16f / 9f;

    private Camera targetCamera;
    private Vector3 dragOrigin;
    private bool isDragging = false;
    private int lastScreenWidth = 0;
    private int lastScreenHeight = 0;
    private Bounds mapBounds;
    private bool hasMapBounds = false;

    void Start()
    {
        targetCamera = GetComponent<Camera>();
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
        FindMapBounds();
        ApplyAspectRatio();
        ClampCameraToMap();
    }

    void FindMapBounds()
    {
        mapBounds = new Bounds(Vector3.zero, new Vector3(81.92f, 40.96f, 0f));
        SpriteRenderer[] allRenderers = FindObjectsByType<SpriteRenderer>();
        for (int i = 0; i < allRenderers.Length; i++)
        {
            string objName = allRenderers[i].gameObject.name;
            if (objName == "map" || objName.Contains("earth"))
            {
                mapBounds = allRenderers[i].bounds;
                break;
            }
        }
        hasMapBounds = true;
    }

    void ApplyAspectRatio()
    {
        if (targetCamera == null)
        {
            return;
        }

        if (Screen.height <= 0)
        {
            return;
        }

        lastScreenWidth = Screen.width;
        lastScreenHeight = Screen.height;

        float windowAspect = (float)Screen.width / (float)Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        Rect rect = new Rect(0f, 0f, 1f, 1f);
        if (scaleHeight < 1f)
        {
            rect.width = 1f;
            rect.height = scaleHeight;
            rect.x = 0f;
            rect.y = (1f - scaleHeight) * 0.5f;
        }
        else
        {
            float scaleWidth = 1f / scaleHeight;
            rect.width = scaleWidth;
            rect.height = 1f;
            rect.x = (1f - scaleWidth) * 0.5f;
            rect.y = 0f;
        }

        targetCamera.rect = rect;
    }

    void ClampCameraToMap()
    {
        if (targetCamera == null || hasMapBounds == false)
        {
            return;
        }

        float maxAllowedZoom = maxZoom;
        float maxZoomY = mapBounds.extents.y;
        float maxZoomX = mapBounds.extents.x / targetAspect;
        if (maxZoomY < maxAllowedZoom)
        {
            maxAllowedZoom = maxZoomY;
        }
        if (maxZoomX < maxAllowedZoom)
        {
            maxAllowedZoom = maxZoomX;
        }

        if (targetCamera.orthographicSize > maxAllowedZoom)
        {
            targetCamera.orthographicSize = maxAllowedZoom;
        }
        if (targetCamera.orthographicSize < minZoom)
        {
            targetCamera.orthographicSize = minZoom;
        }

        float camHalfHeight = targetCamera.orthographicSize;
        float camHalfWidth = camHalfHeight * targetAspect;

        float minX = mapBounds.min.x + camHalfWidth;
        float maxX = mapBounds.max.x - camHalfWidth;
        float minY = mapBounds.min.y + camHalfHeight;
        float maxY = mapBounds.max.y - camHalfHeight;

        Vector3 pos = transform.position;
        if (minX > maxX)
        {
            pos.x = mapBounds.center.x;
        }
        else
        {
            if (pos.x < minX)
            {
                pos.x = minX;
            }
            if (pos.x > maxX)
            {
                pos.x = maxX;
            }
        }

        if (minY > maxY)
        {
            pos.y = mapBounds.center.y;
        }
        else
        {
            if (pos.y < minY)
            {
                pos.y = minY;
            }
            if (pos.y > maxY)
            {
                pos.y = maxY;
            }
        }

        transform.position = pos;
    }

    void Update()
    {
        if (Screen.width != lastScreenWidth || Screen.height != lastScreenHeight)
        {
            ApplyAspectRatio();
            ClampCameraToMap();
        }

        if (Mouse.current == null)
        {
            return;
        }

        if (targetCamera == null)
        {
            return;
        }

        float scrollDelta = Mouse.current.scroll.ReadValue().y;
        if (scrollDelta != 0f)
        {
            float currentSize = targetCamera.orthographicSize;
            float newSize = currentSize - (scrollDelta * zoomSpeed * currentSize * 0.1f);
            if (newSize < minZoom)
            {
                newSize = minZoom;
            }
            if (newSize > maxZoom)
            {
                newSize = maxZoom;
            }
            targetCamera.orthographicSize = newSize;
            ClampCameraToMap();
        }

        bool rightPressedNow = Mouse.current.rightButton.wasPressedThisFrame;
        bool middlePressedNow = Mouse.current.middleButton.wasPressedThisFrame;

        if (rightPressedNow == true || middlePressedNow == true)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Vector3 screenVec = new Vector3(mousePos.x, mousePos.y, 0f);
            dragOrigin = targetCamera.ScreenToWorldPoint(screenVec);
            isDragging = true;
        }

        bool rightHeld = Mouse.current.rightButton.isPressed;
        bool middleHeld = Mouse.current.middleButton.isPressed;
        if (rightHeld == false && middleHeld == false)
        {
            isDragging = false;
        }

        if (isDragging == true)
        {
            Vector2 currentMousePos = Mouse.current.position.ReadValue();
            Vector3 currentScreenVec = new Vector3(currentMousePos.x, currentMousePos.y, 0f);
            Vector3 currentWorldPos = targetCamera.ScreenToWorldPoint(currentScreenVec);
            Vector3 offset = dragOrigin - currentWorldPos;
            offset.z = 0f;
            Vector3 nextPos = transform.position + offset;
            transform.position = nextPos;
            ClampCameraToMap();
        }
    }
}
