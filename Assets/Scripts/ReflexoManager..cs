using UnityEngine;
using UnityEngine.UI;

public class ReflexoManager : MonoBehaviour
{
    public RectTransform barraMovel;
    public CombatManager combatManager;

    private bool testeAtivo = false;
    private float velocidade = 600f;
    private float posicao = -285f;
    private int alvoAtual;

    public void IniciarTeste(int alvo)
    {
        alvoAtual = alvo;
        posicao = -285f;
        barraMovel.anchoredPosition = new Vector2(posicao, 0);
        testeAtivo = true;
    }

    void Update()
    {
        if (!testeAtivo) return;

        posicao += velocidade * Time.deltaTime;
        barraMovel.anchoredPosition = new Vector2(posicao, 0);

        if (Input.GetKeyDown(KeyCode.Space))
            VerificarAcerto();

        if (posicao > 285f)
        {
            testeAtivo = false;
            combatManager.TurnoInimigoConcluido(morreu: true, indice: alvoAtual);
        }
    }

    void VerificarAcerto()
    {
        testeAtivo = false;
        bool acertou = Mathf.Abs(posicao) < 40f;
        combatManager.TurnoInimigoConcluido(morreu: !acertou, indice: alvoAtual);
    }
}
