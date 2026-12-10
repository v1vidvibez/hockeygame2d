using UnityEngine;
using UnityEngine.InputSystem;

public class CameraDragZoom : MonoBehaviour
{
    public float zoomSpeed = 75f;
    public float minZoom = 4f;
    public float maxZoom = 20f;

    private Camera targetCamera;
    private Vector3 dragOrigin;
    private bool isDragging = false;

    void Start()
    {
        targetCamera = GetComponent<Camera>();
        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }
    }

    void Update()
    {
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
        }
    }
}
