using UnityEngine;

[CreateAssetMenu(fileName = "PuzzleConfig", menuName = "Eureka/Puzzle Config")]
public class PuzzleConfig : ScriptableObject
{
    
    [Header("Scatter")]
    public float minRadius = 2f;
    public float maxRadius = 3f;
    public float pieceSpacingMultiplier = 1.2f;

    [Header("Snap & Magnet")]
    public float snapThreshold = 0.5f;
    public float magneticRange = 1.5f;
    public float magneticStrength = 5f;
    public bool enableMagnetic = true;

    [Header("Visual Feedback")]
    public Color normalColor = Color.white;
    public Color highlightColor = new Color(1f, 1f, 0.8f, 1f);
    public Color wrongPlacementColor = Color.red;
    
    [Header("Slot Particles")]
    public Color slotParticleColor = new Color(0f, 1f, 0f, 1f);
    public float slotParticleSize = 0.1f;
    public float slotParticleSpeed = 0.3f;
    public float slotParticleLifetime = 1f;
    public float slotParticleRate = 20f;
    public float slotParticleRadius = 0.5f;
    public float slotColliderRadius = 0.5f;
    public ParticleSystemShapeType slotParticleShape = ParticleSystemShapeType.Circle;
    
    [Header("Drag Glow")]
    public Color glowColor = Color.cyan;
    public float glowThickness = 3f;
    public float glowBrightness = 2f;
    
    [Header("Shake")]
    public float shakeDuration = 0.3f;
    public float shakeMagnitude = 0.08f;
}