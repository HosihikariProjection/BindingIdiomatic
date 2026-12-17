using InteropBlockEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.BlockEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A block-related event being dispatched to a handler.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Block"/> it exposes is borrowed from the event as well.
/// </remarks>
public sealed class BlockEvent : IInteropBridge<InteropBlockEvent>
{
    private InteropBlockEvent? _interop;
    private readonly BindingScope _scope;

    private BlockEvent(InteropBlockEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static BlockEvent From(InteropBlockEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new BlockEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropBlockEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(BlockEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The block involved in the event.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? Block => Interop.getBlock() is { } block ? Block.From(block) : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
