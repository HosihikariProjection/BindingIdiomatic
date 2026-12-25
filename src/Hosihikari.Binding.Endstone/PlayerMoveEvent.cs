using InteropPlayerMoveEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerMoveEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player moved.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player it exposes is borrowed from the event as well. The carrier raises this event only for
/// movement above its threshold; cancelling asks the carrier to keep the player at the previous
/// location, and a replacement destination is written back to the native event.
/// </remarks>
public sealed class PlayerMoveEvent : IInteropBridge<InteropPlayerMoveEvent>
{
    private InteropPlayerMoveEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerMoveEvent(InteropPlayerMoveEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerMoveEvent From(InteropPlayerMoveEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerMoveEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerMoveEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerMoveEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player that moved.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The location the player moved from; a replacement written here is kept by the event.</summary>
    public PlayerLocation FromLocation
    {
        get
        {
            using var location = RequireLocation(Interop.getFrom(), nameof(FromLocation));
            return LocationMemory.Read(location);
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            using var location = RequireLocation(Interop.getFrom(), nameof(FromLocation));
            LocationMemory.Write(location, value);
        }
    }

    /// <summary>The location the player moved to; a replacement written here is used by the carrier.</summary>
    public PlayerLocation ToLocation
    {
        get
        {
            using var location = RequireLocation(Interop.getTo(), nameof(ToLocation));
            return LocationMemory.Read(location);
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            using var location = RequireLocation(Interop.getTo(), nameof(ToLocation));
            LocationMemory.Write(location, value);
        }
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier to keep the player at the previous location.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;

    private static Location RequireLocation(Location? location, string name) =>
        location ?? throw new InvalidOperationException($"The event has no {name} location.");
}
