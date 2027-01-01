using InteropPluginEnableEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PluginEnableEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A plugin was enabled.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Plugin"/> it exposes is borrowed from the event as well. The native event is not
/// cancellable.
/// </remarks>
public sealed class PluginEnableEvent : IInteropBridge<InteropPluginEnableEvent>
{
    private InteropPluginEnableEvent? _interop;
    private readonly BindingScope _scope;

    private PluginEnableEvent(InteropPluginEnableEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PluginEnableEvent From(InteropPluginEnableEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PluginEnableEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPluginEnableEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PluginEnableEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The plugin that was enabled.</summary>
    /// <remarks>Borrowed from the event; the plugin is owned by the server.</remarks>
    public Plugin? Plugin =>
        Interop.getPlugin() is { } plugin ? Plugin.From(plugin, _scope) : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
