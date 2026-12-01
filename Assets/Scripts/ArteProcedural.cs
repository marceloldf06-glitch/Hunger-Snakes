using UnityEngine;

public static class ArteProcedural
{
    public static void AplicarDetalhesRato(Transform rato)
    {
        Color pelagem = new Color(0.62f, 0.48f, 0.4f);
        Color pelagemClara = new Color(0.82f, 0.69f, 0.57f);
        CriarDetalhe(rato, "Sombra Rato", new Vector3(0f, -0.06f, 0.22f), new Vector2(0.86f, 0.16f), new Color(0.03f, 0.04f, 0.04f, 0.5f));
        CriarDetalhe(rato, "Costas Rato", new Vector3(0f, 0.16f, -0.2f), new Vector2(0.62f, 0.34f), pelagem);
        CriarDetalhe(rato, "Cabeca Rato", new Vector3(0f, -0.08f, -0.23f), new Vector2(0.56f, 0.42f), pelagemClara);
        CriarDetalhe(rato, "Bochecha L", new Vector3(-0.22f, -0.1f, -0.25f), new Vector2(0.18f, 0.17f), new Color(0.72f, 0.56f, 0.47f));
        CriarDetalhe(rato, "Bochecha R", new Vector3(0.22f, -0.1f, -0.25f), new Vector2(0.18f, 0.17f), new Color(0.72f, 0.56f, 0.47f));
        CriarDetalhe(rato, "Barriga Rato", new Vector3(0f, -0.02f, -0.26f), new Vector2(0.3f, 0.24f), new Color(0.9f, 0.78f, 0.63f));
        CriarDetalhe(rato, "Orelha Externa L", new Vector3(-0.22f, 0.2f, -0.19f), new Vector2(0.2f, 0.2f), pelagemClara);
        CriarDetalhe(rato, "Orelha Externa R", new Vector3(0.22f, 0.2f, -0.19f), new Vector2(0.2f, 0.2f), pelagemClara);
        CriarDetalhe(rato, "Orelha Interna L", new Vector3(-0.22f, 0.2f, -0.3f), new Vector2(0.09f, 0.1f), new Color(0.62f, 0.3f, 0.38f));
        CriarDetalhe(rato, "Orelha Interna R", new Vector3(0.22f, 0.2f, -0.3f), new Vector2(0.09f, 0.1f), new Color(0.62f, 0.3f, 0.38f));
        CriarDetalhe(rato, "Olho Rato L", new Vector3(-0.2f, -0.02f, -0.34f), new Vector2(0.09f, 0.1f), new Color(0.03f, 0.02f, 0.02f));
        CriarDetalhe(rato, "Olho Rato R", new Vector3(0.2f, -0.02f, -0.34f), new Vector2(0.09f, 0.1f), new Color(0.03f, 0.02f, 0.02f));
        CriarDetalhe(rato, "Brilho Olho L", new Vector3(-0.225f, 0.01f, -0.36f), new Vector2(0.025f, 0.03f), Color.white);
        CriarDetalhe(rato, "Brilho Olho R", new Vector3(0.175f, 0.01f, -0.36f), new Vector2(0.025f, 0.03f), Color.white);
        CriarDetalhe(rato, "Focinho Rato", new Vector3(0f, -0.2f, -0.35f), new Vector2(0.14f, 0.09f), new Color(0.95f, 0.48f, 0.55f));
        CriarDetalhe(rato, "Boca Rato", new Vector3(0f, -0.27f, -0.34f), new Vector2(0.16f, 0.025f), new Color(0.3f, 0.1f, 0.13f));
        CriarDetalhe(rato, "Bigode Rato L", new Vector3(-0.33f, -0.19f, -0.35f), new Vector2(0.22f, 0.025f), new Color(0.95f, 0.8f, 0.7f), -8f);
        CriarDetalhe(rato, "Bigode Rato R", new Vector3(0.33f, -0.19f, -0.35f), new Vector2(0.22f, 0.025f), new Color(0.95f, 0.8f, 0.7f), 8f);
        CriarDetalhe(rato, "Pata Rato L", new Vector3(-0.24f, -0.28f, -0.3f), new Vector2(0.16f, 0.1f), new Color(0.72f, 0.45f, 0.4f));
        CriarDetalhe(rato, "Pata Rato R", new Vector3(0.24f, -0.28f, -0.3f), new Vector2(0.16f, 0.1f), new Color(0.72f, 0.45f, 0.4f));
        CriarDetalhe(rato, "Cauda Base", new Vector3(0f, 0.4f, -0.22f), new Vector2(0.1f, 0.28f), new Color(0.9f, 0.58f, 0.52f), 18f);
        CriarDetalhe(rato, "Cauda Meio", new Vector3(0.1f, 0.61f, -0.22f), new Vector2(0.08f, 0.25f), new Color(0.9f, 0.58f, 0.52f), -22f);
        CriarDetalhe(rato, "Ponta Cauda", new Vector3(-0.01f, 0.8f, -0.22f), new Vector2(0.1f, 0.12f), new Color(0.8f, 0.4f, 0.42f), 18f);
    }

    public static void AplicarDetalhesCarro(Transform carro, Color cor)
    {
        SpriteRenderer corpo = carro.GetComponent<SpriteRenderer>();
        if (corpo != null) corpo.color = cor;
        Color sombra = new Color(0.02f, 0.025f, 0.035f, 0.65f);
        CriarDetalhe(carro, "Sombra Carro", new Vector3(0f, -0.05f, 0.28f), new Vector2(1.48f, 2.18f), sombra);
        CriarDetalhe(carro, "Teto Carro", new Vector3(0f, 0.12f, -0.21f), new Vector2(1.02f, 0.65f), CorMaisClara(cor, 0.16f));
        CriarDetalhe(carro, "Divisao Vidro", new Vector3(0f, 0.35f, -0.25f), new Vector2(0.04f, 0.55f), new Color(0.05f, 0.12f, 0.17f));
        CriarDetalhe(carro, "Roda L Frente", new Vector3(-0.58f, 0.65f, -0.2f), new Vector2(0.22f, 0.42f), new Color(0.04f, 0.05f, 0.06f));
        CriarDetalhe(carro, "Roda R Frente", new Vector3(0.58f, 0.65f, -0.2f), new Vector2(0.22f, 0.42f), new Color(0.04f, 0.05f, 0.06f));
        CriarDetalhe(carro, "Roda L Tras", new Vector3(-0.58f, -0.65f, -0.2f), new Vector2(0.22f, 0.42f), new Color(0.04f, 0.05f, 0.06f));
        CriarDetalhe(carro, "Roda R Tras", new Vector3(0.58f, -0.65f, -0.2f), new Vector2(0.22f, 0.42f), new Color(0.04f, 0.05f, 0.06f));
        CriarDetalhe(carro, "Cubo Roda L Frente", new Vector3(-0.58f, 0.65f, -0.28f), new Vector2(0.09f, 0.17f), new Color(0.55f, 0.58f, 0.56f));
        CriarDetalhe(carro, "Cubo Roda R Frente", new Vector3(0.58f, 0.65f, -0.28f), new Vector2(0.09f, 0.17f), new Color(0.55f, 0.58f, 0.56f));
        CriarDetalhe(carro, "Porta L", new Vector3(-0.47f, 0f, -0.2f), new Vector2(0.035f, 0.9f), CorMaisEscura(cor, 0.35f));
        CriarDetalhe(carro, "Porta R", new Vector3(0.47f, 0f, -0.2f), new Vector2(0.035f, 0.9f), CorMaisEscura(cor, 0.35f));
        CriarDetalhe(carro, "Maçaneta L", new Vector3(-0.5f, 0.1f, -0.3f), new Vector2(0.13f, 0.04f), new Color(0.8f, 0.65f, 0.25f));
        CriarDetalhe(carro, "Maçaneta R", new Vector3(0.5f, 0.1f, -0.3f), new Vector2(0.13f, 0.04f), new Color(0.8f, 0.65f, 0.25f));
        CriarDetalhe(carro, "Parachoque Frente", new Vector3(0f, -1.01f, -0.25f), new Vector2(1.04f, 0.11f), CorMaisEscura(cor, 0.42f));
        CriarDetalhe(carro, "Placa Carro", new Vector3(0f, -1.08f, -0.3f), new Vector2(0.34f, 0.1f), new Color(0.86f, 0.84f, 0.65f));
        CriarDetalhe(carro, "Farol L", new Vector3(-0.42f, -0.82f, -0.2f), new Vector2(0.22f, 0.12f), new Color(1f, 0.82f, 0.35f));
        CriarDetalhe(carro, "Farol R", new Vector3(0.42f, -0.82f, -0.2f), new Vector2(0.22f, 0.12f), new Color(1f, 0.82f, 0.35f));
        CriarDetalhe(carro, "Lanterna L", new Vector3(-0.42f, 0.86f, -0.2f), new Vector2(0.22f, 0.12f), new Color(0.8f, 0.08f, 0.06f));
        CriarDetalhe(carro, "Lanterna R", new Vector3(0.42f, 0.86f, -0.2f), new Vector2(0.22f, 0.12f), new Color(0.8f, 0.08f, 0.06f));
    }

    public static void AplicarDetalhesLata(Transform lata)
    {
        CriarDetalhe(lata, "Sombra Lata", new Vector3(0f, -0.04f, 0.28f), new Vector2(1.2f, 0.66f), new Color(0.02f, 0.04f, 0.04f, 0.55f));
        CriarDetalhe(lata, "Tampa Lata", new Vector3(0f, 0.42f, -0.2f), new Vector2(1.2f, 0.14f), new Color(0.06f, 0.19f, 0.19f));
        CriarDetalhe(lata, "Aba Tampa", new Vector3(0.18f, 0.44f, -0.25f), new Vector2(0.22f, 0.05f), new Color(0.4f, 0.65f, 0.6f));
        CriarDetalhe(lata, "Etiqueta Lata", new Vector3(0f, -0.1f, -0.2f), new Vector2(0.48f, 0.22f), new Color(0.85f, 0.72f, 0.25f));
        CriarDetalhe(lata, "Simbolo Reciclagem", new Vector3(0f, -0.1f, -0.25f), new Vector2(0.17f, 0.08f), new Color(0.08f, 0.3f, 0.22f));
        CriarDetalhe(lata, "Roda Lata", new Vector3(-0.38f, -0.37f, -0.2f), new Vector2(0.2f, 0.2f), new Color(0.04f, 0.06f, 0.06f));
        CriarDetalhe(lata, "Roda Lata", new Vector3(0.38f, -0.37f, -0.2f), new Vector2(0.2f, 0.2f), new Color(0.04f, 0.06f, 0.06f));
        CriarDetalhe(lata, "Risco Lata L", new Vector3(-0.25f, 0.15f, -0.2f), new Vector2(0.08f, 0.42f), new Color(0.2f, 0.5f, 0.48f));
        CriarDetalhe(lata, "Risco Lata R", new Vector3(0.24f, 0.12f, -0.2f), new Vector2(0.08f, 0.35f), new Color(0.2f, 0.5f, 0.48f));
        CriarDetalhe(lata, "Lixo Saindo", new Vector3(-0.2f, 0.5f, -0.18f), new Vector2(0.18f, 0.18f), new Color(0.48f, 0.3f, 0.2f));
    }

    public static void AplicarDetalhesPowerUp(Transform powerUp, TipoPowerUp tipo)
    {
        Color detalhe = tipo == TipoPowerUp.Escudo ? new Color(0.82f, 0.95f, 1f) : tipo == TipoPowerUp.Ima ? new Color(1f, 0.82f, 0.9f) : new Color(1f, 0.96f, 0.62f);
        CriarDetalhe(powerUp, "Brilho Power Up", new Vector3(-0.15f, 0.16f, -0.25f), new Vector2(0.11f, 0.11f), detalhe);
        CriarDetalhe(powerUp, "Icone Power Up", new Vector3(0f, -0.03f, -0.25f), new Vector2(0.27f, 0.08f), detalhe);
        CriarDetalhe(powerUp, "Base Icone", new Vector3(0f, -0.03f, -0.24f), new Vector2(0.08f, 0.27f), detalhe);
    }

    private static Color CorMaisClara(Color cor, float valor)
    {
        return new Color(Mathf.Clamp01(cor.r + valor), Mathf.Clamp01(cor.g + valor), Mathf.Clamp01(cor.b + valor), cor.a);
    }

    private static Color CorMaisEscura(Color cor, float fator)
    {
        return new Color(cor.r * fator, cor.g * fator, cor.b * fator, cor.a);
    }

    private static void CriarDetalhe(Transform pai, string nome, Vector3 posicao, Vector2 tamanho, Color cor, float rotacao = 0f)
    {
        GameObject objeto = new GameObject(nome);
        objeto.transform.SetParent(pai, false);
        objeto.transform.localPosition = posicao;
        objeto.transform.localScale = tamanho;
        objeto.transform.localRotation = Quaternion.Euler(0f, 0f, rotacao);
        SpriteRenderer renderizador = objeto.AddComponent<SpriteRenderer>();
        renderizador.sprite = SpriteFactory.PixelArredondado;
        renderizador.color = cor;
    }
}
