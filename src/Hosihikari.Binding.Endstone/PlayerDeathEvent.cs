using InteropPlayerDeathEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerDeathEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player died.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player and damage source it exposes are borrowed from the event as well.
/// </remarks>
public sealed class PlayerDeathEvent : IInteropBridge<InteropPlayerDeathEvent>
{
    private InteropPlayerDeathEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerDeathEvent(InteropPlayerDeathEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerDeathEvent From(InteropPlayerDeathEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerDeathEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerDeathEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerDeathEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player that died.</summary>
    public Player? Player =>
        Interop.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The damage that killed the player.</summary>
    public DamageSource? DamageSource =>
        Interop.AsActorDeathEvent()?.getDamageSource() is { } source
            ? DamageSource.From(source)
            : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
