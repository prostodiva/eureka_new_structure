using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections; 
using System.Collections.Generic;

public class ScoreManager : MonoBehaviour, IScore
{
    [SerializeField] VoidEvent addScoreEvent;
    [SerializeField] VoidEvent scoreChangedEvent;
    [SerializeField] VoidEvent finalScoreEvent; 
    [SerializeField] int scoreAmount = 10; 
    [SerializeField] int levelBonusAmount = 100; 
    public int currentScore { get; private set; } 
    public int levelBonus { get; private set; }  
	public static ScoreManager Instance { get; private set; }

	void Awake()
	{
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject); 
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject); 
    }

    void OnEnable()
    {
        addScoreEvent.RegisterListener(AddScore);
        finalScoreEvent.RegisterListener(AddLevelBonus);
    }

	void Start()
	{
    	RaiseScoreChanged(); 
	}

    void OnDisable()
    {
        addScoreEvent.UnregisterListener(AddScore);
        finalScoreEvent.UnregisterListener(AddLevelBonus);
    }

    void AddScore()
    {
        AddScore(scoreAmount);
    }
    public void AddScore(int amount)
    {
        currentScore += amount;
        scoreChangedEvent.Raise();
    }

   void RaiseScoreChanged()
    {
        scoreChangedEvent.Raise();
    }
   
    void AddLevelBonus()
    {
        levelBonus += levelBonusAmount;
        AddScore(levelBonusAmount);
    }
}
