using UnityEngine;

[System.Serializable]
public class LearningStep
{
    [TextArea] public string subtitle;   // plain-English narration
    public int codeLine;                 // code line to highlight
    public int stopIndex;                // packet stop, 0 to 3
}

[CreateAssetMenu(menuName = "Lesson")]
public class Lesson : ScriptableObject
{
    public string title;
    public LearningStep[] steps;
}