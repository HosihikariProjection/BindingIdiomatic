using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using InteropNativeMethods = global::Hosihikari.Binding.Endstone.Interop.NativeMethods;
using InteropSharedHandle = global::Hosihikari.Binding.Abi.SharedHandle;

namespace Hosihikari.Binding.Endstone;

/// <summary>Dispatches commands to a managed handler.</summary>
/// <remarks>
/// The engine keeps a shared reference once an executor is set on a command, so the caller may
/// dispose this instance right after <see cref="PluginCommand.SetExecutor"/>. The native holder
/// calls the release pointer on teardown; it is zero here on purpose and the callback state is
/// never freed — the GC handle is what keeps the trampoline's target reachable, and letting the
/// engine free it would let a late dispatch race the free. A throwing handler is answered with
/// an error line instead of reaching the engine.
/// </remarks>
public sealed unsafe class CommandExecutor : IDisposable
{
    private readonly GCHandle _self;
    private readonly InteropSharedHandle _handle;
    private Action<CommandSender, Command, string[]>? _handler;

    private CommandExecutor(Action<CommandSender, Command, string[]> handler)
    {
        _handler = handler;
        _self = GCHandle.Alloc(this);
        _handle =
            InteropSharedHandle.FromNative(
                InteropNativeMethods.CreateCommandExecutor(InvokePointer, UserData, 0)
            )
            ?? throw new InvalidOperationException(
                $"Could not create the command executor: {InteropNativeMethods.GetLastError() ?? "the shim returned no handle."}"
            );
    }

    /// <summary>Creates an executor over a handler.</summary>
    /// <param name="handler">Called with the sender, the command, and its raw arguments.</param>
    public static CommandExecutor Create(Action<CommandSender, Command, string[]> handler)
    {
        ArgumentNullException.ThrowIfNull(handler);
        return new CommandExecutor(handler);
    }

    internal InteropSharedHandle Shared => _handle;

    internal nint UserData => GCHandle.ToIntPtr(_self);

    internal static nint InvokePointer =>
        (nint)
            (delegate* unmanaged[Cdecl]<nint, nint, nint, NativeStringView*, nuint, void>)&CommandExecutorTrampoline
                .Invoke;

    /// <summary>Stops dispatch to the handler. The native executor remains.</summary>
    public void Dispose()
    {
        Interlocked.Exchange(ref _handler, null);
        _handle.Dispose();
    }

    private void Dispatch(nint sender, nint command, NativeStringView* args, nuint count)
    {
        var handler = _handler;
        if (handler is null)
        {
            return;
        }

        var senderView = CommandSender.Borrow(sender);
        var commandView = Command.Borrow(command);
        var parsed = new string[checked((int)count)];
        for (var index = 0; index < parsed.Length; index++)
        {
            parsed[index] = args[index].Decode();
        }

        try
        {
            handler(senderView, commandView, parsed);
        }
        catch (Exception exception)
        {
            try
            {
                senderView.SendError(
                    $"{commandView.Name}: {exception.GetType().Name}: {exception.Message}"
                );
            }
            catch
            {
                // The sender itself is gone; nothing else can receive the failure.
            }
        }
    }

    internal static unsafe void Invoke(nint userData, nint sender, nint command, NativeStringView* args, nuint count)
    {
        if (GCHandle.FromIntPtr(userData).Target is CommandExecutor executor)
        {
            executor.Dispatch(sender, command, args, count);
        }
    }
}

/// <summary>The shim's string view: UTF-8 bytes, not NUL terminated.</summary>
[StructLayout(LayoutKind.Sequential)]
internal unsafe struct NativeStringView
{
    public nint Data;
    public nuint Size;

    internal string Decode() =>
        Size == 0 ? "" : Encoding.UTF8.GetString((byte*)Data, checked((int)Size));
}

internal static class CommandExecutorTrampoline
{
    [UnmanagedCallersOnly(CallConvs = [typeof(CallConvCdecl)])]
    internal static unsafe void Invoke(nint userData, nint sender, nint command, NativeStringView* args, nuint count) =>
        CommandExecutor.Invoke(userData, sender, command, args, count);
}
