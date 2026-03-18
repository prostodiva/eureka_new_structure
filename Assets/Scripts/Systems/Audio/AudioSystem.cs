using UnityEngine;

public class AudioSystem : MonoBehaviour, IAudioSystem
{
    [SerializeField] AudioConfig audioConfig;

    public void PlayClickClip()
    {
        if (audioConfig == null) return;
        PlayClip(audioConfig.clickClip, audioConfig.clickVolume);
    }

    public void PlaySuccessClip()
    {
        if (audioConfig == null) return;
        PlayClip(audioConfig.successClip, audioConfig.successVolume);
    }

    private void PlayClip(AudioClip clip, float volume)
    {
        if (clip != null)
        {
            Vector3 cameraPos = Camera.main.transform.position;
            AudioSource.PlayClipAtPoint(clip, cameraPos, volume);
        }
    }

    public void PlayFailClip()
    {
        if (audioConfig == null) return;
        PlayClip(audioConfig.failClip, audioConfig.failVolume);
    }
}