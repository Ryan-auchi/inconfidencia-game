using UnityEngine;

public enum TipoHabilidade
{
    Nenhuma,
    DanoMassivo,      // hit unico muito forte (x2.5)
    QuebraArmadura,   // inimigo passa a receber 50% mais dano pelo resto do combate
    Veneno            // aplica dano por 3 turnos do inimigo
}

[CreateAssetMenu(menuName = "Jogo/Personagem")]
public class PersonagemData : ScriptableObject
{
    public string nomePersonagem;
    [TextArea] public string historia;
    public float danoBase = 20f;
    public Sprite portrait;
    public TipoHabilidade habilidade;
    [TextArea] public string descricaoHabilidade;
    public bool requerDesbloqueio = false;
}
