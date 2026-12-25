using InteropPlayerMoveEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerMoveEvent;
using InteropPlayerTeleportEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerTeleportEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player is being teleported.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player it exposes is borrowed from the event as well. The locations come from the native
/// move-event base; cancelling asks the carrier not to teleport, and a replacement destination
/// is written back to the native event.
/// </remarks>
public sealed class PlayerTeleportEvent : IInteropBridge<InteropPlayerTeleportEvent>
{
    private InteropPlayerTeleportEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerTeleportEvent(InteropPlayerTeleportEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerTeleportEvent From(InteropPlayerTeleportEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerTeleportEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerTeleportEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerTeleportEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player being teleported.</summary>
    public Player? Player =>
        Interop.AsPlayerEvent()?.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The location the player is teleported from; a replacement written here is kept by the event.</summary>
    public PlayerLocation FromLocation
    {
        get
        {
            using var move = Move();
            using var location = RequireLocation(move.getFrom(), nameof(FromLocation));
            return LocationMemory.Read(location);
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            using var move = Move();
            using var location = RequireLocation(move.getFrom(), nameof(FromLocation));
            LocationMemory.Write(location, value);
        }
    }

    /// <summary>The location the player is teleported to; a replacement written here is used by the carrier.</summary>
    public PlayerLocation ToLocation
    {
        get
        {
            using var move = Move();
            using var location = RequireLocation(move.getTo(), nameof(ToLocation));
            return LocationMemory.Read(location);
        }
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            using var move = Move();
            using var location = RequireLocation(move.getTo(), nameof(ToLocation));
            LocationMemory.Write(location, value);
        }
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to teleport the player.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;

    private InteropPlayerMoveEvent Move() =>
        Interop.AsPlayerMoveEvent()
        ?? throw new InvalidOperationException("The teleport event is not a player move event.");

    private static Location RequireLocation(Location? location, string name) =>
        location ?? throw new InvalidOperationException($"The event has no {name} location.");
}
