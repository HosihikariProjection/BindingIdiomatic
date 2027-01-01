using InteropPluginDisableEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PluginDisableEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A plugin was disabled.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Plugin"/> it exposes is borrowed from the event as well. The native event is not
/// cancellable.
/// </remarks>
public sealed class PluginDisableEvent : IInteropBridge<InteropPluginDisableEvent>
{
    private InteropPluginDisableEvent? _interop;
    private readonly BindingScope _scope;

    private PluginDisableEvent(InteropPluginDisableEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PluginDisableEvent From(InteropPluginDisableEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PluginDisableEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPluginDisableEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PluginDisableEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The plugin that was disabled.</summary>
    /// <remarks>Borrowed from the event; the plugin is owned by the server.</remarks>
    public Plugin? Plugin =>
        Interop.getPlugin() is { } plugin ? Plugin.From(plugin, _scope) : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
