using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;  
using System.Collections; 
using System.Collections.Generic;

public class PuzzleUI : MonoBehaviour {

    [SerializeField] GameObject completionPanel;
    [SerializeField] TMP_Text completionText;
    [SerializeField] GameObject generateButton;
    [SerializeField] VoidEvent puzzleCompletedEvent;
    [SerializeField] VoidEvent puzzleResetEvent;
    [SerializeField] VoidEvent puzzleGeneratedEvent;
    [SerializeField] VoidEvent onLevelCompleteEvent;
    
    void Start() {
        if (completionPanel != null) {
            completionPanel.SetActive(false); 
        }

        if (generateButton != null) {
            generateButton.SetActive(true);
        }
    }

    void OnEnable()
    {
        puzzleCompletedEvent.RegisterListener(ShowCompletionPanel);
        puzzleResetEvent.RegisterListener(HideCompletionPanel);
        puzzleGeneratedEvent.RegisterListener(HideGenerateButton);
    }

    void OnDisable() {
        puzzleCompletedEvent.UnregisterListener(ShowCompletionPanel);
        puzzleResetEvent.UnregisterListener(HideCompletionPanel);
        puzzleGeneratedEvent.UnregisterListener(HideGenerateButton);
    }

    void ShowCompletionPanel() {
        if (completionPanel != null) {
            completionPanel.SetActive(true);
        }

        onLevelCompleteEvent.Raise();
    }

    void HideCompletionPanel() {
        if (completionPanel != null) {
            completionPanel.SetActive(false);
        }
    }
    
    void HideGenerateButton() {
        if (generateButton != null) {
            generateButton.SetActive(false);
        }
    }
}
