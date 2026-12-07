using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    public AudioSource bgmSource;
    public AudioSource sfxSource;

    [Header("UI Sounds")]
    public AudioClip mainBGM;
    public AudioClip gameBGM;

    [Header("Game Sounds")]
    public AudioClip buttonClick;
    public AudioClip drop;
    public AudioClip getItem;
    public AudioClip mergeCombo;
    public AudioClip mergeOnce;
    public AudioClip hammerUse;
    public AudioClip bombUse;
    public AudioClip error;
    public AudioClip gameOver;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayButtonSound()
    {
        sfxSource.PlayOneShot(buttonClick);
    }

    public void PlayBGMSound()
    {
        bgmSource.Play();
    }

    public void PlayGameSound(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip);
    }
}

