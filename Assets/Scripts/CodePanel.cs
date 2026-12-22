using System.Collections.Generic;
using System.Text;
using UnityEngine;
using TMPro;

public class CodePanel : MonoBehaviour
{
    public Lesson lesson;
    public TMP_Text text;

    class Row { public int n; public string file, code, plain; }
    List<Row> rows;

    void Parse()
    {
        rows = new List<Row>();
        foreach (string line in lesson.codeData.Split('\n'))
        {
            string[] p = line.Trim().Split('|');
            if (p.Length < 3 || !int.TryParse(p[0].Trim(), out int n)) continue;
            rows.Add(new Row
            {
                n = n,
                file = p[1].Trim(),
                code = p[2].Trim(),
                plain = p.Length > 3 ? p[3].Trim() : ""
            });
        }
    }

    public void Show(int codeLine)
    {
        if (rows == null) Parse();
        Row cur = rows.Find(r => r.n == codeLine);
        if (cur == null) { text.text = ""; return; }

        var sb = new StringBuilder();
        sb.AppendLine("<color=#9DB2C8>" + cur.file + "</color>");
        foreach (var r in rows)
        {
            if (r.file != cur.file) continue;
            string line = r.n.ToString().PadLeft(2) + "  <noparse>" + r.code + "</noparse>";
            sb.AppendLine(r.n == codeLine
                ? "<color=#FFE98A><b>> " + line + "</b></color>"
                : "  " + line);
        }
        if (cur.plain != "")
            sb.AppendLine("\n<size=75%><color=#9DB2C8>In plain words: " + cur.plain + "</color></size>");
        text.text = sb.ToString();
    }
}