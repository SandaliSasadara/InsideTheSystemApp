using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class QuizController : MonoBehaviour
{
    public Quiz quiz;
    public TMP_Text progressText, questionText, feedbackText, checkLabel;
    public Button[] answerButtons;
    public Button checkButton;
    public string exitScene = "Scene1_Layered";

    class Q { public string text, explanation; public string[] options = new string[4]; public int correct; }
    List<Q> questions = new List<Q>();
    int index, selected = -1, score;
    bool checkedAnswer, finished;

    void Start()
    {
        foreach (string line in quiz.questionData.Split('\n'))
        {
            string[] p = line.Trim().Split('|');
            if (p.Length < 7) continue;
            var q = new Q { text = p[0].Trim(), explanation = p[6].Trim() };
            for (int i = 0; i < 4; i++) q.options[i] = p[1 + i].Trim();
            q.correct = "ABCD".IndexOf(p[5].Trim().ToUpper()[0]);
            questions.Add(q);
        }
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int k = i;
            answerButtons[i].onClick.AddListener(() => Select(k));
        }
        checkButton.onClick.AddListener(OnCheck);
        ShowQuestion();
    }

    void ShowQuestion()
    {
        Q q = questions[index];
        checkedAnswer = false;
        selected = -1;
        progressText.text = "Question " + (index + 1) + " of " + questions.Count;
        questionText.text = q.text;
        feedbackText.text = "";
        for (int i = 0; i < 4; i++)
        {
            answerButtons[i].gameObject.SetActive(true);
            answerButtons[i].GetComponentInChildren<TMP_Text>().text = "ABCD"[i] + ".  " + q.options[i];
            Tint(i, "FFFFFF");
        }
        checkLabel.text = "Check";
        checkButton.interactable = false;
    }

    void Select(int i)
    {
        if (checkedAnswer || finished) return;
        selected = i;
        for (int k = 0; k < 4; k++) Tint(k, k == i ? "DCE6F7" : "FFFFFF");
        checkButton.interactable = true;
    }

    void OnCheck()
    {
        if (finished) { SceneManager.LoadScene(exitScene); return; }

        if (!checkedAnswer)
        {
            Q q = questions[index];
            bool right = selected == q.correct;
            if (right) score++;
            Tint(q.correct, "D6F0DF");
            if (!right) Tint(selected, "F9DAD5");
            feedbackText.text = right
            ? "<color=#1E7B45><b>Correct.</b></color> " + q.explanation
            : "<color=#B3321F><b>Not quite.</b></color> The answer is " + "ABCD"[q.correct] + ". " + q.explanation;
            checkedAnswer = true;
            checkLabel.text = index == questions.Count - 1 ? "See my score" : "Next question";
        }
        else
        {
            index++;
            if (index >= questions.Count) ShowResult();
            else ShowQuestion();
        }
    }

    void ShowResult()
    {
        finished = true;
        foreach (var b in answerButtons) b.gameObject.SetActive(false);
        int best = Mathf.Max(PlayerPrefs.GetInt(quiz.saveKey, 0), score);
        PlayerPrefs.SetInt(quiz.saveKey, best);
        PlayerPrefs.SetInt(quiz.saveKey + "_Last", score);
        PlayerPrefs.Save();
        progressText.text = "Quiz finished";
        questionText.text = "You scored " + score + " of " + questions.Count;
        feedbackText.text = "Best score: " + best + " of " + questions.Count;
        checkLabel.text = "Back to the lesson";
        checkButton.interactable = true;
    }

    void Tint(int i, string hex)
    {
        ColorUtility.TryParseHtmlString("#" + hex, out Color c);
        answerButtons[i].GetComponent<Image>().color = c;
    }
}