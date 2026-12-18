using InteropPlayerPickupItemEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerPickupItemEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player is about to pick up an item.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. Cancelling
/// asks the carrier not to pick the item up.
/// </remarks>
public sealed class PlayerPickupItemEvent : IInteropBridge<InteropPlayerPickupItemEvent>
{
    private InteropPlayerPickupItemEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerPickupItemEvent(InteropPlayerPickupItemEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerPickupItemEvent From(
        InteropPlayerPickupItemEvent interop,
        BindingScope scope
    )
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerPickupItemEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerPickupItemEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerPickupItemEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player picking the item up.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The item stack behind the picked-up item entity.</summary>
    /// <remarks>The native getter copies the stack; the returned wrapper owns its copy.</remarks>
    public OwnedItemStack? Item =>
        Interop.getItem()?.getItemStack() is { } item ? OwnedItemStack.Adopt(item) : null;

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to pick the item up.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
