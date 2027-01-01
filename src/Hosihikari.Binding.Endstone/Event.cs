using InteropEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.Event;

namespace Hosihikari.Binding.Endstone;

/// <summary>An event being dispatched to a handler.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it and is
/// not tracked by the identity registry.
/// </remarks>
public sealed class Event : IInteropBridge<InteropEvent>
{
    private InteropEvent? _interop;
    private readonly BindingScope _scope;

    private Event(InteropEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static Event From(InteropEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new Event(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropEvent Interop => _interop ?? throw new ObjectDisposedException(nameof(Event));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The carrier's event name.</summary>
    public string Name => Interop.getEventName();

    /// <summary>Whether the carrier dispatches the event asynchronously.</summary>
    public bool IsAsynchronous => Interop.isAsynchronous();

    /// <summary>The event as a player-join event, or <see langword="null"/> for another type.</summary>
    public PlayerJoinEvent? AsPlayerJoin() =>
        Interop.TryAsPlayerJoinEvent() is { } value ? PlayerJoinEvent.From(value, _scope) : null;

    /// <summary>The event as a player-quit event, or <see langword="null"/> for another type.</summary>
    public PlayerQuitEvent? AsPlayerQuit() =>
        Interop.TryAsPlayerQuitEvent() is { } value ? PlayerQuitEvent.From(value, _scope) : null;

    /// <summary>The event as a player-chat event, or <see langword="null"/> for another type.</summary>
    public PlayerChatEvent? AsPlayerChat() =>
        Interop.TryAsPlayerChatEvent() is { } value ? PlayerChatEvent.From(value, _scope) : null;

    /// <summary>The event as a player-command event, or <see langword="null"/> for another type.</summary>
    public PlayerCommandEvent? AsPlayerCommand() =>
        Interop.TryAsPlayerCommandEvent() is { } value
            ? PlayerCommandEvent.From(value, _scope)
            : null;

    /// <summary>The event as a block event, or <see langword="null"/> for another type.</summary>
    public BlockEvent? AsBlockEvent() =>
        Interop.TryAsBlockEvent() is { } value ? BlockEvent.From(value, _scope) : null;

    /// <summary>The event as a block-break event, or <see langword="null"/> for another type.</summary>
    public BlockBreakEvent? AsBlockBreak() =>
        Interop.TryAsBlockBreakEvent() is { } value ? BlockBreakEvent.From(value, _scope) : null;

    /// <summary>The event as a block-place event, or <see langword="null"/> for another type.</summary>
    public BlockPlaceEvent? AsBlockPlace() =>
        Interop.TryAsBlockPlaceEvent() is { } value ? BlockPlaceEvent.From(value, _scope) : null;

    /// <summary>The event as a player-interact event, or <see langword="null"/> for another type.</summary>
    public PlayerInteractEvent? AsPlayerInteract() =>
        Interop.TryAsPlayerInteractEvent() is { } value
            ? PlayerInteractEvent.From(value, _scope)
            : null;

    /// <summary>The event as a player-interact-actor event, or <see langword="null"/> for another type.</summary>
    public PlayerInteractActorEvent? AsPlayerInteractActor() =>
        Interop.TryAsPlayerInteractActorEvent() is { } value
            ? PlayerInteractActorEvent.From(value, _scope)
            : null;

    /// <summary>The event as a player-respawn event, or <see langword="null"/> for another type.</summary>
    public PlayerRespawnEvent? AsPlayerRespawn() =>
        Interop.TryAsPlayerRespawnEvent() is { } value
            ? PlayerRespawnEvent.From(value, _scope)
            : null;

    /// <summary>The event as a player-game-mode-change event, or <see langword="null"/> for another type.</summary>
    public PlayerGameModeChangeEvent? AsPlayerGameModeChange() =>
        Interop.TryAsPlayerGameModeChangeEvent() is { } value
            ? PlayerGameModeChangeEvent.From(value, _scope)
            : null;

    /// <summary>The event as a player-kick event, or <see langword="null"/> for another type.</summary>
    public PlayerKickEvent? AsPlayerKick() =>
        Interop.TryAsPlayerKickEvent() is { } value ? PlayerKickEvent.From(value, _scope) : null;

    /// <summary>The event as a player-login event, or <see langword="null"/> for another type.</summary>
    public PlayerLoginEvent? AsPlayerLogin() =>
        Interop.TryAsPlayerLoginEvent() is { } value ? PlayerLoginEvent.From(value, _scope) : null;

    /// <summary>The event as a player-move event, or <see langword="null"/> for another type.</summary>
    public PlayerMoveEvent? AsPlayerMove() =>
        Interop.TryAsPlayerMoveEvent() is { } value ? PlayerMoveEvent.From(value, _scope) : null;

    /// <summary>The event as a player-teleport event, or <see langword="null"/> for another type.</summary>
    public PlayerTeleportEvent? AsPlayerTeleport() =>
        Interop.TryAsPlayerTeleportEvent() is { } value
            ? PlayerTeleportEvent.From(value, _scope)
            : null;

    /// <summary>The event as a player-item-held event, or <see langword="null"/> for another type.</summary>
    public PlayerItemHeldEvent? AsPlayerItemHeld() =>
        Interop.TryAsPlayerItemHeldEvent() is { } value
            ? PlayerItemHeldEvent.From(value, _scope)
            : null;

    /// <summary>The event as a player-item-consume event, or <see langword="null"/> for another type.</summary>
    public PlayerItemConsumeEvent? AsPlayerItemConsume() =>
        Interop.TryAsPlayerItemConsumeEvent() is { } value
            ? PlayerItemConsumeEvent.From(value, _scope)
            : null;

    /// <summary>The event as an actor-death event, or <see langword="null"/> for another type.</summary>
    public ActorDeathEvent? AsActorDeath() =>
        Interop.TryAsActorDeathEvent() is { } value ? ActorDeathEvent.From(value, _scope) : null;

    /// <summary>The event as an actor-damage event, or <see langword="null"/> for another type.</summary>
    public ActorDamageEvent? AsActorDamage() =>
        Interop.TryAsActorDamageEvent() is { } value ? ActorDamageEvent.From(value, _scope) : null;

    /// <summary>The event as an actor-spawn event, or <see langword="null"/> for another type.</summary>
    public ActorSpawnEvent? AsActorSpawn() =>
        Interop.TryAsActorSpawnEvent() is { } value ? ActorSpawnEvent.From(value, _scope) : null;

    /// <summary>The event as an actor-explode event, or <see langword="null"/> for another type.</summary>
    public ActorExplodeEvent? AsActorExplode() =>
        Interop.TryAsActorExplodeEvent() is { } value
            ? ActorExplodeEvent.From(value, _scope)
            : null;

    /// <summary>The event as a block-explode event, or <see langword="null"/> for another type.</summary>
    public BlockExplodeEvent? AsBlockExplode() =>
        Interop.TryAsBlockExplodeEvent() is { } value
            ? BlockExplodeEvent.From(value, _scope)
            : null;

    /// <summary>The event as a block-cook event, or <see langword="null"/> for another type.</summary>
    public BlockCookEvent? AsBlockCook() =>
        Interop.TryAsBlockCookEvent() is { } value ? BlockCookEvent.From(value, _scope) : null;

    /// <summary>The event as a block-piston-extend event, or <see langword="null"/> for another type.</summary>
    public BlockPistonExtendEvent? AsBlockPistonExtend() =>
        Interop.TryAsBlockPistonExtendEvent() is { } value
            ? BlockPistonExtendEvent.From(value, _scope)
            : null;

    /// <summary>The event as a block-piston-retract event, or <see langword="null"/> for another type.</summary>
    public BlockPistonRetractEvent? AsBlockPistonRetract() =>
        Interop.TryAsBlockPistonRetractEvent() is { } value
            ? BlockPistonRetractEvent.From(value, _scope)
            : null;

    /// <summary>The event as a leaves-decay event, or <see langword="null"/> for another type.</summary>
    public LeavesDecayEvent? AsLeavesDecay() =>
        Interop.TryAsLeavesDecayEvent() is { } value
            ? LeavesDecayEvent.From(value, _scope)
            : null;

    /// <summary>The event as an actor-knockback event, or <see langword="null"/> for another type.</summary>
    public ActorKnockbackEvent? AsActorKnockback() =>
        Interop.TryAsActorKnockbackEvent() is { } value
            ? ActorKnockbackEvent.From(value, _scope)
            : null;

    /// <summary>The event as an actor-teleport event, or <see langword="null"/> for another type.</summary>
    public ActorTeleportEvent? AsActorTeleport() =>
        Interop.TryAsActorTeleportEvent() is { } value
            ? ActorTeleportEvent.From(value, _scope)
            : null;

    /// <summary>The event as an actor-remove event, or <see langword="null"/> for another type.</summary>
    public ActorRemoveEvent? AsActorRemove() =>
        Interop.TryAsActorRemoveEvent() is { } value ? ActorRemoveEvent.From(value, _scope) : null;

    /// <summary>The event as a player-death event, or <see langword="null"/> for another type.</summary>
    public PlayerDeathEvent? AsPlayerDeath() =>
        Interop.TryAsPlayerDeathEvent() is { } value ? PlayerDeathEvent.From(value, _scope) : null;

    /// <summary>The event as a player-drop-item event, or <see langword="null"/> for another type.</summary>
    public PlayerDropItemEvent? AsPlayerDropItem() =>
        Interop.TryAsPlayerDropItemEvent() is { } value
            ? PlayerDropItemEvent.From(value, _scope)
            : null;

    /// <summary>The event as a player-pickup-item event, or <see langword="null"/> for another type.</summary>
    public PlayerPickupItemEvent? AsPlayerPickupItem() =>
        Interop.TryAsPlayerPickupItemEvent() is { } value
            ? PlayerPickupItemEvent.From(value, _scope)
            : null;

    /// <summary>The event as a packet-receive event, or <see langword="null"/> for another type.</summary>
    public PacketReceiveEvent? AsPacketReceive() =>
        Interop.TryAsPacketReceiveEvent() is { } value
            ? PacketReceiveEvent.From(value, _scope)
            : null;

    /// <summary>The event as a packet-send event, or <see langword="null"/> for another type.</summary>
    public PacketSendEvent? AsPacketSend() =>
        Interop.TryAsPacketSendEvent() is { } value ? PacketSendEvent.From(value, _scope) : null;

    /// <summary>The event as a chunk-load event, or <see langword="null"/> for another type.</summary>
    public ChunkLoadEvent? AsChunkLoad() =>
        Interop.TryAsChunkLoadEvent() is { } value ? ChunkLoadEvent.From(value, _scope) : null;

    /// <summary>The event as a chunk-unload event, or <see langword="null"/> for another type.</summary>
    public ChunkUnloadEvent? AsChunkUnload() =>
        Interop.TryAsChunkUnloadEvent() is { } value ? ChunkUnloadEvent.From(value, _scope) : null;

    /// <summary>The event as a weather-change event, or <see langword="null"/> for another type.</summary>
    public WeatherChangeEvent? AsWeatherChange() =>
        Interop.TryAsWeatherChangeEvent() is { } value
            ? WeatherChangeEvent.From(value, _scope)
            : null;

    /// <summary>The event as a thunder-change event, or <see langword="null"/> for another type.</summary>
    public ThunderChangeEvent? AsThunderChange() =>
        Interop.TryAsThunderChangeEvent() is { } value
            ? ThunderChangeEvent.From(value, _scope)
            : null;

    /// <summary>The event as a server-load event, or <see langword="null"/> for another type.</summary>
    public ServerLoadEvent? AsServerLoad() =>
        Interop.TryAsServerLoadEvent() is { } value ? ServerLoadEvent.From(value, _scope) : null;

    /// <summary>The event as a server-command event, or <see langword="null"/> for another type.</summary>
    public ServerCommandEvent? AsServerCommand() =>
        Interop.TryAsServerCommandEvent() is { } value
            ? ServerCommandEvent.From(value, _scope)
            : null;

    /// <summary>The event as a server-list-ping event, or <see langword="null"/> for another type.</summary>
    public ServerListPingEvent? AsServerListPing() =>
        Interop.TryAsServerListPingEvent() is { } value
            ? ServerListPingEvent.From(value, _scope)
            : null;

    /// <summary>The event as a map-initialize event, or <see langword="null"/> for another type.</summary>
    public MapInitializeEvent? AsMapInitialize() =>
        Interop.TryAsMapInitializeEvent() is { } value
            ? MapInitializeEvent.From(value, _scope)
            : null;

    /// <summary>The event as a plugin-enable event, or <see langword="null"/> for another type.</summary>
    public PluginEnableEvent? AsPluginEnable() =>
        Interop.TryAsPluginEnableEvent() is { } value
            ? PluginEnableEvent.From(value, _scope)
            : null;

    /// <summary>The event as a plugin-disable event, or <see langword="null"/> for another type.</summary>
    public PluginDisableEvent? AsPluginDisable() =>
        Interop.TryAsPluginDisableEvent() is { } value
            ? PluginDisableEvent.From(value, _scope)
            : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
