using UnityEngine;

public class Bootstrapper : MonoBehaviour {

    [SerializeField] AudioSystem audioSystem;
    [SerializeField] PuzzleManager puzzleManager;
    [SerializeField] LevelManager levelManager;
    [SerializeField] HintAnimationController hintSystem; 
    [SerializeField] HealthManager healthManager;
    [SerializeField] ScoreManager scoreManager;
    [SerializeField] TutorialManager tutorialManager;

    void Awake() {
        ServiceLocator.Register<IAudioSystem>(audioSystem);
        ServiceLocator.Register<IPuzzleManager>(puzzleManager);
        ServiceLocator.Register<ILevelManager>(levelManager);
        ServiceLocator.Register<IHintSystem>(hintSystem);  
        ServiceLocator.Register<IHealthManager>(healthManager);
        ServiceLocator.Register<IScore>(scoreManager);
        ServiceLocator.Register<ITutorialManager>(tutorialManager);
    }

    void OnDestroy() {
        ServiceLocator.Unregister<IAudioSystem>();
        ServiceLocator.Unregister<IPuzzleManager>();
        ServiceLocator.Unregister<ILevelManager>();
        ServiceLocator.Unregister<IHintSystem>();
        ServiceLocator.Unregister<IHealthManager>();
        ServiceLocator.Unregister<IScore>();
        ServiceLocator.Unregister<ITutorialManager>();
    }
} 