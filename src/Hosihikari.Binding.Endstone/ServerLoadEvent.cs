using InteropServerLoadEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ServerLoadEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>The server finished starting up or reloading.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// native event is not cancellable.
/// </remarks>
public sealed class ServerLoadEvent : IInteropBridge<InteropServerLoadEvent>
{
    private InteropServerLoadEvent? _interop;

    private ServerLoadEvent(InteropServerLoadEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ServerLoadEvent From(InteropServerLoadEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ServerLoadEvent(interop);
    }

    /// <inheritdoc/>
    public InteropServerLoadEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ServerLoadEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>What completed.</summary>
    public ServerLoadType Type => (ServerLoadType)Interop.getType();

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
