using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Fontes de Áudio")]
    [Tooltip("Arraste o AudioSource que toca a Música de Fundo")]
    public AudioSource bgmSource;

    [Tooltip("Arraste o NOVO AudioSource que fará os Efeitos Sonoros")]
    public AudioSource sfxSource;

    private void Awake()
    {
        // Configuração para a música não parar ao trocar de tela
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

    /// <summary>
    /// Função perfeita para o MÈTODO B. 
    /// Ela permite que você arraste qualquer arquivo de som direto no botão da Unity!
    /// </summary>
    public void TocarSomNoBotao(AudioClip som)
    {
        if (som != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(som);
        }
    }

    /// <summary>
    /// Caso precise tocar algum som por código no futuro (Ex: som ao levar dano)
    /// </summary>
    public void TocarSFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}