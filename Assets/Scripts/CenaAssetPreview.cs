using UnityEngine;

/// <summary>
/// Chão estático mostrado no menu inicial. Ao começar a partida,
/// o GameManager chama OcultarParaIniciar e o RoadSpawner assume o ciclo infinito.
/// </summary>
[ExecuteAlways]
public class CenaAssetPreview : MonoBehaviour
{
    private const string NomeRaiz = "Chao Inicial da Cena";
    private Transform raizChao;

    void OnEnable()
    {
        if (!Application.isPlaying) ConstruirChao();
    }

    void Start()
    {
        if (Application.isPlaying) ConstruirChao();
    }

    public void OcultarParaIniciar()
    {
        if (raizChao == null) raizChao = transform.Find(NomeRaiz);
        if (raizChao != null) raizChao.gameObject.SetActive(false);
        Transform previewAntigo = transform.Find("Assets Prontos da Cena");
        if (previewAntigo != null) previewAntigo.gameObject.SetActive(false);
    }

    private void ConstruirChao()
    {
        Transform previewAntigo = transform.Find("Assets Prontos da Cena");
        if (previewAntigo != null)
        {
            if (Application.isPlaying) previewAntigo.gameObject.SetActive(false);
            else DestroyImmediate(previewAntigo.gameObject);
        }
        Transform existente = transform.Find(NomeRaiz);
        if (existente != null)
        {
            raizChao = existente;
            return;
        }

        GameObject raiz = new GameObject(NomeRaiz);
        raiz.transform.SetParent(transform, false);
        raizChao = raiz.transform;
        CriarRetangulo("Chao", new Vector3(0f, 0f, 1f), new Vector2(8f, 18f), new Color(0.13f, 0.15f, 0.17f));
        CriarRetangulo("Calcada Esquerda", new Vector3(-4.5f, 0f, 0f), new Vector2(1f, 18f), new Color(0.33f, 0.31f, 0.25f));
        CriarRetangulo("Calcada Direita", new Vector3(4.5f, 0f, 0f), new Vector2(1f, 18f), new Color(0.33f, 0.31f, 0.25f));
        CriarRetangulo("Faixa Esquerda", new Vector3(-1.075f, 0f, -0.1f), new Vector2(0.08f, 18f), new Color(0.82f, 0.73f, 0.39f));
        CriarRetangulo("Faixa Direita", new Vector3(1.075f, 0f, -0.1f), new Vector2(0.08f, 18f), new Color(0.82f, 0.73f, 0.39f));
    }

    private void CriarRetangulo(string nome, Vector3 posicao, Vector2 tamanho, Color cor)
    {
        GameObject objeto = new GameObject(nome);
        objeto.transform.SetParent(raizChao, false);
        objeto.transform.localPosition = posicao;
        objeto.transform.localScale = tamanho;
        SpriteRenderer renderizador = objeto.AddComponent<SpriteRenderer>();
        renderizador.sprite = SpriteFactory.Quadrado;
        renderizador.color = cor;
    }
}
