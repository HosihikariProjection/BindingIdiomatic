namespace Hosihikari.Binding.Endstone;

/// <summary>The decoration carried by both faces of a sign block.</summary>
/// <remarks>
/// Colors are 24-bit RGB values (<c>0xRRGGBB</c>); black, the default, is <c>0</c>. Alpha is not
/// carried. The instance is immutable.
/// </remarks>
public sealed class SignDecoration
{
    /// <summary>The default decoration: black text on both faces, no glow, not waxed.</summary>
    public static SignDecoration Default { get; } = new();

    /// <summary>The highest valid 24-bit RGB color value.</summary>
    public const int MaxColor = 0xFFFFFF;

    /// <summary>Creates a sign decoration snapshot.</summary>
    /// <param name="frontColor">The front text color, 0x000000 through 0xFFFFFF.</param>
    /// <param name="backColor">The back text color, 0x000000 through 0xFFFFFF.</param>
    /// <param name="frontGlowing">Whether the front text glows.</param>
    /// <param name="backGlowing">Whether the back text glows.</param>
    /// <param name="waxed">Whether the sign is waxed.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// A color is outside 0x000000 through 0xFFFFFF.
    /// </exception>
    public SignDecoration(
        int frontColor = 0,
        int backColor = 0,
        bool frontGlowing = false,
        bool backGlowing = false,
        bool waxed = false
    )
    {
        if ((uint)frontColor > MaxColor)
        {
            throw new ArgumentOutOfRangeException(
                nameof(frontColor),
                frontColor,
                "A sign color must be a 24-bit RGB value."
            );
        }

        if ((uint)backColor > MaxColor)
        {
            throw new ArgumentOutOfRangeException(
                nameof(backColor),
                backColor,
                "A sign color must be a 24-bit RGB value."
            );
        }

        FrontColor = frontColor;
        BackColor = backColor;
        FrontGlowing = frontGlowing;
        BackGlowing = backGlowing;
        Waxed = waxed;
    }

    /// <summary>The front text color as a 24-bit RGB value.</summary>
    public int FrontColor { get; }

    /// <summary>The back text color as a 24-bit RGB value.</summary>
    public int BackColor { get; }

    /// <summary>Whether the front text glows.</summary>
    public bool FrontGlowing { get; }

    /// <summary>Whether the back text glows.</summary>
    public bool BackGlowing { get; }

    /// <summary>Whether the sign is waxed.</summary>
    public bool Waxed { get; }
}
