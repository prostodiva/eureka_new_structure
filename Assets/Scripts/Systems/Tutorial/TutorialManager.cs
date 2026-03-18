using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections; 
using System.Collections.Generic;
using UnityEngine;
using System.Collections;
using System.Linq;

public class TutorialManager : MonoBehaviour, ITutorialManager
{
    [Header("References")]
    [SerializeField] TutorialUI tutorialUI;
    [SerializeField] PuzzleManager puzzleManager;

    [Header("Events")]
    [SerializeField] VoidEvent onTutorialStartEvent;
    [SerializeField] VoidEvent onTutorialFinishedEvent;

    private TutorialStep currentStep = TutorialStep.None;
    public bool IsTutorialActive { get; private set; } = false;
    public int CurrentStepID => (int)currentStep;
    public TutorialStep CurrentStepEnum => currentStep;
    [SerializeField] private TutorialConfig tutorialConfig;

    public int GetPieceForStep(TutorialStep step)
    {
        return tutorialConfig.steps.FirstOrDefault(s => s.step == step).pieceID;
    }

    void Awake()
    {
        ServiceLocator.Register<ITutorialManager>(this);
    }

    void OnEnable()
    {
        puzzleManager.puzzleGeneratedEvent.RegisterListener(OnPuzzleReady);
    }

    void OnDisable()
    {
        puzzleManager.puzzleGeneratedEvent.UnregisterListener(OnPuzzleReady);
    }

    void OnPuzzleReady()
    {
        StartTutorial();
    }

    public void StartTutorial()
    {
        IsTutorialActive = true;
        currentStep = TutorialStep.PickFirstPiece;
        onTutorialStartEvent?.Raise();
        
        AnimateFirstPiece();
    }

    public void CompleteTutorial()
    {
        IsTutorialActive = false;
        currentStep = TutorialStep.Finished;
        onTutorialFinishedEvent?.Raise();
    }

    public void NextStep()
    {
        if (currentStep == TutorialStep.PickFirstPiece)
        {
            currentStep = TutorialStep.PlaceFirstPiece;
        }
        else if (currentStep == TutorialStep.PlaceFirstPiece)
        {
            CompleteTutorial();
        }
    }

    public void AnimateFirstPiece()
    {
        int pieceID = GetPieceForStep(currentStep);
        if (!puzzleManager.TryGetPiece(pieceID, out PuzzlePiece piece))
            return;

        Vector3 startWorldPos = piece.transform.position;
        Vector3 targetWorldPos = piece.CorrectPosition;
        
        tutorialUI.gameObject.SetActive(true);
        tutorialUI.ShowHand();
        
        tutorialUI.DragPiece(startWorldPos, targetWorldPos, 0.5f, Camera.main, piece);
    }

    private IEnumerator SnapPieceAfterDelay(PuzzlePiece piece, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (piece != null)
        {
            puzzleManager.SnapOnePiece(piece.PieceID); 
        }
    }
}