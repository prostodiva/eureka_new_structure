using UnityEngine;

[CreateAssetMenu(fileName = "HealthConfig", menuName = "Eureka/Health Config")]
public class HealthConfig : ScriptableObject
{
    [Header("Core")]
    public int maxHealth = 9;         
    public int startingHealth = 9;    
}