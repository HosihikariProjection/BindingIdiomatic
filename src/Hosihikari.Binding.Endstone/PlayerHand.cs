namespace Hosihikari.Binding.Endstone;

/// <summary>The hand a player used, mirroring the native equipment slot values.</summary>
/// <remarks>
/// The values match Endstone's <c>EquipmentSlot</c> values for the two hands. Events that only
/// report a hand use these two members.
/// </remarks>
public enum PlayerHand
{
    /// <summary>The player's main hand.</summary>
    MainHand = 0,

    /// <summary>The player's off hand.</summary>
    OffHand = 1,
}
