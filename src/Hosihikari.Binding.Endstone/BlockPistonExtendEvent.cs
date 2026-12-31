using InteropBlockPistonExtendEvent =
    global::Hosihikari.Binding.Endstone.Interop.endstone.BlockPistonExtendEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A piston is about to extend.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Block"/> it exposes is borrowed from the event as well. Cancelling asks the carrier
/// to skip this extension.
/// </remarks>
public sealed class BlockPistonExtendEvent : IInteropBridge<InteropBlockPistonExtendEvent>
{
    private InteropBlockPistonExtendEvent? _interop;

    private BlockPistonExtendEvent(InteropBlockPistonExtendEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static BlockPistonExtendEvent From(
        InteropBlockPistonExtendEvent interop,
        BindingScope scope
    )
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new BlockPistonExtendEvent(interop);
    }

    /// <inheritdoc/>
    public InteropBlockPistonExtendEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(BlockPistonExtendEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The piston block.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? Block =>
        Interop.AsBlockEvent()?.getBlock() is { } block ? Block.From(block) : null;

    /// <summary>The extension direction as an Endstone <c>BlockFace</c> value, or -1 when absent.</summary>
    public int Direction => Interop.AsBlockPistonEvent()?.getDirection() ?? -1;

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier to skip this extension.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
