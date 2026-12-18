namespace PixelPointer.Core.LiveZoom;

/// <summary>
/// Geometria da lupa circular do Ctrl+1 (estilo Presentify): um círculo centrado no cursor mostra a região sob ele
/// ampliada, mantendo o ponto sob o cursor no centro da lupa.
/// </summary>
public static class MagnifierLens
{
    public const float MinLevel = 1.25f;
    public const float MaxLevel = 16f;
    public const float MinRadius = 48f;
    public const float SizeStep = 1.15f;
    public const float LevelStep = 1.25f;

    /// <summary>Raio inicial: um sexto do menor lado da janela, sem passar dos limites.</summary>
    public static float DefaultRadius(int width, int height) => ClampRadius(Math.Min(width, height) / 6f, width, height);

    /// <summary>O diâmetro nunca passa do menor lado da janela.</summary>
    public static float ClampRadius(float radius, int width, int height)
    {
        var max = Math.Max(MinRadius, Math.Min(width, height) / 2f);
        return Math.Clamp(radius, MinRadius, max);
    }

    public static float StepRadius(float radius, int direction, int width, int height) =>
        ClampRadius(direction > 0 ? radius * SizeStep : radius / SizeStep, width, height);

    public static float ClampLevel(float level) => Math.Clamp(level, MinLevel, MaxLevel);

    public static float StepLevel(float level, int direction) =>
        ClampLevel(direction > 0 ? level * LevelStep : level / LevelStep);

    /// <summary>
    /// Região da imagem (coordenadas de origem) que a lupa desenha sobre a janela inteira, antes do recorte circular.
    /// <paramref name="viewLeft"/>/<paramref name="viewTop"/>/<paramref name="viewScale"/> descrevem a vista atual
    /// (pixels de janela por pixel de imagem); o ponto da imagem sob (<paramref name="cursorX"/>, <paramref name="cursorY"/>)
    /// continua sob o cursor, agora ampliado <paramref name="level"/> vezes.
    /// </summary>
    public static (float Left, float Top, float Width, float Height) SourceView(float cursorX, float cursorY,
        float viewLeft, float viewTop, float viewScale, float level, int width, int height)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(width);
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(height);
        if (!(viewScale > 0))
        {
            throw new ArgumentOutOfRangeException(nameof(viewScale), "A escala da vista deve ser positiva.");
        }

        var scale = viewScale * ClampLevel(level);
        var imageX = viewLeft + (cursorX / viewScale);
        var imageY = viewTop + (cursorY / viewScale);
        return (imageX - (cursorX / scale), imageY - (cursorY / scale), width / scale, height / scale);
    }
}
