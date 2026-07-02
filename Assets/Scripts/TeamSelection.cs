using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TeamSelection : MonoBehaviour
{
    public TMP_Text slot1;
    public TMP_Text slot2;
    public TMP_Text slot3;

    public TMP_Text infoTexto;

    public Button iniciarMissao;

    // Guarda o texto original dos slots para restaurar ao limpar
    private string slot1Inicial;
    private string slot2Inicial;
    private string slot3Inicial;

    void Start()
    {
        slot1Inicial = slot1.text;
        slot2Inicial = slot2.text;
        slot3Inicial = slot3.text;

        LimparSelecao();
    }

    public void LimparSelecao()
    {
        EquipeSelecionada.Limpar();

        slot1.text = slot1Inicial;
        slot2.text = slot2Inicial;
        slot3.text = slot3Inicial;

        if (infoTexto != null)
            infoTexto.text = "";

        iniciarMissao.interactable = false;
    }

    public void AdicionarPersonagem(PersonagemData dados)
    {
        // Mostra a descricao do personagem clicado, mesmo que ele nao entre na equipe
        MostrarInfo(dados);

        if (EquipeSelecionada.quantidade >= 3)
            return;

        // Nao permite escolher o mesmo personagem mais de uma vez
        for (int i = 0; i < EquipeSelecionada.quantidade; i++)
            if (EquipeSelecionada.equipe[i] == dados)
                return;

        EquipeSelecionada.equipe[EquipeSelecionada.quantidade] = dados;
        EquipeSelecionada.quantidade++;

        if (EquipeSelecionada.quantidade == 1)
            slot1.text = dados.nomePersonagem;

        if (EquipeSelecionada.quantidade == 2)
            slot2.text = dados.nomePersonagem;

        if (EquipeSelecionada.quantidade == 3)
        {
            slot3.text = dados.nomePersonagem;
            iniciarMissao.interactable = true;
        }
    }

    void MostrarInfo(PersonagemData dados)
    {
        if (infoTexto == null || dados == null)
            return;

        string habilidade = string.IsNullOrEmpty(dados.descricaoHabilidade)
            ? "Sem habilidade especial."
            : dados.descricaoHabilidade;

        string historia = string.IsNullOrEmpty(dados.historia)
            ? ""
            : dados.historia + "\n\n";

        infoTexto.text =
            dados.nomePersonagem + "\n\n" +
            historia +
            "Dano base: " + dados.danoBase + "\n" +
            "Habilidade: " + habilidade;
    }
}
