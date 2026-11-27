using System.Text;
using UnityEngine;
using TMPro;

public class CodePanel : MonoBehaviour
{
    public TMP_Text text;

    static readonly string[] files = { "OrdersController.cs", "OrderService.cs", "OrderRepository.cs" };

    // line number, file index, code (shortened for the phone screen)
    static readonly (int n, int f, string t)[] code =
    {
        (1, 0, "PlaceOrder(OrderRequest req)"),
        (2, 0, "var order = _service.Place(req);"),
        (3, 0, "return Ok(order);"),
        (4, 1, "Order Place(OrderRequest req)"),
        (5, 1, "if (req.Quantity <= 0) throw ..."),
        (6, 1, "var order = new Order(...);"),
        (7, 1, "_repo.Save(order);"),
        (8, 1, "return order;"),
        (9, 2, "void Save(Order o)"),
        (10, 2, "_db.Orders.Add(o); _db.SaveChanges();")
    };

    public void Show(int codeLine)
    {
        int file = 0;
        foreach (var c in code) if (c.n == codeLine) file = c.f;

        var sb = new StringBuilder();
        sb.AppendLine("<color=#9DB2C8>" + files[file] + "</color>");
        foreach (var c in code)
        {
            if (c.f != file) continue;
            string line = c.n.ToString().PadLeft(2) + "  <noparse>" + c.t + "</noparse>";
            if (c.n == codeLine)
                sb.AppendLine("<color=#FFE98A><b>> " + line + "</b></color>");
            else
                sb.AppendLine("  " + line);
        }
        text.text = sb.ToString();
    }
}