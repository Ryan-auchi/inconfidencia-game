using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Caixas de Som")]
    public AudioSource bgmSource; // Para a música (Loop)
    public AudioSource sfxSource; // Para os efeitos

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // Torna-o imortal
        }
        else if (Instance != this)
        {
            Destroy(gameObject); // Destrói clones ao voltar ao Menu
            return;
        }
    }

    public void TocarSFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}