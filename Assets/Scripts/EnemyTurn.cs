using UnityEngine;
using System.Collections.Generic;

public class EnemyTurn : MonoBehaviour
{
    public ReflexoManager reflexo;
    public CameraManager cameraManager;
    public CombatManager combatManager;
    public EnemyHealth inimigoSaude;

    public void ExecutarTurnoInimigo()
    {
        // aplica tick de veneno antes do ataque do inimigo
        inimigoSaude.TickVeneno();

        List<int> vivos = new List<int>();
        for (int i = 0; i < combatManager.personagensVivos.Length; i++)
            if (combatManager.personagensVivos[i]) vivos.Add(i);

        int alvo = vivos[Random.Range(0, vivos.Count)];
        cameraManager.MostrarCamera(alvo);
        reflexo.IniciarTeste(alvo);
    }
}
