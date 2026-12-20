using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using TMPro;

public class PartInfo : MonoBehaviour
{
    public GameObject card;
    public TMP_Text title;
    public TMP_Text body;
    public Camera cam;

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

        Camera c = cam != null ? cam : Camera.main;
        if (Physics.Raycast(c.ScreenPointToRay(pos), out RaycastHit hit))
            Show(hit.collider.gameObject.name);
    }

    void Show(string part)
    {
        string t, b;
        switch (part)
        {
            case "Slab_Presentation":
                t = "Presentation layer";
                b = "<b>What it does</b>\nTakes input from the user and shows results.\n\n<b>What it represents</b>\nThe screen the customer sees.\n\n<b>Changes when</b>\nThe design of a page changes.";
                break;
            case "Slab_Business":
                t = "Business layer";
                b = "<b>What it does</b>\nHolds the shop's rules, like checking the quantity is at least 1.\n\n<b>What it represents</b>\nThe decisions of the system.\n\n<b>Changes when</b>\nA rule changes, like a new discount.";
                break;
            case "Slab_DataAccess":
                t = "Data Access layer";
                b = "<b>What it does</b>\nReads and writes data for the layers above.\n\n<b>What it represents</b>\nThe go-between for the database.\n\n<b>Changes when</b>\nThe database changes, like SQL Server to PostgreSQL.";
                break;
            case "DB_Drum":
                t = "Database";
                b = "<b>What it does</b>\nStores the data permanently.\n\n<b>What it represents</b>\nThe shop's saved orders.\n\n<b>Changes when</b>\nA new column is added.";
                break;
            case "Packet":
                t = "Data packet";
                b = "<b>What it does</b>\nCarries the request down through the layers and the answer back up.\n\n<b>What it represents</b>\nA message travelling between parts of the system.\n\n<b>In this lesson</b>\nThe Place order request.";
                break;
            default:
                return;
        }
        title.text = t;
        body.text = b;
        card.SetActive(true);
    }

    public void Close() { card.SetActive(false); }
}