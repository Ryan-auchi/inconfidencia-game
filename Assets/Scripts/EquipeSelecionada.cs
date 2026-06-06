// Classe estatica — guarda a equipe escolhida na tela de selecao
// e permanece disponivel em qualquer cena sem precisar de GameObject
public static class EquipeSelecionada
{
    public static PersonagemData[] equipe = new PersonagemData[3];
    public static int quantidade = 0;
    public static int faseAtual = 1;

    public static void Limpar()
    {
        equipe = new PersonagemData[3];
        quantidade = 0;
    }
}
