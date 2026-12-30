using InteropBlockExplodeEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.BlockExplodeEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A block is exploding.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Block"/> it exposes is borrowed from the event as well. Cancelling asks the carrier
/// not to run the explosion.
/// </remarks>
public sealed class BlockExplodeEvent : IInteropBridge<InteropBlockExplodeEvent>
{
    private InteropBlockExplodeEvent? _interop;

    private BlockExplodeEvent(InteropBlockExplodeEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static BlockExplodeEvent From(InteropBlockExplodeEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new BlockExplodeEvent(interop);
    }

    /// <inheritdoc/>
    public InteropBlockExplodeEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(BlockExplodeEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The exploding block.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? Block =>
        Interop.AsBlockEvent()?.getBlock() is { } block ? Block.From(block) : null;

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to run the explosion.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
