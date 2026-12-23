using System.Runtime.InteropServices;
using System.Text;

namespace Hosihikari.Binding.Endstone;

/// <summary>The Endstone shim's entity-container write exports over the loaded library.</summary>
/// <remarks>
/// The carrier bootstrap loads the shim for its binding table; opening it by path here only
/// reopens the already-loaded library. The handle is kept for the process: the shim backs
/// every live game object and must not be unloaded.
/// </remarks>
internal sealed unsafe class EndstoneEntityContainerWriteBridge : IEntityContainerWriteBridge
{
    private const string ShimFileName = "Hosihikari.Binding.Endstone.Shim.dll";

    private const string UnixShimFileName = "libHosihikari.Binding.Endstone.Shim.so";

    private const string AddExport = "hosihikari_endstone_entity_container_add";
    private const string RemoveExport = "hosihikari_endstone_entity_container_remove";
    private const string LastErrorExport =
        "hosihikari_endstone_entity_container_last_error";

    private readonly nint _library;

    private readonly delegate* unmanaged[Cdecl]<
        byte*,
        nuint,
        int,
        int,
        int,
        byte*,
        nuint,
        int,
        byte*,
        nuint,
        int,
        int*,
        int
    > _add;

    private readonly delegate* unmanaged[Cdecl]<
        byte*,
        nuint,
        int,
        int,
        int,
        byte*,
        nuint,
        int,
        byte*,
        nuint,
        int,
        int*,
        int
    > _remove;

    private readonly delegate* unmanaged[Cdecl]<nint> _lastError;

    internal EndstoneEntityContainerWriteBridge(string shimPath)
    {
        _library = NativeLibrary.Load(shimPath);
        _add = (delegate* unmanaged[Cdecl]<
            byte*,
            nuint,
            int,
            int,
            int,
            byte*,
            nuint,
            int,
            byte*,
            nuint,
            int,
            int*,
            int
        >)
            NativeLibrary.GetExport(_library, AddExport);
        _remove = (delegate* unmanaged[Cdecl]<
            byte*,
            nuint,
            int,
            int,
            int,
            byte*,
            nuint,
            int,
            byte*,
            nuint,
            int,
            int*,
            int
        >)
            NativeLibrary.GetExport(_library, RemoveExport);
        _lastError = (delegate* unmanaged[Cdecl]<nint>)
            NativeLibrary.GetExport(_library, LastErrorExport);
    }

    public EntityContainerWriteStatus Add(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount,
        out int changed
    ) => Invoke(_add, world, x, y, z, containerType, slot, itemType, amount, out changed);

    public EntityContainerWriteStatus Remove(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount,
        out int changed
    ) => Invoke(_remove, world, x, y, z, containerType, slot, itemType, amount, out changed);

    private static EntityContainerWriteStatus Invoke(
        delegate* unmanaged[Cdecl]<
            byte*,
            nuint,
            int,
            int,
            int,
            byte*,
            nuint,
            int,
            byte*,
            nuint,
            int,
            int*,
            int
        > operation,
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount,
        out int changed
    )
    {
        var worldBytes = Encoding.UTF8.GetBytes(world);
        var containerBytes = Encoding.UTF8.GetBytes(containerType);
        var itemBytes = Encoding.UTF8.GetBytes(itemType);
        var actual = 0;
        int status;
        fixed (byte* worldPointer = worldBytes)
        fixed (byte* containerPointer = containerBytes)
        fixed (byte* itemPointer = itemBytes)
        {
            status = operation(
                worldPointer,
                (nuint)worldBytes.Length,
                x,
                y,
                z,
                containerPointer,
                (nuint)containerBytes.Length,
                slot,
                itemPointer,
                (nuint)itemBytes.Length,
                amount,
                &actual
            );
        }

        changed = actual;
        return (EntityContainerWriteStatus)status;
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
            var directory = Path.GetDirectoryName(
                typeof(EndstoneEntityContainerWriteBridge).Assembly.Location
            );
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
