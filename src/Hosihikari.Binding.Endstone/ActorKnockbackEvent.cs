using System.Numerics;
using InteropActorKnockbackEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ActorKnockbackEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A mob is being knocked back.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The mob
/// and source it exposes are borrowed from the event as well. Cancelling asks the carrier not to
/// apply the knockback. The knockback vector is a read-only snapshot; writing it back is not
/// exposed here.
/// </remarks>
public sealed class ActorKnockbackEvent : IInteropBridge<InteropActorKnockbackEvent>
{
    private InteropActorKnockbackEvent? _interop;

    private ActorKnockbackEvent(InteropActorKnockbackEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ActorKnockbackEvent From(InteropActorKnockbackEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ActorKnockbackEvent(interop);
    }

    /// <inheritdoc/>
    public InteropActorKnockbackEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ActorKnockbackEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The mob being knocked back.</summary>
    /// <remarks>Borrowed from the event; every read yields a fresh mob borrow.</remarks>
    public Mob? Actor =>
        Interop.AsActorEvent_endstone__Mob_()?.getActor() is { } actor ? Mob.From(actor) : null;

    /// <summary>The actor that caused the knockback, or <see langword="null"/> when none is attributed.</summary>
    /// <remarks>Borrowed from the event; every read yields a fresh actor borrow.</remarks>
    public Actor? Source =>
        Interop.getSource() is { } source
            ? global::Hosihikari.Binding.Endstone.Actor.From(source)
            : null;

    /// <summary>The knockback vector, or zero when the carrier does not expose one.</summary>
    /// <remarks>The carrier allocates the native vector; it is released when this property is read.</remarks>
    public Vector3 Knockback
    {
        get
        {
            using var knockback = Interop.getKnockback();
            return knockback is null
                ? default
                : new Vector3(knockback.getX(), knockback.getY(), knockback.getZ());
        }
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to apply the knockback.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
