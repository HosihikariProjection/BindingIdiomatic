using InteropPlayerDropItemEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerDropItemEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player is about to drop an item.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The item
/// stack it exposes is borrowed from the event as well. Cancelling asks the carrier not to drop
/// the item.
/// </remarks>
public sealed class PlayerDropItemEvent : IInteropBridge<InteropPlayerDropItemEvent>
{
    private InteropPlayerDropItemEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerDropItemEvent(InteropPlayerDropItemEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerDropItemEvent From(InteropPlayerDropItemEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerDropItemEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerDropItemEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerDropItemEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player dropping the item.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The item stack being dropped.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native stack.</remarks>
    public ItemStack? Item => Interop.getItem() is { } item ? ItemStack.From(item) : null;

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to drop the item.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
