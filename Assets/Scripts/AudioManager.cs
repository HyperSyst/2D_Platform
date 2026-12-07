using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private AudioSource backgroundSource;
    [SerializeField] private AudioSource effectSource;
    [SerializeField] private AudioClip backgroundSound;
    [SerializeField] private AudioClip coinSound;
    [SerializeField] private AudioClip jumpSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayBackgroundMusic();
    }

    public void PlayBackgroundMusic()
    {
        backgroundSource.clip = backgroundSound;
        backgroundSource.Play();
    }

    public void PlayCoinSound()
    {
        effectSource.PlayOneShot(coinSound);
    }

    public void PlayJumpSound()
    {
        effectSource.PlayOneShot(jumpSound);
    }
}
