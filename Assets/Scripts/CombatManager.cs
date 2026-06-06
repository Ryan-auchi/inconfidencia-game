using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

public class CombatManager : MonoBehaviour
{
    [Header("UI - Botoes")]
    public Button botaoAtacar;
    public Button botaoEspecial;
    public Button botaoItem;

    [Header("UI - Painel de Itens")]
    public GameObject painelItens;
    public Button botaoUsarReviver;
    public Button botaoUsarProtecao;

    [Header("UI - Geral")]
    public TMP_Text turnoTexto;
    public TMP_Text textoEquipe;
    public NarracaoManager narracao;

    [Header("Combate")]
    public CameraManager cameraManager;
    public EnemyHealth inimigoSaude;
    public ReflexoManager reflexo;

    [Header("Debug")]
    public PersonagemData[] equipeDebug = new PersonagemData[3];
    public int debugPocaoReviver  = 0;
    public int debugPocaoProtecao = 0;

    // ── Estado ───────────────────────────────────────────────
    public bool[] personagensVivos = { true,  true,  true  };
    private bool[] especialUsado   = { false, false, false };
    private bool[] escudoAtivo     = { false, false, false };

    private PersonagemData[] equipe = new PersonagemData[3];
    private int turnoAtual = 0;
    private bool combateEncerrado = false;

    // lista de indices que ainda vao jogar esta rodada (em ordem)
    private List<int> turnosDaRodada = new List<int>();
    private int indiceTurno = 0;

    // ── Inicializacao ─────────────────────────────────────────
    void Start()
    {
        for (int i = 0; i < 3; i++)
            equipe[i] = EquipeSelecionada.equipe[i] ?? equipeDebug[i];

        if (debugPocaoReviver  > 0) InventarioManager.PocaoReviver  = debugPocaoReviver;
        if (debugPocaoProtecao > 0) InventarioManager.PocaoProtecao = debugPocaoProtecao;

        painelItens.SetActive(false);
        IniciarRodada();
    }

    // Monta a lista de quem joga esta rodada (apenas vivos, em ordem de indice)
    void IniciarRodada()
    {
        turnosDaRodada.Clear();
        for (int i = 0; i < equipe.Length; i++)
            if (personagensVivos[i])
                turnosDaRodada.Add(i);

        indiceTurno = 0;
        turnoAtual  = turnosDaRodada[0];
        AtualizarTurno();
        AtualizarBotoes(true);
    }

    // Avanca para o proximo da lista; se acabou, turno do inimigo
    void ProximoTurno()
    {
        indiceTurno++;
        if (indiceTurno >= turnosDaRodada.Count)
        {
            StartCoroutine(FluxoInimigo());
            return;
        }
        turnoAtual = turnosDaRodada[indiceTurno];
        AtualizarTurno();
        AtualizarBotoes(true);
    }

    // ── Botoes de acao ────────────────────────────────────────

    public void Atacar()
    {
        if (combateEncerrado) return;
        AtualizarBotoes(false);
        StartCoroutine(FluxoAtaque(usarEspecial: false));
    }

    public void UsarEspecial()
    {
        if (combateEncerrado) return;
        especialUsado[turnoAtual] = true;
        AtualizarBotoes(false);
        StartCoroutine(FluxoAtaque(usarEspecial: true));
    }

    public void AbrirItens()
    {
        botaoUsarReviver.GetComponentInChildren<TMP_Text>().text  = "Reviver x"  + InventarioManager.PocaoReviver;
        botaoUsarProtecao.GetComponentInChildren<TMP_Text>().text = "Protecao x" + InventarioManager.PocaoProtecao;

        bool temMortos = personagensVivos.Any(v => !v);
        botaoUsarReviver.interactable  = InventarioManager.PocaoReviver  > 0 && temMortos;
        botaoUsarProtecao.interactable = InventarioManager.PocaoProtecao > 0 && !escudoAtivo[turnoAtual];

        painelItens.SetActive(true);
        botaoAtacar.gameObject.SetActive(false);
        botaoEspecial.gameObject.SetActive(false);
        botaoItem.gameObject.SetActive(false);
    }

    public void FecharItens()
    {
        painelItens.SetActive(false);
        botaoAtacar.gameObject.SetActive(true);
        botaoEspecial.gameObject.SetActive(true);
        botaoItem.gameObject.SetActive(true);
    }

    public void UsarReviver()
    {
        if (InventarioManager.PocaoReviver <= 0) return;

        List<int> mortos = new List<int>();
        for (int i = 0; i < personagensVivos.Length; i++)
            if (!personagensVivos[i]) mortos.Add(i);
        if (mortos.Count == 0) return;

        InventarioManager.PocaoReviver--;

        int revivedIdx = mortos[Random.Range(0, mortos.Count)];
        personagensVivos[revivedIdx] = true;

        // Insere o revivido na lista se o turno dele ainda nao passou
        // (ou seja, o indice dele e maior que o do personagem atual)
        if (revivedIdx > turnoAtual)
        {
            bool inserido = false;
            for (int j = indiceTurno + 1; j < turnosDaRodada.Count; j++)
            {
                if (revivedIdx < turnosDaRodada[j])
                {
                    turnosDaRodada.Insert(j, revivedIdx);
                    inserido = true;
                    break;
                }
            }
            if (!inserido) turnosDaRodada.Add(revivedIdx);
        }

        FecharItens();
        AtualizarBotoes(false);
        StartCoroutine(FluxoAposReviver(revivedIdx));
    }

    public void UsarProtecao()
    {
        if (InventarioManager.PocaoProtecao <= 0) return;

        InventarioManager.PocaoProtecao--;
        escudoAtivo[turnoAtual] = true;

        FecharItens();
        StartCoroutine(FluxoAposProtecao());
    }

    // ── Fluxo de ataque ───────────────────────────────────────

    IEnumerator FluxoAtaque(bool usarEspecial)
    {
        PersonagemData p = equipe[turnoAtual];
        string nome = NomePersonagem(turnoAtual);

        yield return StartCoroutine(narracao.Mostrar("Turno de " + nome + "."));

        float dano = p != null ? p.danoBase : 20f;
        string msgDano;

        if (usarEspecial && p != null)
        {
            switch (p.habilidade)
            {
                case TipoHabilidade.DanoMassivo:
                    dano *= 2.5f;
                    msgDano = nome + " usou especial e deu " + (int)dano + " de dano!";
                    break;
                case TipoHabilidade.QuebraArmadura:
                    inimigoSaude.AplicarQuebraArmadura();
                    dano = 0f;
                    msgDano = nome + " quebrou a armadura do inimigo! Ele recebe 50% mais dano.";
                    break;
                case TipoHabilidade.Veneno:
                    inimigoSaude.AplicarVeneno(p.danoBase * 0.5f, turnos: 3);
                    dano *= 0.5f;
                    msgDano = nome + " envenenou o inimigo! " + (int)dano + " de dano e veneno por 3 turnos.";
                    break;
                default:
                    msgDano = nome + " deu " + (int)dano + " de dano.";
                    break;
            }
        }
        else
        {
            msgDano = nome + " deu " + (int)dano + " de dano.";
        }

        if (dano > 0f) inimigoSaude.ReceberDano(dano);

        yield return StartCoroutine(narracao.Mostrar(msgDano));
        if (combateEncerrado) yield break;

        ProximoTurno();
    }

    IEnumerator FluxoAposReviver(int revivedIdx)
    {
        yield return StartCoroutine(narracao.Mostrar(NomePersonagem(revivedIdx) + " foi revivido e retorna ao combate!"));
        AtualizarTextoEquipe();
        ProximoTurno();
    }

    IEnumerator FluxoAposProtecao()
    {
        yield return StartCoroutine(narracao.Mostrar(NomePersonagem(turnoAtual) + " ativou um escudo de protecao!"));
        AtualizarBotoes(true); // pode ainda atacar
    }

    // ── Fluxo do inimigo ──────────────────────────────────────

    IEnumerator FluxoInimigo()
    {
        float danoVeneno = inimigoSaude.TickVeneno();
        if (danoVeneno > 0f)
        {
            yield return StartCoroutine(narracao.Mostrar("Inimigo sofreu " + (int)danoVeneno + " de veneno."));
            if (combateEncerrado) yield break;
        }

        yield return StartCoroutine(narracao.Mostrar("Turno do inimigo."));

        List<int> vivos = new List<int>();
        for (int i = 0; i < personagensVivos.Length; i++)
            if (personagensVivos[i]) vivos.Add(i);

        int alvo = vivos[Random.Range(0, vivos.Count)];
        yield return StartCoroutine(narracao.Mostrar("Inimigo ira atacar " + NomePersonagem(alvo) + "."));
        yield return StartCoroutine(narracao.Mostrar("3", 1f));
        yield return StartCoroutine(narracao.Mostrar("2", 1f));
        yield return StartCoroutine(narracao.Mostrar("1", 1f));
        yield return StartCoroutine(narracao.Mostrar("Esquive!", 0.5f));

        cameraManager.MostrarCamera(alvo);
        reflexo.IniciarTeste(alvo);
    }

    // ── Resultado do reflexo ──────────────────────────────────

    public void TurnoInimigoConcluido(bool morreu, int indice)
    {
        StartCoroutine(ProcessarResultado(morreu, indice));
    }

    IEnumerator ProcessarResultado(bool morreu, int indice)
    {
        string nome = NomePersonagem(indice);

        if (!morreu)
        {
            yield return StartCoroutine(narracao.Mostrar(nome + " conseguiu esquivar."));
        }
        else if (escudoAtivo[indice])
        {
            escudoAtivo[indice] = false;
            yield return StartCoroutine(narracao.Mostrar("O escudo de " + nome + " absorveu o ataque!"));
        }
        else
        {
            personagensVivos[indice] = false;
            AtualizarTextoEquipe();

            if (!personagensVivos.Any(v => v))
            {
                yield return StartCoroutine(narracao.Mostrar(nome + " falhou. Nao sobrou ninguem da equipe. A missao falhou."));
                combateEncerrado = true;
                AplicarPerdaMissao();
                turnoTexto.text = "DERROTA!";
                yield return new WaitForSeconds(2f);
                SceneManager.LoadScene("Missoes");
                yield break;
            }

            yield return StartCoroutine(narracao.Mostrar(nome + " falhou no teste e esta inconsciente."));
        }

        IniciarRodada();
    }

    // ── Vitoria ───────────────────────────────────────────────

    public void InimigoDerrotado()
    {
        if (combateEncerrado) return;
        combateEncerrado = true;
        StartCoroutine(FluxoVitoria());
    }

    IEnumerator FluxoVitoria()
    {
        int fase = EquipeSelecionada.faseAtual;
        InventarioManager.Ouro += 10;

        string msgRecompensa = "Recompensa: +10 ouro";

        if (PlayerPrefs.GetInt("Fase" + fase + "ItemGanho", 0) == 0)
        {
            PlayerPrefs.SetInt("Fase" + fase + "ItemGanho", 1);
            switch (fase)
            {
                case 1: case 3: case 5:
                    InventarioManager.PocaoReviver++;
                    msgRecompensa += " e Pocao de Reviver!";
                    break;
                case 2: case 4:
                    InventarioManager.PocaoProtecao++;
                    msgRecompensa += " e Pocao de Protecao!";
                    break;
            }
            if (fase == 4)
            {
                InventarioManager.BatedorDesbloqueado = true;
                msgRecompensa += " Batedor desbloqueado!";
            }
        }
        else
        {
            msgRecompensa += "!";
        }

        PlayerPrefs.SetInt("Fase" + fase + "Completa", 1);
        PlayerPrefs.Save();

        yield return StartCoroutine(narracao.Mostrar("Inimigo derrotado. VITORIA!"));
        yield return StartCoroutine(narracao.Mostrar(msgRecompensa));
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("Missoes");
    }

    // ── Helpers ───────────────────────────────────────────────

    void AplicarPerdaMissao()
    {
        List<int> completadas = new List<int>();
        for (int i = 1; i <= 5; i++)
            if (i != EquipeSelecionada.faseAtual && PlayerPrefs.GetInt("Fase" + i + "Completa", 0) == 1)
                completadas.Add(i);

        if (completadas.Count > 0)
        {
            int perdida = completadas[Random.Range(0, completadas.Count)];
            PlayerPrefs.SetInt("Fase" + perdida + "Completa", 0);
            PlayerPrefs.Save();
        }
    }

    void AtualizarTurno()
    {
        turnoTexto.text = "Turno: " + NomePersonagem(turnoAtual);
        cameraManager.MostrarCamera(turnoAtual);
        AtualizarTextoEquipe();
    }

    void AtualizarBotoes(bool habilitar)
    {
        botaoAtacar.interactable = habilitar;
        botaoItem.interactable   = habilitar;

        bool podeEspecial = habilitar
            && equipe[turnoAtual] != null
            && equipe[turnoAtual].habilidade != TipoHabilidade.Nenhuma
            && !especialUsado[turnoAtual];

        botaoEspecial.interactable = podeEspecial;
    }

    void AtualizarTextoEquipe()
    {
        if (textoEquipe == null) return;

        var sb = new System.Text.StringBuilder();
        for (int i = 0; i < equipe.Length; i++)
        {
            string cor;
            if (!personagensVivos[i])
                cor = "red";
            else if (equipe[i] != null
                     && equipe[i].habilidade != TipoHabilidade.Nenhuma
                     && !especialUsado[i])
                cor = "#5599FF";
            else
                cor = "white";

            sb.AppendLine("<color=" + cor + ">" + NomePersonagem(i) + "</color>");
        }
        textoEquipe.text = sb.ToString().TrimEnd();
    }

    string NomePersonagem(int i)
    {
        return equipe[i] != null ? equipe[i].nomePersonagem : "Personagem " + (i + 1);
    }
}
