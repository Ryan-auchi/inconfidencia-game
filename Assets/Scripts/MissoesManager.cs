using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MissoesManager : MonoBehaviour
{
    [System.Serializable]
    public class SlotMissao
    {
        public GameObject imagemVermelha;
        public GameObject imagemAzul;
        public Button botao;
        public string titulo;
        [TextArea] public string descricao;
    }

    [Header("Slots das missoes")]
    public SlotMissao[] missoes = new SlotMissao[5];

    [Header("Painel de descricao")]
    public GameObject painelDescricao;
    public TMP_Text textoDescricao;
    public Button botaoIniciarMissao;

    [Header("HUD")]
    public TMP_Text textoOuro;

    private int missaoSelecionada = -1;

    void Start()
    {
        painelDescricao.SetActive(false);
        AtualizarUI();
    }

    void AtualizarUI()
    {
        textoOuro.text = "Ouro: " + InventarioManager.Ouro;

        for (int i = 0; i < missoes.Length; i++)
        {
            bool concluida    = PlayerPrefs.GetInt("Fase" + (i + 1) + "Completa", 0) == 1;
            bool desbloqueada = MissaoDesbloqueada(i);

            missoes[i].imagemVermelha.SetActive(!concluida);
            missoes[i].imagemAzul.SetActive(concluida);

            if (missoes[i].botao != null)
            {
                string label = missoes[i].titulo;
                if (!desbloqueada) label = "🔒 " + label;
                missoes[i].botao.GetComponentInChildren<TMP_Text>().text = label;
            }
        }
    }

    // Cada botao de missao chama esse metodo com seu indice (0 a 4)
    public void ClicarMissao(int indice)
    {
        if (!MissaoDesbloqueada(indice)) return;

        missaoSelecionada = indice;
        textoDescricao.text = missoes[indice].descricao;
        painelDescricao.SetActive(true);
    }

    public void FecharDescricao()
    {
        painelDescricao.SetActive(false);
    }

    public void IniciarMissaoSelecionada()
    {
        if (missaoSelecionada < 0) return;
        EquipeSelecionada.faseAtual = missaoSelecionada + 1;
        SceneManager.LoadScene("SelecaoEquipe");
    }

    public void AbrirLoja()
    {
        SceneManager.LoadScene("Loja");
    }

    bool MissaoDesbloqueada(int indice)
    {
        if (indice == 0) return true;
        for (int i = 0; i < indice; i++)
            if (PlayerPrefs.GetInt("Fase" + (i + 1) + "Completa", 0) == 0)
                return false;
        return true;
    }
}
