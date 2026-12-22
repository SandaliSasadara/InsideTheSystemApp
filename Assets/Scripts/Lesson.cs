using UnityEngine;

[System.Serializable]
public class LearningStep
{
    [TextArea] public string subtitle;
    public int codeLine;
    public int stopIndex;
}

[System.Serializable]
public class PartData
{
    public string objectName;
    public string title;
    public Color colour = Color.white;
    [TextArea] public string summary;
    [TextArea] public string represents;
    [TextArea] public string changesWhen;
    [TextArea] public string example;
}

[CreateAssetMenu(menuName = "Lesson")]
public class Lesson : ScriptableObject
{
    public string title;
    public LearningStep[] steps;
    public PartData[] parts;
    [TextArea(12, 30)] public string codeData;
}