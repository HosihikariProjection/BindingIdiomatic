using InteropActorTeleportEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ActorTeleportEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A non-player actor is being teleported.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The actor
/// it exposes is borrowed from the event as well. Cancelling asks the carrier not to teleport,
/// and a replacement destination is written back to the native event. The carrier applies the
/// destination coordinates; rotation write-back is not guaranteed.
/// </remarks>
public sealed class ActorTeleportEvent : IInteropBridge<InteropActorTeleportEvent>
{
    private InteropActorTeleportEvent? _interop;

    private ActorTeleportEvent(InteropActorTeleportEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ActorTeleportEvent From(InteropActorTeleportEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ActorTeleportEvent(interop);
    }

    /// <inheritdoc/>
    public InteropActorTeleportEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ActorTeleportEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The actor being teleported.</summary>
    /// <remarks>Borrowed from the event; every read yields a fresh actor borrow.</remarks>
    public Actor? Actor =>
        Interop.AsActorEvent_endstone__Actor_()?.getActor() is { } actor
            ? Actor.From(actor)
            : null;

    /// <summary>The location the actor is teleported from; a replacement written here is kept by the event.</summary>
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

    /// <summary>The location the actor is teleported to; a replacement written here is used by the carrier.</summary>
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

    /// <summary>Asks the carrier not to teleport the actor.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;

    private static Location RequireLocation(Location? location, string name) =>
        location ?? throw new InvalidOperationException($"The event has no {name} location.");
}
