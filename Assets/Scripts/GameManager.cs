using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instancia { get; private set; }

    public bool JogoIniciado { get; private set; }
    public bool FimDeJogo { get; private set; }
    public bool TemEscudo { get { return tempoEscudo > 0f; } }
    public bool TemIma { get { return tempoIma > 0f; } }
    public bool TemVelocidade { get { return tempoVelocidade > 0f; } }
    public float MultiplicadorVelocidade { get { return TemVelocidade ? 1.65f : 1f; } }
    public float Fome { get { return fome; } }
    public int RatosComidos { get { return ratosComidos; } }
    public int Pontuacao { get { return ObterPontuacaoTotal(); } }
    public float Distancia { get; private set; }

    private Text textoPontuacao;
    private Text textoAjuda;
    private Text textoFimJogo;
    private Text textoRanking;
    private GameObject painelMenu;
    private GameObject painelFimJogo;
    private GameObject painelRanking;
    private float tempoFimJogo;
    private float tempoEscudo;
    private float tempoIma;
    private float tempoBonus;
    private float tempoVelocidade;
    private float fome = 100f;
    private int ratosComidos;
    private int pontosRatos;
    private const int DivisorMoedas = 20;
    private bool entrouNoRanking;
    private RoadSpawner geradorEstrada;
    private GameObject painelSkins;
    private Text textoSkins;

    void Awake()
    {
        Instancia = this;
        CriarAudio();
    }

    void OnDestroy()
    {
        if (Instancia == this) Instancia = null;
    }

    public void Inicializar(Canvas telaUI)
    {
        GameObject hud = new GameObject("Safe Area HUD", typeof(RectTransform));
        hud.transform.SetParent(telaUI.transform, false);
        RectTransform retanguloHud = hud.GetComponent<RectTransform>();
        retanguloHud.anchorMin = Vector2.zero;
        retanguloHud.anchorMax = Vector2.one;
        retanguloHud.offsetMin = Vector2.zero;
        retanguloHud.offsetMax = Vector2.zero;
        hud.AddComponent<SafeAreaFitter>();

        textoPontuacao = CriarTexto(hud.transform, "Score", new Vector2(24, -24), 30, TextAnchor.UpperLeft, Color.white);
        textoAjuda = CriarTexto(hud.transform, "Help", new Vector2(0, -96), 18, TextAnchor.UpperCenter, new Color(0.8f, 0.84f, 0.86f));
        textoAjuda.text = Application.isMobilePlatform ? "Deslize ou toque para trocar de faixa" : "A/D ou setas para trocar de faixa";
        AjustarTextoSuperiorEsquerdo(textoPontuacao, new Vector2(24f, -24f), new Vector2(720f, 58f), TextAnchor.UpperLeft);
        AjustarTextoSuperiorEsquerdo(textoAjuda, new Vector2(24f, -82f), new Vector2(720f, 42f), TextAnchor.UpperLeft);
        textoPontuacao.gameObject.SetActive(false);
        textoAjuda.gameObject.SetActive(false);

        CriarMenuPrincipal(hud.transform);
        CriarPainelFimJogo(hud.transform);
        CriarPainelRanking(hud.transform);
        CriarPainelSkins(hud.transform);
    }

    void Update()
    {
        if (!JogoIniciado)
        {
            if (Input.GetKeyDown(KeyCode.Return)) IniciarPartida();
            return;
        }

        if (!FimDeJogo)
        {
            Distancia += (5f + Distancia * 0.025f) * MultiplicadorVelocidade * Time.deltaTime;
            fome = Mathf.Max(0f, fome - Time.deltaTime * 3.2f);
            tempoEscudo = Mathf.Max(0f, tempoEscudo - Time.deltaTime);
            tempoIma = Mathf.Max(0f, tempoIma - Time.deltaTime);
            tempoBonus = Mathf.Max(0f, tempoBonus - Time.deltaTime);
            tempoVelocidade = Mathf.Max(0f, tempoVelocidade - Time.deltaTime);
            if (fome <= 0f)
            {
                EncerrarPartida("A cobra ficou sem comida!");
                return;
            }
            if (textoPontuacao != null)
            {
                string extras = TemEscudo ? "  ESCUDO" : (TemIma ? "  IMA" : (TemVelocidade ? "  VELOCIDADE" : ""));
                textoPontuacao.text = "RATOS: " + ratosComidos + "   PONTOS: " + Pontuacao + "   DISTÂNCIA: " + Mathf.FloorToInt(Distancia) + "m   FOME: " + Mathf.CeilToInt(fome) + "%" + extras;
            }
            return;
        }

        bool podeReiniciar = Time.unscaledTime - tempoFimJogo > 0.6f;
        bool reiniciar = podeReiniciar && (Input.GetKeyDown(KeyCode.R) || MobileInput.ObterToqueNesteQuadro());
        if (reiniciar) ReiniciarCena();
    }

    public void IniciarPartida()
    {
        if (JogoIniciado) return;
        JogoIniciado = true;
        if (geradorEstrada != null) geradorEstrada.IniciarCicloInfinito();
        CenaAssetPreview preview = FindFirstObjectByType<CenaAssetPreview>();
        if (preview != null) preview.OcultarParaIniciar();
        if (painelMenu != null) painelMenu.SetActive(false);
        if (textoPontuacao != null) textoPontuacao.gameObject.SetActive(true);
        if (textoAjuda != null) textoAjuda.gameObject.SetActive(true);
        if (AudioManager.Instancia != null) AudioManager.Instancia.TocarMenu();
    }

    public void RegistrarGeradorEstrada(RoadSpawner gerador)
    {
        geradorEstrada = gerador;
    }

    public void ColetarRato(int valor)
    {
        if (!JogoIniciado || FimDeJogo) return;
        ratosComidos += Mathf.Max(1, valor);
        pontosRatos += Mathf.RoundToInt(valor * 100f * (TemBonus ? 2f : 1f));
        fome = Mathf.Min(100f, fome + 20f + valor * 4f);
        if (SnakeController.Instancia != null) SnakeController.Instancia.AdicionarCauda(1);
        if (AudioManager.Instancia != null) AudioManager.Instancia.TocarRato();
    }

    public int ObterPontuacaoTotal()
    {
        int multiplicadorRatos = Mathf.Max(1, ratosComidos);
        return pontosRatos + Mathf.FloorToInt(Distancia) * multiplicadorRatos * 100;
    }

    public bool TemBonus { get { return tempoBonus > 0f; } }

    public void AplicarPowerUp(TipoPowerUp tipo)
    {
        if (tipo == TipoPowerUp.Escudo) tempoEscudo = 8f;
        if (tipo == TipoPowerUp.Ima) tempoIma = 9f;
        if (tipo == TipoPowerUp.Bonus) tempoBonus = 10f;
        if (tipo == TipoPowerUp.Velocidade) tempoVelocidade = 8f;
        if (tipo == TipoPowerUp.Escudo && SnakeController.Instancia != null) SnakeController.Instancia.AtivarEscudo(8f);
        if (AudioManager.Instancia != null) AudioManager.Instancia.TocarPowerUp();
    }

    public bool ConsumirEscudo()
    {
        if (!TemEscudo) return false;
        tempoEscudo = 0f;
        return true;
    }

    public void AtingirObstaculo()
    {
        if (!JogoIniciado || FimDeJogo) return;
        EncerrarPartida("A cobra bateu em um obstáculo!");
    }

    private void EncerrarPartida(string motivo)
    {
        if (FimDeJogo) return;
        FimDeJogo = true;
        if (SnakeController.Instancia != null) SnakeController.Instancia.AnimarTontura();
        MobileSupport suporteCamera = Camera.main != null ? Camera.main.GetComponent<MobileSupport>() : null;
        if (suporteCamera != null) suporteCamera.AnimarImpacto();
        tempoFimJogo = Time.unscaledTime;
        entrouNoRanking = RankingLocal.Registrar(Pontuacao);
        int moedasGanhas = Mathf.Max(1, Pontuacao / DivisorMoedas);
        SkinManager.AdicionarMoedas(moedasGanhas);
        if (AudioManager.Instancia != null) AudioManager.Instancia.TocarColisao();
        if (Application.isMobilePlatform) Handheld.Vibrate();
        if (textoFimJogo != null)
        {
            textoFimJogo.text = "FIM DE JOGO\n" + motivo + "\nRatos: " + ratosComidos + "\nPontos: " + Pontuacao + "\nMoedas ganhas: " + moedasGanhas + "\n" + (entrouNoRanking ? "NOVO RECORDE!\n" : "") + (Application.isMobilePlatform ? "Toque para reiniciar" : "Pressione R para reiniciar");
        }
        if (painelFimJogo != null) painelFimJogo.SetActive(true);
        if (entrouNoRanking && AudioManager.Instancia != null) AudioManager.Instancia.TocarRecorde();
    }

    public void AbrirRanking()
    {
        if (painelRanking != null) painelRanking.SetActive(true);
        if (textoRanking != null) textoRanking.text = RankingLocal.ComoTexto();
    }

    public void FecharRanking()
    {
        if (painelRanking != null) painelRanking.SetActive(false);
    }

    public void AbrirSkins()
    {
        if (painelMenu != null) painelMenu.SetActive(false);
        if (painelSkins != null) painelSkins.SetActive(true);
        AtualizarTextoSkins();
    }

    public void FecharSkins()
    {
        if (painelSkins != null) painelSkins.SetActive(false);
        if (!JogoIniciado && painelMenu != null) painelMenu.SetActive(true);
    }

    public void ComprarOuSelecionarSkin(int id)
    {
        if (SkinManager.ComprarOuSelecionar(id) && SnakeController.Instancia != null)
            SnakeController.Instancia.AplicarSkin(id);
        AtualizarTextoSkins();
    }

    private void AtualizarTextoSkins()
    {
        if (textoSkins == null) return;
        textoSkins.text = "MOEDAS: " + SkinManager.Moedas + "\n\nVERDE: " + (SkinManager.EstaDesbloqueada(0) ? "SELECIONAR" : "BLOQUEADA") + "\nAZUL: " + (SkinManager.EstaDesbloqueada(1) ? "SELECIONAR" : "COMPRAR 300") + "\nLARANJA: " + (SkinManager.EstaDesbloqueada(2) ? "SELECIONAR" : "COMPRAR 750") + "\n\nSelecionada: " + SkinManager.SkinSelecionada;
    }

    public void ReiniciarCena()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void CriarAudio()
    {
        GameObject objeto = new GameObject("Audio Manager");
        objeto.AddComponent<AudioManager>();
    }

    private void CriarMenuPrincipal(Transform pai)
    {
        painelMenu = CriarPainelBase(pai, new Vector2(0.5f, 0.5f), new Vector2(820, 820), new Color(0.035f, 0.055f, 0.075f, 0.94f));
        CriarTexto(painelMenu.transform, "Titulo", new Vector2(0, 235), 54, TextAnchor.MiddleCenter, new Color(0.35f, 0.95f, 0.45f)).text = "HUNGER SNAKES";
        CriarTexto(painelMenu.transform, "Subtitulo", new Vector2(0, 165), 22, TextAnchor.MiddleCenter, Color.white).text = "A rua é sua. Os ratos também.";
        CriarBotao(painelMenu.transform, "JOGAR", new Vector2(0, 60), new Color(0.18f, 0.68f, 0.28f), IniciarPartida);
        CriarBotao(painelMenu.transform, "RANKING LOCAL", new Vector2(0, -55), new Color(0.15f, 0.35f, 0.65f), AbrirRanking);
        CriarBotao(painelMenu.transform, "SKINS", new Vector2(0, -170), new Color(0.55f, 0.25f, 0.62f), AbrirSkins);
        CriarTexto(painelMenu.transform, "Controles", new Vector2(0, -270), 18, TextAnchor.MiddleCenter, new Color(0.75f, 0.8f, 0.82f)).text = "3 faixas • ratos dourados valem 3 • pegue power-ups";
    }

    private void CriarPainelFimJogo(Transform pai)
    {
        painelFimJogo = CriarPainelBase(pai, new Vector2(0.5f, 0.5f), new Vector2(760, 620), new Color(0f, 0f, 0f, 0.86f));
        textoFimJogo = CriarTexto(painelFimJogo.transform, "Game Over", new Vector2(0, 95), 40, TextAnchor.MiddleCenter, new Color(1f, 0.8f, 0.35f));
        CriarBotao(painelFimJogo.transform, "JOGAR NOVAMENTE", new Vector2(0, -100), new Color(0.18f, 0.68f, 0.28f), ReiniciarCena);
        painelFimJogo.SetActive(false);
    }

    private void CriarPainelRanking(Transform pai)
    {
        painelRanking = CriarPainelBase(pai, new Vector2(0.5f, 0.5f), new Vector2(650, 620), new Color(0.025f, 0.04f, 0.07f, 0.98f));
        CriarTexto(painelRanking.transform, "Titulo Ranking", new Vector2(0, 180), 38, TextAnchor.MiddleCenter, new Color(1f, 0.75f, 0.18f)).text = "RANKING LOCAL";
        textoRanking = CriarTexto(painelRanking.transform, "Lista Ranking", new Vector2(0, 20), 32, TextAnchor.MiddleCenter, Color.white);
        textoRanking.text = RankingLocal.ComoTexto();
        CriarBotao(painelRanking.transform, "VOLTAR", new Vector2(0, -190), new Color(0.2f, 0.25f, 0.3f), FecharRanking);
        painelRanking.SetActive(false);
    }

    private void CriarPainelSkins(Transform pai)
    {
        painelSkins = CriarPainelBase(pai, new Vector2(0.5f, 0.5f), new Vector2(760, 760), new Color(0.025f, 0.04f, 0.07f, 0.98f));
        CriarTexto(painelSkins.transform, "Titulo Skins", new Vector2(0, 285), 38, TextAnchor.MiddleCenter, new Color(0.65f, 0.4f, 1f)).text = "SKINS DA COBRA";
        textoSkins = CriarTexto(painelSkins.transform, "Texto Skins", new Vector2(0, 100), 24, TextAnchor.MiddleCenter, Color.white);
        CriarBotao(painelSkins.transform, "VERDE", new Vector2(0, -40), new Color(0.18f, 0.68f, 0.28f), () => ComprarOuSelecionarSkin(0));
        CriarBotao(painelSkins.transform, "AZUL 300", new Vector2(0, -135), new Color(0.15f, 0.35f, 0.75f), () => ComprarOuSelecionarSkin(1));
        CriarBotao(painelSkins.transform, "LARANJA 750", new Vector2(0, -230), new Color(0.8f, 0.3f, 0.1f), () => ComprarOuSelecionarSkin(2));
        CriarBotao(painelSkins.transform, "VOLTAR", new Vector2(0, -325), new Color(0.2f, 0.25f, 0.3f), FecharSkins);
        painelSkins.SetActive(false);
    }

    private GameObject CriarPainelBase(Transform pai, Vector2 ancora, Vector2 tamanho, Color cor)
    {
        GameObject painel = new GameObject("Painel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        painel.transform.SetParent(pai, false);
        RectTransform retangulo = painel.GetComponent<RectTransform>();
        retangulo.anchorMin = retangulo.anchorMax = ancora;
        retangulo.pivot = new Vector2(0.5f, 0.5f);
        retangulo.anchoredPosition = Vector2.zero;
        retangulo.sizeDelta = tamanho;
        painel.GetComponent<Image>().color = cor;
        return painel;
    }

    private Button CriarBotao(Transform pai, string titulo, Vector2 posicao, Color cor, UnityEngine.Events.UnityAction acao)
    {
        GameObject objeto = new GameObject(titulo, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        objeto.transform.SetParent(pai, false);
        RectTransform retangulo = objeto.GetComponent<RectTransform>();
        retangulo.anchorMin = retangulo.anchorMax = new Vector2(0.5f, 0.5f);
        retangulo.sizeDelta = new Vector2(520, 86);
        retangulo.anchoredPosition = posicao;
        Image imagem = objeto.GetComponent<Image>();
        imagem.color = cor;
        Button botao = objeto.GetComponent<Button>();
        botao.onClick.AddListener(acao);
        CriarTexto(objeto.transform, "Texto Botao", Vector2.zero, 26, TextAnchor.MiddleCenter, Color.white).text = titulo;
        return botao;
    }

    private Text CriarTexto(Transform pai, string nome, Vector2 posicaoAncorada, int tamanho, TextAnchor ancora, Color cor)
    {
        GameObject objeto = new GameObject(nome, typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
        objeto.transform.SetParent(pai, false);
        RectTransform retangulo = objeto.GetComponent<RectTransform>();
        retangulo.anchorMin = retangulo.anchorMax = new Vector2(0.5f, 0.5f);
        retangulo.pivot = new Vector2(0.5f, 0.5f);
        retangulo.anchoredPosition = posicaoAncorada;
        retangulo.sizeDelta = new Vector2(1000, 120);
        Text texto = objeto.GetComponent<Text>();
        texto.font = RecursosFonte();
        texto.fontSize = tamanho;
        texto.alignment = ancora;
        texto.color = cor;
        texto.horizontalOverflow = HorizontalWrapMode.Wrap;
        texto.verticalOverflow = VerticalWrapMode.Overflow;
        return texto;
    }

    private void AjustarTextoSuperiorEsquerdo(Text texto, Vector2 posicao, Vector2 tamanho, TextAnchor alinhamento)
    {
        RectTransform retangulo = texto.GetComponent<RectTransform>();
        retangulo.anchorMin = retangulo.anchorMax = new Vector2(0f, 1f);
        retangulo.pivot = new Vector2(0f, 1f);
        retangulo.anchoredPosition = posicao;
        retangulo.sizeDelta = tamanho;
        texto.alignment = alinhamento;
    }

    private Font RecursosFonte()
    {
        Font fonte = null;
        try { fonte = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
        if (fonte == null) try { fonte = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
        if (fonte == null) fonte = Font.CreateDynamicFontFromOSFont("Arial", 32);
        return fonte;
    }
}
