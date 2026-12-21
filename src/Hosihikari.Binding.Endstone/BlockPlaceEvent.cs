using InteropBlockPlaceEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.BlockPlaceEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player is placing a block.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// blocks and state it exposes are borrowed from the event as well.
/// </remarks>
public sealed class BlockPlaceEvent : IInteropBridge<InteropBlockPlaceEvent>
{
    private InteropBlockPlaceEvent? _interop;
    private readonly BindingScope _scope;

    private BlockPlaceEvent(InteropBlockPlaceEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static BlockPlaceEvent From(InteropBlockPlaceEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new BlockPlaceEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropBlockPlaceEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(BlockPlaceEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player placing the block.</summary>
    public Player? Player =>
        Interop.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The state of the block being placed.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native state.</remarks>
    public BlockState? BlockPlacedState =>
        Interop.getBlockPlacedState() is { } placed ? BlockState.From(placed) : null;

    /// <summary>The block being replaced.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? BlockReplaced =>
        Interop.getBlockReplaced() is { } replaced ? Block.From(replaced) : null;

    /// <summary>The block the new block is placed against.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? BlockAgainst =>
        Interop.getBlockAgainst() is { } against ? Block.From(against) : null;

    /// <summary>The item in the placing player's main hand, when there is one.</summary>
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

    /// <summary>Asks the carrier not to place the block.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
