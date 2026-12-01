using System.Collections;
using UnityEngine;

public class RatPickup : MonoBehaviour
{
    private GameManager gerenciadorJogo;
    private Transform jogador;
    private bool coletado;
    private int valor = 1;
    private float velocidade;
    private float tempoIA;
    private float proximaMudanca;
    private float alvoX;
    private float posicaoYBase;

    public void Inicializar(GameManager gerenciador, int valorRato, float escalaRato)
    {
        gerenciadorJogo = gerenciador;
        valor = valorRato;
        velocidade = valorRato >= 3 ? 1.8f : 0.8f;
        alvoX = transform.localPosition.x;
        posicaoYBase = transform.localPosition.y;
        proximaMudanca = Random.Range(0.8f, 2.1f);
    }

    void Start()
    {
        if (gerenciadorJogo == null) gerenciadorJogo = GameManager.Instancia;
        if (SnakeController.Instancia != null) jogador = SnakeController.Instancia.transform;
    }

    void Update()
    {
        if (coletado || gerenciadorJogo == null || !gerenciadorJogo.JogoIniciado || gerenciadorJogo.FimDeJogo) return;
        if (jogador == null && SnakeController.Instancia != null) jogador = SnakeController.Instancia.transform;
        if (jogador == null) return;

        tempoIA += Time.deltaTime;
        proximaMudanca -= Time.deltaTime;
        if (proximaMudanca <= 0f)
        {
            EscolherNovoCaminho();
            proximaMudanca = Random.Range(0.8f, 2.2f);
        }
        EvitarObstaculoProximo();
        Vector3 local = transform.localPosition;
        local.x = Mathf.MoveTowards(local.x, alvoX, velocidade * Time.deltaTime);
        local.y = posicaoYBase + Mathf.Sin(tempoIA * 5f) * 0.05f;
        transform.localPosition = local;

        if (gerenciadorJogo.TemIma && Vector2.Distance(transform.position, jogador.position) < 4.2f)
            transform.position = Vector3.MoveTowards(transform.position, jogador.position, velocidade * Time.deltaTime * 4f);
        if (Vector2.Distance(transform.position, jogador.position) < 1.05f)
            StartCoroutine(Engolir());
    }

    void EscolherNovoCaminho()
    {
        float[] faixas = { -2.15f, 0f, 2.15f };
        System.Collections.Generic.List<float> faixasSeguras = new System.Collections.Generic.List<float>();
        for (int i = 0; i < faixas.Length; i++)
        {
            if (LaneEstaLivre(faixas[i], transform.localPosition.y)) faixasSeguras.Add(faixas[i]);
        }
        if (faixasSeguras.Count > 0) alvoX = faixasSeguras[Random.Range(0, faixasSeguras.Count)];
    }

    void EvitarObstaculoProximo()
    {
        if (transform.parent == null) return;
        Obstacle[] obstaculos = transform.parent.GetComponentsInChildren<Obstacle>();
        for (int i = 0; i < obstaculos.Length; i++)
        {
            if (obstaculos[i] == null) continue;
            Vector3 obstaculoLocal = obstaculos[i].transform.localPosition;
            bool noCorredor = Mathf.Abs(obstaculoLocal.y - transform.localPosition.y) < 1.75f;
            bool bloqueiaAlvo = Mathf.Abs(obstaculoLocal.x - alvoX) < 1.25f;
            bool bloqueiaRato = Mathf.Abs(obstaculoLocal.x - transform.localPosition.x) < 1.25f;
            if (noCorredor && (bloqueiaAlvo || bloqueiaRato))
            {
                float[] faixas = { -2.15f, 0f, 2.15f };
                for (int faixa = 0; faixa < faixas.Length; faixa++)
                {
                    if (LaneEstaLivre(faixas[faixa], transform.localPosition.y))
                    {
                        alvoX = faixas[faixa];
                        break;
                    }
                }
            }
        }
    }

    bool LaneEstaLivre(float x, float y)
    {
        if (transform.parent == null) return true;
        Obstacle[] obstaculos = transform.parent.GetComponentsInChildren<Obstacle>();
        for (int i = 0; i < obstaculos.Length; i++)
        {
            if (obstaculos[i] == null) continue;
            Vector3 obstaculoLocal = obstaculos[i].transform.localPosition;
            if (Mathf.Abs(obstaculoLocal.y - y) < 1.75f && Mathf.Abs(obstaculoLocal.x - x) < 1.25f)
                return false;
        }
        return true;
    }

    IEnumerator Engolir()
    {
        coletado = true;
        if (SnakeController.Instancia != null) SnakeController.Instancia.AnimarEngolir();
        Vector3 escalaInicial = transform.localScale;
        Vector3 posicaoInicial = transform.position;
        float inicio = Time.time;
        while (Time.time - inicio < 0.3f && jogador != null)
        {
            float progresso = (Time.time - inicio) / 0.3f;
            transform.position = Vector3.Lerp(posicaoInicial, jogador.position + Vector3.up * 0.55f, progresso);
            transform.localScale = Vector3.Lerp(escalaInicial, Vector3.zero, progresso);
            yield return null;
        }
        gerenciadorJogo.ColetarRato(valor);
        Destroy(gameObject);
    }
}
