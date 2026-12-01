using System.Collections.Generic;
using UnityEngine;

public static class RankingLocal
{
    private const int QuantidadeMaxima = 3;

    public static List<int> LerPontuacoes()
    {
        List<int> pontuacoes = new List<int>();
        for (int i = 0; i < QuantidadeMaxima; i++)
        {
            int valor = PlayerPrefs.GetInt("HungerSnakes_Ranking_" + i, -1);
            if (valor < 0) valor = PlayerPrefs.GetInt("Cobrinha_Ranking_" + i, 0);
            pontuacoes.Add(valor);
        }
        return pontuacoes;
    }

    public static bool Registrar(int pontuacao)
    {
        List<int> pontuacoes = LerPontuacoes();
        pontuacoes.Add(pontuacao);
        pontuacoes.Sort((a, b) => b.CompareTo(a));
        bool entrou = pontuacoes.IndexOf(pontuacao) < QuantidadeMaxima;
        for (int i = 0; i < QuantidadeMaxima; i++)
            PlayerPrefs.SetInt("HungerSnakes_Ranking_" + i, pontuacoes[i]);
        PlayerPrefs.Save();
        return entrou;
    }

    public static string ComoTexto()
    {
        List<int> pontuacoes = LerPontuacoes();
        return "1º  " + pontuacoes[0] + " pontos\n2º  " + pontuacoes[1] + " pontos\n3º  " + pontuacoes[2] + " pontos";
    }
}
