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
    private const string ReadDecorationExport = "hosihikari_endstone_sign_read_decoration";
    private const string WriteDecorationExport = "hosihikari_endstone_sign_write_decoration";
    private const string LastErrorExport = "hosihikari_endstone_sign_last_error";

    private const int MaxPayloadBytes = 1 << 20;

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeSignDecoration
    {
        public uint FrontColor;
        public uint BackColor;
        public byte FrontGlowing;
        public byte BackGlowing;
        public byte Waxed;
        public byte Reserved;
    }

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
    private readonly delegate* unmanaged[Cdecl]<
        byte*,
        nuint,
        int,
        int,
        int,
        NativeSignDecoration*,
        int
    > _readDecoration;
    private readonly delegate* unmanaged[Cdecl]<
        byte*,
        nuint,
        int,
        int,
        int,
        NativeSignDecoration*,
        byte*,
        nuint,
        int
    > _writeDecoration;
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
        _readDecoration = (delegate* unmanaged[Cdecl]<
            byte*,
            nuint,
            int,
            int,
            int,
            NativeSignDecoration*,
            int
        >)
            NativeLibrary.GetExport(_library, ReadDecorationExport);
        _writeDecoration = (delegate* unmanaged[Cdecl]<
            byte*,
            nuint,
            int,
            int,
            int,
            NativeSignDecoration*,
            byte*,
            nuint,
            int
        >)
            NativeLibrary.GetExport(_library, WriteDecorationExport);
        _lastError = (delegate* unmanaged[Cdecl]<nint>)
            NativeLibrary.GetExport(_library, LastErrorExport);
    }

    public SignStatus Read(
        string world,
        int x,
        int y,
        int z,
        out string[] frontLines,
        out string[] backLines,
        out SignDecoration decoration
    )
    {
        frontLines = [];
        backLines = [];
        decoration = SignDecoration.Default;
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

        if (!TryParse(payload, (int)length, out frontLines, out backLines))
        {
            return SignStatus.InternalError;
        }

        NativeSignDecoration nativeDecoration = default;
        SignStatus decorationStatus;
        fixed (byte* worldPointer = worldBytes)
        {
            decorationStatus = (SignStatus)
                _readDecoration(
                    worldPointer,
                    (nuint)worldBytes.Length,
                    x,
                    y,
                    z,
                    &nativeDecoration
                );
        }

        if (decorationStatus != SignStatus.Ok)
        {
            return decorationStatus;
        }

        if (
            nativeDecoration.FrontColor > SignDecoration.MaxColor
            || nativeDecoration.BackColor > SignDecoration.MaxColor
            || nativeDecoration.FrontGlowing > 1
            || nativeDecoration.BackGlowing > 1
            || nativeDecoration.Waxed > 1
        )
        {
            return SignStatus.InternalError;
        }

        decoration = new SignDecoration(
            (int)nativeDecoration.FrontColor,
            (int)nativeDecoration.BackColor,
            nativeDecoration.FrontGlowing != 0,
            nativeDecoration.BackGlowing != 0,
            nativeDecoration.Waxed != 0
        );
        return SignStatus.Ok;
    }

    public SignStatus Write(
        string world,
        int x,
        int y,
        int z,
        string[] frontLines,
        string[] backLines,
        SignDecoration? decoration
    )
    {
        var payload = EncodeLines(frontLines, backLines);
        if (payload is null || payload.Length > MaxPayloadBytes)
        {
            return SignStatus.InvalidArgument;
        }

        var worldBytes = Encoding.UTF8.GetBytes(world);
        if (decoration is null)
        {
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

        var nativeDecoration = new NativeSignDecoration
        {
            FrontColor = (uint)decoration.FrontColor,
            BackColor = (uint)decoration.BackColor,
            FrontGlowing = decoration.FrontGlowing ? (byte)1 : (byte)0,
            BackGlowing = decoration.BackGlowing ? (byte)1 : (byte)0,
            Waxed = decoration.Waxed ? (byte)1 : (byte)0,
            Reserved = 0,
        };
        fixed (byte* worldPointer = worldBytes)
        fixed (byte* payloadPointer = payload)
        {
            return (SignStatus)
                _writeDecoration(
                    worldPointer,
                    (nuint)worldBytes.Length,
                    x,
                    y,
                    z,
                    &nativeDecoration,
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
