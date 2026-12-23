using System.Reflection;
using System.Runtime.CompilerServices;
using InteropActor = global::Hosihikari.Binding.Endstone.Interop.endstone.Actor;

namespace Hosihikari.Binding.Endstone;

/// <summary>Any actor: a player, a mob, or another entity.</summary>
/// <remarks>
/// Only reached by borrowing, e.g. through <see cref="CommandSender.AsActor"/>; the wrapper is
/// invalid once the dispatch returns. The same native target can also carry a
/// <see cref="Player"/> wrapper, so actor borrows are not identity-registered: every call yields
/// a fresh wrapper, while <see cref="AsPlayer"/> hands back the registered player instead.
/// </remarks>
public sealed class Actor : IInteropBridge<InteropActor>
{
    private InteropActor? _interop;

    private Actor(InteropActor interop) => _interop = interop;

    /// <summary>Borrows the actor behind an Interop wrapper.</summary>
    /// <param name="interop">The wrapper to bridge.</param>
    public static Actor From(InteropActor interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new Actor(interop);
    }

    /// <inheritdoc/>
    public InteropActor Interop => _interop ?? throw new ObjectDisposedException(nameof(Actor));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The actor's name tag.</summary>
    public string Name => Interop.getNameTag();

    /// <summary>The actor's id.</summary>
    public long Id => Interop.getId();

    /// <summary>The actor's runtime id.</summary>
    public ulong RuntimeId => Interop.getRuntimeId();

    /// <summary>The actor's type identifier, for example <c>minecraft:zombie</c>.</summary>
    public string Type => Interop.getType();

    /// <summary>Whether the actor's name tag is visible.</summary>
    public bool IsNameTagVisible => Interop.isNameTagVisible();

    /// <summary>Whether the actor's name tag is always visible.</summary>
    public bool IsNameTagAlwaysVisible => Interop.isNameTagAlwaysVisible();

    /// <summary>Whether the actor is sheared.</summary>
    /// <remarks>Read through the Endstone shim; call on the server thread.</remarks>
    public bool IsSheared => ActorStates.Read(Interop.Handle).Sheared;

    /// <summary>Whether the actor is leashed.</summary>
    /// <remarks>Read through the Endstone shim; call on the server thread.</remarks>
    public bool IsLeashed => ActorStates.Read(Interop.Handle).Leashed;

    /// <summary>The dimension containing the actor.</summary>
    /// <remarks>Borrowed from the native actor; the <c>Dimension</c> remains the Interop wrapper.</remarks>
    public Dimension? Dimension => Interop.getDimension();

    /// <summary>The actor's location.</summary>
    /// <remarks>The returned wrapper is owned by the caller and must be disposed.</remarks>
    public Location? Location => Interop.getLocation();

    /// <summary>The player behind this actor, or <see langword="null"/> for a non-player actor.</summary>
    /// <param name="scope">The scope that owns the returned identity; defaults to the caller's.</param>
    public Player? AsPlayer(BindingScope? scope = null)
    {
        var player = Interop.TryAsPlayer();
        return player is null ? null : Player.From(player, scope ?? CallerScope());
    }

    /// <summary>The mob behind this actor, or <see langword="null"/> for an actor without health.</summary>
    /// <returns>A fresh mob borrow over the same native target.</returns>
    public Mob? AsMob() => Interop.asMob() is { } mob ? Mob.From(mob) : null;

    /// <summary>Invalidates this instance. The native actor is untouched.</summary>
    public void Dispose() => _interop = null;

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static BindingScope CallerScope() => BindingScope.For(Assembly.GetCallingAssembly());
}
