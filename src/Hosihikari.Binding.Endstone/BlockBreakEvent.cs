using InteropBlockBreakEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.BlockBreakEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player is breaking a block.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Block"/> it exposes is borrowed from the event as well.
/// </remarks>
public sealed class BlockBreakEvent : IInteropBridge<InteropBlockBreakEvent>
{
    private InteropBlockBreakEvent? _interop;
    private readonly BindingScope _scope;

    private BlockBreakEvent(InteropBlockBreakEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static BlockBreakEvent From(InteropBlockBreakEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new BlockBreakEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropBlockBreakEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(BlockBreakEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player breaking the block.</summary>
    public Player? Player =>
        Interop.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The block being broken.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? Block =>
        Interop.AsBlockEvent()?.getBlock() is { } block ? Block.From(block) : null;

    /// <summary>The item in the breaking player's main hand, when there is one.</summary>
    /// <remarks>
    /// The carrier hands this out as a copy; the caller owns it and must dispose it.
    /// </remarks>
    public OwnedItemStack? Item =>
        Interop.getPlayer()?.getInventory()?.getItemInMainHand() is { } item
            ? OwnedItemStack.Adopt(item)
            : null;

    /// <summary>The main-hand item's identifier, or an empty string when the hand is empty.</summary>
    /// <remarks>The item copy is released after the identifier is read.</remarks>
    public string ItemType
    {
        get
        {
            using var item = Item;
            return item?.TypeId ?? string.Empty;
        }
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to break the block.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
