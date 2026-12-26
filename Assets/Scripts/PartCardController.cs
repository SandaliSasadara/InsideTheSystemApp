using System;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PartCardController : MonoBehaviour
{
    public Lesson lesson;
    public GameObject card;
    public Image dot;
    public TMP_Text title;
    public TMP_Text body;
    public TMP_Text moreLabel;
    public Camera cam;
    public Button moreButton;
    public Button closeButton;

    PartData current;
    bool expanded;

    void Start()
{
    if (moreButton != null) moreButton.onClick.AddListener(ToggleMore);
    if (closeButton != null) closeButton.onClick.AddListener(Close);
}

    void Update()
    {
        bool pressed = false, overUI = false;
        Vector2 pos = Vector2.zero;

        var touch = Touchscreen.current;
        if (touch != null && touch.primaryTouch.press.wasPressedThisFrame)
        {
            pressed = true;
            pos = touch.primaryTouch.position.ReadValue();
            overUI = EventSystem.current != null &&
                     EventSystem.current.IsPointerOverGameObject(touch.primaryTouch.touchId.ReadValue());
        }
        else if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            pressed = true;
            pos = Mouse.current.position.ReadValue();
            overUI = EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        if (!pressed || overUI) return;
        if (Time.frameCount <= PlaceOnPlane.placedFrame + 1) return;

        Camera c = cam != null ? cam : Camera.main;
        var hits = Physics.RaycastAll(c.ScreenPointToRay(pos));
        if (hits.Length == 0) return;

        // the packet wins if the tap touches it, otherwise the nearest part
        var packet = hits.FirstOrDefault(h => h.collider.gameObject.name.Trim() == "Packet");
        var chosen = packet.collider != null ? packet : hits.OrderBy(h => h.distance).First();
        Show(chosen.collider.gameObject.name);
    }

    void Show(string objectName)
    {
        string key = objectName.Trim();
        foreach (var p in lesson.parts)
        {
            if (!string.Equals(p.objectName.Trim(), key, StringComparison.OrdinalIgnoreCase)) continue;

            current = p;
            expanded = false;
            dot.color = p.colour;
            title.text = p.title;
            card.SetActive(true);
            Refresh();
            return;
        }
        Debug.LogWarning("No part data for: '" + objectName + "'");
    }

    void Refresh()
    {
        string hex = ColorUtility.ToHtmlStringRGB(Color.Lerp(current.colour, Color.white, 0.55f));
        string Label(string s) => "<color=#" + hex + "><size=70%><b>" + s + "</b></size></color>\n";

        if (!expanded)
        {
            body.text = current.summary;
            moreLabel.text = "More";
        }
        else
        {
            body.text = Label("REPRESENTS") + current.represents + "\n\n"
                      + Label("CHANGES WHEN") + current.changesWhen + "\n\n"
                      + Label("EXAMPLE") + current.example;
            moreLabel.text = "Less";
        }
        LayoutRebuilder.ForceRebuildLayoutImmediate(card.GetComponent<RectTransform>());
    }

    public void ToggleMore() { expanded = !expanded; Refresh(); }
    public void Close() { card.SetActive(false); }
}