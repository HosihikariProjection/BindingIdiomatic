using InteropThunderChangeEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ThunderChangeEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>The thunder state in a level is changing.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Level"/> it exposes is borrowed from the event as well. Cancelling asks the carrier
/// to keep the current thunder state.
/// </remarks>
public sealed class ThunderChangeEvent : IInteropBridge<InteropThunderChangeEvent>
{
    private InteropThunderChangeEvent? _interop;
    private readonly BindingScope _scope;

    private ThunderChangeEvent(InteropThunderChangeEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ThunderChangeEvent From(InteropThunderChangeEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new ThunderChangeEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropThunderChangeEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ThunderChangeEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The level whose thunder state is changing.</summary>
    public Level? Level =>
        Interop.AsWeatherEvent()?.getLevel() is { } level ? Level.From(level, _scope) : null;

    /// <summary>Whether thunder is being changed to thundering.</summary>
    public bool ToThunderState => Interop.toThunderState();

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier to keep the current thunder state.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
