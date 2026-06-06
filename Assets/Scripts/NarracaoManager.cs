using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class NarracaoManager : MonoBehaviour
{
    public TMP_Text caixaTexto;
    public int maxLinhas = 8;

    private List<string> linhas = new List<string>();

    public IEnumerator Mostrar(string mensagem, float duracao = 1.5f)
    {
        linhas.Add(mensagem);

        if (linhas.Count > maxLinhas)
            linhas.RemoveAt(0);

        caixaTexto.text = string.Join("\n", linhas);

        yield return new WaitForSeconds(duracao);
    }
}
