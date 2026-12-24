using UnityEngine;

public class SafetyNotice : MonoBehaviour
{
    public GameObject panel;
    const string Key = "SafetyAccepted";

    void Start() { panel.SetActive(PlayerPrefs.GetInt(Key, 0) == 0); }

    public void Accept()
    {
        PlayerPrefs.SetInt(Key, 1);
        PlayerPrefs.Save();
        panel.SetActive(false);
    }
}