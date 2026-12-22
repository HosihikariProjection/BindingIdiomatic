namespace Hosihikari.Binding.Endstone;

/// <summary>Reads the text on both faces of a sign block.</summary>
/// <remarks>
/// <para>
/// The block is resolved by dimension name and block coordinates, and both text faces of its
/// sign block entity are copied out without changing it.
/// </para>
/// <para>
/// Call this method on the server thread. World names are <c>Overworld</c>, <c>Nether</c> and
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
        var status = bridge.Read(world, x, y, z, out var frontLines, out var backLines);
        return status switch
        {
            SignStatus.Ok => new SignText(frontLines, backLines),
            SignStatus.NotSign => null,
            _ => throw Failure(status, world, bridge.LastError()),
        };
    }

    private static ISignBridge ResolveBridge()
    {
        lock (Gate)
        {
            return s_bridge ??= new EndstoneSignBridge(EndstoneSignBridge.DefaultPath);
        }
    }

    private static Exception Failure(SignStatus status, string world, string? detail)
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
                $"Signs can only be read on the server thread.{suffix}"
            ),
            SignStatus.InternalError => new InvalidOperationException(
                $"The sign read failed.{suffix}"
            ),
            _ => new InvalidOperationException(
                $"The sign read returned status {(int)status}.{suffix}"
            ),
        };
    }
}
