using InteropDamageSource = global::Hosihikari.Binding.Endstone.Interop.endstone.DamageSource;

namespace Hosihikari.Binding.Endstone;

/// <summary>What caused damage to an actor.</summary>
/// <remarks>
/// Reached by borrowing from a death event; the wrapper is valid only for the handler that
/// received it. The actors it exposes are borrowed as well.
/// </remarks>
public sealed class DamageSource : IInteropBridge<InteropDamageSource>
{
    private InteropDamageSource? _interop;

    private DamageSource(InteropDamageSource interop) => _interop = interop;

    /// <summary>Borrows the damage source behind an Interop wrapper.</summary>
    public static DamageSource From(InteropDamageSource interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new DamageSource(interop);
    }

    /// <inheritdoc/>
    public InteropDamageSource Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(DamageSource));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The damage type identifier, for example <c>entity_attack</c>.</summary>
    public string Type => Interop.getType();

    /// <summary>The actor credited with causing the damage, or the shooter/thrower for a projectile.</summary>
    public Actor? Actor => Interop.getActor() is { } actor ? Actor.From(actor) : null;

    /// <summary>The actor that directly inflicted the damage, such as the projectile itself.</summary>
    public Actor? DamagingActor =>
        Interop.getDamagingActor() is { } actor ? Actor.From(actor) : null;

    /// <summary>Whether the damage arrived through an indirect source such as a projectile.</summary>
    public bool IsIndirect => Interop.isIndirect();

    /// <summary>Invalidates this instance. The native damage source is untouched.</summary>
    public void Dispose() => _interop = null;
}
