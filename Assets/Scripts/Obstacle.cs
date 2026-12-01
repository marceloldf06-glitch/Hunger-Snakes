using UnityEngine;

public class Obstacle : MonoBehaviour
{
    private GameManager gerenciadorJogo;
    private Transform jogador;
    private float distanciaColisao;

    void Start()
    {
        gerenciadorJogo = GameManager.Instancia;
        if (SnakeController.Instancia != null) jogador = SnakeController.Instancia.transform;
        distanciaColisao = gameObject.name.Contains("Car") ? 1.35f : 1.0f;
    }

    void Update()
    {
        if (gerenciadorJogo == null || !gerenciadorJogo.JogoIniciado || gerenciadorJogo.FimDeJogo) return;
        if (jogador == null && SnakeController.Instancia != null) jogador = SnakeController.Instancia.transform;
        if (jogador == null) return;
        if (Vector2.Distance(transform.position, jogador.position) < distanciaColisao)
        {
            if (gerenciadorJogo.ConsumirEscudo())
            {
                Destroy(gameObject);
                return;
            }
            gerenciadorJogo.AtingirObstaculo();
        }
    }
}
