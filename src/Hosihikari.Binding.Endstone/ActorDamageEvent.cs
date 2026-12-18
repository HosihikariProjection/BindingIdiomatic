using InteropActorDamageEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ActorDamageEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A non-player mob is taking damage.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The mob
/// and damage source it exposes are borrowed from the event as well. Cancelling asks the carrier
/// not to apply the damage.
/// </remarks>
public sealed class ActorDamageEvent : IInteropBridge<InteropActorDamageEvent>
{
    private InteropActorDamageEvent? _interop;

    private ActorDamageEvent(InteropActorDamageEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ActorDamageEvent From(InteropActorDamageEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ActorDamageEvent(interop);
    }

    /// <inheritdoc/>
    public InteropActorDamageEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ActorDamageEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The mob taking damage.</summary>
    /// <remarks>Borrowed from the event; every read yields a fresh mob borrow.</remarks>
    public Mob? Actor =>
        Interop.AsActorEvent_endstone__Mob_()?.getActor() is { } actor ? Mob.From(actor) : null;

    /// <summary>The source of the damage.</summary>
    public DamageSource? DamageSource =>
        Interop.getDamageSource() is { } source ? DamageSource.From(source) : null;

    /// <summary>The raw damage amount, before the carrier reduces it.</summary>
    public float Damage
    {
        get => Interop.getDamage();
        set => Interop.setDamage(value);
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to apply the damage.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
