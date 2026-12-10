namespace Hosihikari.Binding.Endstone;

/// <summary>How much the engine trusts a command sender, mirroring the native enum.</summary>
/// <remarks>
/// The values match the runtime one to one. The console reports <see cref="Console"/>; a player
/// raised to operator reports <see cref="Operator"/>; everyone else is <see cref="Default"/>.
/// </remarks>
public enum PermissionLevel
{
    /// <summary>An ordinary player.</summary>
    Default = 0,

    /// <summary>An operator of the server.</summary>
    Operator = 1,

    /// <summary>The server console itself.</summary>
    Console = 2,
}
