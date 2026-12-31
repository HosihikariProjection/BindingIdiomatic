using InteropChunkUnloadEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ChunkUnloadEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A chunk was unloaded.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Chunk"/> it exposes is borrowed from the event as well. The native event is not
/// cancellable.
/// </remarks>
public sealed class ChunkUnloadEvent : IInteropBridge<InteropChunkUnloadEvent>
{
    private InteropChunkUnloadEvent? _interop;

    private ChunkUnloadEvent(InteropChunkUnloadEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ChunkUnloadEvent From(InteropChunkUnloadEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ChunkUnloadEvent(interop);
    }

    /// <inheritdoc/>
    public InteropChunkUnloadEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ChunkUnloadEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The chunk that was unloaded.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native chunk.</remarks>
    public Chunk? Chunk =>
        Interop.AsChunkEvent()?.getChunk() is { } chunk ? Chunk.From(chunk) : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
