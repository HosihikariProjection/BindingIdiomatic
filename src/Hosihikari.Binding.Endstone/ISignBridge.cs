namespace Hosihikari.Binding.Endstone;

/// <summary>The sign-status codes returned by the Endstone shim.</summary>
internal enum SignStatus
{
    Ok = 0,
    InvalidArgument = 1,
    UnknownWorld = 2,
    NotSign = 3,
    WrongThread = 5,
    InternalError = 6,
}

/// <summary>The native sign read/write, behind a seam for tests.</summary>
internal interface ISignBridge
{
    SignStatus Read(
        string world,
        int x,
        int y,
        int z,
        out string[] frontLines,
        out string[] backLines
    );

    SignStatus Write(
        string world,
        int x,
        int y,
        int z,
        string[] frontLines,
        string[] backLines
    );

    string? LastError();
}
