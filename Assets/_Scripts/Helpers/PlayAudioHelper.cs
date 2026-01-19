using UnityEngine;

/// <summary>
/// Helper class to play different sounds with the animations
/// </summary>
public class PlayAudioHelper : MonoBehaviour
{
    [SerializeField]
    private AudioSource m_audioSource;
    [SerializeField]
    private AudioClip m_stepSound, m_jumpSound;
    
    public void PlayStepSound()
    {
        m_audioSource.PlayOneShot(m_stepSound);
    }
    
    public void PlayJumpSound()
    {
        m_audioSource.PlayOneShot(m_jumpSound);
    }
    
}
