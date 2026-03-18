using UnityEngine;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using System;


public class TutorialUI : MonoBehaviour
{
    [SerializeField] GameObject panel;       
    [SerializeField] private Image handImageUI;
    [SerializeField] private Sprite openHandSprite;
    [SerializeField] private Sprite closedHandSprite;
    [SerializeField] VoidEvent onTutorialStartEvent;
    [SerializeField] VoidEvent onTutorialFinishedEvent;
    [SerializeField] VoidEvent onPuzzleGeneratedEvent;
    private ITutorialManager tutorialManager;
    [SerializeField] private float animationStartDelay = 0.5f;
    [SerializeField] private float approachDuration = 0.4f;
    private RectTransform handImage => handImageUI.rectTransform;
    
    void Awake()
    {
        tutorialManager = ServiceLocator.Get<ITutorialManager>();
        panel.SetActive(false); 
    }
    void OnEnable()
    {
        onTutorialStartEvent.RegisterListener(ShowPanel);
        onTutorialFinishedEvent.RegisterListener(HidePanel);
        onPuzzleGeneratedEvent.RegisterListener(OnPuzzleReady);
    }

    void OnDisable()
    {
        onTutorialStartEvent.UnregisterListener(ShowPanel);
        onTutorialFinishedEvent.UnregisterListener(HidePanel);
        onPuzzleGeneratedEvent.UnregisterListener(OnPuzzleReady);
    }
    
    void OnPuzzleReady()
    {
        ShowPanel();
        ShowHand();
    }

    void ShowPanel() => panel.SetActive(true);
    void HidePanel() => panel.SetActive(false);
    
    public void ShowHand()
    {
        if (handImage != null)
            handImage.gameObject.SetActive(true);
    }

    public void HideHand()
    {
        if (handImage != null)
            handImage.gameObject.SetActive(false);
    }
    

    public void DragPiece(Vector3 startWorld, Vector3 targetWorld, float duration, Camera worldCamera, PuzzlePiece piece = null)
    {
        panel.SetActive(true);
        handImage.gameObject.SetActive(true);
        StartCoroutine(MoveHand(startWorld, targetWorld, duration, worldCamera, piece));
    }
    
       
       private IEnumerator MoveHand(Vector3 startWorld, Vector3 targetWorld, float duration, Camera worldCamera, PuzzlePiece piece = null)
    {
        yield return new WaitForSeconds(1.5f); 

        Vector3 startScreen = worldCamera.WorldToScreenPoint(startWorld);
        Vector3 targetScreen = worldCamera.WorldToScreenPoint(targetWorld);
        
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        Vector2 startCanvasPos;
        Vector2 targetCanvasPos;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(panelRect, startScreen, worldCamera, out startCanvasPos);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(panelRect, targetScreen, worldCamera, out targetCanvasPos);

        // 1. Place hand at center, open
        handImageUI.sprite = openHandSprite;
        handImage.anchoredPosition = Vector2.zero;
        handImageUI.gameObject.SetActive(true);

        // 2. Smoothly move from center to piece
        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / approachDuration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            handImage.anchoredPosition = Vector2.Lerp(Vector2.zero, startCanvasPos, smoothT);
            yield return null;
        }
        handImage.anchoredPosition = startCanvasPos;

        // 3. Brief pause over piece
        yield return new WaitForSeconds(0.15f);

        // 4. Close hand = grab
        handImageUI.sprite = closedHandSprite;
        yield return new WaitForSeconds(0.1f);

        // 5. Drag piece to target
        t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float smoothT = Mathf.SmoothStep(0f, 1f, t);
            
            handImage.anchoredPosition = Vector2.Lerp(startCanvasPos, targetCanvasPos, smoothT);
            
            if (piece != null)
                piece.transform.position = Vector3.Lerp(startWorld, targetWorld, smoothT);
            
            yield return null;
        }

        handImage.anchoredPosition = targetCanvasPos;

        // 6. Open hand = release
        handImageUI.sprite = openHandSprite;
        yield return new WaitForSeconds(0.1f);

        if (piece != null)
        {
            piece.transform.position = targetWorld;
            piece.SnapToPosition();
        }

        HideHand();
    }
    
    public void OnOkayButtonPressed()
    {
        panel.SetActive(false);
        HideHand();
        
        tutorialManager?.NextStep();
    }
}