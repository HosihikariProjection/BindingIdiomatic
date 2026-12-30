using InteropActorExplodeEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ActorExplodeEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>An actor is exploding.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The actor
/// and explosion location are borrowed from the event as well. Cancelling asks the carrier not
/// to run the explosion.
/// </remarks>
public sealed class ActorExplodeEvent : IInteropBridge<InteropActorExplodeEvent>
{
    private InteropActorExplodeEvent? _interop;

    private ActorExplodeEvent(InteropActorExplodeEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ActorExplodeEvent From(InteropActorExplodeEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ActorExplodeEvent(interop);
    }

    /// <inheritdoc/>
    public InteropActorExplodeEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ActorExplodeEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The exploding actor.</summary>
    /// <remarks>Borrowed from the event; every read yields a fresh actor borrow.</remarks>
    public Actor? Actor =>
        Interop.AsActorEvent_endstone__Actor_()?.getActor() is { } actor
            ? Actor.From(actor)
            : null;

    /// <summary>The location where the explosion happens, as a managed snapshot.</summary>
    public PlayerLocation? Location
    {
        get
        {
            using var location = Interop.getLocation();
            return location is null ? null : LocationMemory.Read(location);
        }
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to run the explosion.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
