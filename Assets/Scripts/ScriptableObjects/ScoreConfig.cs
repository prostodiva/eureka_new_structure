using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ScoreConfig", menuName = "Eureka/Score Config")]
public class ScoreConfig : ScriptableObject
{
    public int scoreAmount = 10; 
    public int levelBonusAmount = 100; 
}