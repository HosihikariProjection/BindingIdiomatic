namespace Hosihikari.Binding.Endstone;

/// <summary>Adds and removes items in an entity-owned container.</summary>
/// <remarks>
/// <para>
/// The container is resolved by dimension name and block coordinates. Armor stands use
/// <c>minecraft:armor_stand</c> with the CoreProtect equipment slots feet <c>0</c>, legs
/// <c>1</c>, chest <c>2</c>, head <c>3</c>, main hand <c>4</c> and off hand <c>5</c>; item
/// frames use <c>minecraft:item_frame</c> or <c>minecraft:glow_item_frame</c> with slot
/// <c>0</c>. A change made here does not raise a player container transaction event.
/// </para>
/// <para>
/// Operations are partial: an occupied slot holding another item, a full slot or a short
/// request changes what it can and returns the actual count. A position without the matching
/// armor stand or item frame changes nothing and returns zero. An item frame holds one item,
/// so adding places one item into an empty frame and removing clears a matching item.
/// </para>
/// <para>
/// Call these methods on the server thread. World names are <c>Overworld</c>, <c>Nether</c> and
/// <c>TheEnd</c>, matched case-insensitively. Container types accept the namespaced names above
/// and their bare keys; item types are identifiers such as <c>minecraft:dirt</c>, and a bare key
/// uses the <c>minecraft</c> namespace. Stacks are matched by item type only.
/// </para>
/// </remarks>
public static class EntityContainers
{
    private const string ArmorStandType = "minecraft:armor_stand";
    private const string ItemFrameType = "minecraft:item_frame";
    private const string GlowItemFrameType = "minecraft:glow_item_frame";
    private const int ArmorStandSlotCount = 6;
    private const int ItemFrameSlot = 0;

    private static readonly object Gate = new();
    private static IEntityContainerWriteBridge? s_bridge;

    internal static IEntityContainerWriteBridge? BridgeOverride { get; set; }

    /// <summary>Adds up to <paramref name="amount"/> items to the entity container slot.</summary>
    /// <returns>The number of items actually added, between zero and <paramref name="amount"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// The world, container type or item type is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The world, container type or item type is empty, the world, container type or item type
    /// is unknown, or the item type is not an item (for example <c>minecraft:air</c>).
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="amount"/> is negative, or <paramref name="slot"/> is outside the
    /// container's slots (armor stand <c>0..5</c>, item frame <c>0</c>).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Called off the server thread, or the native operation failed.
    /// </exception>
    public static int Add(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount
    ) => Change(world, x, y, z, containerType, slot, itemType, amount, add: true);

    /// <summary>Removes up to <paramref name="amount"/> items from the entity container slot.</summary>
    /// <returns>The number of items actually removed, between zero and <paramref name="amount"/>.</returns>
    /// <exception cref="ArgumentNullException">
    /// The world, container type or item type is null.
    /// </exception>
    /// <exception cref="ArgumentException">
    /// The world, container type or item type is empty, the world, container type or item type
    /// is unknown, or the item type is not an item (for example <c>minecraft:air</c>).
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">
    /// <paramref name="amount"/> is negative, or <paramref name="slot"/> is outside the
    /// container's slots (armor stand <c>0..5</c>, item frame <c>0</c>).
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Called off the server thread, or the native operation failed.
    /// </exception>
    public static int Remove(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount
    ) => Change(world, x, y, z, containerType, slot, itemType, amount, add: false);

    private static int Change(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount,
        bool add
    )
    {
        ArgumentNullException.ThrowIfNull(world);
        ArgumentNullException.ThrowIfNull(containerType);
        ArgumentNullException.ThrowIfNull(itemType);
        if (string.IsNullOrWhiteSpace(world))
        {
            throw new ArgumentException("The world name cannot be empty.", nameof(world));
        }

        if (string.IsNullOrWhiteSpace(containerType))
        {
            throw new ArgumentException("The container type cannot be empty.", nameof(containerType));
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

        var normalizedType = NormalizeContainerType(containerType, slot);
        var bridge = BridgeOverride ?? ResolveBridge();
        int changed;
        var status = add
            ? bridge.Add(
                world,
                x,
                y,
                z,
                normalizedType,
                slot,
                itemType,
                amount,
                out changed
            )
            : bridge.Remove(
                world,
                x,
                y,
                z,
                normalizedType,
                slot,
                itemType,
                amount,
                out changed
            );
        return status switch
        {
            EntityContainerWriteStatus.Ok => changed,
            EntityContainerWriteStatus.NotFound => 0,
            _ => throw Failure(status, world, containerType, itemType, bridge.LastError()),
        };
    }

    private static string NormalizeContainerType(string containerType, int slot)
    {
        var normalized = containerType.Trim().ToLowerInvariant();
        if (!normalized.Contains(':'))
        {
            normalized = "minecraft:" + normalized;
        }

        switch (normalized)
        {
            case ArmorStandType:
                if (slot < 0 || slot >= ArmorStandSlotCount)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(slot),
                        slot,
                        "Armor stand slots are 0 through 5."
                    );
                }

                return normalized;
            case ItemFrameType:
            case GlowItemFrameType:
                if (slot != ItemFrameSlot)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(slot),
                        slot,
                        "An item frame only has slot 0."
                    );
                }

                return normalized;
            default:
                throw new ArgumentException(
                    $"Unknown entity container type '{containerType}'. Expected minecraft:armor_stand, minecraft:item_frame, or minecraft:glow_item_frame.",
                    nameof(containerType)
                );
        }
    }

    private static IEntityContainerWriteBridge ResolveBridge()
    {
        lock (Gate)
        {
            return s_bridge ??= new EndstoneEntityContainerWriteBridge(
                EndstoneEntityContainerWriteBridge.DefaultPath
            );
        }
    }

    private static Exception Failure(
        EntityContainerWriteStatus status,
        string world,
        string containerType,
        string itemType,
        string? detail
    )
    {
        var suffix = string.IsNullOrEmpty(detail) ? string.Empty : $" {detail}";
        return status switch
        {
            EntityContainerWriteStatus.InvalidArgument => new ArgumentException(
                $"The entity container request is not valid.{suffix}"
            ),
            EntityContainerWriteStatus.UnknownWorld => new ArgumentException(
                $"Unknown world '{world}'. Expected Overworld, Nether, or TheEnd.{suffix}",
                nameof(world)
            ),
            EntityContainerWriteStatus.UnknownItem => new ArgumentException(
                $"Unknown item type '{itemType}'.{suffix}",
                nameof(itemType)
            ),
            EntityContainerWriteStatus.WrongThread => new InvalidOperationException(
                $"Entity containers can only be changed on the server thread.{suffix}"
            ),
            EntityContainerWriteStatus.InternalError => new InvalidOperationException(
                $"The entity container operation failed.{suffix}"
            ),
            _ => new InvalidOperationException(
                $"The entity container operation for '{containerType}' returned status {(int)status}.{suffix}"
            ),
        };
    }
}
