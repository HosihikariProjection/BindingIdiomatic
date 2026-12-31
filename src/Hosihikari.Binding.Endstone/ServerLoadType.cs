namespace Hosihikari.Binding.Endstone;

/// <summary>Why the server completed a load.</summary>
/// <remarks>The values match Endstone's <c>ServerLoadEvent::LoadType</c> one to one.</remarks>
public enum ServerLoadType
{
    /// <summary>The initial server startup completed.</summary>
    Startup = 0,

    /// <summary>A server reload completed.</summary>
    Reload = 1,
}
