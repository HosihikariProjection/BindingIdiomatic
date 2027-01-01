using InteropMapInitializeEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.MapInitializeEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A map was initialized.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Map"/> it exposes is borrowed from the event as well. The native event is not
/// cancellable.
/// </remarks>
public sealed class MapInitializeEvent : IInteropBridge<InteropMapInitializeEvent>
{
    private InteropMapInitializeEvent? _interop;

    private MapInitializeEvent(InteropMapInitializeEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static MapInitializeEvent From(
        InteropMapInitializeEvent interop,
        BindingScope scope
    )
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new MapInitializeEvent(interop);
    }

    /// <inheritdoc/>
    public InteropMapInitializeEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(MapInitializeEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The map that was initialized.</summary>
    /// <remarks>Borrowed from the event; do not dispose the native map view.</remarks>
    public MapView? Map => Interop.getMap() is { } map ? MapView.From(map) : null;

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
