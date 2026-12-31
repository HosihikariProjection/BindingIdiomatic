using InteropChunkLoadEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ChunkLoadEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A chunk was loaded.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Chunk"/> it exposes is borrowed from the event as well. The native event is not
/// cancellable.
/// </remarks>
public sealed class ChunkLoadEvent : IInteropBridge<InteropChunkLoadEvent>
{
    private InteropChunkLoadEvent? _interop;

    private ChunkLoadEvent(InteropChunkLoadEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ChunkLoadEvent From(InteropChunkLoadEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ChunkLoadEvent(interop);
    }

    /// <inheritdoc/>
    public InteropChunkLoadEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ChunkLoadEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The chunk that was loaded.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native chunk.</remarks>
    public Chunk? Chunk =>
        Interop.AsChunkEvent()?.getChunk() is { } chunk ? Chunk.From(chunk) : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
