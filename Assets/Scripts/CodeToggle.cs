using UnityEngine;
using TMPro;

public class CodeToggle : MonoBehaviour
{
    public GameObject codePanel;
    public GameObject subtitlePanel;
    public GameObject subtitleText;
    public TMP_Text buttonLabel;
    bool showCode = false;

    void Start() { Apply(); }
    public void Toggle() { showCode = !showCode; Apply(); }

    void Apply()
    {
        codePanel.SetActive(showCode);
        subtitlePanel.SetActive(!showCode);
        subtitleText.SetActive(!showCode);
        buttonLabel.text = showCode ? "Text" : "Code";
    }
}