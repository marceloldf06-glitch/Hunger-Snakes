using UnityEngine;

public static class SkinManager
{
    private const string MoedasChave = "HungerSnakes_Moedas";
    private const string SkinSelecionadaChave = "HungerSnakes_SkinSelecionada";

    public static int Moedas
    {
        get { return PlayerPrefs.GetInt(MoedasChave, 0); }
    }

    public static int SkinSelecionada
    {
        get { return PlayerPrefs.GetInt(SkinSelecionadaChave, 0); }
    }

    public static int ObterCusto(int id)
    {
        if (id == 1) return 300;
        if (id == 2) return 750;
        return 0;
    }

    public static bool EstaDesbloqueada(int id)
    {
        return id == 0 || PlayerPrefs.GetInt("HungerSnakes_Skin_" + id, 0) == 1;
    }

    public static void AdicionarMoedas(int quantidade)
    {
        PlayerPrefs.SetInt(MoedasChave, Mathf.Max(0, Moedas + Mathf.Max(0, quantidade)));
        PlayerPrefs.Save();
    }

    public static bool ComprarOuSelecionar(int id)
    {
        if (id < 0 || id > 2) return false;
        if (!EstaDesbloqueada(id))
        {
            int custo = ObterCusto(id);
            if (Moedas < custo) return false;
            PlayerPrefs.SetInt(MoedasChave, Moedas - custo);
            PlayerPrefs.SetInt("HungerSnakes_Skin_" + id, 1);
        }
        PlayerPrefs.SetInt(SkinSelecionadaChave, id);
        PlayerPrefs.Save();
        return true;
    }

    public static Color ObterCorCorpo(int id)
    {
        if (id == 1) return new Color(0.15f, 0.38f, 0.82f);
        if (id == 2) return new Color(0.78f, 0.3f, 0.12f);
        return new Color(0.18f, 0.72f, 0.32f);
    }

    public static Color ObterCorCabeca(int id)
    {
        if (id == 1) return new Color(0.28f, 0.64f, 0.98f);
        if (id == 2) return new Color(0.98f, 0.48f, 0.16f);
        return new Color(0.28f, 0.9f, 0.38f);
    }
}
