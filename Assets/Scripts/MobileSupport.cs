using System.Collections;
using UnityEngine;

/// <summary>Configura o jogo para telas de celular: retrato, 60 FPS, tela sempre acesa e câmera ortográfica.</summary>
public class MobileSupport : MonoBehaviour
{
    public Camera cameraAlvo;
    [Tooltip("Metade da largura visível que deve sempre caber na tela.")]
    public float meiaLarguraHorizontal = 4.9f;
    [Tooltip("Tamanho ortográfico mínimo para telas largas.")]
    public float tamanhoOrtoMinimo = 8.5f;
    private bool sacudindo;

    void Awake()
    {
        Application.targetFrameRate = 60;
        Screen.sleepTimeout = SleepTimeout.NeverSleep;
        Screen.orientation = ScreenOrientation.Portrait;
        Input.multiTouchEnabled = false;
    }

    void Update()
    {
        if (cameraAlvo == null) cameraAlvo = Camera.main;
        if (cameraAlvo == null || !cameraAlvo.orthographic) return;
        float proporcao = (float)Screen.width / Mathf.Max(1, Screen.height);
        float tamanhoAjustado = meiaLarguraHorizontal / Mathf.Max(0.1f, proporcao);
        cameraAlvo.orthographicSize = Mathf.Max(tamanhoOrtoMinimo, tamanhoAjustado);
    }

    public void AnimarImpacto()
    {
        if (!sacudindo) StartCoroutine(SacudirCamera());
    }

    IEnumerator SacudirCamera()
    {
        sacudindo = true;
        Vector3 origem = cameraAlvo != null ? cameraAlvo.transform.localPosition : Vector3.zero;
        float inicio = Time.unscaledTime;
        while (cameraAlvo != null && Time.unscaledTime - inicio < 0.35f)
        {
            float intensidade = 0.12f * (1f - (Time.unscaledTime - inicio) / 0.35f);
            cameraAlvo.transform.localPosition = origem + (Vector3)Random.insideUnitCircle * intensidade;
            yield return null;
        }
        if (cameraAlvo != null) cameraAlvo.transform.localPosition = origem;
        sacudindo = false;
    }
}
