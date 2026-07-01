using UnityEngine;

public class SomDoBotao : MonoBehaviour
{
    [Tooltip("Arraste aqui o som que este botão deve fazer (Ex: Clique, Erro)")]
    public AudioClip somDeClique;

    /// <summary>
    /// Esta função será chamada no OnClick do próprio botão.
    /// </summary>
    public void Tocar()
    {
        if (AudioManager.Instance != null && somDeClique != null)
        {
            AudioManager.Instance.TocarSFX(somDeClique);
        }
    }
}