using UnityEngine;
using UnityEngine.UI;

public class BotaoPersonagem : MonoBehaviour
{
    public PersonagemData dados;

    private TeamSelection teamSelection;

    void Start()
    {
        teamSelection = FindAnyObjectByType<TeamSelection>();

        if (dados != null && dados.requerDesbloqueio && !InventarioManager.BatedorDesbloqueado)
            GetComponent<Button>().interactable = false;
    }

    public void Selecionar()
    {
        teamSelection.AdicionarPersonagem(dados);
    }
}
