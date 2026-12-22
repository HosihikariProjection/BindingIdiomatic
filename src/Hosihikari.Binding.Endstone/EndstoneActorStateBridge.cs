using System.Runtime.InteropServices;

namespace Hosihikari.Binding.Endstone;

/// <summary>The Endstone shim's actor-state export over the loaded library.</summary>
/// <remarks>
/// The carrier bootstrap loads the shim for its binding table; opening it by path here only
/// reopens the already-loaded library. The handle is kept for the process: the shim backs
/// every live game object and must not be unloaded.
/// </remarks>
internal sealed unsafe class EndstoneActorStateBridge : IActorStateBridge
{
    /// <summary>The shim file name, beside the carrier package, per platform.</summary>
    internal const string ShimFileName = "Hosihikari.Binding.Endstone.Shim.dll";

    private const string UnixShimFileName = "libHosihikari.Binding.Endstone.Shim.so";

    private const string StateExport = "hosihikari_endstone_actor_state";
    private const string LastErrorExport = "hosihikari_endstone_actor_state_last_error";

    private const int ShearedBit = 1;
    private const int LeashedBit = 2;

    private readonly nint _library;
    private readonly delegate* unmanaged[Cdecl]<nint, int*, int> _state;
    private readonly delegate* unmanaged[Cdecl]<nint> _lastError;

    internal EndstoneActorStateBridge(string shimPath)
    {
        _library = NativeLibrary.Load(shimPath);
        _state = (delegate* unmanaged[Cdecl]<nint, int*, int>)
            NativeLibrary.GetExport(_library, StateExport);
        _lastError = (delegate* unmanaged[Cdecl]<nint>)
            NativeLibrary.GetExport(_library, LastErrorExport);
    }

    public ActorStateStatus Read(nint actor, out bool sheared, out bool leashed)
    {
        var state = 0;
        var status = (ActorStateStatus)_state(actor, &state);
        sheared = (state & ShearedBit) != 0;
        leashed = (state & LeashedBit) != 0;
        return status;
    }

    public string? LastError()
    {
        var pointer = _lastError();
        return pointer == 0 ? null : Marshal.PtrToStringUTF8(pointer);
    }

    /// <summary>The shim next to this assembly, where the carrier package places it.</summary>
    internal static string DefaultPath
    {
        get
        {
            var directory = Path.GetDirectoryName(typeof(EndstoneActorStateBridge).Assembly.Location);
            if (string.IsNullOrEmpty(directory))
            {
                throw new InvalidOperationException("The carrier package directory is unknown.");
            }

            return Path.Combine(
                directory,
                OperatingSystem.IsWindows() ? ShimFileName : UnixShimFileName
            );
        }
    }
}
