using InteropMapView = global::Hosihikari.Binding.Endstone.Interop.endstone.MapView;

namespace Hosihikari.Binding.Endstone;

/// <summary>A map item as the server knows it.</summary>
/// <remarks>
/// A borrowed view: the server owns the map view. Disposing the wrapper only invalidates it and
/// leaves the native map untouched. The <see cref="Dimension"/> remains the Interop wrapper.
/// </remarks>
public sealed class MapView : IInteropBridge<InteropMapView>
{
    private InteropMapView? _interop;

    private MapView(InteropMapView interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static MapView From(InteropMapView interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new MapView(interop);
    }

    /// <inheritdoc/>
    public InteropMapView Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(MapView));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The unique map id.</summary>
    public long Id => Interop.getId();

    /// <summary>The map scale.</summary>
    public int Scale => Interop.getScale();

    /// <summary>The center x coordinate.</summary>
    public int CenterX => Interop.getCenterX();

    /// <summary>The center z coordinate.</summary>
    public int CenterZ => Interop.getCenterZ();

    /// <summary>The dimension this map is associated with.</summary>
    /// <remarks>Borrowed from the native map; the <c>Dimension</c> remains the Interop wrapper.</remarks>
    public Dimension? Dimension => Interop.getDimension();

    /// <summary>Whether the map is locked.</summary>
    public bool IsLocked => Interop.isLocked();

    /// <summary>Whether unlimited tracking is enabled.</summary>
    public bool IsUnlimitedTracking => Interop.isUnlimitedTracking();

    /// <summary>Whether the map is virtual (its lowermost renderer is plugin-provided).</summary>
    public bool IsVirtual => Interop.isVirtual();

    /// <summary>Invalidates this instance. The native map is untouched.</summary>
    public void Dispose() => _interop = null;
}
