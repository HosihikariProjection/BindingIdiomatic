namespace Hosihikari.Binding.Endstone;

/// <summary>Reads and writes the text and decoration on both faces of a sign block.</summary>
/// <remarks>
/// <para>
/// The block is resolved by dimension name and block coordinates. Reads copy both text faces and
/// the sign's decoration out without changing it; writes replace all four lines of both faces
/// (and optionally the decoration) in one call.
/// </para>
/// <para>
/// Call these methods on the server thread. World names are <c>Overworld</c>, <c>Nether</c> and
/// <c>TheEnd</c>, matched case-insensitively.
/// </para>
/// </remarks>
public static class Signs
{
    private static readonly object Gate = new();
    private static ISignBridge? s_bridge;

    internal static ISignBridge? BridgeOverride { get; set; }

    /// <summary>Reads both text faces of the sign at the given block.</summary>
    /// <returns>
    /// The sign's front and back lines, or <see langword="null"/> when the block is not a sign or
    /// has no sign block entity.
    /// </returns>
    /// <exception cref="ArgumentNullException">The world is null.</exception>
    /// <exception cref="ArgumentException">
    /// The world is empty, the world is unknown, or the block position is not valid.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Called off the server thread, or the native read failed.
    /// </exception>
    public static SignText? TryRead(string world, int x, int y, int z)
    {
        ArgumentNullException.ThrowIfNull(world);
        if (string.IsNullOrWhiteSpace(world))
        {
            throw new ArgumentException("The world name cannot be empty.", nameof(world));
        }

        var bridge = BridgeOverride ?? ResolveBridge();
        var status = bridge.Read(world, x, y, z, out var frontLines, out var backLines, out var decoration);
        return status switch
        {
            SignStatus.Ok => new SignText(frontLines, backLines, decoration),
            SignStatus.NotSign => null,
            _ => throw Failure(status, world, bridge.LastError(), "read"),
        };
    }

    /// <summary>Replaces both text faces of the sign at the given block.</summary>
    /// <param name="world">The dimension name.</param>
    /// <param name="x">The block x coordinate.</param>
    /// <param name="y">The block y coordinate.</param>
    /// <param name="z">The block z coordinate.</param>
    /// <param name="frontLines">Exactly four lines for the front face; empty strings clear rows.</param>
    /// <param name="backLines">Exactly four lines for the back face; empty strings clear rows.</param>
    /// <returns>
    /// <see langword="true"/> when both faces were written; <see langword="false"/> when the block
    /// is not a sign or has no sign block entity.
    /// </returns>
    /// <exception cref="ArgumentNullException">The world or a line list is null.</exception>
    /// <exception cref="ArgumentException">
    /// The world is empty, the world is unknown, the block position is not valid, either list does
    /// not contain exactly four non-null lines without line breaks or NUL characters, or the text
    /// is too large for the sign block entity.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Called off the server thread, or the native write failed.
    /// </exception>
    public static bool TryWrite(
        string world,
        int x,
        int y,
        int z,
        IReadOnlyList<string> frontLines,
        IReadOnlyList<string> backLines
    )
    {
        ArgumentNullException.ThrowIfNull(world);
        if (string.IsNullOrWhiteSpace(world))
        {
            throw new ArgumentException("The world name cannot be empty.", nameof(world));
        }

        var front = ValidateLines(frontLines, nameof(frontLines));
        var back = ValidateLines(backLines, nameof(backLines));
        var bridge = BridgeOverride ?? ResolveBridge();
        var status = bridge.Write(world, x, y, z, front, back, decoration: null);
        return status switch
        {
            SignStatus.Ok => true,
            SignStatus.NotSign => false,
            _ => throw Failure(status, world, bridge.LastError(), "write"),
        };
    }

    /// <summary>
    /// Replaces both text faces and the decoration of the sign at the given block in one call.
    /// </summary>
    /// <param name="world">The dimension name.</param>
    /// <param name="x">The block x coordinate.</param>
    /// <param name="y">The block y coordinate.</param>
    /// <param name="z">The block z coordinate.</param>
    /// <param name="frontLines">Exactly four lines for the front face; empty strings clear rows.</param>
    /// <param name="backLines">Exactly four lines for the back face; empty strings clear rows.</param>
    /// <param name="decoration">The text colors, glow flags and waxed state for both faces.</param>
    /// <returns>
    /// <see langword="true"/> when both faces and the decoration were written;
    /// <see langword="false"/> when the block is not a sign or has no sign block entity.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    /// The world, a line list or the decoration is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The world is empty, the world is unknown, the block position is not valid, either list does
    /// not contain exactly four non-null lines without line breaks or NUL characters, or the text
    /// is too large for the sign block entity.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Called off the server thread, or the native write failed.
    /// </exception>
    public static bool TryWrite(
        string world,
        int x,
        int y,
        int z,
        IReadOnlyList<string> frontLines,
        IReadOnlyList<string> backLines,
        SignDecoration decoration
    )
    {
        ArgumentNullException.ThrowIfNull(world);
        if (string.IsNullOrWhiteSpace(world))
        {
            throw new ArgumentException("The world name cannot be empty.", nameof(world));
        }

        ArgumentNullException.ThrowIfNull(decoration);
        var front = ValidateLines(frontLines, nameof(frontLines));
        var back = ValidateLines(backLines, nameof(backLines));
        var bridge = BridgeOverride ?? ResolveBridge();
        var status = bridge.Write(world, x, y, z, front, back, decoration);
        return status switch
        {
            SignStatus.Ok => true,
            SignStatus.NotSign => false,
            _ => throw Failure(status, world, bridge.LastError(), "write"),
        };
    }

    private static string[] ValidateLines(IReadOnlyList<string> lines, string parameterName)
    {
        ArgumentNullException.ThrowIfNull(lines, parameterName);
        if (lines.Count != SignText.LineCount)
        {
            throw new ArgumentException("A sign has exactly four text lines.", parameterName);
        }

        var copy = new string[SignText.LineCount];
        for (var index = 0; index < copy.Length; index++)
        {
            var line =
                lines[index]
                ?? throw new ArgumentException("Sign lines cannot be null.", parameterName);
            if (line.Contains('\n') || line.Contains('\0'))
            {
                throw new ArgumentException(
                    "Sign lines cannot contain line breaks or NUL characters.",
                    parameterName
                );
            }

            copy[index] = line;
        }

        return copy;
    }

    private static ISignBridge ResolveBridge()
    {
        lock (Gate)
        {
            return s_bridge ??= new EndstoneSignBridge(EndstoneSignBridge.DefaultPath);
        }
    }

    private static Exception Failure(
        SignStatus status,
        string world,
        string? detail,
        string operation
    )
    {
        var suffix = string.IsNullOrEmpty(detail) ? string.Empty : $" {detail}";
        return status switch
        {
            SignStatus.InvalidArgument => new ArgumentException(
                $"The world or block position is not valid.{suffix}"
            ),
            SignStatus.UnknownWorld => new ArgumentException(
                $"Unknown world '{world}'. Expected Overworld, Nether, or TheEnd.{suffix}",
                nameof(world)
            ),
            SignStatus.WrongThread => new InvalidOperationException(
                $"Signs can only be {operation} on the server thread.{suffix}"
            ),
            SignStatus.InternalError => new InvalidOperationException(
                $"The sign {operation} failed.{suffix}"
            ),
            _ => new InvalidOperationException(
                $"The sign {operation} returned status {(int)status}.{suffix}"
            ),
        };
    }
}
