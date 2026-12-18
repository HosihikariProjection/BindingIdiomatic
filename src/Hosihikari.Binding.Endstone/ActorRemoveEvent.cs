using InteropActorRemoveEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ActorRemoveEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A non-player actor is being removed from the level.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// actor it exposes is borrowed from the event as well.
/// </remarks>
public sealed class ActorRemoveEvent : IInteropBridge<InteropActorRemoveEvent>
{
    private InteropActorRemoveEvent? _interop;

    private ActorRemoveEvent(InteropActorRemoveEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ActorRemoveEvent From(InteropActorRemoveEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ActorRemoveEvent(interop);
    }

    /// <inheritdoc/>
    public InteropActorRemoveEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ActorRemoveEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The actor being removed.</summary>
    /// <remarks>Borrowed from the event; every read yields a fresh actor borrow.</remarks>
    public Actor? Actor =>
        Interop.AsActorEvent_endstone__Actor_()?.getActor() is { } actor
            ? Actor.From(actor)
            : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
