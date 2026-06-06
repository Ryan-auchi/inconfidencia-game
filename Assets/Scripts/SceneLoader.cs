using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public void AbrirMissoes()
    {
        SceneManager.LoadScene("Missoes");
    }

    public void AbrirSelecaoEquipe()
    {
        SceneManager.LoadScene("SelecaoEquipe");
    }

    public void AbrirFase1()
    {
        SceneManager.LoadScene("Fase1");
    }

    public void AbrirCombateTemplate()
    {
        SceneManager.LoadScene("CombateTemplate");
    }

    public void AbrirLoja()
    {
        SceneManager.LoadScene("Loja");
    }

    public void SairJogo()
    {
        Application.Quit();
    }
}