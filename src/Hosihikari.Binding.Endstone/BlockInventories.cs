namespace Hosihikari.Binding.Endstone;

/// <summary>Adds and removes items in the inventory of a container block.</summary>
/// <remarks>
/// <para>
/// The block is resolved by dimension name and block coordinates, and its Bedrock container is
/// changed directly. A change made here does not raise a player container transaction event.
/// </para>
/// <para>
/// Operations are partial: a full container or a short supply moves what it can and returns the
/// actual count. A position that is not a container, or has no container block entity, changes
/// nothing and returns zero.
/// </para>
/// <para>
/// Call these methods on the server thread. World names are <c>Overworld</c>, <c>Nether</c> and
/// <c>TheEnd</c>, matched case-insensitively. Item types are identifiers such as
/// <c>minecraft:dirt</c>; a bare key uses the <c>minecraft</c> namespace. Stacks are matched by
/// item type only.
/// </para>
/// </remarks>
public static class BlockInventories
{
    private static readonly object Gate = new();
    private static IBlockInventoryBridge? s_bridge;

    internal static IBlockInventoryBridge? BridgeOverride { get; set; }

    /// <summary>Adds up to <paramref name="amount"/> items to the container at the given block.</summary>
    /// <returns>The number of items actually added, between zero and <paramref name="amount"/>.</returns>
    /// <exception cref="ArgumentNullException">The world or item type is null.</exception>
    /// <exception cref="ArgumentException">
    /// The world or item type is empty, the world or item type is unknown, or the item type is
    /// not a placeable item (for example <c>minecraft:air</c>).
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="amount"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">
    /// Called off the server thread, or the native operation failed.
    /// </exception>
    public static int Add(string world, int x, int y, int z, string itemType, int amount) =>
        Change(world, x, y, z, itemType, amount, add: true);

    /// <summary>Removes up to <paramref name="amount"/> items from the container at the given block.</summary>
    /// <returns>The number of items actually removed, between zero and <paramref name="amount"/>.</returns>
    /// <exception cref="ArgumentNullException">The world or item type is null.</exception>
    /// <exception cref="ArgumentException">
    /// The world or item type is empty, the world or item type is unknown, or the item type is
    /// not an item (for example <c>minecraft:air</c>).
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException"><paramref name="amount"/> is negative.</exception>
    /// <exception cref="InvalidOperationException">
    /// Called off the server thread, or the native operation failed.
    /// </exception>
    public static int Remove(string world, int x, int y, int z, string itemType, int amount) =>
        Change(world, x, y, z, itemType, amount, add: false);

    private static int Change(
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount,
        bool add
    )
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(itemType);
        if (string.IsNullOrWhiteSpace(world))
        {
            throw new ArgumentException("The world name cannot be empty.", nameof(world));
        }

        if (string.IsNullOrWhiteSpace(itemType))
        {
            throw new ArgumentException("The item type cannot be empty.", nameof(itemType));
        }

        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                amount,
                "The amount cannot be negative."
            );
        }

        var bridge = BridgeOverride ?? ResolveBridge();
        int changed;
        var status = add
            ? bridge.Add(world, x, y, z, itemType, amount, out changed)
            : bridge.Remove(world, x, y, z, itemType, amount, out changed);
        return status switch
        {
            BlockInventoryStatus.Ok => changed,
            BlockInventoryStatus.NotContainer => 0,
            _ => throw Failure(status, world, itemType, bridge.LastError()),
        };
    }

    private static IBlockInventoryBridge ResolveBridge()
    {
        lock (Gate)
        {
            return s_bridge ??= new EndstoneBlockInventoryBridge(
                EndstoneBlockInventoryBridge.DefaultPath
            );
        }
    }

    private static Exception Failure(
        BlockInventoryStatus status,
        string world,
        string itemType,
        string? detail
    )
    {
        var suffix = string.IsNullOrEmpty(detail) ? string.Empty : $" {detail}";
        return status switch
        {
            BlockInventoryStatus.InvalidArgument => new ArgumentException(
                $"The world or item type is not valid.{suffix}"
            ),
            BlockInventoryStatus.UnknownWorld => new ArgumentException(
                $"Unknown world '{world}'. Expected Overworld, Nether, or TheEnd.{suffix}",
                nameof(world)
            ),
            BlockInventoryStatus.UnknownItem => new ArgumentException(
                $"Unknown item type '{itemType}'.{suffix}",
                nameof(itemType)
            ),
            BlockInventoryStatus.WrongThread => new InvalidOperationException(
                $"Block inventories can only be changed on the server thread.{suffix}"
            ),
            BlockInventoryStatus.InternalError => new InvalidOperationException(
                $"The block inventory operation failed.{suffix}"
            ),
            _ => new InvalidOperationException(
                $"The block inventory operation returned status {(int)status}.{suffix}"
            ),
        };
    }
}
