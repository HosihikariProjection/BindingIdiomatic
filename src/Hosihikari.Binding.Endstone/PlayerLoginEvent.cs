using InteropPlayerLoginEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerLoginEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player is logging in.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player it exposes is borrowed from the event as well. Cancelling asks the carrier to reject
/// the login with the kick message.
/// </remarks>
public sealed class PlayerLoginEvent : IInteropBridge<InteropPlayerLoginEvent>
{
    private InteropPlayerLoginEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerLoginEvent(InteropPlayerLoginEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerLoginEvent From(InteropPlayerLoginEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerLoginEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerLoginEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerLoginEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player logging in.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The message shown when the login is cancelled; a replacement written here is used.</summary>
    public string KickMessage
    {
        get => Interop.getKickMessage();
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            Interop.setKickMessage(value);
        }
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier to reject the login.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
