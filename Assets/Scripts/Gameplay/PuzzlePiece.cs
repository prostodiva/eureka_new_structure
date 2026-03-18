using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using SpriteGlow;

public class PuzzlePiece : MonoBehaviour
{
    private bool isDragging = false;
    private bool isLocked = false;
    private bool isMouseOver = false;
    private Vector3 offset;
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private int originalSortingOrder;
    private Vector3 originalScale;
    private IAudioSystem audioSystem;
    private IPuzzleManager puzzleManager;
    private PuzzleConfig puzzleConfig;
    private IHealthManager healthManager;
    public int PieceID => pieceID;
    private SpriteGlowEffect glowEffect;
    private bool isBeingHinted = false;
    public Vector3 CorrectPosition => correctPosition;
    
    
    Vector3 correctPosition;
    [SerializeField] int pieceID;
    private ParticleSystem correctPositionParticles;
    
    
    void Awake()
    {
        puzzleManager = ServiceLocator.Get<IPuzzleManager>();
    
        if (puzzleManager != null && puzzleManager.TryGetCorrectPosition(pieceID, out var layoutPos))
        {
            correctPosition = layoutPos;
        }
    }
    
    void Start()
    {
        audioSystem   = ServiceLocator.Get<IAudioSystem>();
        healthManager = ServiceLocator.Get<IHealthManager>();
        
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalSortingOrder = spriteRenderer.sortingOrder;
        originalScale = transform.localScale;

        if (puzzleManager != null)
        {
            puzzleConfig = puzzleManager.Config;
        }
        
        glowEffect = gameObject.AddComponent<SpriteGlowEffect>();
        glowEffect.GlowColor = puzzleConfig.glowColor;
        glowEffect.OutlineWidth = (int)puzzleConfig.glowThickness;
        glowEffect.GlowBrightness = puzzleConfig.glowBrightness;
        glowEffect.AlphaThreshold = 0.1f;
        glowEffect.enabled = false;
    }
    

      public void FindSlotParticles()
      {
        Collider2D[] cols = Physics2D.OverlapPointAll(new Vector2(correctPosition.x, correctPosition.y));
        foreach (Collider2D col in cols)
        {
            if (col.gameObject != gameObject)
            {
                correctPositionParticles = col.GetComponent<ParticleSystem>();
                break;
            }
        }
      }
      
      public IEnumerator MoveToPosition(Vector3 target)
      {
          isBeingHinted = true;                        
          spriteRenderer.color = puzzleConfig.normalColor; 
          if (glowEffect != null) glowEffect.enabled = false;
          Vector3 start = transform.position;
          float t = 0f;
          float speed = 3f;

          while (t < 1f)
          {
              t += Time.deltaTime * speed;
              transform.position = Vector3.Lerp(start, target, t);
              yield return null;
          }

          transform.position = target;
          isBeingHinted = false;
          SnapToPosition();   
      }
    
    
    void Update()
    {
        var tutorial = ServiceLocator.Get<ITutorialManager>();
        if (tutorial != null && tutorial.IsTutorialActive)
        {
            if (tutorial.CurrentStepEnum == TutorialStep.PickFirstPiece && pieceID != 0)
                return;
        }

        if (isLocked || isBeingHinted) return;  
        
        CheckMouseOver();
        
        if (isDragging)
        {
            DragPiece();
        }
        
        if (Mouse.current.leftButton.wasPressedThisFrame && isMouseOver && !isDragging)
        {
            StartDrag();
        }
        
        if (Mouse.current.leftButton.wasReleasedThisFrame && isDragging)
        {
            EndDrag();
        }
    }
    
    void CheckMouseOver()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(new Vector3(mousePosition.x, mousePosition.y, mainCamera.nearClipPlane));
        mouseWorldPos.z = transform.position.z;
        
        RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
        
        bool wasOver = isMouseOver;
        isMouseOver = hit.collider != null && hit.collider.gameObject == gameObject;
    }
    
    void StartDrag()
    {
        var tutorial = ServiceLocator.Get<ITutorialManager>();
        if (tutorial != null && tutorial.IsTutorialActive)
        {
            if (tutorial.CurrentStepEnum == TutorialStep.PickFirstPiece && pieceID != 0)
                return;
        }
        
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = GetMouseWorldPosition(mousePosition);
        
        offset = transform.position - mouseWorldPos;
        isDragging = true;
        
        if (audioSystem != null)
        {
            audioSystem.PlayClickClip();
        }
        
        spriteRenderer.sortingOrder = 100;
        transform.localScale = originalScale * 1.05f;
        spriteRenderer.color = puzzleConfig.highlightColor;
        if (correctPositionParticles != null)
            correctPositionParticles.Stop();
        
        if (glowEffect != null) glowEffect.enabled = true;
    }
    
    void DragPiece()
    {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Vector3 mouseWorldPos = GetMouseWorldPosition(mousePosition);
        Vector3 targetPosition = mouseWorldPos + offset;
    
        float distanceToCorrect = Vector3.Distance(targetPosition, correctPosition);
        
        if (distanceToCorrect < puzzleConfig.magneticRange)
        {
            if (correctPositionParticles != null && !correctPositionParticles.isPlaying)
                correctPositionParticles.Play();
        }
        else
        {
            if (correctPositionParticles != null)
                correctPositionParticles.Stop();
        }

        if (puzzleConfig.enableMagnetic)
        {
            if (distanceToCorrect < puzzleConfig.magneticRange && distanceToCorrect > puzzleConfig.snapThreshold)
            {
                float pullStrength = 1f - (distanceToCorrect / puzzleConfig.magneticRange);
                pullStrength = Mathf.Pow(pullStrength, 2);
                targetPosition = Vector3.Lerp(targetPosition, correctPosition,
                    pullStrength * puzzleConfig.magneticStrength * Time.deltaTime);
            }
        }

        transform.position = targetPosition;
    }
    
    void EndDrag()
    {
        isDragging = false;
        transform.localScale = originalScale;
        spriteRenderer.color = puzzleConfig.normalColor;
        
        float distance = Vector3.Distance(transform.position, correctPosition);
        
        if (distance < puzzleConfig.snapThreshold)
        {
            SnapToPosition();
        }
        else
        {
            spriteRenderer.sortingOrder = originalSortingOrder;
            spriteRenderer.color = puzzleConfig.normalColor;
            
            healthManager?.TakeDamage(1);
            spriteRenderer.color = puzzleConfig.wrongPlacementColor;
            audioSystem.PlayFailClip();
            StartCoroutine(ShakePiece()); 

            if (correctPositionParticles != null)
                correctPositionParticles.Stop();
        }
        
        if (glowEffect != null) glowEffect.enabled = false;
    }
    
    public void SnapToPosition()
    {
        var tutorial = ServiceLocator.Get<ITutorialManager>();

        if (tutorial != null && tutorial.IsTutorialActive)
        {
            if (tutorial.CurrentStepEnum == TutorialStep.PlaceFirstPiece)
            {
                tutorial.NextStep();
            }
        }
        
        transform.position = correctPosition;
        isLocked = true;
        
        if (audioSystem != null)
        {
            audioSystem.PlayClickClip();
        }
        
        spriteRenderer.sortingOrder = originalSortingOrder - 1;
        if (correctPositionParticles != null)
            correctPositionParticles.Stop();
        
        puzzleManager?.PieceSnapped(pieceID);
        
        if (glowEffect != null) glowEffect.enabled = false;
    }
    
    Vector3 GetMouseWorldPosition(Vector2 screenPosition)
    {
        Vector3 mousePos = new Vector3(screenPosition.x, screenPosition.y, mainCamera.nearClipPlane);
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);
        worldPos.z = 0;
        return worldPos;
    }
    
    void OnDrawGizmosSelected()
    {
        if (puzzleConfig == null) return;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(correctPosition, puzzleConfig.magneticRange);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(correctPosition, puzzleConfig.snapThreshold);
    
        Gizmos.DrawLine(transform.position, correctPosition);
    }
    
    private IEnumerator ShakePiece()
    {
        Vector3 originalPos = transform.position;
        float elapsed = 0f;

        while (elapsed < puzzleConfig.shakeDuration)
        {
            float x = originalPos.x + UnityEngine.Random.Range(-1f, 1f) * puzzleConfig.shakeMagnitude;
            float y = originalPos.y + UnityEngine.Random.Range(-1f, 1f) * puzzleConfig.shakeMagnitude;
            transform.position = new Vector3(x, y, originalPos.z);
        
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = originalPos;
        spriteRenderer.color = puzzleConfig.normalColor;
    }
}