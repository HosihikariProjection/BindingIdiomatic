using InteropMob = global::Hosihikari.Binding.Endstone.Interop.endstone.Mob;

namespace Hosihikari.Binding.Endstone;

/// <summary>A living mob: a player, a creature, or another damageable actor.</summary>
/// <remarks>
/// Only reached by borrowing, e.g. through an actor event; the wrapper is valid only while the
/// native mob is alive and for the handler that received it. The same native target can also
/// carry an <see cref="Actor"/> or <see cref="Player"/> wrapper, so mob borrows are not
/// identity-registered.
/// </remarks>
public sealed class Mob : IInteropBridge<InteropMob>
{
    private InteropMob? _interop;

    private Mob(InteropMob interop) => _interop = interop;

    /// <summary>Borrows the mob behind an Interop wrapper.</summary>
    /// <param name="interop">The wrapper to bridge.</param>
    public static Mob From(InteropMob interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new Mob(interop);
    }

    /// <inheritdoc/>
    public InteropMob Interop => _interop ?? throw new ObjectDisposedException(nameof(Mob));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The mob's health, from zero (dead) up to <see cref="MaxHealth"/>.</summary>
    public int Health => Interop.getHealth();

    /// <summary>The mob's maximum health.</summary>
    public int MaxHealth => Interop.getMaxHealth();

    /// <summary>The actor behind this mob.</summary>
    /// <returns>A fresh actor borrow over the same native target.</returns>
    public Actor? AsActor() => Interop.AsActor() is { } actor ? Actor.From(actor) : null;

    /// <summary>Invalidates this instance. The native mob is untouched.</summary>
    public void Dispose() => _interop = null;
}
