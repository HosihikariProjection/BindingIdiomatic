using InteropPlayerGameModeChangeEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerGameModeChangeEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player's game mode is changing.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player it exposes is borrowed from the event as well. Cancelling asks the carrier to keep the
/// player's current game mode.
/// </remarks>
public sealed class PlayerGameModeChangeEvent : IInteropBridge<InteropPlayerGameModeChangeEvent>
{
    private InteropPlayerGameModeChangeEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerGameModeChangeEvent(InteropPlayerGameModeChangeEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerGameModeChangeEvent From(
        InteropPlayerGameModeChangeEvent interop,
        BindingScope scope
    )
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerGameModeChangeEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerGameModeChangeEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerGameModeChangeEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player whose game mode is changing.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The game mode the player is switching to.</summary>
    public GameMode NewGameMode => (GameMode)Interop.getNewGameMode();

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier to keep the player's current game mode.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
