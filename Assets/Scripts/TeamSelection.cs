using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TeamSelection : MonoBehaviour
{
    public TMP_Text slot1;
    public TMP_Text slot2;
    public TMP_Text slot3;

    public Button iniciarMissao;

    void Start()
    {
        EquipeSelecionada.Limpar();
        iniciarMissao.interactable = false;
    }

    public void AdicionarPersonagem(PersonagemData dados)
    {
        if (EquipeSelecionada.quantidade >= 3)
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
}
