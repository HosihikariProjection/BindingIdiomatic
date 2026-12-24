using System.Runtime.InteropServices;
using System.Text;

namespace Hosihikari.Binding.Endstone;

/// <summary>The Endstone shim's sign-read/write exports over the loaded library.</summary>
/// <remarks>
/// The carrier bootstrap loads the shim for its binding table; opening it by path here only
/// reopens the already-loaded library. The handle is kept for the process: the shim backs
/// every live game object and must not be unloaded.
/// </remarks>
internal sealed unsafe class EndstoneSignBridge : ISignBridge
{
    /// <summary>The shim file name, beside the carrier package, per platform.</summary>
    internal const string ShimFileName = "Hosihikari.Binding.Endstone.Shim.dll";

    private const string UnixShimFileName = "libHosihikari.Binding.Endstone.Shim.so";

    private const string ReadExport = "hosihikari_endstone_sign_read";
    private const string WriteExport = "hosihikari_endstone_sign_write";
    private const string LastErrorExport = "hosihikari_endstone_sign_last_error";

    private const int MaxPayloadBytes = 1 << 20;

    private readonly nint _library;
    private readonly delegate* unmanaged[Cdecl]<
        byte*,
        nuint,
        int,
        int,
        int,
        byte*,
        nuint,
        nuint*,
        int
    > _read;
    private readonly delegate* unmanaged[Cdecl]<byte*, nuint, int, int, int, byte*, nuint, int>
        _write;
    private readonly delegate* unmanaged[Cdecl]<nint> _lastError;

    internal EndstoneSignBridge(string shimPath)
    {
        _library = NativeLibrary.Load(shimPath);
        _read = (delegate* unmanaged[Cdecl]<
            byte*,
            nuint,
            int,
            int,
            int,
            byte*,
            nuint,
            nuint*,
            int
        >)
            NativeLibrary.GetExport(_library, ReadExport);
        _write = (delegate* unmanaged[Cdecl]<byte*, nuint, int, int, int, byte*, nuint, int>)
            NativeLibrary.GetExport(_library, WriteExport);
        _lastError = (delegate* unmanaged[Cdecl]<nint>)
            NativeLibrary.GetExport(_library, LastErrorExport);
    }

    public SignStatus Read(
        string world,
        int x,
        int y,
        int z,
        out string[] frontLines,
        out string[] backLines
    )
    {
        frontLines = [];
        backLines = [];
        var worldBytes = Encoding.UTF8.GetBytes(world);
        nuint required = 0;
        SignStatus status;
        fixed (byte* worldPointer = worldBytes)
        {
            status = (SignStatus)
                _read(worldPointer, (nuint)worldBytes.Length, x, y, z, null, 0, &required);
        }

        if (status != SignStatus.Ok)
        {
            return status;
        }

        if (required == 0 || required > MaxPayloadBytes)
        {
            return SignStatus.InternalError;
        }

        var capacity = (int)required;
        var payload = new byte[capacity];
        nuint length = 0;
        fixed (byte* worldPointer = worldBytes)
        fixed (byte* payloadPointer = payload)
        {
            status = (SignStatus)
                _read(
                    worldPointer,
                    (nuint)worldBytes.Length,
                    x,
                    y,
                    z,
                    payloadPointer,
                    (nuint)capacity,
                    &length
                );
        }

        if (status != SignStatus.Ok)
        {
            return status;
        }

        if (length > (nuint)capacity)
        {
            return SignStatus.InternalError;
        }

        return TryParse(payload, (int)length, out frontLines, out backLines)
            ? SignStatus.Ok
            : SignStatus.InternalError;
    }

    public SignStatus Write(
        string world,
        int x,
        int y,
        int z,
        string[] frontLines,
        string[] backLines
    )
    {
        var payload = EncodeLines(frontLines, backLines);
        if (payload is null || payload.Length > MaxPayloadBytes)
        {
            return SignStatus.InvalidArgument;
        }

        var worldBytes = Encoding.UTF8.GetBytes(world);
        fixed (byte* worldPointer = worldBytes)
        fixed (byte* payloadPointer = payload)
        {
            return (SignStatus)
                _write(
                    worldPointer,
                    (nuint)worldBytes.Length,
                    x,
                    y,
                    z,
                    payloadPointer,
                    (nuint)payload.Length
                );
        }
    }

    private static byte[]? EncodeLines(string[] frontLines, string[] backLines)
    {
        if (frontLines.Length != SignText.LineCount || backLines.Length != SignText.LineCount)
        {
            return null;
        }

        var total = 0;
        for (var index = 0; index < SignText.LineCount; index++)
        {
            total += Encoding.UTF8.GetByteCount(frontLines[index]) + 1;
            total += Encoding.UTF8.GetByteCount(backLines[index]) + 1;
        }

        var payload = new byte[total];
        var offset = 0;
        foreach (var line in frontLines)
        {
            offset += Encoding.UTF8.GetBytes(line, payload.AsSpan(offset));
            payload[offset++] = 0;
        }

        foreach (var line in backLines)
        {
            offset += Encoding.UTF8.GetBytes(line, payload.AsSpan(offset));
            payload[offset++] = 0;
        }

        return payload;
    }

    public string? LastError()
    {
        var pointer = _lastError();
        return pointer == 0 ? null : Marshal.PtrToStringUTF8(pointer);
    }

    private static bool TryParse(
        byte[] payload,
        int length,
        out string[] frontLines,
        out string[] backLines
    )
    {
        frontLines = new string[SignText.LineCount];
        backLines = new string[SignText.LineCount];
        var offset = 0;
        for (var index = 0; index < SignText.LineCount * 2; index++)
        {
            if (offset >= length)
            {
                return false;
            }

            var end = Array.IndexOf(payload, (byte)0, offset, length - offset);
            if (end < 0)
            {
                return false;
            }

            var line = Encoding.UTF8.GetString(payload, offset, end - offset);
            if (index < SignText.LineCount)
            {
                frontLines[index] = line;
            }
            else
            {
                backLines[index - SignText.LineCount] = line;
            }

            offset = end + 1;
        }

        return offset == length;
    }

    /// <summary>The shim next to this assembly, where the carrier package places it.</summary>
    internal static string DefaultPath
    {
        get
        {
            var directory = Path.GetDirectoryName(typeof(EndstoneSignBridge).Assembly.Location);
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
