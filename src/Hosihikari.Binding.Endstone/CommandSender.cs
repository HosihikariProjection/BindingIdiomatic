using System.Reflection;
using System.Runtime.CompilerServices;
using InteropCommandSender = global::Hosihikari.Binding.Endstone.Interop.endstone.CommandSender;
using InteropPermissible = global::Hosihikari.Binding.Endstone.Interop.endstone.Permissible;
using InteropVariantText = global::Hosihikari.Binding.Endstone.Interop.Variant_228e24a8;

namespace Hosihikari.Binding.Endstone;

/// <summary>Whoever ran a command: the console, a player, or another actor.</summary>
/// <remarks>
/// Only reached by borrowing. The engine owns the sender for the duration of the dispatch; the
/// wrapper becomes invalid once the handler returns, so code that keeps a player identity beyond
/// it must hold the <see cref="Player"/> returned by <see cref="AsPlayer"/> instead.
/// </remarks>
public sealed class CommandSender : IInteropBridge<InteropCommandSender>
{
    private InteropCommandSender? _interop;

    private CommandSender(InteropCommandSender interop) => _interop = interop;

    /// <summary>Borrows the sender behind a native handle.</summary>
    /// <param name="handle">The native sender address.</param>
    public static CommandSender Borrow(nint handle) => new(InteropCommandSender.Borrow(handle));

    /// <inheritdoc/>
    public InteropCommandSender Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(CommandSender));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The sender's name; <c>Server</c> for the console.</summary>
    public string Name => Interop.getName();

    /// <summary>How much the engine trusts the sender.</summary>
    public PermissionLevel PermissionLevel =>
        (PermissionLevel)PermissibleView().getPermissionLevel();

    /// <summary>Whether the named permission is explicitly set on the sender.</summary>
    /// <param name="name">The permission node, e.g. <c>hosihikari.command.example</c>.</param>
    public bool IsPermissionSet(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return PermissibleView().isPermissionSet(name);
    }

    /// <summary>Whether the sender holds the named permission.</summary>
    /// <param name="name">The permission node, e.g. <c>hosihikari.command.example</c>.</param>
    /// <remarks>
    /// An unset node falls back to the engine default: the console and operators pass, an
    /// ordinary player is refused.
    /// </remarks>
    public bool HasPermission(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        return PermissibleView().hasPermission(name);
    }

    /// <summary>The player behind the sender, or <see langword="null"/> for any other origin.</summary>
    /// <param name="scope">The scope that owns the returned identity; defaults to the caller's.</param>
    public Player? AsPlayer(BindingScope? scope = null)
    {
        var player = Interop.TryAsPlayer();
        return player is null ? null : Player.From(player, scope ?? CallerScope());
    }

    /// <summary>The actor behind the sender, or <see langword="null"/> for the console.</summary>
    /// <returns>A fresh borrow for every call; lets an actor origin be told apart from the
    /// console. Players are also actors.</returns>
    public Actor? AsActor()
    {
        var actor = Interop.TryAsActor();
        return actor is null ? null : Actor.From(actor);
    }

    /// <summary>Sends a plain chat line back to the sender.</summary>
    /// <param name="message">The line.</param>
    public void SendMessage(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        using var text = InteropVariantText.CreateString(message);
        Interop.sendMessage(text);
    }

    /// <summary>Sends an error line back to the sender.</summary>
    /// <param name="message">The line.</param>
    public void SendError(string message)
    {
        ArgumentNullException.ThrowIfNull(message);
        using var text = InteropVariantText.CreateString(message);
        Interop.sendErrorMessage(text);
    }

    /// <summary>Invalidates this instance. The native sender is untouched.</summary>
    public void Dispose() => _interop = null;

    private InteropPermissible PermissibleView() =>
        Interop.AsPermissible()
        ?? throw new InvalidOperationException(
            "The sender has no permissible view; it is stale or not a valid sender."
        );

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static BindingScope CallerScope() => BindingScope.For(Assembly.GetCallingAssembly());
}
