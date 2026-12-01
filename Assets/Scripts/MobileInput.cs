using UnityEngine;

/// <summary>
/// Leitura de controles mobile sem depender do Input System novo.
/// Funciona com toque no celular e com mouse no Editor.
/// </summary>
public static class MobileInput
{
    private static bool rastreando;
    private static Vector2 posicaoInicial;
    private static float tempoInicial;

    private static float Limiar
    {
        get { return Mathf.Max(60f, Screen.width * 0.06f); }
    }

    /// <summary>
    /// Swipe para os lados ou toque na metade esquerda/direita da tela.
    /// Retorna -1 para esquerda e +1 para direita.
    /// </summary>
    public static bool TentarObterEntradaFaixa(out int direcao)
    {
        direcao = 0;
        Vector2 deslocamento;
        Vector2 posicaoFinal;
        bool foiToque;
        if (!TentarConsumirSoltura(out deslocamento, out posicaoFinal, out foiToque)) return false;

        if (Mathf.Abs(deslocamento.x) >= Limiar)
        {
            direcao = deslocamento.x > 0f ? 1 : -1;
        }
        else if (foiToque)
        {
            direcao = posicaoFinal.x >= Screen.width * 0.5f ? 1 : -1;
        }
        return direcao != 0;
    }

    /// <summary>Toque curto sem arrastar; usado para reiniciar a partida.</summary>
    public static bool ObterToqueNesteQuadro()
    {
        Vector2 deslocamento;
        Vector2 posicaoFinal;
        bool foiToque;
        if (!TentarConsumirSoltura(out deslocamento, out posicaoFinal, out foiToque)) return false;
        return foiToque;
    }

    private static bool TentarConsumirSoltura(out Vector2 deslocamento, out Vector2 posicaoFinal, out bool foiToque)
    {
        deslocamento = Vector2.zero;
        posicaoFinal = Vector2.zero;
        foiToque = false;

        if (Input.touchCount > 0)
        {
            Touch toque = Input.GetTouch(0);
            if (toque.phase == TouchPhase.Began)
            {
                posicaoInicial = toque.position;
                tempoInicial = Time.unscaledTime;
                rastreando = true;
            }
            if (rastreando && (toque.phase == TouchPhase.Ended || toque.phase == TouchPhase.Canceled))
            {
                rastreando = false;
                deslocamento = toque.position - posicaoInicial;
                posicaoFinal = toque.position;
                foiToque = toque.phase == TouchPhase.Ended
                    && deslocamento.magnitude < Limiar
                    && Time.unscaledTime - tempoInicial < 0.4f;
                return true;
            }
            return false;
        }

        // Fallback para testar no Editor com o mouse.
        if (Input.GetMouseButtonDown(0))
        {
            posicaoInicial = Input.mousePosition;
            tempoInicial = Time.unscaledTime;
            rastreando = true;
        }
        if (rastreando && Input.GetMouseButtonUp(0))
        {
            rastreando = false;
            deslocamento = (Vector2)Input.mousePosition - posicaoInicial;
            posicaoFinal = Input.mousePosition;
            foiToque = deslocamento.magnitude < Limiar
                && Time.unscaledTime - tempoInicial < 0.4f;
            return true;
        }
        return false;
    }
}
