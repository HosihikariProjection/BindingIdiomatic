using System.Reflection;
using System.Runtime.CompilerServices;
using InteropNativeMethods = global::Hosihikari.Binding.Endstone.Interop.NativeMethods;
using InteropPlugin = global::Hosihikari.Binding.Endstone.Interop.endstone.Plugin;
using InteropPluginCommand = global::Hosihikari.Binding.Endstone.Interop.endstone.PluginCommand;
using InteropSharedHandle = global::Hosihikari.Binding.Abi.SharedHandle;

namespace Hosihikari.Binding.Endstone;

/// <summary>A command registered for a plugin, carrying the plugin's identity and executor.</summary>
/// <remarks>
/// <see cref="Create"/> copies the definition and returns an owned object. The map takes a
/// shared reference to the base <see cref="Command"/> when it is registered, which is why
/// <see cref="Adopt"/> converts the owned pointer into that shape before registration; after it
/// returns, this wrapper has given up its handle.
/// </remarks>
public sealed class PluginCommand : IDisposable, IInteropBridge<InteropPluginCommand>
{
    private InteropPluginCommand? _interop;

    private PluginCommand(InteropPluginCommand interop) => _interop = interop;

    /// <summary>Copies a command into a plugin command owned by <paramref name="owner"/>.</summary>
    /// <param name="command">The definition to copy.</param>
    /// <param name="owner">The plugin the registration belongs to.</param>
    public static PluginCommand Create(Command command, Plugin owner)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(owner);
        var created = InteropPluginCommand.Create(command.Interop, owner.Interop);
        return created is null
            ? throw new InvalidOperationException(
                $"Could not create the plugin command: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            )
            : new PluginCommand(created);
    }

    internal static PluginCommand FromInterop(InteropPluginCommand interop) => new(interop);

    /// <inheritdoc/>
    public InteropPluginCommand Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PluginCommand));

    /// <summary>The native handle, or zero once adopted or disposed.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The plugin the registration belongs to.</summary>
    public Plugin? Owner => Interop.getPlugin() is { } plugin ? Plugin.From(plugin, CallerScope()) : null;

    /// <summary>Sets the executor the command dispatches to.</summary>
    /// <param name="executor">The executor; the command keeps its own reference.</param>
    public void SetExecutor(CommandExecutor executor)
    {
        ArgumentNullException.ThrowIfNull(executor);
        Interop.setExecutor(executor.Shared);
    }

    /// <summary>Takes the native command over as a shared <see cref="Command"/>.</summary>
    /// <returns>The adopted command, which owns the shared reference and releases it on dispose.</returns>
    /// <remarks>Must be called on an owned instance; the caller disposes it afterwards.</remarks>
    public Command Adopt()
    {
        var raw = Interop.ReleaseHandle();
        var handle =
            InteropSharedHandle.FromNative(InteropNativeMethods.AdoptPluginCommand(raw))
            ?? throw new InvalidOperationException(
                $"Could not adopt the plugin command: {InteropNativeMethods.GetLastError() ?? "the shim returned no handle."}"
            );
        return Command.FromShared(handle);
    }

    /// <summary>Destroys the native command when this instance still owns it.</summary>
    public void Dispose()
    {
        var interop = _interop;
        if (interop is null)
        {
            return;
        }

        _interop = null;
        interop.DisposeIfDisposable();
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static BindingScope CallerScope() => BindingScope.For(Assembly.GetCallingAssembly());
}
