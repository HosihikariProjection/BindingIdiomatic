namespace Hosihikari.Binding.Endstone;

/// <summary>The entity-container write status codes returned by the Endstone shim.</summary>
internal enum EntityContainerWriteStatus
{
    Ok = 0,
    InvalidArgument = 1,
    UnknownWorld = 2,
    NotFound = 3,
    UnknownItem = 4,
    WrongThread = 5,
    InternalError = 6,
}

/// <summary>The native entity-container write operations, behind a seam for tests.</summary>
internal interface IEntityContainerWriteBridge
{
    EntityContainerWriteStatus Add(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount,
        out int changed
    );

    EntityContainerWriteStatus Remove(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount,
        out int changed
    );

    string? LastError();
}
