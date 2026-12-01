using System.Collections.Generic;
using UnityEngine;

public class RoadSpawner : MonoBehaviour
{
    public float alturaSegmento = 5.5f;
    public int segmentosVisiveis = 8;
    public int segmentosIniciaisLivres = 4;
    public float larguraFaixa = 2.15f;
    public float velocidadeRolagem = 5f;

    private readonly List<GameObject> segmentos = new List<GameObject>();
    private GameManager gerenciadorJogo;
    private Transform raizMundo;
    private float proximoY;
    private int indiceSegmento;
    private bool cicloIniciado;
    private bool fundoContinuoCriado;

    public void Inicializar(GameManager gerenciador, Transform raiz)
    {
        gerenciadorJogo = gerenciador;
        raizMundo = raiz;
        cicloIniciado = false;
        proximoY = -7f;
    }

    public void IniciarCicloInfinito()
    {
        if (cicloIniciado) return;
        cicloIniciado = true;
        CriarFundoContinuo();
        for (int i = 0; i < segmentosVisiveis; i++) CriarSegmento(i < segmentosIniciaisLivres, i % 2);
    }

    void Update()
    {
        if (!cicloIniciado || gerenciadorJogo == null || !gerenciadorJogo.JogoIniciado || gerenciadorJogo.FimDeJogo) return;
        float velocidade = (velocidadeRolagem + gerenciadorJogo.Distancia * 0.025f) * gerenciadorJogo.MultiplicadorVelocidade;
        for (int i = segmentos.Count - 1; i >= 0; i--)
        {
            GameObject segmento = segmentos[i];
            if (segmento == null) { segmentos.RemoveAt(i); continue; }
            segmento.transform.position += Vector3.down * velocidade * Time.deltaTime;
            if (segmento.transform.position.y < -12f)
            {
                Destroy(segmento);
                segmentos.RemoveAt(i);
                CriarSegmento(false, Random.Range(0, 100) < 42 ? 0 : 1);
            }
        }
        GarantirEstradaNaFrente();
    }

    void GarantirEstradaNaFrente()
    {
        // Mantém uma reserva à frente da câmera mesmo se vários segmentos forem removidos juntos.
        float maiorY = -999f;
        for (int i = 0; i < segmentos.Count; i++)
        {
            if (segmentos[i] != null) maiorY = Mathf.Max(maiorY, segmentos[i].transform.position.y);
        }
        while (maiorY < 25f)
        {
            CriarSegmento(false, Random.Range(0, 100) < 42 ? 0 : 1);
            maiorY = proximoY - alturaSegmento;
        }
    }

    void CriarSegmento(bool areaLivre, int padrao)
    {
        GameObject segmento = new GameObject("Road Segment " + indiceSegmento++);
        segmento.transform.SetParent(raizMundo);
        segmento.transform.position = new Vector3(0f, proximoY, 0f);
        proximoY += alturaSegmento;
        segmentos.Add(segmento);
        CriarCenarioLateral(segmento.transform, indiceSegmento);
        if (areaLivre) return;

        bool[] faixaOcupada = new bool[3];
        int faixaRato = Random.Range(0, 3);
        CriarRato(segmento.transform, faixaRato);
        faixaOcupada[faixaRato] = true;

        int faixaObstaculo = EncontrarFaixaLivre(faixaOcupada, (faixaRato + 1) % 3);
        if (faixaObstaculo >= 0)
        {
            if (padrao == 0) CriarCarro(segmento.transform, faixaObstaculo);
            else CriarLata(segmento.transform, faixaObstaculo);
            faixaOcupada[faixaObstaculo] = true;
        }

        // O segundo obstáculo só é criado se ainda houver uma lane livre.
        if (Random.value < 0.72f)
        {
            int faixaSegundoObstaculo = EncontrarFaixaLivre(faixaOcupada, (faixaRato + 2) % 3);
            if (faixaSegundoObstaculo >= 0)
            {
                CriarLata(segmento.transform, faixaSegundoObstaculo);
                faixaOcupada[faixaSegundoObstaculo] = true;
            }
        }

        // Power-up nunca ocupa a lane de um rato ou obstáculo.
        if (Random.value < 0.5f)
        {
            int faixaPowerUp = EncontrarFaixaLivre(faixaOcupada, -1);
            if (faixaPowerUp >= 0) CriarPowerUp(segmento.transform, Random.Range(0, 4), faixaPowerUp);
        }
    }

    int EncontrarFaixaLivre(bool[] ocupada, int preferida)
    {
        if (preferida >= 0 && preferida < ocupada.Length && !ocupada[preferida]) return preferida;
        List<int> livres = new List<int>();
        for (int i = 0; i < ocupada.Length; i++) if (!ocupada[i]) livres.Add(i);
        return livres.Count == 0 ? -1 : livres[Random.Range(0, livres.Count)];
    }

    void CriarCenarioLateral(Transform pai, int indice)
    {
        float lado = indice % 2 == 0 ? -1f : 1f;
        Color parede = indice % 3 == 0 ? new Color(0.55f, 0.32f, 0.28f) : new Color(0.28f, 0.43f, 0.52f);
        CriarRetangulo(pai, "Casa Suburbana", new Vector3(lado * 4.55f, 0.75f, 0.9f), new Vector2(0.72f, 1.2f), parede);
        CriarRetangulo(pai, "Telhado Casa", new Vector3(lado * 4.55f, 1.42f, 0.75f), new Vector2(0.9f, 0.18f), new Color(0.18f, 0.12f, 0.16f));
        CriarRetangulo(pai, "Janela Casa", new Vector3(lado * 4.55f, 0.88f, 0.65f), new Vector2(0.2f, 0.22f), new Color(0.92f, 0.75f, 0.35f));
        CriarRetangulo(pai, "Predio Distante", new Vector3(-lado * 4.72f, -0.8f, 1.0f), new Vector2(0.42f, 1.5f), new Color(0.24f, 0.27f, 0.34f));
        CriarRetangulo(pai, "Grelha Esgoto", new Vector3(-lado * 4.08f, -1.3f, 0.7f), new Vector2(0.55f, 0.24f), new Color(0.07f, 0.08f, 0.09f));
        CriarRetangulo(pai, "Risco Grelha", new Vector3(-lado * 4.08f, -1.3f, 0.55f), new Vector2(0.07f, 0.18f), new Color(0.3f, 0.32f, 0.34f));
    }

    void CriarFundoContinuo()
    {
        if (fundoContinuoCriado) return;
        fundoContinuoCriado = true;
        CriarRetangulo(raizMundo, "Estrada Continua", new Vector3(0f, 0f, 2f), new Vector2(7.8f, 2000f), new Color(0.13f, 0.15f, 0.17f));
        CriarRetangulo(raizMundo, "Calcada Continua L", new Vector3(-4.4f, 0f, 1.8f), new Vector2(1f, 2000f), new Color(0.33f, 0.31f, 0.25f));
        CriarRetangulo(raizMundo, "Calcada Continua R", new Vector3(4.4f, 0f, 1.8f), new Vector2(1f, 2000f), new Color(0.33f, 0.31f, 0.25f));
        CriarRetangulo(raizMundo, "Linha Amarela Continua L", new Vector3(-larguraFaixa * 0.5f, 0f, 1.6f), new Vector2(0.08f, 2000f), new Color(0.95f, 0.78f, 0.2f));
        CriarRetangulo(raizMundo, "Linha Amarela Continua R", new Vector3(larguraFaixa * 0.5f, 0f, 1.6f), new Vector2(0.08f, 2000f), new Color(0.95f, 0.78f, 0.2f));
    }

    void CriarRato(Transform pai, int faixa)
    {
        TipoRato tipo = Random.value < 0.1f ? TipoRato.Dourado : (Random.value < 0.3f ? TipoRato.Rapido : TipoRato.Cinza);
        Color cor; int valor; float escala;
        VarianteRato.Obter(tipo, out cor, out valor, out escala);
        GameObject objeto = CriarRetangulo(pai, "Rat", new Vector3((faixa - 1) * larguraFaixa, Random.Range(-1.2f, 1.2f), -1f), new Vector2(0.72f, 0.48f), cor);
        objeto.transform.localScale = new Vector3(0.72f * escala, 0.48f * escala, 1f);
        objeto.AddComponent<RatPickup>().Inicializar(gerenciadorJogo, valor, escala);
        CriarRetangulo(objeto.transform, "Rat Ear L", new Vector3(-0.22f, 0.2f, -0.1f), new Vector2(0.18f, 0.18f), new Color(0.87f, 0.66f, 0.55f));
        CriarRetangulo(objeto.transform, "Rat Ear R", new Vector3(0.22f, 0.2f, -0.1f), new Vector2(0.18f, 0.18f), new Color(0.87f, 0.66f, 0.55f));
        CriarRetangulo(objeto.transform, "Rat Tail", new Vector3(0f, 0.34f, -0.1f), new Vector2(0.08f, 0.35f), new Color(0.95f, 0.65f, 0.57f));
        ArteProcedural.AplicarDetalhesRato(objeto.transform);
    }

    void CriarPowerUp(Transform pai, int tipoInteiro, int faixa)
    {
        TipoPowerUp tipo = (TipoPowerUp)tipoInteiro;
        Color cor = tipo == TipoPowerUp.Escudo ? new Color(0.18f, 0.65f, 0.95f) : tipo == TipoPowerUp.Ima ? new Color(0.95f, 0.3f, 0.45f) : tipo == TipoPowerUp.Velocidade ? new Color(0.25f, 1f, 0.45f) : new Color(0.95f, 0.72f, 0.2f);
        GameObject objeto = CriarRetangulo(pai, "Power Up", new Vector3((faixa - 1) * larguraFaixa, Random.Range(-1f, 1f), -1f), new Vector2(0.62f, 0.62f), cor);
        objeto.AddComponent<PowerUp>().Inicializar(gerenciadorJogo, tipo);
        ArteProcedural.AplicarDetalhesPowerUp(objeto.transform, tipo);
    }

    void CriarLata(Transform pai, int faixa)
    {
        GameObject objeto = CriarRetangulo(pai, "Fallen Trash Bin", new Vector3((faixa - 1) * larguraFaixa, Random.Range(-1f, 1f), -1f), new Vector2(1.1f, 0.75f), new Color(0.12f, 0.34f, 0.32f));
        objeto.transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(-25f, 25f));
        objeto.AddComponent<Obstacle>();
        ArteProcedural.AplicarDetalhesLata(objeto.transform);
    }

    void CriarCarro(Transform pai, int faixa)
    {
        Color cor = Random.value < 0.5f ? new Color(0.55f, 0.18f, 0.19f) : new Color(0.16f, 0.3f, 0.55f);
        GameObject objeto = CriarRetangulo(pai, "Parked Car", new Vector3((faixa - 1) * larguraFaixa, Random.Range(-0.5f, 0.8f), -1f), new Vector2(1.35f, 2.3f), cor);
        objeto.AddComponent<Obstacle>();
        CriarRetangulo(objeto.transform, "Windshield", new Vector3(0f, 0.35f, -0.1f), new Vector2(0.95f, 0.55f), new Color(0.16f, 0.28f, 0.34f));
        ArteProcedural.AplicarDetalhesCarro(objeto.transform, cor);
    }

    GameObject CriarRetangulo(Transform pai, string nome, Vector3 posicao, Vector2 tamanho, Color cor)
    {
        GameObject objeto = new GameObject(nome);
        objeto.transform.SetParent(pai);
        objeto.transform.localPosition = posicao;
        objeto.transform.localScale = tamanho;
        SpriteRenderer renderizadorSprite = objeto.AddComponent<SpriteRenderer>();
        bool eFundoContinuo = nome.Contains("Continua") || nome.Contains("Linha Amarela");
        renderizadorSprite.sprite = eFundoContinuo ? SpriteFactory.Quadrado : SpriteFactory.PixelArredondado;
        renderizadorSprite.color = cor;
        return objeto;
    }
}
