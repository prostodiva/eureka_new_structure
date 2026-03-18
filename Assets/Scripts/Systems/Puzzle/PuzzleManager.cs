using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections; 
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using System.Linq;

public class PuzzleManager : MonoBehaviour, IPuzzleManager
{
	
	[SerializeField] PuzzleConfig puzzleConfig;
	[SerializeField] Transform puzzlePiecesContainer;
	[SerializeField] PuzzleLayoutConfig layout;
	[SerializeField] VoidEvent puzzleCompletedEvent;
	[SerializeField] VoidEvent puzzleResetEvent;
	[SerializeField] public VoidEvent puzzleGeneratedEvent;
	[SerializeField] VoidEvent onLevelCompleteEvent;
	[SerializeField] VoidEvent finalScoreEvent;
	[SerializeField] VoidEvent onSnapPieceEvent;

	[Header("Scatter Distance")]
    private Vector2 minBounds;  
    private Vector2 maxBounds;

    private HashSet<int> snappedPieces = new HashSet<int>();
    private int totalPieces;
    private IAudioSystem audioSystem;
    private PuzzlePiece[] pieces;

    [SerializeField] VoidEvent addScoreEvent; 
	
	public PuzzleConfig Config => puzzleConfig;
   private Action snapAction; 

	void OnEnable()
    {
        snapAction = () => SnapOnePiece();
        if (onSnapPieceEvent != null)
            onSnapPieceEvent.RegisterListener(snapAction);
    }

    void OnDisable()
    {
        if (onSnapPieceEvent != null)
            onSnapPieceEvent.UnregisterListener(snapAction);
    }

	
    void Awake()
    {
	    audioSystem = ServiceLocator.Get<IAudioSystem>();

	    if (puzzlePiecesContainer == null)
		    puzzlePiecesContainer = GameObject.FindWithTag("PuzzlePieces").transform;

	    pieces = puzzlePiecesContainer.GetComponentsInChildren<PuzzlePiece>(true);
	    SpawnSlots();
    }
    
	void Start()
    {
        totalPieces = pieces.Length;
        CalculateBounds();
        foreach (PuzzlePiece piece in pieces)
        {
	        piece.FindSlotParticles();
        }

		 puzzleGeneratedEvent.RegisterListener(StartTutorialIfFirstLevel);
    }

	void OnDestroy()
	{
    	puzzleGeneratedEvent.UnregisterListener(StartTutorialIfFirstLevel);
	}

	void StartTutorialIfFirstLevel()
	{
    	if (SceneManager.GetActiveScene().buildIndex == 0)
    	{
        	var tutorial = ServiceLocator.Get<ITutorialManager>();
        	if (tutorial != null)
            tutorial.StartTutorial();
    	}
	}

	void SpawnSlots()
	{
		if (layout == null || layout.pieces == null) return;

		foreach (var piece in layout.pieces)
		{
			GameObject slot = new GameObject($"Slot_{piece.pieceID}");
			slot.transform.position = piece.correctPosition;

			// particle glow effect
			ParticleSystem ps = slot.AddComponent<ParticleSystem>();
			var main = ps.main;
			main.startColor = puzzleConfig.slotParticleColor;
			main.startSize = puzzleConfig.slotParticleSize;
			main.startSpeed = puzzleConfig.slotParticleSpeed;
			main.startLifetime = puzzleConfig.slotParticleLifetime;
			
			main.loop = true;
			main.simulationSpace = ParticleSystemSimulationSpace.World;

			var emission = ps.emission;
			emission.rateOverTime = puzzleConfig.slotParticleRate;

			var shape = ps.shape;
			shape.shapeType = puzzleConfig.slotParticleShape;
			shape.radius = puzzleConfig.slotParticleRadius;

			ps.Stop(); 
			
			var renderer = ps.GetComponent<ParticleSystemRenderer>();
			renderer.material = new Material(Shader.Find("Sprites/Default"));

			CircleCollider2D col = slot.AddComponent<CircleCollider2D>();
			col.radius = puzzleConfig.slotColliderRadius;
		}
	}
	
	void OnHintPressed()
	{
    	SnapOnePiece();
	}

	public void SnapOnePiece(int? pieceID = null)
	{
    	if (pieceID.HasValue)
    	{
        	if (TryGetPiece(pieceID.Value, out PuzzlePiece piece))
        	{
            	StartCoroutine(piece.MoveToPosition(layout.pieces[pieceID.Value].correctPosition));
            	PieceSnapped(pieceID.Value); 
        	}
    	}
    	else
    	{
        	foreach (PuzzlePiece piece in pieces)
        		{
            		if (!snappedPieces.Contains(piece.PieceID))
            	{
                	StartCoroutine(piece.MoveToPosition(layout.pieces[piece.PieceID].correctPosition));
                	PieceSnapped(piece.PieceID);
                	break;
            	}
        	}
    	}
	}
   
	public void PieceSnapped(int pieceID)
	{
    	if (!snappedPieces.Contains(pieceID))
    	{
        	snappedPieces.Add(pieceID);
        	addScoreEvent?.Raise(); 
        	if (snappedPieces.Count >= totalPieces)
        	{
            	PuzzleCompleted();
        	}
    	}
	}
    
    void PuzzleCompleted()
    {
        StartCoroutine(PlayCompletionSound());
        puzzleCompletedEvent.Raise();
		onLevelCompleteEvent.Raise(); 
        finalScoreEvent.Raise(); 
    }
    
    IEnumerator PlayCompletionSound()
    {
        yield return new WaitForSeconds(0.2f); 
        if (audioSystem != null)
        {
            audioSystem.PlaySuccessClip();
        }
    }
    
    
    public void ResetPuzzle()
    {
        snappedPieces.Clear();
        puzzleResetEvent.Raise();
        ScramblePieces();
    }


    public void ScramblePieces() {
	    if (pieces == null || pieces.Length == 0) return;
	    List<Vector2> placedPositions = new List<Vector2>();

	    foreach (PuzzlePiece piece in pieces) {
		    ScramblePiece(piece, placedPositions);
	    }

	    snappedPieces.Clear();
	    puzzleGeneratedEvent.Raise();
    }
	
    private void ScramblePiece(PuzzlePiece piece, List<Vector2> placedPositions) {
	    Collider2D col = piece.GetComponent<Collider2D>();
	    if (col == null) return;

	    Vector2 size = col.bounds.size * 1.05f;

	    if (!TryPlacePiece(piece, col, size, placedPositions)) {
		    PlacePieceFallback(piece, placedPositions);
	    }
    }

	private bool TryPlacePiece(PuzzlePiece piece, Collider2D col, Vector2 size, List<Vector2> placedPositions) {
		for (int attempt = 0; attempt < 100; attempt++) {

			Vector2 localPos = GetRandomCircularPosition();
			Vector2 worldPos = piece.transform.parent.TransformPoint(localPos);
			
			float paddingX = size.x / 2f;
			float paddingY = size.y / 2f;
			worldPos.x = Mathf.Clamp(worldPos.x, minBounds.x + paddingX, maxBounds.x - paddingX);
			worldPos.y = Mathf.Clamp(worldPos.y, minBounds.y + paddingY, maxBounds.y - paddingY);
			
			bool overlaps = false;
			float spacing = puzzleConfig != null ? puzzleConfig.pieceSpacingMultiplier : 1.4f;
			float minDistance = Mathf.Max(size.x, size.y) * spacing;

			foreach (Vector2 placedPos in placedPositions) {
				if (Vector2.Distance(worldPos, placedPos) < minDistance) {
					overlaps = true;
					break;
				}
			}

			if (!overlaps) {
				localPos = piece.transform.parent.InverseTransformPoint(worldPos);
				piece.transform.localPosition = localPos;
				placedPositions.Add(worldPos); 
				return true;
			}
		}
		return false;
	}

	private Vector2 GetRandomCircularPosition() {
		float minR = puzzleConfig != null ? puzzleConfig.minRadius : 2f;
		float maxR = puzzleConfig != null ? puzzleConfig.maxRadius : 3f;
		float angle = UnityEngine.Random.Range(0f, Mathf.PI * 2f);
		float radius = UnityEngine.Random.Range(minR, maxR);
		return new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
	}

	private void PlacePieceFallback(PuzzlePiece piece, List<Vector2> placedPositions) {
		Vector2 worldPos = new Vector2(
			UnityEngine.Random.Range(minBounds.x + 0.5f, maxBounds.x - 0.5f),
			UnityEngine.Random.Range(minBounds.y + 0.5f, maxBounds.y - 0.5f)
		);
		piece.transform.localPosition = piece.transform.parent.InverseTransformPoint(worldPos);
		placedPositions.Add(worldPos);
	}
	
	private void CalculateBounds() {
		Camera mainCamera = Camera.main;
		float distance = Mathf.Abs(transform.position.z - mainCamera.transform.position.z);
		minBounds = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, distance));
		maxBounds = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, distance));
		
		float padding = 2f;
		minBounds.x += padding;
		minBounds.y += padding;
		maxBounds.x -= padding;
		maxBounds.y -= padding;
	}
	
	public bool TryGetCorrectPosition(int pieceID, out Vector3 position)
	{
		position = default;

		if (layout == null || layout.pieces == null)
			return false;

		for (int i = 0; i < layout.pieces.Length; i++)
		{
			if (layout.pieces[i].pieceID == pieceID)
			{
				position = layout.pieces[i].correctPosition;
				return true;
			}
		}

		return false;
	}

	public Vector3 GetPieceWorldPosition(int pieceID)
	{
    	foreach (var piece in pieces)
        	if (piece.PieceID == pieceID)
            	return piece.transform.position;
    	return Vector3.zero;
	}

	public void SnapPieceTutorial(int pieceID)
	{
    	foreach (var piece in pieces)
    	{
        	if (piece.PieceID == pieceID)
        	{
            	StartCoroutine(piece.MoveToPosition(piece.CorrectPosition));
            	PieceSnapped(pieceID);
            	break;
        	}
    	}
	}

	public bool TryGetPiece(int pieceID, out PuzzlePiece piece)
	{
    	piece = pieces.FirstOrDefault(p => p.PieceID == pieceID);
    	return piece != null;
	}

	public void RaiseSnapPieceEvent(int pieceID)
	{
    	if (TryGetPiece(pieceID, out PuzzlePiece piece))
    	{
        	StartCoroutine(piece.MoveToPosition(piece.CorrectPosition));
        	PieceSnapped(pieceID);
    	}
	}

	private IEnumerator SnapPieceAfterDelay(PuzzlePiece piece, float delay)
	{
    	yield return new WaitForSeconds(delay);
    	if (piece != null)
    	{
        	SnapOnePiece(piece.PieceID); 
    	}
	}
}