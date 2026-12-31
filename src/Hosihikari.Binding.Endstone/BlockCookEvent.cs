using InteropBlockCookEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.BlockCookEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A campfire finished cooking an item.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Block"/>, <see cref="Source"/> and <see cref="Result"/> it exposes are borrowed from
/// the event as well. Cancelling asks the carrier not to spawn the result and leaves the source
/// item cooking.
/// </remarks>
public sealed class BlockCookEvent : IInteropBridge<InteropBlockCookEvent>
{
    private InteropBlockCookEvent? _interop;

    private BlockCookEvent(InteropBlockCookEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static BlockCookEvent From(InteropBlockCookEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new BlockCookEvent(interop);
    }

    /// <inheritdoc/>
    public InteropBlockCookEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(BlockCookEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The campfire block.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? Block =>
        Interop.AsBlockEvent()?.getBlock() is { } block ? Block.From(block) : null;

    /// <summary>The source item stack being cooked.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native stack.</remarks>
    public ItemStack? Source =>
        Interop.getSource() is { } source ? ItemStack.From(source) : null;

    /// <summary>The result item stack produced by the cook.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native stack.</remarks>
    public ItemStack? Result =>
        Interop.getResult() is { } result ? ItemStack.From(result) : null;

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to spawn the result.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
