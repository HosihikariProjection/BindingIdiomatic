using InteropPlayerKickEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerKickEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player is being kicked from the server.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player it exposes is borrowed from the event as well. Cancelling asks the carrier not to kick
/// the player; the reason may be rewritten before the kick proceeds.
/// </remarks>
public sealed class PlayerKickEvent : IInteropBridge<InteropPlayerKickEvent>
{
    private InteropPlayerKickEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerKickEvent(InteropPlayerKickEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerKickEvent From(InteropPlayerKickEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerKickEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerKickEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerKickEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player being kicked.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The reason shown to the player; the carrier uses a replacement written here.</summary>
    public string Reason
    {
        get => Interop.getReason();
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            Interop.setReason(value);
        }
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to kick the player.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
