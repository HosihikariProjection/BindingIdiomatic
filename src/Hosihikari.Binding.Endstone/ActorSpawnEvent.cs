using InteropActorSpawnEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ActorSpawnEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A non-player actor is spawning into the world.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The actor
/// it exposes is borrowed from the event as well. Cancelling asks the carrier not to spawn the
/// actor.
/// </remarks>
public sealed class ActorSpawnEvent : IInteropBridge<InteropActorSpawnEvent>
{
    private InteropActorSpawnEvent? _interop;

    private ActorSpawnEvent(InteropActorSpawnEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ActorSpawnEvent From(InteropActorSpawnEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ActorSpawnEvent(interop);
    }

    /// <inheritdoc/>
    public InteropActorSpawnEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ActorSpawnEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The actor being spawned.</summary>
    /// <remarks>Borrowed from the event; every read yields a fresh actor borrow.</remarks>
    public Actor? Actor =>
        Interop.AsActorEvent_endstone__Actor_()?.getActor() is { } actor
            ? Actor.From(actor)
            : null;

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to spawn the actor.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
