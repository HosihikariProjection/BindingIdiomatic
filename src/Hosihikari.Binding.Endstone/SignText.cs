using System.Collections.ObjectModel;

namespace Hosihikari.Binding.Endstone;

/// <summary>The text and decoration on both faces of a sign block.</summary>
/// <remarks>
/// Each face carries exactly four lines in row order; blank rows are empty strings. Both lists
/// are read-only snapshots copied at construction; the decoration snapshot is immutable.
/// </remarks>
public sealed class SignText
{
    internal const int LineCount = 4;

    internal SignText(
        IReadOnlyList<string> frontLines,
        IReadOnlyList<string> backLines,
        SignDecoration? decoration = null
    )
    {
        FrontLines = CopyLines(frontLines, nameof(frontLines));
        BackLines = CopyLines(backLines, nameof(backLines));
        Decoration = decoration ?? SignDecoration.Default;
    }

    /// <summary>The front face's lines in row order, exactly four entries.</summary>
    public IReadOnlyList<string> FrontLines { get; }

    /// <summary>The back face's lines in row order, exactly four entries.</summary>
    public IReadOnlyList<string> BackLines { get; }

    /// <summary>The decoration on both faces of the sign.</summary>
    public SignDecoration Decoration { get; }

    /// <summary>The front text color as a 24-bit RGB value.</summary>
    public int FrontColor => Decoration.FrontColor;

    /// <summary>The back text color as a 24-bit RGB value.</summary>
    public int BackColor => Decoration.BackColor;

    /// <summary>Whether the front text glows.</summary>
    public bool FrontGlowing => Decoration.FrontGlowing;

    /// <summary>Whether the back text glows.</summary>
    public bool BackGlowing => Decoration.BackGlowing;

    /// <summary>Whether the sign is waxed.</summary>
    public bool Waxed => Decoration.Waxed;

    private static IReadOnlyList<string> CopyLines(
        IReadOnlyList<string> lines,
        string parameterName
    )
    {
        ArgumentNullException.ThrowIfNull(lines, parameterName);
        if (lines.Count != LineCount)
        {
            throw new ArgumentException("A sign has exactly four text lines.", parameterName);
        }

        var copy = new string[LineCount];
        for (var index = 0; index < copy.Length; index++)
        {
            copy[index] =
                lines[index]
                ?? throw new ArgumentException("Sign lines cannot be null.", parameterName);
        }

        return new ReadOnlyCollection<string>(copy);
    }
}
