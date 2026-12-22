namespace Hosihikari.Binding.Endstone;

/// <summary>The game mode a player can be in, mirroring the native enum.</summary>
/// <remarks>The values match Endstone's <c>GameMode</c> one to one.</remarks>
public enum GameMode
{
    /// <summary>Normal survival gameplay.</summary>
    Survival = 0,

    /// <summary>Creative mode with flight and unrestricted building.</summary>
    Creative = 1,

    /// <summary>Adventure mode with limited block interaction.</summary>
    Adventure = 2,

    /// <summary>Spectator mode: invisible and able to fly through blocks.</summary>
    Spectator = 3,
}
