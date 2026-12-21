namespace Hosihikari.Binding.Endstone;

/// <summary>The block-inventory status codes returned by the Endstone shim.</summary>
internal enum BlockInventoryStatus
{
    Ok = 0,
    InvalidArgument = 1,
    UnknownWorld = 2,
    NotContainer = 3,
    UnknownItem = 4,
    WrongThread = 5,
    InternalError = 6,
}

/// <summary>The native block-inventory operations, behind a seam for tests.</summary>
internal interface IBlockInventoryBridge
{
    BlockInventoryStatus Add(
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount,
        out int changed
    );

    BlockInventoryStatus Remove(
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount,
        out int changed
    );

    string? LastError();
}
