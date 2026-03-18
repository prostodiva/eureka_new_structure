public interface ITutorialManager
{
    bool IsTutorialActive { get; }
    int CurrentStepID { get; } 
    void StartTutorial();
    void CompleteTutorial();

    void NextStep();
    TutorialStep CurrentStepEnum { get; }
}
