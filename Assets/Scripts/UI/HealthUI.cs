using UnityEngine;

public class HealthUI : MonoBehaviour
{
    [SerializeField] GameObject[] hearts;
    [SerializeField] int healthPerHeart = 3;
    [SerializeField] VoidEvent onHealthChangedEvent;

    IHealthManager healthManager;

    void Awake()
    {
        healthManager = ServiceLocator.Get<IHealthManager>();
    }

    void OnEnable()
    {
        onHealthChangedEvent.RegisterListener(UpdateHearts);
        UpdateHearts(); 
    }

    
    void OnDisable()
    {
        onHealthChangedEvent.UnregisterListener(UpdateHearts);
    }

    void UpdateHearts()
    {
        if (healthManager == null) return;

        int current = healthManager.CurrentHealth;
        int heartsToShow = Mathf.CeilToInt(current / (float)healthPerHeart);

        for (int i = 0; i < hearts.Length; i++)
        {
            bool visible = i < heartsToShow;
            hearts[i].SetActive(visible);
        }
    }
}
