
using TMPro;
using UnityEngine;

public class BonusScoreUI : MonoBehaviour
{
    [SerializeField] VoidEvent scoreChangedEvent;
    [SerializeField] TextMeshProUGUI scoreText;
	[SerializeField] TextMeshProUGUI bonusText;
    [SerializeField] ScoreManager scoreManager;

   void OnEnable()
    {
        if (scoreChangedEvent == null) return; 
        scoreChangedEvent.RegisterListener(UpdateUI);
    }

    void OnDisable()
    {
        scoreChangedEvent.UnregisterListener(UpdateUI);
    }

    void UpdateUI()
    {
        if (scoreManager == null) return; 
        if (scoreText == null) return; 
		if (bonusText == null) return;

        int total = scoreManager.currentScore + scoreManager.levelBonus; 
        scoreText.text = total.ToString();
		bonusText.text = $"+{scoreManager.levelBonus}"; 
    }
}