using UnityEngine;

[System.Serializable]
public struct TutorialStepData
{
    public TutorialStep step;
    public int pieceID;
}

[CreateAssetMenu(fileName="TutorialConfig", menuName="Eureka/Tutorial Config")]
public class TutorialConfig : ScriptableObject
{
    public TutorialStepData[] steps;
}