using UnityEngine;

public enum TipoRato
{
    Cinza,
    Dourado,
    Rapido
}

public static class VarianteRato
{
    public static void Obter(TipoRato tipo, out Color cor, out int valor, out float escala)
    {
        cor = new Color(0.48f, 0.5f, 0.52f);
        valor = 1;
        escala = 1f;
        if (tipo == TipoRato.Dourado)
        {
            cor = new Color(1f, 0.72f, 0.12f);
            valor = 3;
            escala = 1.15f;
        }
        else if (tipo == TipoRato.Rapido)
        {
            cor = new Color(0.35f, 0.72f, 0.9f);
            valor = 2;
            escala = 0.8f;
        }
    }
}
