using System.Collections.Generic;
using UnityEngine;

public class SnakeController : MonoBehaviour
{
    public static SnakeController Instancia { get; private set; }
    public float larguraFaixa = 2.15f;
    public float velocidadeLateral = 12f;

    private int faixa = 1;
    private GameManager gerenciadorJogo;
    private Transform visual;
    private SnakeAnimator animador;
    private readonly List<Transform> cauda = new List<Transform>();
    private float tempoCauda;

    public void Inicializar(GameManager gerenciador)
    {
        gerenciadorJogo = gerenciador;
        Instancia = this;
        MontarVisual();
        animador = gameObject.AddComponent<SnakeAnimator>();
        animador.Inicializar(visual);
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    void Update()
    {
        if (gerenciadorJogo == null || !gerenciadorJogo.JogoIniciado || gerenciadorJogo.FimDeJogo) return;
        if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A)) faixa--;
        if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D)) faixa++;
        int direcaoToque;
        if (MobileInput.TentarObterEntradaFaixa(out direcaoToque)) faixa += direcaoToque;
        faixa = Mathf.Clamp(faixa, 0, 2);
        float xAlvo = (faixa - 1) * larguraFaixa;
        transform.position = new Vector3(Mathf.Lerp(transform.position.x, xAlvo, velocidadeLateral * Time.deltaTime), transform.position.y, 0f);
        AtualizarCauda();
    }

    /// <summary>Adiciona somente visual. Nenhum segmento recebe Collider ou lógica de hitbox.</summary>
    public void AdicionarCauda(int quantidade)
    {
        for (int i = 0; i < Mathf.Max(1, quantidade); i++)
        {
            GameObject segmento = CriarParte("Cauda " + cauda.Count, new Vector3(0f, -0.45f - cauda.Count * 0.38f, 0.05f), new Vector2(0.82f, 0.52f), new Color(0.12f, 0.58f, 0.25f));
            Transform parte = segmento.transform;
            CriarDetalheFilho(parte, "Barriga Cauda", new Vector3(0f, -0.05f, -0.1f), new Vector2(0.48f, 0.14f), new Color(0.25f, 0.75f, 0.32f));
            CriarDetalheFilho(parte, "Escama Cauda", new Vector3(0f, 0.08f, -0.1f), new Vector2(0.42f, 0.11f), new Color(0.32f, 0.82f, 0.3f));
            cauda.Add(parte);
        }
    }

    void AtualizarCauda()
    {
        tempoCauda += Time.deltaTime * 7f;
        for (int i = 0; i < cauda.Count; i++)
        {
            Transform parte = cauda[i];
            if (parte == null) continue;
            float deslocamentoX = Mathf.Sin(tempoCauda + i * 0.65f) * (0.07f + i * 0.008f);
            Vector3 alvo = new Vector3(deslocamentoX, -0.48f - i * 0.38f, 0.05f + i * 0.01f);
            parte.localPosition = Vector3.Lerp(parte.localPosition, alvo, 14f * Time.deltaTime);
            parte.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(tempoCauda + i) * 8f);
        }
    }

    public void AtivarEscudo(float duracao)
    {
        if (animador != null) animador.AtivarEscudo(duracao);
    }

    public void AnimarTontura()
    {
        if (animador != null) animador.AnimarTontura();
    }

    public void AnimarEngolir()
    {
        if (animador != null) animador.AnimarEngolir();
    }

    public void AplicarSkin(int id)
    {
        if (visual == null) return;
        Color corpo = SkinManager.ObterCorCorpo(id);
        Color cabeca = SkinManager.ObterCorCabeca(id);
        foreach (SpriteRenderer renderizador in visual.GetComponentsInChildren<SpriteRenderer>(true))
        {
            string nome = renderizador.gameObject.name;
            if (nome.Contains("Eye") || nome.Contains("Pupil") || nome.Contains("Nostril") || nome.Contains("Tongue")) continue;
            if (nome.Contains("Head") || nome.Contains("Bochecha") || nome.Contains("Testa")) renderizador.color = cabeca;
            else if (nome.Contains("Escama")) renderizador.color = Color.Lerp(corpo, Color.black, 0.35f);
            else if (nome.Contains("Barriga")) renderizador.color = Color.Lerp(corpo, Color.white, 0.35f);
            else if (nome.Contains("Sombra")) continue;
            else renderizador.color = corpo;
        }
    }

    void MontarVisual()
    {
        visual = new GameObject("Snake Visual").transform;
        visual.SetParent(transform);
        visual.localPosition = Vector3.zero;
        CriarDetalheFilho(visual, "Sombra Cobra", new Vector3(0f, -0.28f, 0.25f), new Vector2(1.55f, 0.22f), new Color(0.02f, 0.05f, 0.03f, 0.48f));
        CriarParte("Body", new Vector3(0f, 0f, 0f), new Vector2(1.35f, 0.8f), new Color(0.18f, 0.72f, 0.32f));
        CriarDetalheFilho(visual, "Barriga Cobra", new Vector3(0f, -0.2f, -0.12f), new Vector2(0.82f, 0.22f), new Color(0.38f, 0.82f, 0.35f));
        CriarDetalheFilho(visual, "Escama Corpo L", new Vector3(-0.32f, -0.08f, -0.1f), new Vector2(0.18f, 0.3f), new Color(0.08f, 0.45f, 0.2f));
        CriarDetalheFilho(visual, "Escama Corpo R", new Vector3(0.32f, -0.08f, -0.1f), new Vector2(0.18f, 0.3f), new Color(0.08f, 0.45f, 0.2f));
        CriarDetalheFilho(visual, "Escama Corpo Centro", new Vector3(0f, 0.2f, -0.11f), new Vector2(0.22f, 0.1f), new Color(0.35f, 0.86f, 0.32f));
        CriarParte("Head", new Vector3(0f, 0.62f, 0f), new Vector2(1.15f, 0.85f), new Color(0.28f, 0.9f, 0.38f));
        CriarDetalheFilho(visual, "Bochecha Cobra L", new Vector3(-0.38f, 0.55f, -0.1f), new Vector2(0.2f, 0.25f), new Color(0.2f, 0.72f, 0.26f));
        CriarDetalheFilho(visual, "Bochecha Cobra R", new Vector3(0.38f, 0.55f, -0.1f), new Vector2(0.2f, 0.25f), new Color(0.2f, 0.72f, 0.26f));
        CriarDetalheFilho(visual, "Testa Cobra", new Vector3(0f, 0.91f, -0.1f), new Vector2(0.34f, 0.1f), new Color(0.43f, 0.95f, 0.43f));
        CriarParte("EyeL", new Vector3(-0.28f, 0.88f, -0.05f), new Vector2(0.15f, 0.15f), Color.white);
        CriarParte("EyeR", new Vector3(0.28f, 0.88f, -0.05f), new Vector2(0.15f, 0.15f), Color.white);
        CriarParte("PupilL", new Vector3(-0.28f, 0.88f, -0.12f), new Vector2(0.055f, 0.1f), new Color(0.03f, 0.06f, 0.04f));
        CriarParte("PupilR", new Vector3(0.28f, 0.88f, -0.12f), new Vector2(0.055f, 0.1f), new Color(0.03f, 0.06f, 0.04f));
        CriarParte("NostrilL", new Vector3(-0.1f, 0.62f, -0.12f), new Vector2(0.055f, 0.04f), new Color(0.05f, 0.25f, 0.08f));
        CriarParte("NostrilR", new Vector3(0.1f, 0.62f, -0.12f), new Vector2(0.055f, 0.04f), new Color(0.05f, 0.25f, 0.08f));
        CriarParte("Tongue", new Vector3(0f, 1.1f, -0.05f), new Vector2(0.06f, 0.3f), new Color(0.95f, 0.25f, 0.35f));
        CriarParte("Tongue Fork L", new Vector3(-0.07f, 1.24f, -0.05f), new Vector2(0.045f, 0.16f), new Color(0.95f, 0.25f, 0.35f), -25f);
        CriarParte("Tongue Fork R", new Vector3(0.07f, 1.24f, -0.05f), new Vector2(0.045f, 0.16f), new Color(0.95f, 0.25f, 0.35f), 25f);
        AplicarSkin(SkinManager.SkinSelecionada);
    }

    GameObject CriarParte(string nomeParte, Vector3 posicao, Vector2 tamanho, Color cor, float rotacao = 0f)
    {
        GameObject objeto = new GameObject(nomeParte);
        objeto.transform.SetParent(visual);
        objeto.transform.localPosition = posicao;
        objeto.transform.localScale = tamanho;
        objeto.transform.localRotation = Quaternion.Euler(0f, 0f, rotacao);
        SpriteRenderer renderizadorSprite = objeto.AddComponent<SpriteRenderer>();
        renderizadorSprite.sprite = SpriteFactory.PixelArredondado;
        renderizadorSprite.color = cor;
        return objeto;
    }

    GameObject CriarDetalheFilho(Transform pai, string nomeParte, Vector3 posicao, Vector2 tamanho, Color cor)
    {
        GameObject objeto = new GameObject(nomeParte);
        objeto.transform.SetParent(pai, false);
        objeto.transform.localPosition = posicao;
        objeto.transform.localScale = tamanho;
        SpriteRenderer renderizadorSprite = objeto.AddComponent<SpriteRenderer>();
        renderizadorSprite.sprite = SpriteFactory.PixelArredondado;
        renderizadorSprite.color = cor;
        return objeto;
    }
}
