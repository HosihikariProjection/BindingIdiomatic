using InteropActorDeathEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ActorDeathEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A non-player actor died.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// actor and damage source it exposes are borrowed from the event as well. Player deaths are
/// reported through <see cref="PlayerDeathEvent"/> instead.
/// </remarks>
public sealed class ActorDeathEvent : IInteropBridge<InteropActorDeathEvent>
{
    private InteropActorDeathEvent? _interop;
    private readonly BindingScope _scope;

    private ActorDeathEvent(InteropActorDeathEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ActorDeathEvent From(InteropActorDeathEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new ActorDeathEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropActorDeathEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ActorDeathEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The actor that died.</summary>
    /// <remarks>Borrowed from the event; every read yields a fresh actor borrow.</remarks>
    public Actor? Actor =>
        Interop.AsActorEvent_endstone__Mob_()?.getActor()?.AsActor() is { } actor
            ? Actor.From(actor)
            : null;

    /// <summary>The damage that killed the actor.</summary>
    public DamageSource? DamageSource =>
        Interop.getDamageSource() is { } source ? DamageSource.From(source) : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
