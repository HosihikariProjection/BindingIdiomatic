namespace Hosihikari.Binding.Endstone;

/// <summary>What the player did to trigger an interaction, mirroring the native enum.</summary>
/// <remarks>
/// The values match the runtime one to one. Air actions carry no block; read
/// <see cref="PlayerInteractEvent.HasBlock"/> before using the block properties.
/// </remarks>
public enum PlayerInteractAction
{
    /// <summary>The player left-clicked a block.</summary>
    LeftClickBlock = 0,

    /// <summary>The player right-clicked a block.</summary>
    RightClickBlock = 1,

    /// <summary>The player left-clicked into the air.</summary>
    LeftClickAir = 2,

    /// <summary>The player right-clicked into the air.</summary>
    RightClickAir = 3,
}
