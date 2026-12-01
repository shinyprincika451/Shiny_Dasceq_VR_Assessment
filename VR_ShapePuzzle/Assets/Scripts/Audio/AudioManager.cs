using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource bgmSource;

    [Header("Background Music")]
    [SerializeField] private AudioClip backgroundMusic;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip hoverSound;
    [SerializeField] private AudioClip grabSound;
    [SerializeField] private AudioClip correctSound;
    [SerializeField] private AudioClip incorrectSound;
    [SerializeField] private AudioClip completedSound;

    private void Start()
    {
        bgmSource.clip = backgroundMusic;
        bgmSource.Play();
    }

    public void PlayHover()
    {
        PlaySound(hoverSound);
    }

    public void PlayGrab()
    {
        PlaySound(grabSound);
    }

    public void PlayCorrect()
    {
        PlaySound(correctSound);
    }

    public void PlayIncorrect()
    {
        PlaySound(incorrectSound);
    }

    public void PlayCompleted()
    {
        PlaySound(completedSound);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null)
            sfxSource.PlayOneShot(clip);
    }
}