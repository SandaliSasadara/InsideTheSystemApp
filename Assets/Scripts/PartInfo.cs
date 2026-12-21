using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PartInfo : MonoBehaviour
{
    public GameObject card;
    public TMP_Text title;
    public TMP_Text body;
    public Image chip;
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

    string Fmt(string a, string b, string l3, string c)
    {
        string h = "<color=#5B6573><size=70%>";
        return h + "WHAT IT DOES</size></color>\n" + a + "\n\n"
             + h + "WHAT IT REPRESENTS</size></color>\n" + b + "\n\n"
             + h + l3 + "</size></color>\n" + c;
    }

    void Show(string part)
    {
        string t, b; Color col;
        switch (part)
        {
            case "Slab_Presentation":
                t = "Presentation layer"; col = Hex("3B82D6");
                b = Fmt("Takes input and shows results.", "The screen the customer sees.", "CHANGES WHEN", "A page design changes.");
                break;
            case "Slab_Business":
                t = "Business layer"; col = Hex("7E5BC4");
                b = Fmt("Holds the shop's rules, like checking the quantity.", "The decisions of the system.", "CHANGES WHEN", "A rule changes, like a discount.");
                break;
            case "Slab_DataAccess":
                t = "Data Access layer"; col = Hex("3FA37F");
                b = Fmt("Reads and writes data for the layers above.", "The go-between for the database.", "CHANGES WHEN", "The database changes.");
                break;
            case "DB_Drum":
                t = "Database"; col = Hex("E08A3C");
                b = Fmt("Stores the data permanently.", "The shop's saved orders.", "CHANGES WHEN", "A new column is added.");
                break;
            case "Packet":
                t = "Data packet"; col = Hex("1AA7C9");
                b = Fmt("Carries the request down and the answer back up.", "A message between parts of the system.", "IN THIS LESSON", "The Place order request.");
                break;
            default:
                return;
        }
        title.text = t;
        body.text = b;
        if (chip != null) chip.color = col;
        card.SetActive(true);
    }

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString("#" + h, out Color c);
        return c;
    }

    public void Close() { card.SetActive(false); }
}