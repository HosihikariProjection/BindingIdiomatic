using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Hosihikari;
using Hosihikari.Binding;
using Hosihikari.Binding.Endstone;
using Hosihikari.Binding.Endstone.Interop;
using InteropItemStack = Hosihikari.Binding.Endstone.Interop.endstone.ItemStack;
using InteropItemType = Hosihikari.Binding.Endstone.Interop.endstone.Identifier_endstone__ItemType_;
using InteropPlugin = Hosihikari.Binding.Endstone.Interop.endstone.Plugin;
using InteropServer = Hosihikari.Binding.Endstone.Interop.endstone.Server;

/// <summary>Exercises the Endstone Idiomatic surface inside a real Endstone process.</summary>
public sealed class IdiomaticEndstoneSmokePlugin : IPlugin
{
    private IPluginContext _context = null!;

    public ValueTask OnLoad(IPluginContext context, CancellationToken cancellationToken)
    {
        _context = context;
        return ValueTask.CompletedTask;
    }

    public ValueTask<PluginHookResult> OnEnable(CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(_context.DataDirectory);
        var resultPath = Path.Combine(_context.DataDirectory, "idiomatic-endstone-smoke.txt");
        var log = new StringBuilder();

        // Hooks arrive on a thread the pool did not start; the item registry insists on the
        // server thread. Post through the carrier's scheduler, the same way the adapters do.
        var hostHandle = CarrierHostHandle(out var hostDiagnostics);
        if (hostHandle == 0)
        {
            log.AppendLine($"error=the carrier host handle is missing ({hostDiagnostics})");
            log.AppendLine("result=FAIL");
            File.WriteAllText(resultPath, log.ToString());
            return ValueTask.FromResult(PluginHookResult.Allow());
        }

        var owner = Plugin.From(
            InteropPlugin.Borrow(hostHandle),
            BindingScope.For(typeof(IdiomaticEndstoneSmokePlugin).Assembly)
        );
        new ServerExecutor(owner).Post(() =>
        {
            try
            {
            var shimPath = Path.Combine(
                _context.PackageDirectory,
                "Hosihikari.Binding.Endstone.Shim.dll"
            );
            NativeMethods.Load(shimPath);
            log.AppendLine("load=ok");

            using var scope = new BindingScope { Identities = new IdentityRegistry() };

            var serverHandle = NativeMethods.GetServer();
            log.AppendLine($"server.handle={(serverHandle != 0 ? "present" : "missing")}");

            var server = Server.From(InteropServer.Borrow(serverHandle), scope);
            log.AppendLine($"server.name={server.Name}");
            log.AppendLine($"server.maxplayers={server.MaxPlayers}");
            log.AppendLine($"server.port={server.Port}");
            log.AppendLine($"server.version={server.Version}");
            log.AppendLine($"server.online={server.GetOnlinePlayers(scope).Count}");

            // Identity: bridging the same server twice yields one instance.
            var serverAgain = Server.From(InteropServer.Borrow(serverHandle), scope);
            log.AppendLine(
                $"server.identity={(ReferenceEquals(server, serverAgain) ? "ok" : "failed")}"
            );

            // Player lookups miss rather than throw for an absent name.
            log.AppendLine(
                $"player.missing={(server.GetPlayer("nosuchplayer", scope) is null ? "ok" : "failed")}"
            );

            // Owned item stack: creation, property folding, disposal.
            // Empty-handle regression: the shim returns a null handle when it cannot resolve a
            // symbol, and the surface maps that to null rather than to a dead wrapper.
            using var type = InteropItemType.Create("minecraft", "stone");
            log.AppendLine($"itemtype.created={type is not null}");
            if (type is null)
            {
                throw new InvalidOperationException(
                    $"the item type factory returned null: {NativeMethods.GetLastError() ?? "no reason recorded"}"
                );
            }

            using (var stack = new OwnedItemStack(type, 3, 0))
            {
                log.AppendLine($"itemstack.amount={stack.Amount}");
                log.AppendLine($"itemstack.maxstack={stack.MaxStackSize}");
                log.AppendLine($"itemstack.key={stack.TranslationKey}");
                log.AppendLine($"itemstack.type={stack.Type.getTranslationKey()}");
            }

            log.AppendLine("itemstack.disposed=ok");

            // A borrowed stack never implements IDisposable in this layer.
            log.AppendLine(
                $"itemstack.borrowed_contract={(!typeof(ItemStack).GetInterfaces().Contains(typeof(IDisposable)) ? "ok" : "failed")}"
            );

            // Scope reclaim runs.
            var reclaimed = false;
            scope.Track(new SmokeReclaimable(() => reclaimed = true));

            // Handler isolation.
            var reached = false;
            var reported = false;
            scope.Unhandled += _ => reported = true;
            EventFiring.FireAll<object?>(
                scope,
                [
                    new Action<object?>(_ => throw new InvalidOperationException("smoke")),
                    new Action<object?>(_ => reached = true),
                ],
                null
            );
            log.AppendLine($"handler.isolated={reached && reported}");

            // Forms: the element methods append in order; MessageForm is built through the
            // emitted factory. The loop is the allocation check for that factory: the base
            // class creator would only reserve 128 of 384 bytes, and 200 rounds with strings
            // between them would corrupt the heap.
            using (var action = new OwnedActionForm(scope, "smoke", "form"))
            {
                action.AddHeader("head");
                action.AddLabel("label");
                action.AddDivider();
                action.AddButton("one");
                action.AddButton("two", "textures/items/apple");
                log.AppendLine($"actionform.create={(action.Handle != 0 ? "ok" : "failed")}");
            }

            var messageOk = true;
            for (var i = 0; i < 200; i++)
            {
                using var message = new OwnedMessageForm(
                    scope,
                    $"smoke {i}",
                    new string('x', i),
                    "first",
                    "second"
                );
                messageOk &= message.Handle != 0;
            }

            log.AppendLine($"messageform.loop={(messageOk ? "ok" : "failed")}");

            using (var message = new OwnedMessageForm(scope, "smoke", "message", "first", "second"))
            {
                log.AppendLine($"messageform.create={(message.Handle != 0 ? "ok" : "failed")}");
            }

            scope.Dispose();
            log.AppendLine($"scope.reclaimed={reclaimed}");
            // Disposing the scope clears identities; a borrowed instance stays usable.
            log.AppendLine($"server.survives_scope={(server.Handle != 0 ? "ok" : "failed")}");

            var failures = log.ToString().Split('\n').Count(line => line.Contains("=failed"));
            log.AppendLine(failures == 0 ? "result=OK" : "result=FAIL");
            }
            catch (Exception exception)
            {
                log.AppendLine($"error={exception.GetType().Name}: {exception.Message}");
                log.AppendLine("result=FAIL");
            }

            File.WriteAllText(resultPath, log.ToString());
        });

        return ValueTask.FromResult(PluginHookResult.Allow());
    }

    /// <summary>The host plugin handle the carrier publishes to its services, or zero.</summary>
    private nint CarrierHostHandle(out string diagnostics)
    {
        // Hosihikari.Carrier is not in the carrier's sharedAssemblies, so the type is taken
        // from whichever load context the carrier registered it in, not from the plugin's.
        var hostType = System.Runtime.Loader.AssemblyLoadContext
            .All.SelectMany(context => context.Assemblies)
            .Select(assembly => assembly.GetType("Hosihikari.Carrier.ICarrierHost", false))
            .FirstOrDefault(type => type is not null);
        var host = hostType is null ? null : _context.CarrierServices.GetService(hostType);
        diagnostics = $"type={(hostType is not null ? "found" : "missing")}, service={(host is not null ? "found" : "missing")}";        return host?.GetType().GetProperty("Plugin")?.GetValue(host) switch
        {
            IntPtr handle => handle,
            int handle => handle,
            _ => 0,
        };
    }

    public ValueTask<PluginHookResult> OnDisable(CancellationToken cancellationToken) =>
        ValueTask.FromResult(PluginHookResult.Allow());

    public ValueTask OnUnload(CancellationToken cancellationToken) => ValueTask.CompletedTask;
}

sealed class SmokeReclaimable(Action onDispose) : IDisposable
{
    public void Dispose() => onDispose();
}
