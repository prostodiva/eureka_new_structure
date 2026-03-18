using UnityEngine;
using System;

public class HintAnimationController : MonoBehaviour, IHintSystem {

    [Header("Character")]
    [SerializeField] Animator characterAnimator;
    [SerializeField] Transform characterTransform;
    private Vector3 originalPosition;
    private bool okButtonVisible = false;

    [SerializeField] VoidEvent onHintAnimationEvent;
    [SerializeField] VoidEvent onOkayAnimationEvent;
    [SerializeField] VoidEvent onOkayAnimationCompletedEvent;
    [SerializeField] VoidEvent onSnapPieceEvent;

    void Start() {
        if (characterTransform != null) {
            originalPosition = characterTransform.position;
        }
    }

    public void PlayHintAnimation() {
        if (characterAnimator != null) {
            characterAnimator.SetTrigger("isHintPressed");
        }

        onHintAnimationEvent.Raise();
        onSnapPieceEvent.Raise();
        
        HintUI ui = FindObjectOfType<HintUI>();
        if (ui != null) ui.ShowOkayButton();
    }
    
    public void RaiseSnapPieceEvent() {
        onSnapPieceEvent.Raise();
    }

    public void PlayOkayAnimation() {
        if (characterAnimator != null) {
            characterAnimator.SetTrigger("isOkPressed");
            onOkayAnimationEvent.Raise();
        }
    }

    public void OnOkayAnimationComplete() {
        if (characterTransform != null) {
            characterTransform.position = originalPosition;
        }

        onOkayAnimationCompletedEvent.Raise();
    }
    
    public void OnOkayButtonPressed() {
        if (characterTransform != null)
            characterTransform.position = originalPosition;

        onOkayAnimationCompletedEvent.Raise();
        HintUI ui = FindObjectOfType<HintUI>();
        if (ui != null)
            ui.HideAll(); 
        okButtonVisible = false; 
    }
}