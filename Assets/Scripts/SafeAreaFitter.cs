using UnityEngine;

/// <summary>
/// Mantém o HUD dentro da área segura do aparelho, evitando notch,
/// câmera frontal e barras de navegação.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaFitter : MonoBehaviour
{
    private RectTransform rectTransform;
    private Rect ultimaAreaSegura;
    private int ultimaLargura;
    private int ultimaAltura;

    void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        AplicarAreaSegura();
    }

    void Update()
    {
        if (Screen.safeArea != ultimaAreaSegura || Screen.width != ultimaLargura || Screen.height != ultimaAltura)
            AplicarAreaSegura();
    }

    private void AplicarAreaSegura()
    {
        if (rectTransform == null) rectTransform = GetComponent<RectTransform>();
        if (Screen.width <= 0 || Screen.height <= 0) return;

        Rect areaSegura = Screen.safeArea;
        Vector2 ancoraMinima = areaSegura.position;
        Vector2 ancoraMaxima = areaSegura.position + areaSegura.size;
        ancoraMinima.x /= Screen.width;
        ancoraMinima.y /= Screen.height;
        ancoraMaxima.x /= Screen.width;
        ancoraMaxima.y /= Screen.height;

        rectTransform.anchorMin = ancoraMinima;
        rectTransform.anchorMax = ancoraMaxima;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;

        ultimaAreaSegura = areaSegura;
        ultimaLargura = Screen.width;
        ultimaAltura = Screen.height;
    }
}
