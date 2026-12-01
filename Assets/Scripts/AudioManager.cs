using UnityEngine;

/// <summary>Gera efeitos sonoros simples em runtime, sem arquivos externos.</summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instancia { get; private set; }

    private AudioSource fonte;
    private AudioClip somRato;
    private AudioClip somPowerUp;
    private AudioClip somColisao;
    private AudioClip somMenu;
    private AudioClip somRecorde;

    void Awake()
    {
        if (Instancia != null) { Destroy(gameObject); return; }
        Instancia = this;
        fonte = gameObject.AddComponent<AudioSource>();
        fonte.playOnAwake = false;
        fonte.volume = 0.22f;
        somRato = CriarSom("Rato", new[] { 660f, 880f }, 0.12f);
        somPowerUp = CriarSom("PowerUp", new[] { 440f, 660f, 880f, 1100f }, 0.2f);
        somColisao = CriarSom("Colisao", new[] { 160f, 110f, 70f }, 0.28f);
        somMenu = CriarSom("Menu", new[] { 330f, 495f }, 0.18f);
        somRecorde = CriarSom("Recorde", new[] { 523f, 659f, 784f, 1047f }, 0.3f);
    }

    public void TocarRato() { Tocar(somRato); }
    public void TocarPowerUp() { Tocar(somPowerUp); }
    public void TocarColisao() { Tocar(somColisao); }
    public void TocarMenu() { Tocar(somMenu); }
    public void TocarRecorde() { Tocar(somRecorde); }

    private void Tocar(AudioClip som)
    {
        if (fonte != null && som != null) fonte.PlayOneShot(som);
    }

    private AudioClip CriarSom(string nome, float[] frequencias, float duracao)
    {
        int taxa = 44100;
        int amostras = Mathf.CeilToInt(taxa * duracao);
        AudioClip clip = AudioClip.Create(nome, amostras, 1, taxa, false);
        float[] dados = new float[amostras];
        for (int i = 0; i < amostras; i++)
        {
            float t = (float)i / taxa;
            int indice = Mathf.Min(frequencias.Length - 1, Mathf.FloorToInt(t / duracao * frequencias.Length));
            float envelope = Mathf.Exp(-t * 7f);
            dados[i] = Mathf.Sin(2f * Mathf.PI * frequencias[indice] * t) * envelope * 0.55f;
        }
        clip.SetData(dados, 0);
        return clip;
    }
}
