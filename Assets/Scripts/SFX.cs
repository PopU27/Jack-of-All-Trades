using UnityEngine;

public class SFX : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sfxClip;

    void Start()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    public void PlaySoundEffect()
    {
        if (audioSource != null && sfxClip != null)
        {
            audioSource.PlayOneShot(sfxClip);
        }
    }
}
