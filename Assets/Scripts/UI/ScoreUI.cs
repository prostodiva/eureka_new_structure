using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] VoidEvent scoreChangedEvent;
    [SerializeField] TextMeshProUGUI scoreText;

    void OnEnable()
    {
        scoreChangedEvent.RegisterListener(UpdateUI);
    }

    void OnDisable()
    {
        scoreChangedEvent.UnregisterListener(UpdateUI);
    }

    void UpdateUI()
    {
        scoreText.text = ServiceLocator.Get<IScore>().currentScore.ToString();
    }
}