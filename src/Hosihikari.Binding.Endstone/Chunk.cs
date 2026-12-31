using InteropChunk = global::Hosihikari.Binding.Endstone.Interop.endstone.Chunk;

namespace Hosihikari.Binding.Endstone;

/// <summary>A chunk of blocks.</summary>
/// <remarks>
/// A borrowed view: the carrier owns the chunk. Disposing the wrapper only invalidates it and
/// leaves the native chunk untouched. The <see cref="Dimension"/> remains the Interop wrapper.
/// </remarks>
public sealed class Chunk : IInteropBridge<InteropChunk>
{
    private InteropChunk? _interop;

    private Chunk(InteropChunk interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static Chunk From(InteropChunk interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new Chunk(interop);
    }

    /// <inheritdoc/>
    public InteropChunk Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(Chunk));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The chunk's x coordinate.</summary>
    public int X => Interop.getX();

    /// <summary>The chunk's z coordinate.</summary>
    public int Z => Interop.getZ();

    /// <summary>The dimension containing the chunk.</summary>
    /// <remarks>Borrowed from the native chunk; the <c>Dimension</c> remains the Interop wrapper.</remarks>
    public Dimension? Dimension => Interop.getDimension();

    /// <summary>Invalidates this instance. The native chunk is untouched.</summary>
    public void Dispose() => _interop = null;
}
