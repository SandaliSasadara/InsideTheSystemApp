using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class StepController : MonoBehaviour
{
    public Lesson lesson;
    public PacketMover packet;
    public CodePanel codePanel;
    public TMP_Text subtitle;
    public TMP_Text stepCounter;
    public Button backButton;
    public Button nextButton;
    int index = 0;

    void Start() { Show(0); }

    public void Next() { if (index < lesson.steps.Length - 1) Show(index + 1); }
    public void Back() { if (index > 0) Show(index - 1); }
    public void ResetLesson() { Show(0); }

    void Show(int i)
    {
        index = i;
        LearningStep s = lesson.steps[i];
        packet.MoveTo(s.stopIndex);
        subtitle.text = s.subtitle;
        stepCounter.text = "Step " + (i + 1) + " of " + lesson.steps.Length;
        if (codePanel != null) codePanel.Show(s.codeLine);
        if (backButton != null) backButton.interactable = i > 0;
        if (nextButton != null) nextButton.interactable = i < lesson.steps.Length - 1;
    }
}