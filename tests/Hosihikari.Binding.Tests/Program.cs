using System.Collections.Concurrent;
using Hosihikari.Binding;
using Hosihikari.Binding.Endstone;
using InteropActor = Hosihikari.Binding.Endstone.Interop.endstone.Actor;
using InteropActorDamageEvent = Hosihikari.Binding.Endstone.Interop.endstone.ActorDamageEvent;
using InteropActorDeathEvent = Hosihikari.Binding.Endstone.Interop.endstone.ActorDeathEvent;
using InteropActorExplodeEvent = Hosihikari.Binding.Endstone.Interop.endstone.ActorExplodeEvent;
using InteropActorKnockbackEvent = Hosihikari.Binding.Endstone.Interop.endstone.ActorKnockbackEvent;
using InteropActorTeleportEvent = Hosihikari.Binding.Endstone.Interop.endstone.ActorTeleportEvent;
using InteropActorSpawnEvent = Hosihikari.Binding.Endstone.Interop.endstone.ActorSpawnEvent;
using InteropActorRemoveEvent = Hosihikari.Binding.Endstone.Interop.endstone.ActorRemoveEvent;
using InteropBlock = Hosihikari.Binding.Endstone.Interop.endstone.Block;
using InteropBlockBreakEvent = Hosihikari.Binding.Endstone.Interop.endstone.BlockBreakEvent;
using InteropBlockCookEvent = Hosihikari.Binding.Endstone.Interop.endstone.BlockCookEvent;
using InteropBlockExplodeEvent = Hosihikari.Binding.Endstone.Interop.endstone.BlockExplodeEvent;
using InteropBlockData = Hosihikari.Binding.Endstone.Interop.endstone.BlockData;
using InteropBlockEvent = Hosihikari.Binding.Endstone.Interop.endstone.BlockEvent;
using InteropBlockPistonExtendEvent = Hosihikari.Binding.Endstone.Interop.endstone.BlockPistonExtendEvent;
using InteropBlockPistonRetractEvent = Hosihikari.Binding.Endstone.Interop.endstone.BlockPistonRetractEvent;
using InteropBlockPlaceEvent = Hosihikari.Binding.Endstone.Interop.endstone.BlockPlaceEvent;
using InteropBlockState = Hosihikari.Binding.Endstone.Interop.endstone.BlockState;
using InteropChunk = Hosihikari.Binding.Endstone.Interop.endstone.Chunk;
using InteropChunkLoadEvent = Hosihikari.Binding.Endstone.Interop.endstone.ChunkLoadEvent;
using InteropChunkUnloadEvent = Hosihikari.Binding.Endstone.Interop.endstone.ChunkUnloadEvent;
using InteropLeavesDecayEvent = Hosihikari.Binding.Endstone.Interop.endstone.LeavesDecayEvent;
using InteropMapInitializeEvent = Hosihikari.Binding.Endstone.Interop.endstone.MapInitializeEvent;
using InteropMapView = Hosihikari.Binding.Endstone.Interop.endstone.MapView;
using InteropDamageSource = Hosihikari.Binding.Endstone.Interop.endstone.DamageSource;
using InteropMob = Hosihikari.Binding.Endstone.Interop.endstone.Mob;
using InteropPlayer = Hosihikari.Binding.Endstone.Interop.endstone.Player;
using InteropPlayerChatEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerChatEvent;
using InteropPlayerCommandEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerCommandEvent;
using InteropPlayerDeathEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerDeathEvent;
using InteropPlayerDropItemEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerDropItemEvent;
using InteropPlayerInteractActorEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerInteractActorEvent;
using InteropPlayerInteractEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerInteractEvent;
using InteropPlayerGameModeChangeEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerGameModeChangeEvent;
using InteropPlayerItemConsumeEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerItemConsumeEvent;
using InteropPlayerItemHeldEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerItemHeldEvent;
using InteropPlayerKickEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerKickEvent;
using InteropPlayerLoginEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerLoginEvent;
using InteropPlayerMoveEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerMoveEvent;
using InteropPlayerTeleportEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerTeleportEvent;
using InteropPlayerPickupItemEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerPickupItemEvent;
using InteropPacketSendEvent = Hosihikari.Binding.Endstone.Interop.endstone.PacketSendEvent;
using InteropPacketReceiveEvent = Hosihikari.Binding.Endstone.Interop.endstone.PacketReceiveEvent;
using InteropPlayerRespawnEvent = Hosihikari.Binding.Endstone.Interop.endstone.PlayerRespawnEvent;
using InteropPluginDisableEvent = Hosihikari.Binding.Endstone.Interop.endstone.PluginDisableEvent;
using InteropPluginEnableEvent = Hosihikari.Binding.Endstone.Interop.endstone.PluginEnableEvent;
using InteropServerCommandEvent = Hosihikari.Binding.Endstone.Interop.endstone.ServerCommandEvent;
using InteropServerListPingEvent = Hosihikari.Binding.Endstone.Interop.endstone.ServerListPingEvent;
using InteropServerLoadEvent = Hosihikari.Binding.Endstone.Interop.endstone.ServerLoadEvent;
using InteropThunderChangeEvent = Hosihikari.Binding.Endstone.Interop.endstone.ThunderChangeEvent;
using InteropWeatherChangeEvent = Hosihikari.Binding.Endstone.Interop.endstone.WeatherChangeEvent;

var failures = 0;

void Check(string name, bool condition)
{
    if (condition)
    {
        return;
    }

    failures++;
    Console.Error.WriteLine($"FAIL {name}");
}

// Identity: same target and generation returns the same instance.
var registry = new IdentityRegistry();
var first = registry.GetOrAdd(0x1000, 1, () => new Subject());
var second = registry.GetOrAdd(0x1000, 1, () => new Subject());
Check("identity is reused", ReferenceEquals(first, second));

// A newer generation prunes the old entry instead of returning the stale instance.
var nextGeneration = registry.GetOrAdd(0x1000, 2, () => new Subject());
Check("generation separates identity", !ReferenceEquals(first, nextGeneration));
Check("pruned generation is gone", registry.TryGet<Subject>(0x1000, 1) is null);

// Zero is never registered but still yields an instance.
Check("zero target yields an instance", registry.GetOrAdd(0, 1, () => new Subject()) is not null);

// Remove drops every generation for a target.
registry.Remove(0x1000);
Check("remove clears the target", registry.TryGet<Subject>(0x1000, 2) is null);

// Scope: reclaimables are disposed in reverse registration order.
var log = new List<int>();
var scope = new BindingScope();
scope.Track(new Disposable(1, log));
scope.Track(new Disposable(2, log));
scope.Dispose();
Check("dispose order is reversed", log is [2, 1]);
Check("scope reports disposed", scope.IsDisposed);

// Disposing twice is a no-op.
scope.Dispose();
Check("dispose is idempotent", log.Count == 2);

// Tracking after release disposes immediately rather than leaking.
var late = new Disposable(3, log);
scope.Track(late);
Check("late track disposes immediately", log is [2, 1, 3]);

// Untrack keeps the reclaimable out of the scope's set.
var kept = new Disposable(4, log);
var other = new BindingScope();
other.Track(kept);
other.Untrack(kept);
other.Dispose();
Check("untracked survives scope dispose", log is [2, 1, 3]);

// Require fails loudly without a live scope.
Check(
    "require rejects a disposed scope",
    Throws<InvalidOperationException>(() => BindingScope.Require(scope))
);

// A default scope is created per assembly and is stable.
Check(
    "default scope is stable",
    ReferenceEquals(
        BindingScope.For(typeof(Program).Assembly),
        BindingScope.For(typeof(Program).Assembly)
    )
);

// Subscriptions run their unsubscribe exactly once.
var unsubscribes = 0;
var subscription = new Subscription(() => unsubscribes++);
subscription.Dispose();
subscription.Dispose();
Check("subscription unsubscribes once", unsubscribes == 1);
Check("subscription reports inactive", !subscription.IsActive);

// A throwing handler is isolated and reported instead of propagating.
var reportScope = new BindingScope();
BindingError? reported = null;
reportScope.Unhandled += error => reported = error;
var handlers = new List<Delegate>
{
    new Action<int>(_ => throw new InvalidOperationException("boom")),
    new Action<int>(value => Check("second handler still runs", value == 7)),
};
EventFiring.FireAll(reportScope, handlers, 7);
Check("failure was reported", reported?.Exception is InvalidOperationException);
Check("reported handler matches", reported?.Handler is Action<int>);

// Disposing the scope clears the identity registry it owns.
var identityScope = new BindingScope { Identities = new IdentityRegistry() };
identityScope.Identities.GetOrAdd(0x2000, 1, () => new Subject());
identityScope.Dispose();
Check(
    "scope dispose clears identities",
    identityScope.Identities.TryGet<Subject>(0x2000, 1) is null
);

// Server context: continuations posted from anywhere run on the installing thread.
using (var server = new FakeServer())
{
    var postedOn = 0;
    server.Context.Post(_ => postedOn = Environment.CurrentManagedThreadId, null);
    Check(
        "post runs on the server thread",
        SpinWait.SpinUntil(() => postedOn != 0, 2000) && postedOn == server.ThreadId
    );

    var sentOn = 0;
    server.Context.Send(_ => sentOn = Environment.CurrentManagedThreadId, null);
    Check("send blocks until the server runs it", sentOn == server.ThreadId);

    var scheduler = new ServerTaskScheduler(server.Context);
    var taskOn = 0;
    Task.Factory.StartNew(
            () => taskOn = Environment.CurrentManagedThreadId,
            CancellationToken.None,
            TaskCreationOptions.None,
            scheduler
        )
        .Wait(2000);
    Check("task scheduler runs on the server thread", taskOn == server.ThreadId);
}

// A throwing continuation is reported instead of escaping onto the native caller.
var contextErrors = new List<Exception>();
using (var server = new FakeServer(contextErrors.Add))
{
    server.Context.Post(_ => throw new InvalidOperationException("boom"), null);
    Check(
        "continuation failure is reported",
        SpinWait.SpinUntil(() => contextErrors.Count == 1, 2000)
            && contextErrors[0] is InvalidOperationException
    );
}

// Endstone block wrappers: borrowed wrappers expose handles, invalidate idempotently and keep
// their disposal contract without touching the native table.
using (var blockScope = new BindingScope())
{
    var block = Block.From(InteropBlock.Borrow(0x100));
    Check("block implements IDisposable", block is IDisposable);
    Check("block bridges the handle", block.Handle == 0x100);
    block.Dispose();
    Check("block dispose clears the handle", block.Handle == 0);
    Check(
        "block Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = block.Interop;
        })
    );
    block.Dispose();
    Check("block dispose is idempotent", true);
    Check("block rejects null interop", Throws<ArgumentNullException>(() => Block.From(null!)));

    var state = BlockState.From(InteropBlockState.Borrow(0x101));
    Check("block state implements IDisposable", state is IDisposable);
    Check("block state bridges the handle", state.Handle == 0x101);
    state.Dispose();
    Check("block state dispose clears the handle", state.Handle == 0);
    Check(
        "block state Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = state.Interop;
        })
    );
    Check(
        "block state rejects null interop",
        Throws<ArgumentNullException>(() => BlockState.From(null!))
    );

    var data = BlockData.From(InteropBlockData.Borrow(0x102));
    Check("block data implements IDisposable", data is IDisposable);
    Check("block data bridges the handle", data.Handle == 0x102);
    data.Dispose();
    Check("block data dispose clears the handle", data.Handle == 0);
    Check(
        "block data Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = data.Interop;
        })
    );
    Check("block data rejects null interop", Throws<ArgumentNullException>(() => BlockData.From(null!)));

    var blockEvent = BlockEvent.From(InteropBlockEvent.Borrow(0x103), blockScope);
    Check(
        "block event is borrowed only",
        !typeof(BlockEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("block event bridges the handle", blockEvent.Handle == 0x103);
    blockEvent.Dispose();
    Check("block event dispose clears the handle", blockEvent.Handle == 0);
    var disposedScope = new BindingScope();
    disposedScope.Dispose();
    Check(
        "block event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            BlockEvent.From(InteropBlockEvent.Borrow(0x104), disposedScope)
        )
    );
    Check(
        "block break event rejects null interop",
        Throws<ArgumentNullException>(() => BlockBreakEvent.From(null!, blockScope))
    );
    Check(
        "block place event rejects null interop",
        Throws<ArgumentNullException>(() => BlockPlaceEvent.From(null!, blockScope))
    );
    Check(
        "player interact event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerInteractEvent.From(null!, blockScope))
    );

    var breakEvent = BlockBreakEvent.From(InteropBlockBreakEvent.Borrow(0x105), blockScope);
    Check(
        "block break event is borrowed only",
        !typeof(BlockBreakEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("block break event bridges the handle", breakEvent.Handle == 0x105);
    breakEvent.Dispose();
    Check("block break event dispose clears the handle", breakEvent.Handle == 0);

    var placeEvent = BlockPlaceEvent.From(InteropBlockPlaceEvent.Borrow(0x106), blockScope);
    Check(
        "block place event is borrowed only",
        !typeof(BlockPlaceEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("block place event bridges the handle", placeEvent.Handle == 0x106);
    placeEvent.Dispose();
    Check("block place event dispose clears the handle", placeEvent.Handle == 0);

    var interactEvent = PlayerInteractEvent.From(
        InteropPlayerInteractEvent.Borrow(0x107),
        blockScope
    );
    Check(
        "player interact event is borrowed only",
        !typeof(PlayerInteractEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player interact event bridges the handle", interactEvent.Handle == 0x107);
    interactEvent.Dispose();
    Check("player interact event dispose clears the handle", interactEvent.Handle == 0);
    Check(
        "player interact event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = interactEvent.Interop;
        })
    );
    Check(
        "player interact event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerInteractEvent.From(InteropPlayerInteractEvent.Borrow(0x108), disposedScope)
        )
    );
    Check(
        "player interact actor event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerInteractActorEvent.From(null!, blockScope))
    );

    var interactActorEvent = PlayerInteractActorEvent.From(
        InteropPlayerInteractActorEvent.Borrow(0x113),
        blockScope
    );
    Check(
        "player interact actor event is borrowed only",
        !typeof(PlayerInteractActorEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check(
        "player interact actor event bridges the handle",
        interactActorEvent.Handle == 0x113
    );
    interactActorEvent.Dispose();
    Check(
        "player interact actor event dispose clears the handle",
        interactActorEvent.Handle == 0
    );
    Check(
        "player interact actor event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = interactActorEvent.Interop;
        })
    );
    Check(
        "player interact actor event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerInteractActorEvent.From(
                InteropPlayerInteractActorEvent.Borrow(0x114),
                disposedScope
            )
        )
    );
    Check(
        "player command event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerCommandEvent.From(null!, blockScope))
    );

    var commandEvent = PlayerCommandEvent.From(
        InteropPlayerCommandEvent.Borrow(0x10A),
        blockScope
    );
    Check(
        "player command event is borrowed only",
        !typeof(PlayerCommandEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player command event bridges the handle", commandEvent.Handle == 0x10A);
    commandEvent.Dispose();
    Check("player command event dispose clears the handle", commandEvent.Handle == 0);
    Check(
        "player command event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = commandEvent.Interop;
        })
    );
    Check(
        "player command event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerCommandEvent.From(InteropPlayerCommandEvent.Borrow(0x10B), disposedScope)
        )
    );

    Check(
        "damage source rejects null interop",
        Throws<ArgumentNullException>(() => DamageSource.From(null!))
    );
    var damageSource = DamageSource.From(InteropDamageSource.Borrow(0x10C));
    Check(
        "damage source is borrowed only",
        !typeof(DamageSource).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("damage source bridges the handle", damageSource.Handle == 0x10C);
    damageSource.Dispose();
    Check("damage source dispose clears the handle", damageSource.Handle == 0);
    Check(
        "damage source Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = damageSource.Interop;
        })
    );

    Check(
        "actor death event rejects null interop",
        Throws<ArgumentNullException>(() => ActorDeathEvent.From(null!, blockScope))
    );
    var actorDeath = ActorDeathEvent.From(
        InteropActorDeathEvent.Borrow(0x10D),
        blockScope
    );
    Check(
        "actor death event is borrowed only",
        !typeof(ActorDeathEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("actor death event bridges the handle", actorDeath.Handle == 0x10D);
    actorDeath.Dispose();
    Check("actor death event dispose clears the handle", actorDeath.Handle == 0);
    Check(
        "actor death event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = actorDeath.Interop;
        })
    );
    Check(
        "actor death event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ActorDeathEvent.From(InteropActorDeathEvent.Borrow(0x10E), disposedScope)
        )
    );

    Check(
        "player death event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerDeathEvent.From(null!, blockScope))
    );
    var playerDeath = PlayerDeathEvent.From(
        InteropPlayerDeathEvent.Borrow(0x10F),
        blockScope
    );
    Check(
        "player death event is borrowed only",
        !typeof(PlayerDeathEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player death event bridges the handle", playerDeath.Handle == 0x10F);
    playerDeath.Dispose();
    Check("player death event dispose clears the handle", playerDeath.Handle == 0);
    Check(
        "player death event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = playerDeath.Interop;
        })
    );
    Check(
        "player death event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerDeathEvent.From(InteropPlayerDeathEvent.Borrow(0x110), disposedScope)
        )
    );

    Check(
        "player drop item event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerDropItemEvent.From(null!, blockScope))
    );
    var dropItem = PlayerDropItemEvent.From(
        InteropPlayerDropItemEvent.Borrow(0x111),
        blockScope
    );
    Check(
        "player drop item event is borrowed only",
        !typeof(PlayerDropItemEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player drop item event bridges the handle", dropItem.Handle == 0x111);
    dropItem.Dispose();
    Check("player drop item event dispose clears the handle", dropItem.Handle == 0);
    Check(
        "player drop item event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = dropItem.Interop;
        })
    );
    Check(
        "player drop item event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerDropItemEvent.From(InteropPlayerDropItemEvent.Borrow(0x112), disposedScope)
        )
    );

    Check(
        "player pickup item event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerPickupItemEvent.From(null!, blockScope))
    );
    var pickupItem = PlayerPickupItemEvent.From(
        InteropPlayerPickupItemEvent.Borrow(0x113),
        blockScope
    );
    Check(
        "player pickup item event is borrowed only",
        !typeof(PlayerPickupItemEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player pickup item event bridges the handle", pickupItem.Handle == 0x113);
    pickupItem.Dispose();
    Check("player pickup item event dispose clears the handle", pickupItem.Handle == 0);
    Check(
        "player pickup item event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = pickupItem.Interop;
        })
    );
    Check(
        "player pickup item event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerPickupItemEvent.From(
                InteropPlayerPickupItemEvent.Borrow(0x114),
                disposedScope
            )
        )
    );

    Check(
        "mob rejects null interop",
        Throws<ArgumentNullException>(() => Mob.From(null!))
    );
    var mob = Mob.From(InteropMob.Borrow(0x115));
    Check(
        "mob is borrowed only",
        !typeof(Mob).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("mob bridges the handle", mob.Handle == 0x115);
    mob.Dispose();
    Check("mob dispose clears the handle", mob.Handle == 0);
    Check(
        "mob Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = mob.Interop;
        })
    );

    Check(
        "actor damage event rejects null interop",
        Throws<ArgumentNullException>(() => ActorDamageEvent.From(null!, blockScope))
    );
    var actorDamage = ActorDamageEvent.From(
        InteropActorDamageEvent.Borrow(0x116),
        blockScope
    );
    Check(
        "actor damage event is borrowed only",
        !typeof(ActorDamageEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("actor damage event bridges the handle", actorDamage.Handle == 0x116);
    actorDamage.Dispose();
    Check("actor damage event dispose clears the handle", actorDamage.Handle == 0);
    Check(
        "actor damage event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = actorDamage.Interop;
        })
    );
    Check(
        "actor damage event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ActorDamageEvent.From(InteropActorDamageEvent.Borrow(0x117), disposedScope)
        )
    );

    Check(
        "actor remove event rejects null interop",
        Throws<ArgumentNullException>(() => ActorRemoveEvent.From(null!, blockScope))
    );
    var actorRemove = ActorRemoveEvent.From(
        InteropActorRemoveEvent.Borrow(0x118),
        blockScope
    );
    Check(
        "actor remove event is borrowed only",
        !typeof(ActorRemoveEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("actor remove event bridges the handle", actorRemove.Handle == 0x118);
    actorRemove.Dispose();
    Check("actor remove event dispose clears the handle", actorRemove.Handle == 0);
    Check(
        "actor remove event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = actorRemove.Interop;
        })
    );
    Check(
        "actor remove event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ActorRemoveEvent.From(InteropActorRemoveEvent.Borrow(0x119), disposedScope)
        )
    );
}

// Endstone entity spawn/explode and block explode event wrappers: borrowed views and disposal.
using (var explosionScope = new BindingScope())
{
    var disposedScope = new BindingScope();
    disposedScope.Dispose();
    Check(
        "actor spawn event rejects null interop",
        Throws<ArgumentNullException>(() => ActorSpawnEvent.From(null!, explosionScope))
    );
    var actorSpawn = ActorSpawnEvent.From(
        InteropActorSpawnEvent.Borrow(0x11A),
        explosionScope
    );
    Check(
        "actor spawn event is borrowed only",
        !typeof(ActorSpawnEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("actor spawn event bridges the handle", actorSpawn.Handle == 0x11A);
    Check(
        "actor spawn event exposes actor and cancel",
        typeof(ActorSpawnEvent).GetProperty(nameof(ActorSpawnEvent.Actor)) is not null
            && typeof(ActorSpawnEvent).GetMethod(nameof(ActorSpawnEvent.Cancel)) is not null
    );
    actorSpawn.Dispose();
    Check("actor spawn event dispose clears the handle", actorSpawn.Handle == 0);
    Check(
        "actor spawn event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = actorSpawn.Interop;
        })
    );
    Check(
        "actor spawn event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ActorSpawnEvent.From(InteropActorSpawnEvent.Borrow(0x11B), disposedScope)
        )
    );

    Check(
        "actor explode event rejects null interop",
        Throws<ArgumentNullException>(() => ActorExplodeEvent.From(null!, explosionScope))
    );
    var actorExplode = ActorExplodeEvent.From(
        InteropActorExplodeEvent.Borrow(0x11C),
        explosionScope
    );
    Check(
        "actor explode event is borrowed only",
        !typeof(ActorExplodeEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("actor explode event bridges the handle", actorExplode.Handle == 0x11C);
    Check(
        "actor explode event exposes actor, location and cancel",
        typeof(ActorExplodeEvent).GetProperty(nameof(ActorExplodeEvent.Actor)) is not null
            && typeof(ActorExplodeEvent).GetProperty(nameof(ActorExplodeEvent.Location)) is not null
            && typeof(ActorExplodeEvent).GetMethod(nameof(ActorExplodeEvent.Cancel)) is not null
    );
    actorExplode.Dispose();
    Check("actor explode event dispose clears the handle", actorExplode.Handle == 0);
    Check(
        "actor explode event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = actorExplode.Interop;
        })
    );
    Check(
        "actor explode event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ActorExplodeEvent.From(InteropActorExplodeEvent.Borrow(0x11D), disposedScope)
        )
    );

    Check(
        "block explode event rejects null interop",
        Throws<ArgumentNullException>(() => BlockExplodeEvent.From(null!, explosionScope))
    );
    var blockExplode = BlockExplodeEvent.From(
        InteropBlockExplodeEvent.Borrow(0x11E),
        explosionScope
    );
    Check(
        "block explode event is borrowed only",
        !typeof(BlockExplodeEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("block explode event bridges the handle", blockExplode.Handle == 0x11E);
    Check(
        "block explode event exposes block and cancel",
        typeof(BlockExplodeEvent).GetProperty(nameof(BlockExplodeEvent.Block)) is not null
            && typeof(BlockExplodeEvent).GetMethod(nameof(BlockExplodeEvent.Cancel)) is not null
    );
    blockExplode.Dispose();
    Check("block explode event dispose clears the handle", blockExplode.Handle == 0);
    Check(
        "block explode event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = blockExplode.Interop;
        })
    );
    Check(
        "block explode event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            BlockExplodeEvent.From(InteropBlockExplodeEvent.Borrow(0x11F), disposedScope)
        )
    );
    Check(
        "event exposes the spawn and explode casts",
        typeof(Event).GetMethod(nameof(Event.AsActorSpawn), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsActorExplode), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsBlockExplode), Type.EmptyTypes) is not null
    );
}

// Endstone block cook, piston and leaves-decay event wrappers: borrowed views and disposal.
using (var blockEventScope = new BindingScope())
{
    var disposedScope = new BindingScope();
    disposedScope.Dispose();
    Check(
        "block cook event rejects null interop",
        Throws<ArgumentNullException>(() => BlockCookEvent.From(null!, blockEventScope))
    );
    var cook = BlockCookEvent.From(InteropBlockCookEvent.Borrow(0x170), blockEventScope);
    Check(
        "block cook event is borrowed only",
        !typeof(BlockCookEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("block cook event bridges the handle", cook.Handle == 0x170);
    Check(
        "block cook event exposes block, borrowed items and cancel",
        typeof(BlockCookEvent).GetProperty(nameof(BlockCookEvent.Block)) is
        {
            CanRead: true,
            CanWrite: false,
            PropertyType: var cookBlockType,
        }
            && cookBlockType == typeof(Block)
            && typeof(BlockCookEvent).GetProperty(nameof(BlockCookEvent.Source)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var cookSourceType,
            }
            && cookSourceType == typeof(ItemStack)
            && typeof(BlockCookEvent).GetProperty(nameof(BlockCookEvent.Result)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var cookResultType,
            }
            && cookResultType == typeof(ItemStack)
            && typeof(BlockCookEvent).GetProperty(nameof(BlockCookEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(BlockCookEvent).GetMethod(
                nameof(BlockCookEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    cook.Dispose();
    Check("block cook event dispose clears the handle", cook.Handle == 0);
    Check(
        "block cook event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = cook.Interop;
        })
    );
    Check(
        "block cook event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            BlockCookEvent.From(InteropBlockCookEvent.Borrow(0x171), disposedScope)
        )
    );

    Check(
        "block piston extend event rejects null interop",
        Throws<ArgumentNullException>(() =>
            BlockPistonExtendEvent.From(null!, blockEventScope)
        )
    );
    var pistonExtend = BlockPistonExtendEvent.From(
        InteropBlockPistonExtendEvent.Borrow(0x172),
        blockEventScope
    );
    Check(
        "block piston extend event is borrowed only",
        !typeof(BlockPistonExtendEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("block piston extend event bridges the handle", pistonExtend.Handle == 0x172);
    Check(
        "block piston extend event exposes block, raw direction and cancel",
        typeof(BlockPistonExtendEvent).GetProperty(nameof(BlockPistonExtendEvent.Block)) is
        {
            CanRead: true,
            CanWrite: false,
            PropertyType: var pistonExtendBlockType,
        }
            && pistonExtendBlockType == typeof(Block)
            && typeof(BlockPistonExtendEvent).GetProperty(
                nameof(BlockPistonExtendEvent.Direction)
            )
                is { CanRead: true, CanWrite: false, PropertyType: var directionType }
            && directionType == typeof(int)
            && typeof(BlockPistonExtendEvent).GetProperty(
                nameof(BlockPistonExtendEvent.IsCancelled)
            )
                is { CanRead: true, CanWrite: false }
            && typeof(BlockPistonExtendEvent).GetMethod(
                nameof(BlockPistonExtendEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    pistonExtend.Dispose();
    Check("block piston extend event dispose clears the handle", pistonExtend.Handle == 0);
    Check(
        "block piston extend event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = pistonExtend.Interop;
        })
    );
    Check(
        "block piston extend event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            BlockPistonExtendEvent.From(
                InteropBlockPistonExtendEvent.Borrow(0x173),
                disposedScope
            )
        )
    );

    Check(
        "block piston retract event rejects null interop",
        Throws<ArgumentNullException>(() =>
            BlockPistonRetractEvent.From(null!, blockEventScope)
        )
    );
    var pistonRetract = BlockPistonRetractEvent.From(
        InteropBlockPistonRetractEvent.Borrow(0x174),
        blockEventScope
    );
    Check(
        "block piston retract event is borrowed only",
        !typeof(BlockPistonRetractEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("block piston retract event bridges the handle", pistonRetract.Handle == 0x174);
    Check(
        "block piston retract event exposes block, raw direction and cancel",
        typeof(BlockPistonRetractEvent).GetProperty(nameof(BlockPistonRetractEvent.Block)) is
        {
            CanRead: true,
            CanWrite: false,
            PropertyType: var pistonRetractBlockType,
        }
            && pistonRetractBlockType == typeof(Block)
            && typeof(BlockPistonRetractEvent).GetProperty(
                nameof(BlockPistonRetractEvent.Direction)
            )
                is { CanRead: true, CanWrite: false, PropertyType: var retractDirectionType }
            && retractDirectionType == typeof(int)
            && typeof(BlockPistonRetractEvent).GetProperty(
                nameof(BlockPistonRetractEvent.IsCancelled)
            )
                is { CanRead: true, CanWrite: false }
            && typeof(BlockPistonRetractEvent).GetMethod(
                nameof(BlockPistonRetractEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    pistonRetract.Dispose();
    Check("block piston retract event dispose clears the handle", pistonRetract.Handle == 0);
    Check(
        "block piston retract event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = pistonRetract.Interop;
        })
    );
    Check(
        "block piston retract event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            BlockPistonRetractEvent.From(
                InteropBlockPistonRetractEvent.Borrow(0x175),
                disposedScope
            )
        )
    );

    Check(
        "leaves decay event rejects null interop",
        Throws<ArgumentNullException>(() => LeavesDecayEvent.From(null!, blockEventScope))
    );
    var leavesDecay = LeavesDecayEvent.From(
        InteropLeavesDecayEvent.Borrow(0x176),
        blockEventScope
    );
    Check(
        "leaves decay event is borrowed only",
        !typeof(LeavesDecayEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("leaves decay event bridges the handle", leavesDecay.Handle == 0x176);
    Check(
        "leaves decay event exposes block and cancel",
        typeof(LeavesDecayEvent).GetProperty(nameof(LeavesDecayEvent.Block)) is
        {
            CanRead: true,
            CanWrite: false,
            PropertyType: var leavesBlockType,
        }
            && leavesBlockType == typeof(Block)
            && typeof(LeavesDecayEvent).GetProperty(nameof(LeavesDecayEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(LeavesDecayEvent).GetMethod(
                nameof(LeavesDecayEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    leavesDecay.Dispose();
    Check("leaves decay event dispose clears the handle", leavesDecay.Handle == 0);
    Check(
        "leaves decay event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = leavesDecay.Interop;
        })
    );
    Check(
        "leaves decay event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            LeavesDecayEvent.From(InteropLeavesDecayEvent.Borrow(0x177), disposedScope)
        )
    );
    Check(
        "event exposes the cook, piston and leaves-decay casts",
        typeof(Event).GetMethod(nameof(Event.AsBlockCook), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsBlockPistonExtend), Type.EmptyTypes)
                is not null
            && typeof(Event).GetMethod(nameof(Event.AsBlockPistonRetract), Type.EmptyTypes)
                is not null
            && typeof(Event).GetMethod(nameof(Event.AsLeavesDecay), Type.EmptyTypes) is not null
    );
}

// Endstone world/server event wrappers: chunk, weather, server load and console command.
using (var worldServerScope = new BindingScope())
{
    var disposedScope = new BindingScope();
    disposedScope.Dispose();

    Check("chunk rejects null interop", Throws<ArgumentNullException>(() => Chunk.From(null!)));
    var chunk = Chunk.From(InteropChunk.Borrow(0x180));
    Check(
        "chunk exposes coordinates and borrowed dimension",
        chunk.Handle == 0x180
            && typeof(Chunk).GetProperty(nameof(Chunk.X)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var chunkXType,
            }
            && chunkXType == typeof(int)
            && typeof(Chunk).GetProperty(nameof(Chunk.Z)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var chunkZType,
            }
            && chunkZType == typeof(int)
            && typeof(Chunk).GetProperty(nameof(Chunk.Dimension)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var chunkDimensionType,
            }
            && chunkDimensionType.Name == "Dimension"
    );
    chunk.Dispose();
    Check("chunk dispose clears the handle", chunk.Handle == 0);
    Check(
        "chunk Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = chunk.Interop;
        })
    );

    Check(
        "server load event rejects null interop",
        Throws<ArgumentNullException>(() => ServerLoadEvent.From(null!, worldServerScope))
    );
    var serverLoad = ServerLoadEvent.From(InteropServerLoadEvent.Borrow(0x181), worldServerScope);
    Check(
        "server load event exposes the load type enum",
        serverLoad.Handle == 0x181
            && typeof(ServerLoadEvent).GetProperty(nameof(ServerLoadEvent.Type)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var serverLoadType,
            }
            && serverLoadType == typeof(ServerLoadType)
            && (int)ServerLoadType.Startup == 0
            && (int)ServerLoadType.Reload == 1
    );
    serverLoad.Dispose();
    Check("server load event dispose clears the handle", serverLoad.Handle == 0);
    Check(
        "server load event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ServerLoadEvent.From(InteropServerLoadEvent.Borrow(0x182), disposedScope)
        )
    );

    Check(
        "chunk load event rejects null interop",
        Throws<ArgumentNullException>(() => ChunkLoadEvent.From(null!, worldServerScope))
    );
    var chunkLoad = ChunkLoadEvent.From(InteropChunkLoadEvent.Borrow(0x183), worldServerScope);
    Check(
        "chunk load event exposes the borrowed chunk",
        chunkLoad.Handle == 0x183
            && typeof(ChunkLoadEvent).GetProperty(nameof(ChunkLoadEvent.Chunk)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var chunkLoadChunkType,
            }
            && chunkLoadChunkType == typeof(Chunk)
    );
    chunkLoad.Dispose();
    Check("chunk load event dispose clears the handle", chunkLoad.Handle == 0);
    Check(
        "chunk load event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ChunkLoadEvent.From(InteropChunkLoadEvent.Borrow(0x184), disposedScope)
        )
    );

    Check(
        "chunk unload event rejects null interop",
        Throws<ArgumentNullException>(() => ChunkUnloadEvent.From(null!, worldServerScope))
    );
    var chunkUnload = ChunkUnloadEvent.From(
        InteropChunkUnloadEvent.Borrow(0x185),
        worldServerScope
    );
    Check(
        "chunk unload event exposes the borrowed chunk",
        chunkUnload.Handle == 0x185
            && typeof(ChunkUnloadEvent).GetProperty(nameof(ChunkUnloadEvent.Chunk)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var chunkUnloadChunkType,
            }
            && chunkUnloadChunkType == typeof(Chunk)
    );
    chunkUnload.Dispose();
    Check("chunk unload event dispose clears the handle", chunkUnload.Handle == 0);
    Check(
        "chunk unload event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ChunkUnloadEvent.From(InteropChunkUnloadEvent.Borrow(0x186), disposedScope)
        )
    );

    Check(
        "weather change event rejects null interop",
        Throws<ArgumentNullException>(() => WeatherChangeEvent.From(null!, worldServerScope))
    );
    var weather = WeatherChangeEvent.From(
        InteropWeatherChangeEvent.Borrow(0x187),
        worldServerScope
    );
    Check(
        "weather change event exposes level, state and cancel",
        weather.Handle == 0x187
            && typeof(WeatherChangeEvent).GetProperty(nameof(WeatherChangeEvent.Level)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var weatherLevelType,
            }
            && weatherLevelType == typeof(Level)
            && typeof(WeatherChangeEvent).GetProperty(nameof(WeatherChangeEvent.ToWeatherState))
                is { CanRead: true, CanWrite: false, PropertyType: var weatherStateType }
            && weatherStateType == typeof(bool)
            && typeof(WeatherChangeEvent).GetProperty(nameof(WeatherChangeEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(WeatherChangeEvent).GetMethod(
                nameof(WeatherChangeEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    weather.Dispose();
    Check("weather change event dispose clears the handle", weather.Handle == 0);
    Check(
        "weather change event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            WeatherChangeEvent.From(InteropWeatherChangeEvent.Borrow(0x188), disposedScope)
        )
    );

    Check(
        "thunder change event rejects null interop",
        Throws<ArgumentNullException>(() => ThunderChangeEvent.From(null!, worldServerScope))
    );
    var thunder = ThunderChangeEvent.From(
        InteropThunderChangeEvent.Borrow(0x189),
        worldServerScope
    );
    Check(
        "thunder change event exposes level, state and cancel",
        thunder.Handle == 0x189
            && typeof(ThunderChangeEvent).GetProperty(nameof(ThunderChangeEvent.Level)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var thunderLevelType,
            }
            && thunderLevelType == typeof(Level)
            && typeof(ThunderChangeEvent).GetProperty(nameof(ThunderChangeEvent.ToThunderState))
                is { CanRead: true, CanWrite: false, PropertyType: var thunderStateType }
            && thunderStateType == typeof(bool)
            && typeof(ThunderChangeEvent).GetProperty(nameof(ThunderChangeEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(ThunderChangeEvent).GetMethod(
                nameof(ThunderChangeEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    thunder.Dispose();
    Check("thunder change event dispose clears the handle", thunder.Handle == 0);
    Check(
        "thunder change event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ThunderChangeEvent.From(InteropThunderChangeEvent.Borrow(0x18A), disposedScope)
        )
    );

    Check(
        "server command event rejects null interop",
        Throws<ArgumentNullException>(() => ServerCommandEvent.From(null!, worldServerScope))
    );
    var serverCommand = ServerCommandEvent.From(
        InteropServerCommandEvent.Borrow(0x18B),
        worldServerScope
    );
    Check(
        "server command event exposes sender, writable command and cancel",
        serverCommand.Handle == 0x18B
            && typeof(ServerCommandEvent).GetProperty(nameof(ServerCommandEvent.Sender)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var senderType,
            }
            && senderType == typeof(CommandSender)
            && typeof(ServerCommandEvent).GetProperty(nameof(ServerCommandEvent.Command)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var commandType,
            }
            && commandType == typeof(string)
            && typeof(ServerCommandEvent).GetProperty(nameof(ServerCommandEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(ServerCommandEvent).GetMethod(
                nameof(ServerCommandEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    serverCommand.Dispose();
    Check("server command event dispose clears the handle", serverCommand.Handle == 0);
    Check(
        "server command event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ServerCommandEvent.From(InteropServerCommandEvent.Borrow(0x18C), disposedScope)
        )
    );

    Check(
        "event exposes the chunk, weather, server load and server command casts",
        typeof(Event).GetMethod(nameof(Event.AsChunkLoad), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsChunkUnload), Type.EmptyTypes)
                is not null
            && typeof(Event).GetMethod(nameof(Event.AsWeatherChange), Type.EmptyTypes)
                is not null
            && typeof(Event).GetMethod(nameof(Event.AsThunderChange), Type.EmptyTypes)
                is not null
            && typeof(Event).GetMethod(nameof(Event.AsServerLoad), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsServerCommand), Type.EmptyTypes)
                is not null
    );
}

// Endstone server-list ping, map initialize and plugin lifecycle wrappers: borrowed views and disposal.
using (var pingMapPluginScope = new BindingScope { Identities = new IdentityRegistry() })
{
    var disposedScope = new BindingScope();
    disposedScope.Dispose();

    Check("map view rejects null interop", Throws<ArgumentNullException>(() => MapView.From(null!)));
    var mapView = MapView.From(InteropMapView.Borrow(0x18D));
    Check(
        "map view is borrowed only",
        !typeof(MapView).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("map view bridges the handle", mapView.Handle == 0x18D);
    Check(
        "map view exposes map fields",
        typeof(MapView).GetProperty(nameof(MapView.Id)) is
        {
            CanRead: true,
            CanWrite: false,
            PropertyType: var mapIdType,
        }
            && mapIdType == typeof(long)
            && typeof(MapView).GetProperty(nameof(MapView.Scale)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var mapScaleType,
            }
            && mapScaleType == typeof(int)
            && typeof(MapView).GetProperty(nameof(MapView.CenterX)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var mapCenterXType,
            }
            && mapCenterXType == typeof(int)
            && typeof(MapView).GetProperty(nameof(MapView.CenterZ)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var mapCenterZType,
            }
            && mapCenterZType == typeof(int)
            && typeof(MapView).GetProperty(nameof(MapView.Dimension)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var mapDimensionType,
            }
            && mapDimensionType.Name == "Dimension"
            && typeof(MapView).GetProperty(nameof(MapView.IsLocked)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var mapLockedType,
            }
            && mapLockedType == typeof(bool)
            && typeof(MapView).GetProperty(nameof(MapView.IsUnlimitedTracking)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var mapTrackingType,
            }
            && mapTrackingType == typeof(bool)
            && typeof(MapView).GetProperty(nameof(MapView.IsVirtual)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var mapVirtualType,
            }
            && mapVirtualType == typeof(bool)
    );
    mapView.Dispose();
    Check("map view dispose clears the handle", mapView.Handle == 0);
    Check(
        "map view Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = mapView.Interop;
        })
    );

    Check(
        "map initialize event rejects null interop",
        Throws<ArgumentNullException>(() => MapInitializeEvent.From(null!, pingMapPluginScope))
    );
    var mapInitialize = MapInitializeEvent.From(
        InteropMapInitializeEvent.Borrow(0x18E),
        pingMapPluginScope
    );
    Check(
        "map initialize event exposes the borrowed map",
        mapInitialize.Handle == 0x18E
            && typeof(MapInitializeEvent).GetProperty(nameof(MapInitializeEvent.Map)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var mapInitializeMapType,
            }
            && mapInitializeMapType == typeof(MapView)
    );
    mapInitialize.Dispose();
    Check("map initialize event dispose clears the handle", mapInitialize.Handle == 0);
    Check(
        "map initialize event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            MapInitializeEvent.From(InteropMapInitializeEvent.Borrow(0x18F), disposedScope)
        )
    );

    Check(
        "server list ping event rejects null interop",
        Throws<ArgumentNullException>(() => ServerListPingEvent.From(null!, pingMapPluginScope))
    );
    var serverListPing = ServerListPingEvent.From(
        InteropServerListPingEvent.Borrow(0x190),
        pingMapPluginScope
    );
    Check("server list ping event bridges the handle", serverListPing.Handle == 0x190);
    Check(
        "server list ping event exposes writable fields",
        typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.Motd)) is
        {
            CanRead: true,
            CanWrite: true,
            PropertyType: var pingMotdType,
        }
            && pingMotdType == typeof(string)
            && typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.NumPlayers)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var pingNumPlayersType,
            }
            && pingNumPlayersType == typeof(int)
            && typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.MaxPlayers)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var pingMaxPlayersType,
            }
            && pingMaxPlayersType == typeof(int)
            && typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.LevelName)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var pingLevelNameType,
            }
            && pingLevelNameType == typeof(string)
            && typeof(ServerListPingEvent).GetProperty(
                nameof(ServerListPingEvent.MinecraftVersionNetwork)
            )
                is { CanRead: true, CanWrite: true, PropertyType: var pingVersionType }
            && pingVersionType == typeof(string)
            && typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.GameMode)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var pingGameModeType,
            }
            && pingGameModeType == typeof(GameMode)
    );
    Check(
        "server list ping event exposes read-only fields and cancel",
        typeof(ServerListPingEvent).GetProperty(
            nameof(ServerListPingEvent.NetworkProtocolVersion)
        )
            is { CanRead: true, CanWrite: false, PropertyType: var pingProtocolType }
            && pingProtocolType == typeof(int)
            && typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.ServerGuid)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var pingGuidType,
            }
            && pingGuidType == typeof(string)
            && typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.LocalPort)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var pingPortType,
            }
            && pingPortType == typeof(int)
            && typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.LocalPortV6)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var pingPortV6Type,
            }
            && pingPortV6Type == typeof(int)
            && typeof(ServerListPingEvent).GetProperty(nameof(ServerListPingEvent.IsCancelled))
                is { CanRead: true, CanWrite: false }
            && typeof(ServerListPingEvent).GetMethod(
                nameof(ServerListPingEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    serverListPing.Dispose();
    Check("server list ping event dispose clears the handle", serverListPing.Handle == 0);
    Check(
        "server list ping event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ServerListPingEvent.From(InteropServerListPingEvent.Borrow(0x191), disposedScope)
        )
    );

    Check(
        "plugin enable event rejects null interop",
        Throws<ArgumentNullException>(() => PluginEnableEvent.From(null!, pingMapPluginScope))
    );
    var pluginEnable = PluginEnableEvent.From(
        InteropPluginEnableEvent.Borrow(0x192),
        pingMapPluginScope
    );
    Check(
        "plugin enable event exposes the borrowed plugin",
        pluginEnable.Handle == 0x192
            && typeof(PluginEnableEvent).GetProperty(nameof(PluginEnableEvent.Plugin)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var enablePluginType,
            }
            && enablePluginType == typeof(Plugin)
    );
    pluginEnable.Dispose();
    Check("plugin enable event dispose clears the handle", pluginEnable.Handle == 0);
    Check(
        "plugin enable event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PluginEnableEvent.From(InteropPluginEnableEvent.Borrow(0x193), disposedScope)
        )
    );

    Check(
        "plugin disable event rejects null interop",
        Throws<ArgumentNullException>(() => PluginDisableEvent.From(null!, pingMapPluginScope))
    );
    var pluginDisable = PluginDisableEvent.From(
        InteropPluginDisableEvent.Borrow(0x194),
        pingMapPluginScope
    );
    Check(
        "plugin disable event exposes the borrowed plugin",
        pluginDisable.Handle == 0x194
            && typeof(PluginDisableEvent).GetProperty(nameof(PluginDisableEvent.Plugin)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var disablePluginType,
            }
            && disablePluginType == typeof(Plugin)
    );
    pluginDisable.Dispose();
    Check("plugin disable event dispose clears the handle", pluginDisable.Handle == 0);
    Check(
        "plugin disable event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PluginDisableEvent.From(InteropPluginDisableEvent.Borrow(0x195), disposedScope)
        )
    );

    Check(
        "event exposes the server list ping, map initialize and plugin lifecycle casts",
        typeof(Event).GetMethod(nameof(Event.AsServerListPing), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsMapInitialize), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsPluginEnable), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsPluginDisable), Type.EmptyTypes) is not null
    );

    var mapPlayer = Player.From(InteropPlayer.Borrow(0x196), pingMapPluginScope);
    Check(
        "player send map rejects a null map",
        Throws<ArgumentNullException>(() => mapPlayer.SendMap(null!))
    );
}

// Endstone entity knockback/teleport event wrappers: borrowed views and disposal.
using (var entityScope = new BindingScope())
{
    var disposedScope = new BindingScope();
    disposedScope.Dispose();
    Check(
        "actor knockback event rejects null interop",
        Throws<ArgumentNullException>(() => ActorKnockbackEvent.From(null!, entityScope))
    );
    var knockback = ActorKnockbackEvent.From(
        InteropActorKnockbackEvent.Borrow(0x160),
        entityScope
    );
    Check(
        "actor knockback event is borrowed only",
        !typeof(ActorKnockbackEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("actor knockback event bridges the handle", knockback.Handle == 0x160);
    Check(
        "actor knockback event exposes actor, source, vector and cancel",
        typeof(ActorKnockbackEvent).GetProperty(nameof(ActorKnockbackEvent.Actor)) is
        {
            CanRead: true,
            CanWrite: false,
            PropertyType: var knockbackActorType,
        }
            && knockbackActorType == typeof(Mob)
            && typeof(ActorKnockbackEvent).GetProperty(nameof(ActorKnockbackEvent.Source)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var knockbackSourceType,
            }
            && knockbackSourceType == typeof(Actor)
            && typeof(ActorKnockbackEvent).GetProperty(nameof(ActorKnockbackEvent.Knockback))
                is { CanRead: true, CanWrite: false, PropertyType: var knockbackVectorType }
            && knockbackVectorType == typeof(System.Numerics.Vector3)
            && typeof(ActorKnockbackEvent).GetProperty(nameof(ActorKnockbackEvent.IsCancelled))
                is { CanRead: true, CanWrite: false }
            && typeof(ActorKnockbackEvent).GetMethod(
                nameof(ActorKnockbackEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    knockback.Dispose();
    Check("actor knockback event dispose clears the handle", knockback.Handle == 0);
    Check(
        "actor knockback event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = knockback.Interop;
        })
    );
    Check(
        "actor knockback event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ActorKnockbackEvent.From(InteropActorKnockbackEvent.Borrow(0x161), disposedScope)
        )
    );

    Check(
        "actor teleport event rejects null interop",
        Throws<ArgumentNullException>(() => ActorTeleportEvent.From(null!, entityScope))
    );
    var actorTeleport = ActorTeleportEvent.From(
        InteropActorTeleportEvent.Borrow(0x162),
        entityScope
    );
    Check(
        "actor teleport event is borrowed only",
        !typeof(ActorTeleportEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("actor teleport event bridges the handle", actorTeleport.Handle == 0x162);
    Check(
        "actor teleport event exposes actor, writable locations and cancel",
        typeof(ActorTeleportEvent).GetProperty(nameof(ActorTeleportEvent.Actor)) is
        {
            CanRead: true,
            CanWrite: false,
            PropertyType: var actorTeleportActorType,
        }
            && actorTeleportActorType == typeof(Actor)
            && typeof(ActorTeleportEvent).GetProperty(nameof(ActorTeleportEvent.FromLocation)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var teleportFromType,
            }
            && teleportFromType == typeof(PlayerLocation)
            && typeof(ActorTeleportEvent).GetProperty(nameof(ActorTeleportEvent.ToLocation)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var teleportToType,
            }
            && teleportToType == typeof(PlayerLocation)
            && typeof(ActorTeleportEvent).GetProperty(nameof(ActorTeleportEvent.IsCancelled))
                is { CanRead: true, CanWrite: false }
            && typeof(ActorTeleportEvent).GetMethod(
                nameof(ActorTeleportEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    actorTeleport.Dispose();
    Check("actor teleport event dispose clears the handle", actorTeleport.Handle == 0);
    Check(
        "actor teleport event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = actorTeleport.Interop;
        })
    );
    Check(
        "actor teleport event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            ActorTeleportEvent.From(InteropActorTeleportEvent.Borrow(0x163), disposedScope)
        )
    );
    Check(
        "event exposes the knockback and teleport casts",
        typeof(Event).GetMethod(nameof(Event.AsActorKnockback), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsActorTeleport), Type.EmptyTypes) is not null
    );
}

// Endstone combat and player-state event wrappers: borrowed views, game-mode enum and disposal.
using (var stateScope = new BindingScope())
{
    var disposedScope = new BindingScope();
    disposedScope.Dispose();
    Check(
        "endstone game mode mirrors native values",
        (int)GameMode.Survival == 0
            && (int)GameMode.Creative == 1
            && (int)GameMode.Adventure == 2
            && (int)GameMode.Spectator == 3
    );
    Check(
        "player game mode exposes the idiomatic enum",
        typeof(Player).GetProperty(nameof(Player.GameMode))?.PropertyType == typeof(GameMode)
    );

    Check(
        "player respawn event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerRespawnEvent.From(null!, stateScope))
    );
    var respawn = PlayerRespawnEvent.From(
        InteropPlayerRespawnEvent.Borrow(0x120),
        stateScope
    );
    Check(
        "player respawn event is borrowed only",
        !typeof(PlayerRespawnEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player respawn event bridges the handle", respawn.Handle == 0x120);
    Check(
        "player respawn event exposes a read-only player",
        typeof(PlayerRespawnEvent).GetProperty(nameof(PlayerRespawnEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PlayerRespawnEvent).GetMethod("Cancel") is null
            && typeof(PlayerRespawnEvent).GetProperty("IsCancelled") is null
    );
    respawn.Dispose();
    Check("player respawn event dispose clears the handle", respawn.Handle == 0);
    Check(
        "player respawn event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = respawn.Interop;
        })
    );
    Check(
        "player respawn event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerRespawnEvent.From(InteropPlayerRespawnEvent.Borrow(0x121), disposedScope)
        )
    );

    Check(
        "player game mode change event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerGameModeChangeEvent.From(null!, stateScope))
    );
    var gameModeChange = PlayerGameModeChangeEvent.From(
        InteropPlayerGameModeChangeEvent.Borrow(0x122),
        stateScope
    );
    Check(
        "player game mode change event is borrowed only",
        !typeof(PlayerGameModeChangeEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check(
        "player game mode change event bridges the handle",
        gameModeChange.Handle == 0x122
    );
    Check(
        "player game mode change event exposes read-only state and cancel",
        typeof(PlayerGameModeChangeEvent).GetProperty(
            nameof(PlayerGameModeChangeEvent.Player)
        ) is { CanRead: true, CanWrite: false }
            && typeof(PlayerGameModeChangeEvent).GetProperty(
                nameof(PlayerGameModeChangeEvent.NewGameMode)
            ) is { CanRead: true, CanWrite: false, PropertyType: var modeType }
            && modeType == typeof(GameMode)
            && typeof(PlayerGameModeChangeEvent).GetProperty(
                nameof(PlayerGameModeChangeEvent.IsCancelled)
            ) is { CanRead: true, CanWrite: false }
            && typeof(PlayerGameModeChangeEvent).GetMethod(
                nameof(PlayerGameModeChangeEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    gameModeChange.Dispose();
    Check(
        "player game mode change event dispose clears the handle",
        gameModeChange.Handle == 0
    );
    Check(
        "player game mode change event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = gameModeChange.Interop;
        })
    );
    Check(
        "player game mode change event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerGameModeChangeEvent.From(
                InteropPlayerGameModeChangeEvent.Borrow(0x123),
                disposedScope
            )
        )
    );
    Check(
        "event exposes the new player-state casts",
        typeof(Event).GetMethod(nameof(Event.AsPlayerRespawn), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(
                nameof(Event.AsPlayerGameModeChange),
                Type.EmptyTypes
            ) is not null
    );
}

// Endstone remaining player-state event wrappers: borrowed views, location snapshots, hand enum
// and disposal.
using (var playerStateScope = new BindingScope())
{
    var disposedScope = new BindingScope();
    disposedScope.Dispose();
    Check(
        "endstone player hand mirrors native values",
        (int)PlayerHand.MainHand == 0 && (int)PlayerHand.OffHand == 1
    );
    Check(
        "player location rejects a null world",
        Throws<ArgumentNullException>(() => new PlayerLocation(null!, 0, 0, 0))
    );
    var location = new PlayerLocation("Overworld", 1.5f, 64.0f, -2.5f, 90.0f, -15.0f);
    Check(
        "player location keeps its values",
        location.World == "Overworld"
            && location.X == 1.5f
            && location.Y == 64.0f
            && location.Z == -2.5f
            && location.Yaw == 90.0f
            && location.Pitch == -15.0f
    );
    Check(
        "player location exposes read-only properties",
        typeof(PlayerLocation).GetProperty(nameof(PlayerLocation.World)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PlayerLocation).GetProperty(nameof(PlayerLocation.X)) is
            {
                CanRead: true,
                CanWrite: false,
            }
    );

    Check(
        "player kick event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerKickEvent.From(null!, playerStateScope))
    );
    var kick = PlayerKickEvent.From(InteropPlayerKickEvent.Borrow(0x130), playerStateScope);
    Check(
        "player kick event is borrowed only",
        !typeof(PlayerKickEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player kick event bridges the handle", kick.Handle == 0x130);
    Check(
        "player kick event exposes writable reason and cancel",
        typeof(PlayerKickEvent).GetProperty(nameof(PlayerKickEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PlayerKickEvent).GetProperty(nameof(PlayerKickEvent.Reason)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var reasonType,
            }
            && reasonType == typeof(string)
            && typeof(PlayerKickEvent).GetProperty(nameof(PlayerKickEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PlayerKickEvent).GetMethod(nameof(PlayerKickEvent.Cancel), Type.EmptyTypes)
                is not null
    );
    kick.Dispose();
    Check("player kick event dispose clears the handle", kick.Handle == 0);
    Check(
        "player kick event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = kick.Interop;
        })
    );
    Check(
        "player kick event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerKickEvent.From(InteropPlayerKickEvent.Borrow(0x131), disposedScope)
        )
    );

    Check(
        "player login event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerLoginEvent.From(null!, playerStateScope))
    );
    var login = PlayerLoginEvent.From(InteropPlayerLoginEvent.Borrow(0x132), playerStateScope);
    Check(
        "player login event is borrowed only",
        !typeof(PlayerLoginEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player login event bridges the handle", login.Handle == 0x132);
    Check(
        "player login event exposes writable kick message and cancel",
        typeof(PlayerLoginEvent).GetProperty(nameof(PlayerLoginEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PlayerLoginEvent).GetProperty(nameof(PlayerLoginEvent.KickMessage)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var messageType,
            }
            && messageType == typeof(string)
            && typeof(PlayerLoginEvent).GetProperty(nameof(PlayerLoginEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PlayerLoginEvent).GetMethod(
                nameof(PlayerLoginEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    login.Dispose();
    Check("player login event dispose clears the handle", login.Handle == 0);
    Check(
        "player login event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = login.Interop;
        })
    );
    Check(
        "player login event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerLoginEvent.From(InteropPlayerLoginEvent.Borrow(0x133), disposedScope)
        )
    );

    Check(
        "player move event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerMoveEvent.From(null!, playerStateScope))
    );
    var move = PlayerMoveEvent.From(InteropPlayerMoveEvent.Borrow(0x134), playerStateScope);
    Check(
        "player move event is borrowed only",
        !typeof(PlayerMoveEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player move event bridges the handle", move.Handle == 0x134);
    Check(
        "player move event exposes writable locations and cancel",
        typeof(PlayerMoveEvent).GetProperty(nameof(PlayerMoveEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PlayerMoveEvent).GetProperty(nameof(PlayerMoveEvent.FromLocation)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var fromType,
            }
            && fromType == typeof(PlayerLocation)
            && typeof(PlayerMoveEvent).GetProperty(nameof(PlayerMoveEvent.ToLocation)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var toType,
            }
            && toType == typeof(PlayerLocation)
            && typeof(PlayerMoveEvent).GetProperty(nameof(PlayerMoveEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PlayerMoveEvent).GetMethod(nameof(PlayerMoveEvent.Cancel), Type.EmptyTypes)
                is not null
    );
    move.Dispose();
    Check("player move event dispose clears the handle", move.Handle == 0);
    Check(
        "player move event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = move.Interop;
        })
    );
    Check(
        "player move event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerMoveEvent.From(InteropPlayerMoveEvent.Borrow(0x135), disposedScope)
        )
    );

    Check(
        "player teleport event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerTeleportEvent.From(null!, playerStateScope))
    );
    var teleport = PlayerTeleportEvent.From(
        InteropPlayerTeleportEvent.Borrow(0x136),
        playerStateScope
    );
    Check(
        "player teleport event is borrowed only",
        !typeof(PlayerTeleportEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player teleport event bridges the handle", teleport.Handle == 0x136);
    Check(
        "player teleport event exposes writable locations and cancel",
        typeof(PlayerTeleportEvent).GetProperty(nameof(PlayerTeleportEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PlayerTeleportEvent).GetProperty(nameof(PlayerTeleportEvent.FromLocation)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var teleportFromType,
            }
            && teleportFromType == typeof(PlayerLocation)
            && typeof(PlayerTeleportEvent).GetProperty(nameof(PlayerTeleportEvent.ToLocation)) is
            {
                CanRead: true,
                CanWrite: true,
                PropertyType: var teleportToType,
            }
            && teleportToType == typeof(PlayerLocation)
            && typeof(PlayerTeleportEvent).GetProperty(nameof(PlayerTeleportEvent.IsCancelled))
                is { CanRead: true, CanWrite: false }
            && typeof(PlayerTeleportEvent).GetMethod(
                nameof(PlayerTeleportEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    teleport.Dispose();
    Check("player teleport event dispose clears the handle", teleport.Handle == 0);
    Check(
        "player teleport event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = teleport.Interop;
        })
    );
    Check(
        "player teleport event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerTeleportEvent.From(
                InteropPlayerTeleportEvent.Borrow(0x137),
                disposedScope
            )
        )
    );

    Check(
        "player item held event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerItemHeldEvent.From(null!, playerStateScope))
    );
    var held = PlayerItemHeldEvent.From(
        InteropPlayerItemHeldEvent.Borrow(0x138),
        playerStateScope
    );
    Check(
        "player item held event is borrowed only",
        !typeof(PlayerItemHeldEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player item held event bridges the handle", held.Handle == 0x138);
    Check(
        "player item held event exposes read-only slots and cancel",
        typeof(PlayerItemHeldEvent).GetProperty(nameof(PlayerItemHeldEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PlayerItemHeldEvent).GetProperty(nameof(PlayerItemHeldEvent.PreviousSlot))
                is { CanRead: true, CanWrite: false, PropertyType: var previousType }
            && previousType == typeof(int)
            && typeof(PlayerItemHeldEvent).GetProperty(nameof(PlayerItemHeldEvent.NewSlot)) is
            {
                CanRead: true,
                CanWrite: false,
                PropertyType: var newType,
            }
            && newType == typeof(int)
            && typeof(PlayerItemHeldEvent).GetProperty(nameof(PlayerItemHeldEvent.IsCancelled))
                is { CanRead: true, CanWrite: false }
            && typeof(PlayerItemHeldEvent).GetMethod(
                nameof(PlayerItemHeldEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    held.Dispose();
    Check("player item held event dispose clears the handle", held.Handle == 0);
    Check(
        "player item held event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = held.Interop;
        })
    );
    Check(
        "player item held event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerItemHeldEvent.From(
                InteropPlayerItemHeldEvent.Borrow(0x139),
                disposedScope
            )
        )
    );

    Check(
        "player item consume event rejects null interop",
        Throws<ArgumentNullException>(() => PlayerItemConsumeEvent.From(null!, playerStateScope))
    );
    var consume = PlayerItemConsumeEvent.From(
        InteropPlayerItemConsumeEvent.Borrow(0x13A),
        playerStateScope
    );
    Check(
        "player item consume event is borrowed only",
        !typeof(PlayerItemConsumeEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("player item consume event bridges the handle", consume.Handle == 0x13A);
    Check(
        "player item consume event exposes borrowed item, hand and cancel",
        typeof(PlayerItemConsumeEvent).GetProperty(nameof(PlayerItemConsumeEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PlayerItemConsumeEvent).GetProperty(
                nameof(PlayerItemConsumeEvent.Item)
            ) is { CanRead: true, CanWrite: false, PropertyType: var itemType }
            && itemType == typeof(ItemStack)
            && typeof(PlayerItemConsumeEvent).GetProperty(
                nameof(PlayerItemConsumeEvent.Hand)
            ) is { CanRead: true, CanWrite: false, PropertyType: var handType }
            && handType == typeof(PlayerHand)
            && typeof(PlayerItemConsumeEvent).GetProperty(
                nameof(PlayerItemConsumeEvent.IsCancelled)
            ) is { CanRead: true, CanWrite: false }
            && typeof(PlayerItemConsumeEvent).GetMethod(
                nameof(PlayerItemConsumeEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    consume.Dispose();
    Check("player item consume event dispose clears the handle", consume.Handle == 0);
    Check(
        "player item consume event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = consume.Interop;
        })
    );
    Check(
        "player item consume event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PlayerItemConsumeEvent.From(
                InteropPlayerItemConsumeEvent.Borrow(0x13B),
                disposedScope
            )
        )
    );

    Check(
        "event exposes the remaining player-state casts",
        typeof(Event).GetMethod(nameof(Event.AsPlayerKick), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsPlayerLogin), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsPlayerMove), Type.EmptyTypes) is not null
            && typeof(Event).GetMethod(nameof(Event.AsPlayerTeleport), Type.EmptyTypes)
                is not null
            && typeof(Event).GetMethod(nameof(Event.AsPlayerItemHeld), Type.EmptyTypes)
                is not null
            && typeof(Event).GetMethod(nameof(Event.AsPlayerItemConsume), Type.EmptyTypes)
                is not null
    );
}

// Endstone packet receive event: borrowed wrapper, borrowed player, payload and cancel surface.
using (var packetScope = new BindingScope())
{
    var disposedScope = new BindingScope();
    disposedScope.Dispose();
    Check(
        "packet receive event rejects null interop",
        Throws<ArgumentNullException>(() => PacketReceiveEvent.From(null!, packetScope))
    );
    var packetReceive = PacketReceiveEvent.From(
        InteropPacketReceiveEvent.Borrow(0x12A),
        packetScope
    );
    Check(
        "packet receive event is borrowed only",
        !typeof(PacketReceiveEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("packet receive event bridges the handle", packetReceive.Handle == 0x12A);
    Check(
        "packet receive event exposes read-only payload and cancel",
        typeof(PacketReceiveEvent).GetProperty(nameof(PacketReceiveEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PacketReceiveEvent).GetProperty(nameof(PacketReceiveEvent.PacketId)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PacketReceiveEvent).GetProperty(nameof(PacketReceiveEvent.Payload)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PacketReceiveEvent).GetProperty(nameof(PacketReceiveEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PacketReceiveEvent).GetMethod(
                nameof(PacketReceiveEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    packetReceive.Dispose();
    Check("packet receive event dispose clears the handle", packetReceive.Handle == 0);
    Check(
        "packet receive event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = packetReceive.Interop;
        })
    );
    Check(
        "packet receive event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PacketReceiveEvent.From(InteropPacketReceiveEvent.Borrow(0x12B), disposedScope)
        )
    );
    Check(
        "event exposes the packet receive cast",
        typeof(Event).GetMethod(nameof(Event.AsPacketReceive), Type.EmptyTypes) is not null
    );
    Check(
        "packet send event rejects null interop",
        Throws<ArgumentNullException>(() => PacketSendEvent.From(null!, packetScope))
    );
    var packetSend = PacketSendEvent.From(InteropPacketSendEvent.Borrow(0x12C), packetScope);
    Check(
        "packet send event is borrowed only",
        !typeof(PacketSendEvent).GetInterfaces().Contains(typeof(IDisposable))
    );
    Check("packet send event bridges the handle", packetSend.Handle == 0x12C);
    Check(
        "packet send event exposes read-only payload and cancel",
        typeof(PacketSendEvent).GetProperty(nameof(PacketSendEvent.Player)) is
        {
            CanRead: true,
            CanWrite: false,
        }
            && typeof(PacketSendEvent).GetProperty(nameof(PacketSendEvent.PacketId)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PacketSendEvent).GetProperty(nameof(PacketSendEvent.Payload)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PacketSendEvent).GetProperty(nameof(PacketSendEvent.IsCancelled)) is
            {
                CanRead: true,
                CanWrite: false,
            }
            && typeof(PacketSendEvent).GetMethod(
                nameof(PacketSendEvent.Cancel),
                Type.EmptyTypes
            ) is not null
    );
    packetSend.Dispose();
    Check("packet send event dispose clears the handle", packetSend.Handle == 0);
    Check(
        "packet send event Interop throws after dispose",
        Throws<ObjectDisposedException>(() =>
        {
            _ = packetSend.Interop;
        })
    );
    Check(
        "packet send event rejects a disposed scope",
        Throws<InvalidOperationException>(() =>
            PacketSendEvent.From(InteropPacketSendEvent.Borrow(0x12D), disposedScope)
        )
    );
    Check(
        "event exposes the packet send cast",
        typeof(Event).GetMethod(nameof(Event.AsPacketSend), Type.EmptyTypes) is not null
    );
}

// Endstone player messaging: the wrapper validates its argument and invalidates with the player
// before touching the native table.
using (var messageScope = new BindingScope { Identities = new IdentityRegistry() })
{
    var player = Player.From(InteropPlayer.Borrow(0x109), messageScope);
    Check(
        "player send message rejects a null line",
        Throws<ArgumentNullException>(() => player.SendMessage(null!))
    );
    Check(
        "player send packet exposes binary overloads",
        typeof(Player).GetMethod(
            nameof(Player.SendPacket),
            [typeof(int), typeof(ReadOnlySpan<byte>)]
        ) is not null
            && typeof(Player).GetMethod(
                nameof(Player.SendPacket),
                [typeof(int), typeof(byte[])]
            ) is not null
    );
    Check(
        "player send packet rejects a null payload",
        Throws<ArgumentNullException>(() => player.SendPacket(1, (byte[])null!))
    );
    player.Dispose();
    Check(
        "player send message refuses an invalidated player",
        Throws<ObjectDisposedException>(() => player.SendMessage("hello"))
    );
    Check(
        "player chat event exposes a writable format",
        typeof(PlayerChatEvent).GetProperty(nameof(PlayerChatEvent.Format)) is
        {
            CanRead: true,
            CanWrite: true,
        }
    );
    Check(
        "player chat event exposes recipients",
        typeof(PlayerChatEvent).GetProperty(nameof(PlayerChatEvent.Recipients)) is
        {
            CanRead: true,
            CanWrite: false,
        }
    );
    var chatEvent = PlayerChatEvent.From(
        InteropPlayerChatEvent.Borrow(0x115),
        messageScope
    );
    Check("player chat event bridges the handle", chatEvent.Handle == 0x115);
    chatEvent.Dispose();
    Check("player chat event dispose clears the handle", chatEvent.Handle == 0);
}

// Endstone block inventories: the wrapper forwards world/coords/type/amount, reports the actual
// change, treats a non-container as an unchanged zero, and maps shim failures to exceptions.
{
    var fakeBlockInventories = new FakeBlockInventoryBridge();
    BlockInventories.BridgeOverride = fakeBlockInventories;
    try
    {
        Check(
            "block inventories add rejects a null world",
            Throws<ArgumentNullException>(() =>
                BlockInventories.Add(null!, 1, 2, 3, "minecraft:dirt", 1)
            )
        );
        Check(
            "block inventories add rejects a null item type",
            Throws<ArgumentNullException>(() =>
                BlockInventories.Add("Overworld", 1, 2, 3, null!, 1)
            )
        );
        Check(
            "block inventories add rejects an empty world",
            Throws<ArgumentException>(() =>
                BlockInventories.Add("", 1, 2, 3, "minecraft:dirt", 1)
            )
        );
        Check(
            "block inventories remove rejects an empty item type",
            Throws<ArgumentException>(() =>
                BlockInventories.Remove("Overworld", 1, 2, 3, " ", 1)
            )
        );
        Check(
            "block inventories add rejects a negative amount",
            Throws<ArgumentOutOfRangeException>(() =>
                BlockInventories.Add("Overworld", 1, 2, 3, "minecraft:dirt", -1)
            )
        );
        Check("block inventories validation skips the bridge", fakeBlockInventories.Calls == 0);

        fakeBlockInventories.NextAddStatus = BlockInventoryStatus.Ok;
        fakeBlockInventories.NextAddChanged = 17;
        var blockAdded = BlockInventories.Add("Overworld", -87, 101, 8, "minecraft:dirt", 64);
        Check("block inventories add returns the actual change", blockAdded == 17);
        Check(
            "block inventories add forwards its arguments",
            fakeBlockInventories.Matches("Overworld", -87, 101, 8, "minecraft:dirt", 64)
        );

        fakeBlockInventories.NextRemoveStatus = BlockInventoryStatus.Ok;
        fakeBlockInventories.NextRemoveChanged = 5;
        var blockRemoved = BlockInventories.Remove("TheEnd", 1, 2, 3, "dirt", 10);
        Check("block inventories remove returns the actual change", blockRemoved == 5);
        Check(
            "block inventories remove forwards its arguments",
            fakeBlockInventories.Matches("TheEnd", 1, 2, 3, "dirt", 10)
        );

        fakeBlockInventories.NextAddStatus = BlockInventoryStatus.Ok;
        fakeBlockInventories.NextAddChanged = 0;
        Check(
            "block inventories full container returns zero",
            BlockInventories.Add("Nether", 0, 64, 0, "minecraft:dirt", 8) == 0
        );

        var errorReads = fakeBlockInventories.LastErrorCalls;
        fakeBlockInventories.NextRemoveStatus = BlockInventoryStatus.NotContainer;
        fakeBlockInventories.LastErrorText = "This position is not a container.";
        Check(
            "block inventories non-container returns zero",
            BlockInventories.Remove("Overworld", 0, 64, 0, "minecraft:dirt", 8) == 0
        );
        Check(
            "block inventories non-container does not read the error",
            fakeBlockInventories.LastErrorCalls == errorReads
        );

        fakeBlockInventories.NextAddStatus = BlockInventoryStatus.InvalidArgument;
        fakeBlockInventories.LastErrorText = "item type minecraft:air is not allowed";
        Check(
            "block inventories invalid argument throws",
            ThrowsContaining<ArgumentException>(
                () => BlockInventories.Add("Overworld", 0, 64, 0, "minecraft:air", 1),
                "minecraft:air"
            )
        );

        fakeBlockInventories.NextRemoveStatus = BlockInventoryStatus.UnknownWorld;
        fakeBlockInventories.LastErrorText = "no dimension named Nowhere";
        Check(
            "block inventories unknown world throws with the world and detail",
            ThrowsContaining<ArgumentException>(
                () => BlockInventories.Remove("Nowhere", 0, 64, 0, "minecraft:dirt", 1),
                "Nowhere",
                "no dimension named Nowhere"
            )
        );

        fakeBlockInventories.NextAddStatus = BlockInventoryStatus.UnknownItem;
        fakeBlockInventories.LastErrorText = "unknown item type minecraft:nope";
        Check(
            "block inventories unknown item throws with the item and detail",
            ThrowsContaining<ArgumentException>(
                () => BlockInventories.Add("Overworld", 0, 64, 0, "minecraft:nope", 1),
                "minecraft:nope"
            )
        );

        fakeBlockInventories.NextRemoveStatus = BlockInventoryStatus.WrongThread;
        fakeBlockInventories.LastErrorText = "not the server thread";
        Check(
            "block inventories wrong thread throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () => BlockInventories.Remove("Overworld", 0, 64, 0, "minecraft:dirt", 1),
                "not the server thread"
            )
        );

        fakeBlockInventories.NextAddStatus = BlockInventoryStatus.InternalError;
        fakeBlockInventories.LastErrorText = "native failure detail";
        Check(
            "block inventories internal error throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () => BlockInventories.Add("Overworld", 0, 64, 0, "minecraft:dirt", 1),
                "native failure detail"
            )
        );

        fakeBlockInventories.NextAddStatus = (BlockInventoryStatus)99;
        fakeBlockInventories.LastErrorText = null;
        Check(
            "block inventories unknown status throws with the status",
            ThrowsContaining<InvalidOperationException>(
                () => BlockInventories.Add("Overworld", 0, 64, 0, "minecraft:dirt", 1),
                "99"
            )
        );
    }
    finally
    {
        BlockInventories.BridgeOverride = null;
    }
}

// Endstone entity containers: the wrapper normalizes the container type, validates the slot,
// forwards the request, reports the actual change and maps shim failures to exceptions.
{
    var fakeEntityContainers = new FakeEntityContainerWriteBridge();
    EntityContainers.BridgeOverride = fakeEntityContainers;
    try
    {
        Check(
            "entity containers add rejects a null world",
            Throws<ArgumentNullException>(() =>
                EntityContainers.Add(
                    null!,
                    1,
                    2,
                    3,
                    "minecraft:armor_stand",
                    0,
                    "minecraft:dirt",
                    1
                )
            )
        );
        Check(
            "entity containers add rejects a null container type",
            Throws<ArgumentNullException>(() =>
                EntityContainers.Add("Overworld", 1, 2, 3, null!, 0, "minecraft:dirt", 1)
            )
        );
        Check(
            "entity containers add rejects a null item type",
            Throws<ArgumentNullException>(() =>
                EntityContainers.Add(
                    "Overworld",
                    1,
                    2,
                    3,
                    "minecraft:armor_stand",
                    0,
                    null!,
                    1
                )
            )
        );
        Check(
            "entity containers add rejects an empty world",
            Throws<ArgumentException>(() =>
                EntityContainers.Add("", 1, 2, 3, "minecraft:armor_stand", 0, "minecraft:dirt", 1)
            )
        );
        Check(
            "entity containers remove rejects an empty container type",
            Throws<ArgumentException>(() =>
                EntityContainers.Remove(
                    "Overworld",
                    1,
                    2,
                    3,
                    " ",
                    0,
                    "minecraft:dirt",
                    1
                )
            )
        );
        Check(
            "entity containers remove rejects an empty item type",
            Throws<ArgumentException>(() =>
                EntityContainers.Remove(
                    "Overworld",
                    1,
                    2,
                    3,
                    "minecraft:armor_stand",
                    0,
                    " ",
                    1
                )
            )
        );
        Check(
            "entity containers add rejects a negative amount",
            Throws<ArgumentOutOfRangeException>(() =>
                EntityContainers.Add(
                    "Overworld",
                    1,
                    2,
                    3,
                    "minecraft:armor_stand",
                    0,
                    "minecraft:dirt",
                    -1
                )
            )
        );
        Check(
            "entity containers rejects an armor stand slot outside zero through five",
            Throws<ArgumentOutOfRangeException>(() =>
                EntityContainers.Add(
                    "Overworld",
                    1,
                    2,
                    3,
                    "armor_stand",
                    6,
                    "minecraft:dirt",
                    1
                )
            )
        );
        Check(
            "entity containers rejects an item frame slot other than zero",
            Throws<ArgumentOutOfRangeException>(() =>
                EntityContainers.Remove(
                    "Overworld",
                    1,
                    2,
                    3,
                    "minecraft:glow_item_frame",
                    1,
                    "minecraft:dirt",
                    1
                )
            )
        );
        Check(
            "entity containers rejects an unknown container type",
            Throws<ArgumentException>(() =>
                EntityContainers.Add(
                    "Overworld",
                    1,
                    2,
                    3,
                    "minecraft:chest",
                    0,
                    "minecraft:dirt",
                    1
                )
            )
        );
        Check("entity containers validation skips the bridge", fakeEntityContainers.Calls == 0);

        fakeEntityContainers.NextAddStatus = EntityContainerWriteStatus.Ok;
        fakeEntityContainers.NextAddChanged = 1;
        var containerAdded = EntityContainers.Add(
            "Overworld",
            -88,
            101,
            9,
            "armor_stand",
            3,
            "minecraft:iron_helmet",
            1
        );
        Check("entity containers add returns the actual change", containerAdded == 1);
        Check(
            "entity containers add normalizes the container type and forwards its arguments",
            fakeEntityContainers.Matches(
                "Overworld",
                -88,
                101,
                9,
                "minecraft:armor_stand",
                3,
                "minecraft:iron_helmet",
                1
            )
        );

        fakeEntityContainers.NextRemoveStatus = EntityContainerWriteStatus.Ok;
        fakeEntityContainers.NextRemoveChanged = 1;
        var containerRemoved = EntityContainers.Remove(
            "TheEnd",
            1,
            2,
            3,
            "minecraft:glow_item_frame",
            0,
            "dirt",
            2
        );
        Check("entity containers remove returns the actual change", containerRemoved == 1);
        Check(
            "entity containers remove forwards its arguments",
            fakeEntityContainers.Matches(
                "TheEnd",
                1,
                2,
                3,
                "minecraft:glow_item_frame",
                0,
                "dirt",
                2
            )
        );

        var errorReads = fakeEntityContainers.LastErrorCalls;
        fakeEntityContainers.NextRemoveStatus = EntityContainerWriteStatus.NotFound;
        fakeEntityContainers.LastErrorText = "The position has no armor stand.";
        Check(
            "entity containers missing target returns zero",
            EntityContainers.Remove(
                "Overworld",
                0,
                64,
                0,
                "minecraft:armor_stand",
                0,
                "minecraft:dirt",
                8
            ) == 0
        );
        Check(
            "entity containers missing target does not read the error",
            fakeEntityContainers.LastErrorCalls == errorReads
        );

        fakeEntityContainers.NextAddStatus = EntityContainerWriteStatus.InvalidArgument;
        fakeEntityContainers.LastErrorText = "item type minecraft:air is not allowed";
        Check(
            "entity containers invalid argument throws",
            ThrowsContaining<ArgumentException>(
                () =>
                    EntityContainers.Add(
                        "Overworld",
                        0,
                        64,
                        0,
                        "minecraft:item_frame",
                        0,
                        "minecraft:air",
                        1
                    ),
                "minecraft:air"
            )
        );

        fakeEntityContainers.NextRemoveStatus = EntityContainerWriteStatus.UnknownWorld;
        fakeEntityContainers.LastErrorText = "no dimension named Nowhere";
        Check(
            "entity containers unknown world throws with the world and detail",
            ThrowsContaining<ArgumentException>(
                () =>
                    EntityContainers.Remove(
                        "Nowhere",
                        0,
                        64,
                        0,
                        "minecraft:armor_stand",
                        0,
                        "minecraft:dirt",
                        1
                    ),
                "Nowhere",
                "no dimension named Nowhere"
            )
        );

        fakeEntityContainers.NextAddStatus = EntityContainerWriteStatus.UnknownItem;
        fakeEntityContainers.LastErrorText = "unknown item type minecraft:nope";
        Check(
            "entity containers unknown item throws with the item and detail",
            ThrowsContaining<ArgumentException>(
                () =>
                    EntityContainers.Add(
                        "Overworld",
                        0,
                        64,
                        0,
                        "minecraft:armor_stand",
                        0,
                        "minecraft:nope",
                        1
                    ),
                "minecraft:nope"
            )
        );

        fakeEntityContainers.NextRemoveStatus = EntityContainerWriteStatus.WrongThread;
        fakeEntityContainers.LastErrorText = "not the server thread";
        Check(
            "entity containers wrong thread throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () =>
                    EntityContainers.Remove(
                        "Overworld",
                        0,
                        64,
                        0,
                        "minecraft:item_frame",
                        0,
                        "minecraft:dirt",
                        1
                    ),
                "not the server thread"
            )
        );

        fakeEntityContainers.NextAddStatus = EntityContainerWriteStatus.InternalError;
        fakeEntityContainers.LastErrorText = "native failure detail";
        Check(
            "entity containers internal error throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () =>
                    EntityContainers.Add(
                        "Overworld",
                        0,
                        64,
                        0,
                        "minecraft:item_frame",
                        0,
                        "minecraft:dirt",
                        1
                    ),
                "native failure detail"
            )
        );

        fakeEntityContainers.NextAddStatus = (EntityContainerWriteStatus)99;
        fakeEntityContainers.LastErrorText = null;
        Check(
            "entity containers unknown status throws with the status",
            ThrowsContaining<InvalidOperationException>(
                () =>
                    EntityContainers.Add(
                        "Overworld",
                        0,
                        64,
                        0,
                        "minecraft:item_frame",
                        0,
                        "minecraft:dirt",
                        1
                    ),
                "99"
            )
        );
    }
    finally
    {
        EntityContainers.BridgeOverride = null;
    }
}

// Endstone actor state flags: the wrapper forwards the native handle through the shim seam,
// reads both flags, and maps shim failures to exceptions.
{
    var fakeActorState = new FakeActorStateBridge();
    ActorStates.BridgeOverride = fakeActorState;
    try
    {
        var actor = Actor.From(InteropActor.Borrow(0x220));
        fakeActorState.NextStatus = ActorStateStatus.Ok;
        fakeActorState.NextSheared = true;
        fakeActorState.NextLeashed = true;
        Check("actor state reads both flags", actor.IsSheared && actor.IsLeashed);
        Check("actor state forwards its handle", fakeActorState.LastActor == 0x220);

        fakeActorState.NextSheared = false;
        fakeActorState.NextLeashed = true;
        Check("actor state reads leashed without sheared", !actor.IsSheared && actor.IsLeashed);

        fakeActorState.NextStatus = ActorStateStatus.InvalidArgument;
        fakeActorState.LastErrorText = "the actor handle is not valid";
        Check(
            "actor state invalid argument throws with the detail",
            ThrowsContaining<ArgumentException>(() => _ = actor.IsSheared, "not valid")
        );

        fakeActorState.NextStatus = ActorStateStatus.WrongThread;
        fakeActorState.LastErrorText = "not the server thread";
        Check(
            "actor state wrong thread throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () => _ = actor.IsLeashed,
                "not the server thread"
            )
        );

        fakeActorState.NextStatus = ActorStateStatus.InternalError;
        fakeActorState.LastErrorText = "native failure detail";
        Check(
            "actor state internal error throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () => _ = actor.IsLeashed,
                "native failure detail"
            )
        );

        fakeActorState.NextStatus = (ActorStateStatus)99;
        fakeActorState.LastErrorText = null;
        Check(
            "actor state unknown status throws with the status",
            ThrowsContaining<InvalidOperationException>(() => _ = actor.IsSheared, "99")
        );

        actor.Dispose();
        Check(
            "actor state refuses a disposed actor",
            Throws<ObjectDisposedException>(() => _ = actor.IsSheared)
        );
    }
    finally
    {
        ActorStates.BridgeOverride = null;
    }
}

// Endstone sign text: the reader forwards world/coords, returns both faces as snapshots, treats
// a non-sign block as null, and maps shim failures to exceptions.
{
    var fakeSigns = new FakeSignBridge();
    Signs.BridgeOverride = fakeSigns;
    try
    {
        Check(
            "signs rejects a null world",
            Throws<ArgumentNullException>(() => Signs.TryRead(null!, 1, 2, 3))
        );
        Check(
            "signs rejects an empty world",
            Throws<ArgumentException>(() => Signs.TryRead(" ", 1, 2, 3))
        );
        Check("signs validation skips the bridge", fakeSigns.Calls == 0);

        fakeSigns.NextStatus = SignStatus.Ok;
        fakeSigns.FrontLines = ["top", "", "third", "bottom"];
        fakeSigns.BackLines = ["back top", "back 2", "", "back 4"];
        fakeSigns.Decoration = new SignDecoration(0x112233, 0x445566, true, false, true);
        var signText = Signs.TryRead("Overworld", -87, 101, 8);
        Check(
            "signs read returns both faces",
            signText is not null
                && signText.FrontLines is ["top", "", "third", "bottom"]
                && signText.BackLines is ["back top", "back 2", "", "back 4"]
        );
        Check(
            "signs read returns the decoration on both faces",
            signText!.Decoration is
            {
                FrontColor: 0x112233,
                BackColor: 0x445566,
                FrontGlowing: true,
                BackGlowing: false,
                Waxed: true,
            }
                && signText.FrontColor == 0x112233
                && signText.BackColor == 0x445566
                && signText.FrontGlowing
                && !signText.BackGlowing
                && signText.Waxed
        );
        Check(
            "signs read forwards its arguments",
            fakeSigns.Matches("Overworld", -87, 101, 8)
        );
        fakeSigns.FrontLines[0] = "mutated";
        Check("signs read snapshots the front lines", signText!.FrontLines[0] == "top");
        fakeSigns.BackLines[3] = "mutated";
        Check("signs read snapshots the back lines", signText.BackLines[3] == "back 4");

        var errorReads = fakeSigns.LastErrorCalls;
        fakeSigns.NextStatus = SignStatus.NotSign;
        fakeSigns.LastErrorText = "This position is not a sign.";
        Check(
            "signs non-sign returns null",
            Signs.TryRead("Overworld", 0, 64, 0) is null
        );
        Check(
            "signs non-sign does not read the error",
            fakeSigns.LastErrorCalls == errorReads
        );

        fakeSigns.NextStatus = SignStatus.InvalidArgument;
        fakeSigns.LastErrorText = "block position is out of range";
        Check(
            "signs invalid argument throws with the detail",
            ThrowsContaining<ArgumentException>(
                () => Signs.TryRead("Overworld", 0, 64, 0),
                "out of range"
            )
        );

        fakeSigns.NextStatus = SignStatus.UnknownWorld;
        fakeSigns.LastErrorText = "no dimension named Nowhere";
        Check(
            "signs unknown world throws with the world and detail",
            ThrowsContaining<ArgumentException>(
                () => Signs.TryRead("Nowhere", 0, 64, 0),
                "Nowhere",
                "no dimension named Nowhere"
            )
        );

        fakeSigns.NextStatus = SignStatus.WrongThread;
        fakeSigns.LastErrorText = "not the server thread";
        Check(
            "signs wrong thread throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () => Signs.TryRead("Overworld", 0, 64, 0),
                "not the server thread"
            )
        );

        fakeSigns.NextStatus = SignStatus.InternalError;
        fakeSigns.LastErrorText = "native failure detail";
        Check(
            "signs internal error throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () => Signs.TryRead("Overworld", 0, 64, 0),
                "native failure detail"
            )
        );

        fakeSigns.NextStatus = (SignStatus)99;
        fakeSigns.LastErrorText = null;
        Check(
            "signs unknown status throws with the status",
            ThrowsContaining<InvalidOperationException>(
                () => Signs.TryRead("Overworld", 0, 64, 0),
                "99"
            )
        );

        Check(
            "sign text rejects a wrong line count",
            Throws<ArgumentException>(() =>
                new SignText(["a", "b"], ["", "", "", ""])
            )
        );
        Check(
            "sign text rejects null lines",
            Throws<ArgumentNullException>(() => new SignText(null!, ["", "", "", ""]))
        );
        Check(
            "sign text rejects a null line",
            Throws<ArgumentException>(() =>
                new SignText(["a", null!, "c", "d"], ["", "", "", ""])
            )
        );
    }
    finally
    {
        Signs.BridgeOverride = null;
    }
}

// Endstone sign writing: argument validation, forwarded faces, non-sign false and shim errors.
{
    var fakeSigns = new FakeSignBridge();
    Signs.BridgeOverride = fakeSigns;
    var empty = new[] { "", "", "", "" };
    try
    {
        Check(
            "sign write rejects a null world",
            Throws<ArgumentNullException>(() =>
                Signs.TryWrite(null!, 1, 2, 3, ["", "", "", ""], ["", "", "", ""])
            )
        );
        Check(
            "sign write rejects an empty world",
            Throws<ArgumentException>(() =>
                Signs.TryWrite(" ", 1, 2, 3, ["", "", "", ""], ["", "", "", ""])
            )
        );
        Check(
            "sign write rejects a null front list",
            Throws<ArgumentNullException>(() =>
                Signs.TryWrite("Overworld", 1, 2, 3, null!, empty)
            )
        );
        Check(
            "sign write rejects a null back list",
            Throws<ArgumentNullException>(() =>
                Signs.TryWrite("Overworld", 1, 2, 3, empty, null!)
            )
        );
        Check(
            "sign write rejects a short front list",
            Throws<ArgumentException>(() =>
                Signs.TryWrite("Overworld", 1, 2, 3, ["a", "b", "c"], empty)
            )
        );
        Check(
            "sign write rejects a long back list",
            Throws<ArgumentException>(() =>
                Signs.TryWrite("Overworld", 1, 2, 3, empty, ["a", "b", "c", "d", "e"])
            )
        );
        Check(
            "sign write rejects a null line",
            Throws<ArgumentException>(() =>
                Signs.TryWrite("Overworld", 1, 2, 3, ["a", null!, "c", "d"], empty)
            )
        );
        Check(
            "sign write rejects a line break inside a line",
            Throws<ArgumentException>(() =>
                Signs.TryWrite("Overworld", 1, 2, 3, ["a\nb", "", "", ""], empty)
            )
        );
        Check(
            "sign write rejects a NUL inside a line",
            Throws<ArgumentException>(() =>
                Signs.TryWrite("Overworld", 1, 2, 3, ["a\0b", "", "", ""], empty)
            )
        );
        Check("sign write validation skips the bridge", fakeSigns.Calls == 0);

        fakeSigns.NextStatus = SignStatus.Ok;
        string[] front = ["top", "", "third", "bottom"];
        string[] back = ["back top", "back 2", "", "back 4"];
        Check("sign write returns true", Signs.TryWrite("Overworld", -87, 101, 8, front, back));
        Check(
            "sign write forwards its arguments",
            fakeSigns.Matches("Overworld", -87, 101, 8)
        );
        Check(
            "sign write forwards both faces",
            fakeSigns.LastWrittenFrontLines is ["top", "", "third", "bottom"]
                && fakeSigns.LastWrittenBackLines is ["back top", "back 2", "", "back 4"]
        );
        Check(
            "sign text-only write preserves the existing decoration",
            !fakeSigns.LastWriteCarriedDecoration && fakeSigns.LastWrittenDecoration is null
        );
        front[0] = "mutated";
        Check(
            "sign write copies the front lines before the call",
            fakeSigns.LastWrittenFrontLines[0] == "top"
        );
        Check(
            "sign write accepts empty lines to clear a face",
            Signs.TryWrite("Overworld", 0, 64, 0, empty, empty)
        );
        Check(
            "sign write forwards cleared faces",
            fakeSigns.LastWrittenFrontLines is ["", "", "", ""]
                && fakeSigns.LastWrittenBackLines is ["", "", "", ""]
        );

        var decoration = new SignDecoration(0xAA0000, 0x00BB00, true, true, true);
        string[] decoratedFront = ["red", "", "", ""];
        string[] decoratedBack = ["", "green", "", ""];
        Check(
            "sign write decorated returns true",
            Signs.TryWrite(
                "Overworld",
                -87,
                101,
                8,
                decoratedFront,
                decoratedBack,
                decoration
            )
        );
        Check(
            "sign write decorated forwards its arguments",
            fakeSigns.Matches("Overworld", -87, 101, 8)
                && fakeSigns.LastWrittenFrontLines is ["red", "", "", ""]
                && fakeSigns.LastWrittenBackLines is ["", "green", "", ""]
        );
        Check(
            "sign write decorated forwards the decoration",
            fakeSigns.LastWriteCarriedDecoration
                && fakeSigns.LastWrittenDecoration is
                {
                    FrontColor: 0xAA0000,
                    BackColor: 0x00BB00,
                    FrontGlowing: true,
                    BackGlowing: true,
                    Waxed: true,
                }
        );
        var validationCalls = fakeSigns.Calls;
        Check(
            "sign write rejects a null decoration",
            Throws<ArgumentNullException>(() =>
                Signs.TryWrite("Overworld", 1, 2, 3, empty, empty, null!)
            )
        );
        Check(
            "sign write null decoration skips the bridge",
            fakeSigns.Calls == validationCalls
        );
        Check(
            "sign decoration defaults to black, unglowing and unwaxed",
            SignDecoration.Default is
            {
                FrontColor: 0,
                BackColor: 0,
                FrontGlowing: false,
                BackGlowing: false,
                Waxed: false,
            }
        );
        Check(
            "sign decoration rejects an out-of-range front color",
            Throws<ArgumentOutOfRangeException>(() => new SignDecoration(frontColor: -1))
        );
        Check(
            "sign decoration rejects an out-of-range back color",
            Throws<ArgumentOutOfRangeException>(() =>
                new SignDecoration(backColor: SignDecoration.MaxColor + 1)
            )
        );
        var defaultSignText = new SignText(empty, empty);
        Check(
            "sign text defaults to the default decoration",
            ReferenceEquals(defaultSignText.Decoration, SignDecoration.Default)
                && defaultSignText is
                {
                    FrontColor: 0,
                    BackColor: 0,
                    FrontGlowing: false,
                    BackGlowing: false,
                    Waxed: false,
                }
        );
        var decoratedSignText = new SignText(empty, empty, decoration);
        Check(
            "sign text exposes the decoration and its fields",
            decoratedSignText.Decoration == decoration
                && decoratedSignText.FrontColor == 0xAA0000
                && decoratedSignText.BackColor == 0x00BB00
                && decoratedSignText.FrontGlowing
                && decoratedSignText.BackGlowing
                && decoratedSignText.Waxed
        );
        fakeSigns.NextStatus = SignStatus.NotSign;
        fakeSigns.LastErrorText = "not a sign";
        Check(
            "sign write decorated non-sign returns false",
            !Signs.TryWrite("Overworld", 0, 64, 0, empty, empty, decoration)
        );
        fakeSigns.NextStatus = SignStatus.Ok;

        var errorWrites = fakeSigns.LastErrorCalls;
        fakeSigns.NextStatus = SignStatus.NotSign;
        fakeSigns.LastErrorText = "This position is not a sign.";
        Check(
            "sign write non-sign returns false",
            !Signs.TryWrite("Overworld", 0, 64, 0, empty, empty)
        );
        Check(
            "sign write non-sign does not read the error",
            fakeSigns.LastErrorCalls == errorWrites
        );

        fakeSigns.NextStatus = SignStatus.InvalidArgument;
        fakeSigns.LastErrorText = "text must contain eight lines";
        Check(
            "sign write invalid argument throws with the detail",
            ThrowsContaining<ArgumentException>(
                () => Signs.TryWrite("Overworld", 0, 64, 0, empty, empty),
                "text must contain eight lines"
            )
        );

        fakeSigns.NextStatus = SignStatus.UnknownWorld;
        fakeSigns.LastErrorText = "no dimension named Nowhere";
        Check(
            "sign write unknown world throws with the world and detail",
            ThrowsContaining<ArgumentException>(
                () => Signs.TryWrite("Nowhere", 0, 64, 0, empty, empty),
                "Nowhere",
                "no dimension named Nowhere"
            )
        );

        fakeSigns.NextStatus = SignStatus.WrongThread;
        fakeSigns.LastErrorText = "not the server thread";
        Check(
            "sign write wrong thread throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () => Signs.TryWrite("Overworld", 0, 64, 0, empty, empty),
                "not the server thread"
            )
        );

        fakeSigns.NextStatus = SignStatus.InternalError;
        fakeSigns.LastErrorText = "native write detail";
        Check(
            "sign write internal error throws with the detail",
            ThrowsContaining<InvalidOperationException>(
                () => Signs.TryWrite("Overworld", 0, 64, 0, empty, empty),
                "native write detail"
            )
        );

        fakeSigns.NextStatus = (SignStatus)99;
        fakeSigns.LastErrorText = null;
        Check(
            "sign write unknown status throws with the status",
            ThrowsContaining<InvalidOperationException>(
                () => Signs.TryWrite("Overworld", 0, 64, 0, empty, empty),
                "99"
            )
        );
    }
    finally
    {
        Signs.BridgeOverride = null;
    }
}

Check(
    "player interact actor event exposes the main-hand item",
    typeof(PlayerInteractActorEvent).GetProperty(nameof(PlayerInteractActorEvent.Item)) is
    {
        CanRead: true,
        CanWrite: false,
    }
        && typeof(PlayerInteractActorEvent).GetProperty(nameof(PlayerInteractActorEvent.ItemType))
            is { CanRead: true, CanWrite: false }
);
Check(
    "actor exposes name-tag visibility as read-only properties",
    typeof(Actor).GetProperty(nameof(Actor.IsNameTagVisible)) is { CanRead: true, CanWrite: false }
        && typeof(Actor).GetProperty(nameof(Actor.IsNameTagAlwaysVisible))
            is { CanRead: true, CanWrite: false }
);

Console.WriteLine(failures == 0 ? "OK" : $"{failures} failure(s)");
return failures == 0 ? 0 : 1;

static bool Throws<TException>(Action action)
    where TException : Exception
{
    try
    {
        action();
        return false;
    }
    catch (TException)
    {
        return true;
    }
}

static bool ThrowsContaining<TException>(Action action, params string[] expected)
    where TException : Exception
{
    try
    {
        action();
        return false;
    }
    catch (TException exception)
    {
        return expected.All(text => exception.Message.Contains(text, StringComparison.Ordinal));
    }
}

sealed class Subject { }

sealed class FakeServer : IServerExecutor, IDisposable
{
    private readonly BlockingCollection<Action> _queue = new();
    private readonly Thread _thread;
    private readonly ManualResetEventSlim _ready = new();

    public FakeServer(Action<Exception>? onError = null)
    {
        _thread = new Thread(() =>
        {
            ThreadId = Environment.CurrentManagedThreadId;
            Context = ServerSynchronizationContext.Install(this, onError);
            _ready.Set();
            foreach (var work in _queue.GetConsumingEnumerable())
            {
                work();
            }
        })
        {
            IsBackground = true,
            Name = "fake-server",
        };
        _thread.Start();
        _ready.Wait();
    }

    public int ThreadId { get; private set; }

    public ServerSynchronizationContext Context { get; private set; } = null!;

    public void Post(Action work) => _queue.Add(work);

    public void Dispose()
    {
        _queue.CompleteAdding();
        _thread.Join();
    }
}

sealed class Disposable(int id, List<int> log) : IDisposable
{
    public int Id { get; } = id;

    public void Dispose() => log.Add(Id);
}

sealed class FakeBlockInventoryBridge : IBlockInventoryBridge
{
    public BlockInventoryStatus NextAddStatus { get; set; }
    public int NextAddChanged { get; set; }
    public BlockInventoryStatus NextRemoveStatus { get; set; }
    public int NextRemoveChanged { get; set; }
    public string? LastErrorText { get; set; }
    public int Calls { get; private set; }
    public int LastErrorCalls { get; private set; }

    private string? _world;
    private int _x;
    private int _y;
    private int _z;
    private string? _itemType;
    private int _amount;

    public BlockInventoryStatus Add(
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount,
        out int changed
    )
    {
        Record(world, x, y, z, itemType, amount);
        changed = NextAddChanged;
        return NextAddStatus;
    }

    public BlockInventoryStatus Remove(
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount,
        out int changed
    )
    {
        Record(world, x, y, z, itemType, amount);
        changed = NextRemoveChanged;
        return NextRemoveStatus;
    }

    public string? LastError()
    {
        LastErrorCalls++;
        return LastErrorText;
    }

    public bool Matches(
        string world,
        int x,
        int y,
        int z,
        string itemType,
        int amount
    ) =>
        _world == world
        && _x == x
        && _y == y
        && _z == z
        && _itemType == itemType
        && _amount == amount;

    private void Record(string world, int x, int y, int z, string itemType, int amount)
    {
        Calls++;
        _world = world;
        _x = x;
        _y = y;
        _z = z;
        _itemType = itemType;
        _amount = amount;
    }
}

sealed class FakeEntityContainerWriteBridge : IEntityContainerWriteBridge
{
    public EntityContainerWriteStatus NextAddStatus { get; set; }
    public int NextAddChanged { get; set; }
    public EntityContainerWriteStatus NextRemoveStatus { get; set; }
    public int NextRemoveChanged { get; set; }
    public string? LastErrorText { get; set; }
    public int Calls { get; private set; }
    public int LastErrorCalls { get; private set; }

    private string? _world;
    private int _x;
    private int _y;
    private int _z;
    private string? _containerType;
    private int _slot;
    private string? _itemType;
    private int _amount;

    public EntityContainerWriteStatus Add(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount,
        out int changed
    )
    {
        Record(world, x, y, z, containerType, slot, itemType, amount);
        changed = NextAddChanged;
        return NextAddStatus;
    }

    public EntityContainerWriteStatus Remove(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount,
        out int changed
    )
    {
        Record(world, x, y, z, containerType, slot, itemType, amount);
        changed = NextRemoveChanged;
        return NextRemoveStatus;
    }

    public string? LastError()
    {
        LastErrorCalls++;
        return LastErrorText;
    }

    public bool Matches(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount
    ) =>
        _world == world
        && _x == x
        && _y == y
        && _z == z
        && _containerType == containerType
        && _slot == slot
        && _itemType == itemType
        && _amount == amount;

    private void Record(
        string world,
        int x,
        int y,
        int z,
        string containerType,
        int slot,
        string itemType,
        int amount
    )
    {
        Calls++;
        _world = world;
        _x = x;
        _y = y;
        _z = z;
        _containerType = containerType;
        _slot = slot;
        _itemType = itemType;
        _amount = amount;
    }
}

sealed class FakeActorStateBridge : IActorStateBridge
{
    public ActorStateStatus NextStatus { get; set; }
    public bool NextSheared { get; set; }
    public bool NextLeashed { get; set; }
    public string? LastErrorText { get; set; }
    public nint LastActor { get; private set; }
    public int LastErrorCalls { get; private set; }

    public ActorStateStatus Read(nint actor, out bool sheared, out bool leashed)
    {
        LastActor = actor;
        sheared = NextSheared;
        leashed = NextLeashed;
        return NextStatus;
    }

    public string? LastError()
    {
        LastErrorCalls++;
        return LastErrorText;
    }
}

sealed class FakeSignBridge : ISignBridge
{
    public SignStatus NextStatus { get; set; }
    public string[] FrontLines { get; set; } = ["", "", "", ""];
    public string[] BackLines { get; set; } = ["", "", "", ""];
    public SignDecoration Decoration { get; set; } = SignDecoration.Default;
    public string? LastErrorText { get; set; }
    public string[] LastWrittenFrontLines { get; private set; } = [];
    public string[] LastWrittenBackLines { get; private set; } = [];
    public SignDecoration? LastWrittenDecoration { get; private set; }
    public bool LastWriteCarriedDecoration { get; private set; }
    public int Calls { get; private set; }
    public int LastErrorCalls { get; private set; }

    private string? _world;
    private int _x;
    private int _y;
    private int _z;

    public SignStatus Read(
        string world,
        int x,
        int y,
        int z,
        out string[] frontLines,
        out string[] backLines,
        out SignDecoration decoration
    )
    {
        Calls++;
        _world = world;
        _x = x;
        _y = y;
        _z = z;
        frontLines = FrontLines;
        backLines = BackLines;
        decoration = Decoration;
        return NextStatus;
    }

    public SignStatus Write(
        string world,
        int x,
        int y,
        int z,
        string[] frontLines,
        string[] backLines,
        SignDecoration? decoration
    )
    {
        Calls++;
        _world = world;
        _x = x;
        _y = y;
        _z = z;
        LastWrittenFrontLines = frontLines;
        LastWrittenBackLines = backLines;
        LastWrittenDecoration = decoration;
        LastWriteCarriedDecoration = decoration is not null;
        return NextStatus;
    }

    public string? LastError()
    {
        LastErrorCalls++;
        return LastErrorText;
    }

    public bool Matches(string world, int x, int y, int z) =>
        _world == world && _x == x && _y == y && _z == z;
}
