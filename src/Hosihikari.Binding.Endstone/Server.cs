using System.Reflection;
using System.Runtime.CompilerServices;
using InteropNativeMethods = global::Hosihikari.Binding.Endstone.Interop.NativeMethods;

namespace Hosihikari.Binding.Endstone;

/// <summary>The running server.</summary>
/// <remarks>
/// The shim generates no disposer for a host-owned Endstone object, and <c>Server.Create</c> is a
/// stub, so an instance is always borrowed and the host decides its lifetime. There is no owned
/// counterpart, hence no <see cref="IDisposable"/>.
/// </remarks>
public sealed class Server : IInteropBridge<InteropServer>
{
    private InteropServer? _interop;

    private Server(InteropServer interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper, reusing the instance already registered for the server.</summary>
    /// <param name="interop">The wrapper to bridge.</param>
    /// <param name="scope">The scope owning the identity registry.</param>
    public static Server From(InteropServer interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        var identities =
            BindingScope.Require(scope).Identities
            ?? throw new InvalidOperationException("The scope does not track identities.");

        var generation = scope.Generations?.GenerationOf(interop.Handle) ?? 0;
        var existing = identities.TryGet<Server>(interop.Handle, generation);
        if (existing is not null)
        {
            existing.Absorb(interop);
            return existing;
        }

        var created = new Server(interop);
        identities.GetOrAdd(interop.Handle, generation, () => created);
        return created;
    }

    /// <inheritdoc/>
    public InteropServer Interop => _interop ?? throw new ObjectDisposedException(nameof(Server));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <inheritdoc/>
    /// <summary>The server name.</summary>
    public string Name => Interop.getName();

    /// <summary>The server version.</summary>
    public string Version => Interop.getVersion();

    /// <summary>The Minecraft version.</summary>
    public string MinecraftVersion => Interop.getMinecraftVersion();

    /// <summary>The protocol version.</summary>
    public int ProtocolVersion => Interop.getProtocolVersion();

    /// <summary>The IPv4 port.</summary>
    public int Port => Interop.getPort();

    /// <summary>The IPv6 port.</summary>
    public int PortV6 => Interop.getPortV6();

    /// <summary>The maximum player count.</summary>
    public int MaxPlayers => Interop.getMaxPlayers();

    /// <summary>Whether online mode is required.</summary>
    public bool OnlineMode => Interop.getOnlineMode();

    /// <summary>Whether the current thread is the primary thread.</summary>
    public bool IsPrimaryThread => Interop.isPrimaryThread();

    /// <summary>The server start time.</summary>
    public long StartTime => Interop.getStartTime();

    /// <summary>Average ticks per second.</summary>
    public float AverageTicksPerSecond => Interop.getAverageTicksPerSecond();

    /// <summary>Average milliseconds per tick.</summary>
    public float AverageMillisecondsPerTick => Interop.getAverageMillisecondsPerTick();

    /// <summary>Average tick usage.</summary>
    public float AverageTickUsage => Interop.getAverageTickUsage();

    /// <summary>Current ticks per second.</summary>
    public float CurrentTicksPerSecond => Interop.getCurrentTicksPerSecond();

    /// <summary>Current milliseconds per tick.</summary>
    public float CurrentMillisecondsPerTick => Interop.getCurrentMillisecondsPerTick();

    /// <summary>Current tick usage.</summary>
    public float CurrentTickUsage => Interop.getCurrentTickUsage();

    /// <summary>The connected players, registered on the caller's scope.</summary>
    /// <remarks>Rebuilt per read; the elements are borrowed views, not copies.</remarks>
    public IReadOnlyList<Player> OnlinePlayers => GetOnlinePlayers(null);

    /// <summary>The connected players, registered on an explicit scope.</summary>
    /// <param name="scope">The scope that owns the returned identities.</param>
    public IReadOnlyList<Player> GetOnlinePlayers(BindingScope? scope)
    {
        var handles = Interop.getOnlinePlayers();
        if (handles.Length == 0)
        {
            return Array.Empty<Player>();
        }

        var owner = scope ?? CallerScope();
        var players = new Player[handles.Length];
        for (var index = 0; index < handles.Length; index++)
        {
            players[index] = Player.From(InteropPlayer.Borrow(handles[index]), owner);
        }

        return players;
    }

    /// <summary>The ban list.</summary>
    public PlayerBanList BanList => Interop.getBanList();

    /// <summary>The IP ban list.</summary>
    public IpBanList IpBanList => Interop.getIpBanList();

    /// <summary>The command sender for the console.</summary>
    public ConsoleCommandSender CommandSender => Interop.getCommandSender();

    /// <summary>The command map the server dispatches through.</summary>
    /// <remarks>The map is a host-owned singleton; the wrapper is borrowed.</remarks>
    public CommandMap GetCommandMap() =>
        CommandMap.From(InteropCommandMap.Borrow(InteropNativeMethods.GetCommandMap()));

    /// <summary>The item factory.</summary>
    public ItemFactory ItemFactory => Interop.getItemFactory();

    /// <summary>The language.</summary>
    public Language Language => Interop.getLanguage();

    /// <summary>The welcome message logged at startup.</summary>
    public string Level => Interop.getLevel()?.getName() ?? "";

    /// <summary>The logger.</summary>
    public Logger Logger => Interop.getLogger();

    /// <summary>The plugin manager.</summary>
    public PluginManager PluginManager => Interop.getPluginManager();

    /// <summary>The scheduler.</summary>
    public Scheduler Scheduler => Interop.getScheduler();

    /// <summary>The service manager.</summary>
    public ServiceManager ServiceManager => Interop.getServiceManager();

    /// <summary>Looks a player up by name, registered on the caller's scope.</summary>
    /// <param name="name">The player's name.</param>
    public Player? this[string name] => GetPlayer(name, null);

    /// <summary>Looks a player up by UUID, registered on the caller's scope.</summary>
    /// <param name="id">The player's UUID.</param>
    public Player? this[UUID id] => GetPlayer(id, null);

    /// <summary>Looks a player up by name on an explicit scope.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="scope">The scope that owns the returned identity.</param>
    public Player? GetPlayer(string name, BindingScope? scope)
    {
        ArgumentNullException.ThrowIfNull(name);
        var wrapper = Interop.getPlayer(name);
        return wrapper is null ? null : Player.From(wrapper, scope ?? CallerScope());
    }

    /// <summary>Looks a player up by UUID on an explicit scope.</summary>
    /// <param name="id">The player's UUID.</param>
    /// <param name="scope">The scope that owns the returned identity.</param>
    public Player? GetPlayer(UUID id, BindingScope? scope)
    {
        ArgumentNullException.ThrowIfNull(id);
        var wrapper = Interop.getPlayer(id.Interop);
        return wrapper is null ? null : Player.From(wrapper, scope ?? CallerScope());
    }

    /// <summary>
    /// The caller's default scope. Kept out of line because Assembly.GetCallingAssembly is
    /// unreliable once the getter is inlined.
    /// </summary>
    [MethodImpl(MethodImplOptions.NoInlining)]
    private static BindingScope CallerScope() => BindingScope.For(Assembly.GetCallingAssembly());

    /// <summary>Broadcasts a raw message.</summary>
    public void Broadcast(Binding.Endstone.Interop.Variant_228e24a8 message) =>
        Interop.broadcastMessage(message);

    /// <summary>Broadcasts a message to players with a permission.</summary>
    public void Broadcast(Binding.Endstone.Interop.Variant_228e24a8 message, string permission) =>
        Interop.broadcast(message, permission);

    /// <summary>Runs a command as a sender.</summary>
    /// <returns>Whether the command succeeded.</returns>
    public bool DispatchCommand(CommandSender sender, string commandLine)
    {
        ArgumentNullException.ThrowIfNull(sender);
        return Interop.dispatchCommand(sender.Interop, commandLine);
    }

    /// <summary>Reloads the server.</summary>
    public void Reload() => Interop.reload();

    /// <summary>Reloads server data.</summary>
    public void ReloadData() => Interop.reloadData();

    /// <summary>Sets the maximum player count.</summary>
    public void SetMaxPlayers(int maxPlayers) => Interop.setMaxPlayers(max_players: maxPlayers);

    /// <summary>Shuts the server down.</summary>
    public void Shutdown() => Interop.shutdown();

    /// <summary>Invalidates this instance. The native server is untouched.</summary>
    public void Dispose() => _interop = null;

    private void Absorb(InteropServer incoming)
    {
        if (ReferenceEquals(incoming, _interop))
        {
            return;
        }

        if (!ReferenceEquals(incoming, _interop))
        {
            _interop = incoming;
        }
    }
}
