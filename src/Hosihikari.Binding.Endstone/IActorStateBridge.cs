namespace Hosihikari.Binding.Endstone;

/// <summary>The actor-state status codes returned by the Endstone shim.</summary>
internal enum ActorStateStatus
{
    Ok = 0,
    InvalidArgument = 1,
    WrongThread = 5,
    InternalError = 6,
}

/// <summary>The native actor-state read, behind a seam for tests.</summary>
internal interface IActorStateBridge
{
    ActorStateStatus Read(nint actor, out bool sheared, out bool leashed);

    string? LastError();
}
