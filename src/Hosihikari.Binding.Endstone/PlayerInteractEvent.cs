using System.Numerics;
using InteropPlayerInteractEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerInteractEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player interacted with a block or the air.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Block"/> it exposes, when present, is borrowed from the event as well; the
/// <see cref="Item"/> snapshot is an owned copy. Cancelling asks the carrier not to perform the
/// interaction.
/// </remarks>
public sealed class PlayerInteractEvent : IInteropBridge<InteropPlayerInteractEvent>
{
    private InteropPlayerInteractEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerInteractEvent(InteropPlayerInteractEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerInteractEvent From(InteropPlayerInteractEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerInteractEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerInteractEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerInteractEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player performing the interaction.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>Which click triggered the interaction.</summary>
    public PlayerInteractAction Action => (PlayerInteractAction)Interop.getAction();

    /// <summary>Whether the interaction involved a block.</summary>
    public bool HasBlock => Interop.hasBlock();

    /// <summary>The clicked block, or <see langword="null"/> for an air interaction.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native block.</remarks>
    public Block? Block => Interop.getBlock() is { } block ? Block.From(block) : null;

    /// <summary>The face of the clicked block.</summary>
    public int BlockFace => Interop.getBlockFace();

    /// <summary>
    /// The clicked position on the block, relative to the block corner (each component between 0
    /// and 1), or <see langword="null"/> outside right-click-block interactions.
    /// </summary>
    /// <remarks>The carrier allocates the native vector; it is released when this property is read.</remarks>
    public Vector3? ClickedPosition
    {
        get
        {
            using var position = Interop.getClickedPosition();
            return position is null
                ? null
                : new Vector3(position.getX(), position.getY(), position.getZ());
        }
    }

    /// <summary>Whether the player held an item.</summary>
    public bool HasItem => Interop.hasItem();

    /// <summary>The item stack the player held, or <see langword="null"/> when the event carries none.</summary>
    /// <remarks>The native getter returns a copy; the returned wrapper owns it and the caller disposes it.</remarks>
    public OwnedItemStack? Item =>
        Interop.getItem() is { } item ? OwnedItemStack.Adopt(item) : null;

    /// <summary>
    /// The held item's identifier, for example <c>minecraft:stone</c>; empty when the event carries
    /// no item.
    /// </summary>
    /// <remarks>The native copy is released after the identifier is read.</remarks>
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

    /// <summary>Asks the carrier not to perform the interaction.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
