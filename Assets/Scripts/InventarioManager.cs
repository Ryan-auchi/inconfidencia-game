using UnityEngine;

// Classe estatica — acessa PlayerPrefs de qualquer lugar sem precisar de GameObject
public static class InventarioManager
{
    public static int Ouro
    {
        get => PlayerPrefs.GetInt("Ouro", 0);
        set { PlayerPrefs.SetInt("Ouro", value); PlayerPrefs.Save(); }
    }

    public static int PocaoReviver
    {
        get => PlayerPrefs.GetInt("PocaoReviver", 0);
        set { PlayerPrefs.SetInt("PocaoReviver", value); PlayerPrefs.Save(); }
    }

    public static int PocaoProtecao
    {
        get => PlayerPrefs.GetInt("PocaoProtecao", 0);
        set { PlayerPrefs.SetInt("PocaoProtecao", value); PlayerPrefs.Save(); }
    }

    public static bool BatedorDesbloqueado
    {
        get => PlayerPrefs.GetInt("BatedorDesbloqueado", 0) == 1;
        set { PlayerPrefs.SetInt("BatedorDesbloqueado", value ? 1 : 0); PlayerPrefs.Save(); }
    }
}
