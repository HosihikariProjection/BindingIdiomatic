using InteropPlayerInteractActorEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerInteractActorEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player interacted with an actor, for example right-clicked an entity.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Player"/> and <see cref="Actor"/> it exposes are borrowed from the event as well.
/// Cancelling asks the carrier not to perform the interaction.
/// </remarks>
public sealed class PlayerInteractActorEvent : IInteropBridge<InteropPlayerInteractActorEvent>
{
    private InteropPlayerInteractActorEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerInteractActorEvent(
        InteropPlayerInteractActorEvent interop,
        BindingScope scope
    )
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerInteractActorEvent From(
        InteropPlayerInteractActorEvent interop,
        BindingScope scope
    )
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerInteractActorEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerInteractActorEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerInteractActorEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player performing the interaction.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The actor that was interacted with.</summary>
    /// <remarks>Borrowed from the event; the same native target can also be wrapped as a player.</remarks>
    public Actor? Actor => Interop.getActor() is { } actor ? Actor.From(actor) : null;

    /// <summary>The item in the interacting player's main hand, when there is one.</summary>
    /// <remarks>
    /// The carrier hands this out as a copy; the caller owns it and must dispose it.
    /// </remarks>
    public OwnedItemStack? Item =>
        Interop.AsPlayerEvent()?.getPlayer()?.getInventory()?.getItemInMainHand() is { } item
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

    /// <summary>Asks the carrier not to perform the interaction.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
