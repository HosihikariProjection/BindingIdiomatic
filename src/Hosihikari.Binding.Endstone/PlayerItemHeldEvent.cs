using InteropPlayerItemHeldEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerItemHeldEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player changed the held hotbar slot.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player it exposes is borrowed from the event as well. Cancelling asks the carrier to restore
/// the previous slot.
/// </remarks>
public sealed class PlayerItemHeldEvent : IInteropBridge<InteropPlayerItemHeldEvent>
{
    private InteropPlayerItemHeldEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerItemHeldEvent(InteropPlayerItemHeldEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerItemHeldEvent From(
        InteropPlayerItemHeldEvent interop,
        BindingScope scope
    )
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerItemHeldEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerItemHeldEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerItemHeldEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player changing the held slot.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The previously selected hotbar slot index.</summary>
    public int PreviousSlot => Interop.getPreviousSlot();

    /// <summary>The newly selected hotbar slot index.</summary>
    public int NewSlot => Interop.getNewSlot();

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier to keep the previous held slot.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
