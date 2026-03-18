using UnityEngine;

public interface IPuzzleManager
{
    void PieceSnapped(int pieceID);
    void ResetPuzzle();
    void ScramblePieces();
    bool TryGetCorrectPosition(int pieceID, out Vector3 position);
    PuzzleConfig Config { get; }
}