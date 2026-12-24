using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class HomeController : MonoBehaviour
{
    [System.Serializable]
    public class Card
    {
        public Button button;
        public string title;
        [TextArea] public string description;
        public string sceneName;
        public string saveKey;
        public int total = 6;
        public bool hero;
    }

    public Card[] cards;

    void Start()
    {
        foreach (var c in cards)
        {
            var label = c.button.GetComponentInChildren<TMP_Text>();
            string scene = (c.sceneName ?? "").Trim();
            bool ready = scene != "";
            string sub = c.description;
            string best = "";
            if (ready && !string.IsNullOrEmpty(c.saveKey) && PlayerPrefs.HasKey(c.saveKey))
                best = "Best quiz: " + PlayerPrefs.GetInt(c.saveKey) + " of " + c.total;
            if (!ready) sub += "  ·  Coming soon";

            if (c.hero)
                label.text = "<size=125%><b>" + c.title + "</b></size>\n<size=70%>" + sub + "</size>"
                           + (best != "" ? "\n\n<size=62%>" + best + "</size>" : "")
                           + "\n\n<size=75%><b>Start lesson  ›</b></size>";
            else
                label.text = "<b>" + c.title + "</b>\n<size=68%><color=#5B6573>" + sub + "</color></size>";

            c.button.interactable = ready;
            if (ready)
                c.button.onClick.AddListener(() => SceneManager.LoadScene(scene));
        }
    }
}