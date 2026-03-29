using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioClip[] slogans = new AudioClip[6];
    private AudioSource audioSource;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        audioSource = gameObject.AddComponent<AudioSource>();
    }

    public void PlaySlogan(int levelIndex)
    {
        if (levelIndex >= 0 && levelIndex < slogans.Length && slogans[levelIndex] != null)
        {
            audioSource.PlayOneShot(slogans[levelIndex]);
        }
        else
        {
            Debug.Log($"[AudioManager] Placeholder: Playing slogan for level {levelIndex + 1}");
        }
    }

    public void PlayClip(AudioClip clip)
    {
        if (clip != null)
            audioSource.PlayOneShot(clip);
    }
}
