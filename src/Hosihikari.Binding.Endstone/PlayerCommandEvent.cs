using InteropPlayerCommandEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerCommandEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player ran a command.</summary>
public sealed class PlayerCommandEvent : IInteropBridge<InteropPlayerCommandEvent>
{
    private InteropPlayerCommandEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerCommandEvent(InteropPlayerCommandEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerCommandEvent From(InteropPlayerCommandEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerCommandEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerCommandEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerCommandEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player that ran the command.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The command line; the carrier dispatches a replacement written here.</summary>
    public string Command
    {
        get => Interop.getCommand();
        set => Interop.setCommand(value);
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Cancels the command.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
