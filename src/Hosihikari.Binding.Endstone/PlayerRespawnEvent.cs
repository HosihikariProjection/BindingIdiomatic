using InteropPlayerRespawnEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerRespawnEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player respawned.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player it exposes is borrowed from the event as well. The native event is not cancellable.
/// </remarks>
public sealed class PlayerRespawnEvent : IInteropBridge<InteropPlayerRespawnEvent>
{
    private InteropPlayerRespawnEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerRespawnEvent(InteropPlayerRespawnEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerRespawnEvent From(InteropPlayerRespawnEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerRespawnEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerRespawnEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerRespawnEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player that respawned.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
