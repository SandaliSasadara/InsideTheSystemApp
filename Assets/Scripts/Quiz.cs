using UnityEngine;

[CreateAssetMenu(menuName = "Quiz")]
public class Quiz : ScriptableObject
{
    public string title;
    public string saveKey = "Scene1_Best";
    [TextArea(12, 40)] public string questionData;
}