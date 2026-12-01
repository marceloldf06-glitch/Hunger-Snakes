using UnityEngine;

public static class SpriteFactory
{
    private static Sprite quadrado;
    private static Sprite pixelArredondado;

    public static Sprite Quadrado
    {
        get
        {
            if (quadrado == null) quadrado = CriarSprite("Pixel Art Quadrado 16x16", false);
            return quadrado;
        }
    }

    public static Sprite PixelArredondado
    {
        get
        {
            if (pixelArredondado == null) pixelArredondado = CriarSprite("Pixel Art Arredondado 16x16", true);
            return pixelArredondado;
        }
    }

    private static Sprite CriarSprite(string nome, bool cantosRecortados)
    {
        const int tamanhoPixelArt = 16;
        var textura = new Texture2D(tamanhoPixelArt, tamanhoPixelArt, TextureFormat.RGBA32, false);
        textura.name = nome;
        textura.filterMode = FilterMode.Point;
        textura.wrapMode = TextureWrapMode.Clamp;
        textura.anisoLevel = 0;
        textura.hideFlags = HideFlags.DontSave;

        for (int y = 0; y < tamanhoPixelArt; y++)
        {
            for (int x = 0; x < tamanhoPixelArt; x++)
            {
                bool canto = cantosRecortados &&
                    ((x < 2 && y < 2) || (x < 2 && y > 13) || (x > 13 && y < 2) || (x > 13 && y > 13));
                if (canto)
                {
                    textura.SetPixel(x, y, Color.clear);
                    continue;
                }

                bool borda = x == 0 || y == 0 || x == tamanhoPixelArt - 1 || y == tamanhoPixelArt - 1;
                textura.SetPixel(x, y, borda ? new Color(0.42f, 0.42f, 0.42f, 1f) : Color.white);
            }
        }

        textura.Apply(false, true);
        Sprite sprite = Sprite.Create(
            textura,
            new Rect(0, 0, tamanhoPixelArt, tamanhoPixelArt),
            new Vector2(0.5f, 0.5f),
            tamanhoPixelArt,
            0,
            SpriteMeshType.FullRect);
        sprite.name = nome;
        sprite.texture.filterMode = FilterMode.Point;
        return sprite;
    }
}
