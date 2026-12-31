using InteropLeavesDecayEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.LeavesDecayEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>Leaves are about to decay naturally.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Block"/> it exposes is borrowed from the event as well. Cancelling keeps the leaves
/// block and asks the carrier not to spawn its drops.
/// </remarks>
public sealed class LeavesDecayEvent : IInteropBridge<InteropLeavesDecayEvent>
{
    private InteropLeavesDecayEvent? _interop;

    private LeavesDecayEvent(InteropLeavesDecayEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static LeavesDecayEvent From(InteropLeavesDecayEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new LeavesDecayEvent(interop);
    }

    /// <inheritdoc/>
    public InteropLeavesDecayEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(LeavesDecayEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The decaying leaves block.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? Block =>
        Interop.AsBlockEvent()?.getBlock() is { } block ? Block.From(block) : null;

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier to keep the leaves block.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
