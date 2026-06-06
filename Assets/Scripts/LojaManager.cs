using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class LojaManager : MonoBehaviour
{
    public TMP_Text textoOuro;
    public TMP_Text textoReviverQtd;
    public TMP_Text textoProtecaoQtd;
    public Button botaoComprarReviver;
    public Button botaoComprarProtecao;

    void Start()
    {
        AtualizarUI();
    }

    void AtualizarUI()
    {
        textoOuro.text = "Ouro: " + InventarioManager.Ouro;
        textoReviverQtd.text = "x" + InventarioManager.PocaoReviver;
        textoProtecaoQtd.text = "x" + InventarioManager.PocaoProtecao;
        botaoComprarReviver.interactable = InventarioManager.Ouro >= 10;
        botaoComprarProtecao.interactable = InventarioManager.Ouro >= 10;
    }

    public void ComprarReviver()
    {
        if (InventarioManager.Ouro < 10) return;
        InventarioManager.Ouro -= 10;
        InventarioManager.PocaoReviver++;
        AtualizarUI();
    }

    public void ComprarProtecao()
    {
        if (InventarioManager.Ouro < 10) return;
        InventarioManager.Ouro -= 10;
        InventarioManager.PocaoProtecao++;
        AtualizarUI();
    }

    public void Voltar()
    {
        SceneManager.LoadScene("Missoes");
    }
}
