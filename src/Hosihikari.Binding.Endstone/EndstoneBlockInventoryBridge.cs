using System.Runtime.InteropServices;
using System.Text;

namespace Hosihikari.Binding.Endstone;

/// <summary>The Endstone shim's block-inventory exports over the loaded library.</summary>
/// <remarks>
/// The carrier bootstrap loads the shim for its binding table; opening it by path here only
/// reopens the already-loaded library. The handle is kept for the process: the shim backs
/// every live game object and must not be unloaded.
/// </remarks>
internal sealed unsafe class EndstoneBlockInventoryBridge : IBlockInventoryBridge
{
    /// <summary>The shim file name, beside the carrier package, per platform.</summary>
    internal const string ShimFileName = "Hosihikari.Binding.Endstone.Shim.dll";

    private const string UnixShimFileName = "libHosihikari.Binding.Endstone.Shim.so";

    private const string AddExport = "hosihikari_endstone_block_inventory_add";
    private const string RemoveExport = "hosihikari_endstone_block_inventory_remove";
    private const string LastErrorExport = "hosihikari_endstone_block_inventory_last_error";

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
        int*,
        int
    > _remove;
    private readonly delegate* unmanaged[Cdecl]<nint> _lastError;

    internal EndstoneBlockInventoryBridge(string shimPath)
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
            int*,
            int
        >)
            NativeLibrary.GetExport(_library, RemoveExport);
        _lastError = (delegate* unmanaged[Cdecl]<nint>)
            NativeLibrary.GetExport(_library, LastErrorExport);
    }

    public BlockInventoryStatus Add(
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount,
        out int changed
    ) => Invoke(_add, world, x, y, z, itemType, amount, out changed);

    public BlockInventoryStatus Remove(
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount,
        out int changed
    ) => Invoke(_remove, world, x, y, z, itemType, amount, out changed);

    private static BlockInventoryStatus Invoke(
        delegate* unmanaged[Cdecl]<byte*, nuint, int, int, int, byte*, nuint, int, int*, int> operation,
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount,
        out int changed
    )
    {
        var worldBytes = Encoding.UTF8.GetBytes(world);
        var itemBytes = Encoding.UTF8.GetBytes(itemType);
        var actual = 0;
        int status;
        fixed (byte* worldPointer = worldBytes)
        fixed (byte* itemPointer = itemBytes)
        {
            status = operation(
                worldPointer,
                (nuint)worldBytes.Length,
                x,
                y,
                z,
                itemPointer,
                (nuint)itemBytes.Length,
                amount,
                &actual
            );
        }

        changed = actual;
        return (BlockInventoryStatus)status;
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
            var directory = Path.GetDirectoryName(typeof(EndstoneBlockInventoryBridge).Assembly.Location);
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
