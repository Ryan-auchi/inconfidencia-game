using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHealth : MonoBehaviour
{
    public float vidaMaxima = 100f;
    public Slider barraVida;
    public TMP_Text textoVida;

    private float vidaAtual;
    private float multiplicadorDano = 1f;
    private float danoVenenoPorturno = 0f;
    private int turnosVenenoRestantes = 0;

    void Start()
    {
        vidaMaxima = 100f + (EquipeSelecionada.faseAtual - 1) * 50f;
        vidaAtual = vidaMaxima;
        barraVida.maxValue = vidaMaxima;
        barraVida.value = vidaMaxima;
        AtualizarTexto();
    }

    public void ReceberDano(float dano)
    {
        float danoFinal = dano * multiplicadorDano;
        vidaAtual = Mathf.Max(0f, vidaAtual - danoFinal);
        barraVida.value = vidaAtual;
        AtualizarTexto();

        if (vidaAtual <= 0f)
            FindAnyObjectByType<CombatManager>().InimigoDerrotado();
    }

    public void AplicarQuebraArmadura()
    {
        multiplicadorDano = 1.5f;
    }

    public void AplicarVeneno(float danoPorTurno, int turnos)
    {
        danoVenenoPorturno = danoPorTurno;
        turnosVenenoRestantes = turnos;
    }

    // Retorna o dano causado para a narracao exibir
    public float TickVeneno()
    {
        if (turnosVenenoRestantes <= 0) return 0f;

        turnosVenenoRestantes--;
        vidaAtual = Mathf.Max(0f, vidaAtual - danoVenenoPorturno);
        barraVida.value = vidaAtual;
        AtualizarTexto();

        if (vidaAtual <= 0f)
            FindAnyObjectByType<CombatManager>().InimigoDerrotado();

        return danoVenenoPorturno;
    }

    private void AtualizarTexto()
    {
        if (textoVida != null)
            textoVida.text = (int)vidaAtual + " / " + (int)vidaMaxima;
    }
}
