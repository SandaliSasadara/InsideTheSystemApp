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
        public string sceneName;
        public string saveKey;
        public int total = 6;
    }

    public Card[] cards;

    void Start()
    {
        foreach (var c in cards)
        {
            var label = c.button.GetComponentInChildren<TMP_Text>();
            bool ready = !string.IsNullOrWhiteSpace(c.sceneName);
            string status;
            if (!ready) status = "Coming soon";
            else if (PlayerPrefs.HasKey(c.saveKey)) status = "Best quiz: " + PlayerPrefs.GetInt(c.saveKey) + " of " + c.total;
            else status = "About 3 min";

            label.text = "<b>" + c.title + "</b>\n<size=70%><color=#5B6573>" + status + "</color></size>";
            c.button.interactable = ready;
            if (ready)
            {
                string s = c.sceneName.Trim();
                c.button.onClick.AddListener(() => SceneManager.LoadScene(s));
            }
        }
    }
}