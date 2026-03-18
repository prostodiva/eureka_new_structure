using UnityEngine;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "LevelConfig", menuName = "Eureka/Level Config")]
public class LevelConfig : ScriptableObject
{
    public float sceneLoadDelay = 1f;
    public string menuSceneName = "Menu";
    public string gameOverSceneName = "GameOver";
    public List<string> levels = new List<string>();
}