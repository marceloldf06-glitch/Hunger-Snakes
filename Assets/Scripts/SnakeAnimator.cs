using System.Collections;
using UnityEngine;

public class SnakeAnimator : MonoBehaviour
{
    private Transform visual;
    private ParticleSystem poeira;
    private float tempo;
    private bool estaTonta;

    public void Inicializar(Transform visualCobra)
    {
        visual = visualCobra;
        CriarPoeira();
    }

    void Update()
    {
        tempo += Time.deltaTime;
        if (visual != null && !estaTonta)
        {
            float pulso = Mathf.Sin(tempo * 8f) * 0.045f;
            visual.localScale = new Vector3(1f + pulso, 1f - pulso, 1f);
            visual.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(tempo * 8f) * 4f);
        }
        if (poeira != null && !poeira.isPlaying) poeira.Play();
    }

    public void AnimarTontura()
    {
        if (!estaTonta) StartCoroutine(SequenciaTontura());
    }

    public void AnimarEngolir()
    {
        if (!estaTonta) StartCoroutine(SequenciaEngolir());
    }

    IEnumerator SequenciaEngolir()
    {
        float tempoInicial = Time.time;
        while (visual != null && Time.time - tempoInicial < 0.28f)
        {
            float pulso = Mathf.Sin((Time.time - tempoInicial) * 32f) * 0.1f;
            visual.localScale = Vector3.one * (1f + pulso);
            yield return null;
        }
    }

    IEnumerator SequenciaTontura()
    {
        estaTonta = true;
        float duracao = 0.9f;
        float tempoInicial = Time.unscaledTime;
        while (visual != null && Time.unscaledTime - tempoInicial < duracao)
        {
            float decorrido = Time.unscaledTime - tempoInicial;
            visual.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(decorrido * 28f) * 22f);
            visual.localScale = Vector3.one * (1f + Mathf.Sin(decorrido * 18f) * 0.08f);
            yield return null;
        }
        if (visual != null) visual.localRotation = Quaternion.identity;
        estaTonta = false;
    }

    public void AtivarEscudo(float duracao)
    {
        GameObject escudo = new GameObject("Escudo Visual");
        escudo.transform.SetParent(transform, false);
        escudo.transform.localScale = new Vector3(1.8f, 1.8f, 1f);
        SpriteRenderer sr = escudo.AddComponent<SpriteRenderer>();
        sr.sprite = SpriteFactory.PixelArredondado;
        sr.color = new Color(0.25f, 0.85f, 1f, 0.28f);
        Destroy(escudo, duracao);
    }

    private void CriarPoeira()
    {
        GameObject objeto = new GameObject("Poeira da Cobra");
        objeto.transform.SetParent(transform, false);
        objeto.transform.localPosition = new Vector3(0f, -0.75f, 0.2f);
        poeira = objeto.AddComponent<ParticleSystem>();
        var principal = poeira.main;
        principal.startColor = new Color(0.75f, 0.67f, 0.5f, 0.5f);
        principal.startLifetime = 0.55f;
        principal.startSpeed = 0.35f;
        principal.startSize = 0.18f;
        principal.maxParticles = 25;
        var emissao = poeira.emission;
        emissao.rateOverTime = 8f;
        var forma = poeira.shape;
        forma.shapeType = ParticleSystemShapeType.Circle;
        forma.radius = 0.35f;
        poeira.Play();
    }
}
