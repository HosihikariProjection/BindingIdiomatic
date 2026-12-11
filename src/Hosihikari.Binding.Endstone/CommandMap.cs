using InteropNativeMethods = global::Hosihikari.Binding.Endstone.Interop.NativeMethods;

namespace Hosihikari.Binding.Endstone;

/// <summary>A borrowed command map.</summary>
/// <remarks>
/// Borrowed only: <c>Create</c> is a stub on this surface (the class has no accessible
/// destructor), so no owned counterpart exists.
/// </remarks>
public sealed class CommandMap : IInteropBridge<InteropCommandMap>
{
    private InteropCommandMap? _interop;

    private CommandMap(InteropCommandMap interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static CommandMap From(InteropCommandMap interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new CommandMap(interop);
    }

    /// <inheritdoc/>
    public InteropCommandMap Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(CommandMap));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>Looks a command up by name.</summary>
    /// <param name="name">The command name.</param>
    public Command? this[string name] => GetCommand(name);

    /// <summary>Looks a command up by name.</summary>
    /// <param name="name">The command name.</param>
    /// <returns>The command owning the shared lookup reference, or <see langword="null"/>.</returns>
    public Command? GetCommand(string name)
    {
        ArgumentNullException.ThrowIfNull(name);
        var shared = Interop.getCommand(name);
        return shared is null ? null : Command.FromShared(shared);
    }

    /// <summary>Runs a command line as if <paramref name="sender"/> had typed it.</summary>
    /// <param name="sender">The origin the command runs as.</param>
    /// <param name="commandLine">The line, without the leading slash, e.g. <c>example 1 two</c>.</param>
    /// <returns>Whether the map found the command and ran it.</returns>
    public bool Dispatch(CommandSender sender, string commandLine)
    {
        ArgumentNullException.ThrowIfNull(sender);
        ArgumentNullException.ThrowIfNull(commandLine);
        return Interop.dispatch(sender.Interop, commandLine);
    }

    /// <summary>Removes every command registered on the map.</summary>
    /// <remarks>
    /// The engine registers its built-ins again on the next start. Nothing keeps a returned
    /// <see cref="Command"/> alive past this call.
    /// </remarks>
    public void ClearCommands() => Interop.clearCommands();

    /// <summary>Registers a command owned by <paramref name="owner"/>.</summary>
    /// <param name="name">The command name, without the slash.</param>
    /// <param name="description">The description shown in the command list.</param>
    /// <param name="usages">The usage lines, with the leading slash.</param>
    /// <param name="permissions">The permission nodes checked before dispatch.</param>
    /// <param name="owner">The plugin the registration belongs to.</param>
    /// <param name="executor">The executor the command dispatches to.</param>
    /// <remarks>The definition is copied, so it is not kept alive past this call.</remarks>
    public void Register(
        string name,
        string description,
        string[] usages,
        string[] permissions,
        Plugin owner,
        CommandExecutor executor
    )
    {
        ArgumentNullException.ThrowIfNull(owner);
        ArgumentNullException.ThrowIfNull(executor);
        using var definition = Command.Create(name, description, usages, [], permissions);
        var pluginCommand = PluginCommand.Create(definition, owner);
        var adopted = pluginCommand.Adopt();
        var borrow =
            adopted.AsPluginCommand()
            ?? throw new InvalidOperationException("The registered command is not a plugin command.");
        borrow.SetExecutor(executor);
        if (!Interop.registerCommand(adopted.Shared))
        {
            adopted.Dispose();
            throw new InvalidOperationException(
                $"Could not register the command '{name}': {InteropNativeMethods.GetLastError() ?? "the shim refused it."}"
            );
        }
    }

    /// <summary>Whether two maps are equal.</summary>
    public static bool operator ==(CommandMap? left, CommandMap? right) =>
        left is null ? right is null : right is not null && left.Handle == right.Handle;

    /// <summary>Whether two maps differ.</summary>
    public static bool operator !=(CommandMap? left, CommandMap? right) => !(left == right);

    /// <inheritdoc/>
    public override bool Equals(object? obj) => obj is CommandMap other && this == other;

    /// <inheritdoc/>
    public override int GetHashCode() => HashCode.Combine(Handle);

    /// <summary>Invalidates this instance. The native map is untouched.</summary>
    public void Dispose() => _interop = null;
}
