using UnityEngine;

public enum TipoPowerUp
{
    Escudo,
    Ima,
    Bonus,
    Velocidade
}

public class PowerUp : MonoBehaviour
{
    private TipoPowerUp tipo;
    private GameManager gerenciadorJogo;
    private Transform jogador;
    private float tempo;
    private SpriteRenderer renderizador;

    public void Inicializar(GameManager gerenciador, TipoPowerUp tipoPowerUp)
    {
        gerenciadorJogo = gerenciador;
        tipo = tipoPowerUp;
        renderizador = GetComponent<SpriteRenderer>();
        if (renderizador != null) renderizador.color = ObterCor();
    }

    void Update()
    {
        if (gerenciadorJogo == null || !gerenciadorJogo.JogoIniciado || gerenciadorJogo.FimDeJogo) return;
        if (jogador == null && SnakeController.Instancia != null) jogador = SnakeController.Instancia.transform;
        tempo += Time.deltaTime;
        transform.Rotate(0f, 0f, 120f * Time.deltaTime);
        float escala = 1f + Mathf.Sin(tempo * 7f) * 0.12f;
        transform.localScale = Vector3.one * escala;

        if (jogador != null && Vector2.Distance(transform.position, jogador.position) < 1.1f)
        {
            gerenciadorJogo.AplicarPowerUp(tipo);
            Destroy(gameObject);
        }
    }

    private Color ObterCor()
    {
        if (tipo == TipoPowerUp.Escudo) return new Color(0.2f, 0.75f, 1f);
        if (tipo == TipoPowerUp.Ima) return new Color(0.95f, 0.25f, 0.85f);
        if (tipo == TipoPowerUp.Velocidade) return new Color(0.25f, 1f, 0.45f);
        return new Color(1f, 0.75f, 0.12f);
    }
}
