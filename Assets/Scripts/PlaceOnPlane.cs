using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class PlaceOnPlane : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public Transform systemRoot;
    public float scale = 0.25f;

    static readonly List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Start() { systemRoot.gameObject.SetActive(false); }

    void Update()
    {
        var screen = Touchscreen.current;
        if (screen == null) return;
        var touch = screen.primaryTouch;
        if (!touch.press.wasPressedThisFrame) return;

        // ignore taps that land on the UI buttons
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(touch.touchId.ReadValue())) return;

        Vector2 pos = touch.position.ReadValue();
        if (raycastManager.Raycast(pos, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose pose = hits[0].pose;
            systemRoot.position = pose.position;
            systemRoot.localScale = Vector3.one * scale;
            systemRoot.gameObject.SetActive(true);
        }
    }
}