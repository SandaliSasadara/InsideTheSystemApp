using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceOnPlane : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public ARPlaneManager planeManager;
    public Transform systemRoot;
    public GameObject moveButton;
    public float scale = 0.25f;
    bool placed = false;
    public static int placedFrame = -10;

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start()
    {
        systemRoot.gameObject.SetActive(false);
        if (moveButton != null) moveButton.SetActive(false);
    }

    public void ResetPlacement()
    {
        placed = false;
        systemRoot.gameObject.SetActive(false);
        if (moveButton != null) moveButton.SetActive(false);
        SetPlanesVisible(true);
    }

    void SetPlanesVisible(bool on)
    {
        planeManager.enabled = on;
        foreach (var p in planeManager.trackables) p.gameObject.SetActive(on);
    }

    void Update()
    {
        if (placed) return;

        bool pressed = false, overUI = false;
        Vector2 pos = Vector2.zero;

        var screen = Touchscreen.current;
        if (screen != null && screen.primaryTouch.press.wasPressedThisFrame)
        {
            pressed = true;
            pos = screen.primaryTouch.position.ReadValue();
            overUI = EventSystem.current != null &&
                     EventSystem.current.IsPointerOverGameObject(screen.primaryTouch.touchId.ReadValue());
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            pressed = true;
            pos = Mouse.current.position.ReadValue();
            overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        if (!pressed || overUI) return;

        if (raycastManager.Raycast(pos, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = hits[0].pose;
            systemRoot.position = pose.position;
            systemRoot.localScale = Vector3.one * scale;
            systemRoot.gameObject.SetActive(true);
            placed = true;
            placedFrame = Time.frameCount;
            if (moveButton != null) moveButton.SetActive(true);
            SetPlanesVisible(false);
        }
    }
}