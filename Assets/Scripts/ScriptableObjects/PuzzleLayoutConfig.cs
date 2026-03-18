using UnityEngine;

[System.Serializable]
public class PieceLayout
{
    public int pieceID;
    public Vector3 correctPosition;
}

[CreateAssetMenu(fileName = "PuzzleLayout", menuName = "Eureka/Puzzle Layout")]
public class PuzzleLayoutConfig : ScriptableObject
{
    public PieceLayout[] pieces;
}