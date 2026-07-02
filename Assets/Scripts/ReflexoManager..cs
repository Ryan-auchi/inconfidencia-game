using UnityEngine;
using UnityEngine.UI;

public class ReflexoManager : MonoBehaviour
{
    public RectTransform barraMovel;
    public RectTransform zonaVerde;
    public CombatManager combatManager;

    private bool testeAtivo = false;
    private float velocidade = 600f;
    private float posicao = -285f;
    private int alvoAtual;

    public void IniciarTeste(int alvo)
    {
        alvoAtual = alvo;
        posicao = -285f;
        barraMovel.anchoredPosition = new Vector2(posicao, barraMovel.anchoredPosition.y);
        testeAtivo = true;
    }

    void Update()
    {
        if (!testeAtivo) return;

        posicao += velocidade * Time.deltaTime;
        barraMovel.anchoredPosition = new Vector2(posicao, barraMovel.anchoredPosition.y);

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

        bool acertou;
        if (zonaVerde != null)
        {
            // Acerto = marcador dentro dos limites reais do quadrado verde.
            float centroVerde = zonaVerde.anchoredPosition.x;
            float meiaLargura = zonaVerde.rect.width / 2f;
            acertou = Mathf.Abs(posicao - centroVerde) < meiaLargura;
        }
        else
        {
            // Fallback caso a zona verde nao esteja atribuida no Inspector.
            acertou = Mathf.Abs(posicao) < 40f;
        }

        combatManager.TurnoInimigoConcluido(morreu: !acertou, indice: alvoAtual);
    }
}
