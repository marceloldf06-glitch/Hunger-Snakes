using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GameBootstrap : MonoBehaviour
{
    public Camera cameraPrincipal;
    public Transform raizMundo;
    public SnakeController prefabCobra;
    public RoadSpawner geradorEstrada;
    public Canvas telaUI;
    private GameManager gerenciadorJogo;

    void Awake()
    {
        GarantirCamera();
        GarantirRaizMundo();
        GarantirTelaUI();
        CriarGerenciadorJogo();
        CriarCobra();
        CriarGeradorEstrada();
        CriarEventSystem();
    }

    void GarantirCamera()
    {
        if (cameraPrincipal == null) cameraPrincipal = Camera.main;
        if (cameraPrincipal == null)
        {
            GameObject objeto = new GameObject("Main Camera");
            cameraPrincipal = objeto.AddComponent<Camera>();
            objeto.tag = "MainCamera";
        }
        cameraPrincipal.orthographic = true;
        cameraPrincipal.orthographicSize = 8.5f;
        cameraPrincipal.transform.position = new Vector3(0f, 0f, -10f);
        cameraPrincipal.backgroundColor = new Color(0.055f, 0.07f, 0.09f);
        MobileSupport suporteMobile = cameraPrincipal.GetComponent<MobileSupport>();
        if (suporteMobile == null) suporteMobile = cameraPrincipal.gameObject.AddComponent<MobileSupport>();
        suporteMobile.cameraAlvo = cameraPrincipal;
        suporteMobile.meiaLarguraHorizontal = 4.9f;
        suporteMobile.tamanhoOrtoMinimo = 8.5f;
    }

    void GarantirRaizMundo()
    {
        if (raizMundo == null)
        {
            GameObject objeto = new GameObject("World");
            raizMundo = objeto.transform;
        }
    }

    void GarantirTelaUI()
    {
        if (telaUI != null) return;
        GameObject objeto = new GameObject("UI Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        telaUI = objeto.GetComponent<Canvas>();
        telaUI.renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler escalonador = objeto.GetComponent<CanvasScaler>();
        escalonador.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        escalonador.referenceResolution = new Vector2(1080f, 1920f);
        escalonador.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        escalonador.matchWidthOrHeight = 0.5f;
    }

    void CriarGerenciadorJogo()
    {
        GameObject objeto = new GameObject("Game Manager");
        gerenciadorJogo = objeto.AddComponent<GameManager>();
        gerenciadorJogo.Inicializar(telaUI);
    }

    void CriarCobra()
    {
        GameObject objetoCobra = new GameObject("Snake");
        objetoCobra.transform.SetParent(raizMundo);
        objetoCobra.transform.position = new Vector3(0f, -3.5f, 0f);
        SnakeController cobra = objetoCobra.AddComponent<SnakeController>();
        cobra.Inicializar(gerenciadorJogo);
    }

    void CriarGeradorEstrada()
    {
        GameObject objeto = new GameObject("Infinite Road Spawner");
        objeto.transform.SetParent(raizMundo);
        geradorEstrada = objeto.AddComponent<RoadSpawner>();
        geradorEstrada.Inicializar(gerenciadorJogo, raizMundo);
        gerenciadorJogo.RegistrarGeradorEstrada(geradorEstrada);
    }

    void CriarEventSystem()
    {
        if (FindFirstObjectByType<EventSystem>() != null) return;
        GameObject objeto = new GameObject("Event System");
        objeto.AddComponent<EventSystem>();
        objeto.AddComponent<StandaloneInputModule>();
    }
}
