using UnityEngine;

[CreateAssetMenu(fileName = "AudioConfig", menuName = "Eureka/Audio Config")]
public class AudioConfig : ScriptableObject
{
    [Header("Click")]
    public AudioClip clickClip;
    [Range(0f, 1f)] public float clickVolume = 1f;
    
    [Header("Success")]
    public AudioClip successClip;
    [Range(0f, 1f)] public float successVolume = 1f;
    
    [Header("Fail")]
    public AudioClip failClip;
    [Range(0f, 1f)] public float failVolume = 1f;
}