using InteropPlayerItemConsumeEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerItemConsumeEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player finished consuming an item.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player and item it exposes are borrowed from the event as well. Cancelling asks the carrier
/// not to apply the item's effect and not to remove it from the inventory.
/// </remarks>
public sealed class PlayerItemConsumeEvent : IInteropBridge<InteropPlayerItemConsumeEvent>
{
    private InteropPlayerItemConsumeEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerItemConsumeEvent(InteropPlayerItemConsumeEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerItemConsumeEvent From(
        InteropPlayerItemConsumeEvent interop,
        BindingScope scope
    )
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerItemConsumeEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerItemConsumeEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerItemConsumeEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player consuming the item.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The consumed item stack.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native stack.</remarks>
    public ItemStack? Item => Interop.getItem() is { } item ? ItemStack.From(item) : null;

    /// <summary>The hand used to consume the item.</summary>
    public PlayerHand Hand => (PlayerHand)Interop.getHand();

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to apply the item's effect or remove it.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
