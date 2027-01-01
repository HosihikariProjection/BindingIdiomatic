using InteropServerListPingEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ServerListPingEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A server list ping is being answered.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// writable fields are written back to the carrier's response; cancelling suppresses the ping
/// response. Endstone dispatches this event asynchronously, so handlers may run on a network
/// thread rather than the server thread.
/// </remarks>
public sealed class ServerListPingEvent : IInteropBridge<InteropServerListPingEvent>
{
    private InteropServerListPingEvent? _interop;

    private ServerListPingEvent(InteropServerListPingEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ServerListPingEvent From(
        InteropServerListPingEvent interop,
        BindingScope scope
    )
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ServerListPingEvent(interop);
    }

    /// <inheritdoc/>
    public InteropServerListPingEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ServerListPingEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The message of the day shown in the server list.</summary>
    public string Motd
    {
        get => Interop.getMotd();
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            Interop.setMotd(value);
        }
    }

    /// <summary>The number of players reported in the server list.</summary>
    public int NumPlayers
    {
        get => Interop.getNumPlayers();
        set => Interop.setNumPlayers(value);
    }

    /// <summary>The maximum number of players reported in the server list.</summary>
    public int MaxPlayers
    {
        get => Interop.getMaxPlayers();
        set => Interop.setMaxPlayers(value);
    }

    /// <summary>The level name shown in the server list.</summary>
    public string LevelName
    {
        get => Interop.getLevelName();
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            Interop.setLevelName(value);
        }
    }

    /// <summary>The Minecraft version string reported in the server list.</summary>
    public string MinecraftVersionNetwork
    {
        get => Interop.getMinecraftVersionNetwork();
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            Interop.setMinecraftVersionNetwork(value);
        }
    }

    /// <summary>The game mode reported in the server list.</summary>
    public GameMode GameMode
    {
        get => (GameMode)Interop.getGameMode();
        set => Interop.setGameMode((int)value);
    }

    /// <summary>The network protocol version.</summary>
    public int NetworkProtocolVersion => Interop.getNetworkProtocolVersion();

    /// <summary>The unique server GUID.</summary>
    public string ServerGuid => Interop.getServerGuid();

    /// <summary>The local IPv4 port.</summary>
    public int LocalPort => Interop.getLocalPort();

    /// <summary>The local IPv6 port.</summary>
    public int LocalPortV6 => Interop.getLocalPortV6();

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Suppresses the ping response.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
