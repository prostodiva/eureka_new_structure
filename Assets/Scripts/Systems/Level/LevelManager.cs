using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour, ILevelManager
{
    [SerializeField] LevelConfig levelConfig;
    [SerializeField] VoidEvent onPlayerDiedEvent;
    [SerializeField] VoidEvent onLevelCompleteEvent;

    int currentLevelIndex = 0;
    private string nextLevelName;

    void OnEnable()
    {
        if (onPlayerDiedEvent != null)
            onPlayerDiedEvent.RegisterListener(OnPlayerDied);

        if (onLevelCompleteEvent != null)
        {
            onLevelCompleteEvent.RegisterListener(OnLevelComplete);
        }
    }

    void OnDisable()
    {
        if (onPlayerDiedEvent != null)
            onPlayerDiedEvent.UnregisterListener(OnPlayerDied);

        if (onLevelCompleteEvent != null)
            onLevelCompleteEvent.UnregisterListener(OnLevelComplete);
    }

    void OnPlayerDied()
    {
        LoadGameOver();
    }

    void OnLevelComplete()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        int index = levelConfig.levels.IndexOf(currentScene);

        
        if (index + 1 < levelConfig.levels.Count)
        {
            nextLevelName = levelConfig.levels[index + 1];
        }
        else
        {
            nextLevelName = levelConfig.menuSceneName;
        }
        
    }
    
    public void LoadNextLevel()
    {
        if (!string.IsNullOrEmpty(nextLevelName))
        {
            SceneManager.LoadScene(nextLevelName);
        }
    }

    public void LoadGame()
    {
        SceneManager.LoadScene(levelConfig.levels[currentLevelIndex]);
    }

    public void LoadMainMenu()
    {
        ServiceLocator.Get<IScore>().ResetScore();
        SceneManager.LoadScene(levelConfig.menuSceneName);
    }

    public void LoadGameOver()
    {
        StartCoroutine(WaitAndLoad(levelConfig.gameOverSceneName, levelConfig.sceneLoadDelay));
    }

    IEnumerator WaitAndLoad(string sceneName, float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene(sceneName);
    }
}