using InteropCommand = global::Hosihikari.Binding.Endstone.Interop.endstone.Command;
using InteropNativeMethods = global::Hosihikari.Binding.Endstone.Interop.NativeMethods;
using InteropPluginCommand = global::Hosihikari.Binding.Endstone.Interop.endstone.PluginCommand;
using InteropSharedHandle = global::Hosihikari.Binding.Abi.SharedHandle;

namespace Hosihikari.Binding.Endstone;

/// <summary>A command definition the caller owns until it is registered.</summary>
/// <remarks>
/// <see cref="Create"/> hands out an owned pointer. The map keeps its own reference once the
/// command is registered, so the caller can dispose this instance afterwards. A command obtained
/// from <see cref="CommandMap.GetCommand"/> owns the shared reference behind the lookup and
/// releases it on dispose; use <see cref="Borrow"/> for the engine's transient dispatch pointer.
/// </remarks>
public sealed class Command : IDisposable, IInteropBridge<InteropCommand>
{
    private InteropCommand? _interop;
    private InteropSharedHandle? _handle;

    private Command(InteropCommand interop, InteropSharedHandle? handle)
    {
        _interop = interop;
        _handle = handle;
    }

    /// <summary>Creates a command definition.</summary>
    /// <param name="name">The command name, without the slash.</param>
    /// <param name="description">The description shown in the command list.</param>
    /// <param name="usages">The usage lines, with the leading slash.</param>
    /// <param name="aliases">The alias names.</param>
    /// <param name="permissions">The permission nodes checked before dispatch.</param>
    /// <returns>The owned command.</returns>
    public static Command Create(
        string name,
        string description,
        string[] usages,
        string[] aliases,
        string[] permissions
    )
    {
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(description);
        ArgumentNullException.ThrowIfNull(usages);
        ArgumentNullException.ThrowIfNull(aliases);
        ArgumentNullException.ThrowIfNull(permissions);
        var created = InteropCommand.Create(name, description, usages, aliases, permissions);
        return created is null
            ? throw new InvalidOperationException(
                $"Could not create the command: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            )
            : new Command(created, null);
    }

    /// <summary>Borrows a command for the duration of the native call.</summary>
    /// <param name="handle">The native command address.</param>
    public static Command Borrow(nint handle) => new(InteropCommand.Borrow(handle), null);

    internal static Command FromShared(InteropSharedHandle handle) =>
        new(InteropCommand.Borrow(handle.Target), handle);

    /// <inheritdoc/>
    public InteropCommand Interop => _interop ?? throw new ObjectDisposedException(nameof(Command));

    /// <summary>The native handle, or zero once disposed.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The shared reference behind a lookup, when this instance owns one.</summary>
    internal InteropSharedHandle? Shared => _handle;

    /// <summary>The command name, without the slash.</summary>
    public string Name => Interop.getName();

    /// <summary>The description shown in the command list.</summary>
    public string Description => Interop.getDescription();

    /// <summary>The usage lines, each with the leading slash.</summary>
    public string[] Usages => Interop.getUsages();

    /// <summary>The alias names.</summary>
    public string[] Aliases => Interop.getAliases();

    /// <summary>The permission nodes checked before dispatch.</summary>
    public string[] Permissions => Interop.getPermissions();

    /// <summary>Views this command as the plugin command the map registers.</summary>
    /// <returns>The borrowed plugin command, or <see langword="null"/> when the native object is not one.</returns>
    public PluginCommand? AsPluginCommand()
    {
        var command = Interop.asPluginCommand();
        return command is null ? null : PluginCommand.FromInterop(command);
    }

    /// <summary>Destroys the native command when this instance owns it.</summary>
    public void Dispose()
    {
        var interop = _interop;
        var handle = _handle;
        if (interop is null)
        {
            return;
        }

        _interop = null;
        _handle = null;
        interop.DisposeIfDisposable();
        handle?.Dispose();
    }
}
