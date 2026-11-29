using UnityEngine;

public class JINIVoiceController : MonoBehaviour
{
    [Header("Voice Settings")]
    public AudioSource voiceSource;

    public void Speak(AudioClip voiceClip)
    {
        if (voiceSource == null || voiceClip == null)
        {
            Debug.LogWarning("JINI voice source or audio clip is missing.");
            return;
        }

        voiceSource.Stop();
        voiceSource.clip = voiceClip;
        voiceSource.Play();
    }

    public void StopSpeaking()
    {
        if (voiceSource != null)
            voiceSource.Stop();
    }

    public bool IsSpeaking()
    {
        return voiceSource != null && voiceSource.isPlaying;
    }
}