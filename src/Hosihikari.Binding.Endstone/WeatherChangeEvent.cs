using InteropWeatherChangeEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.WeatherChangeEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>The rain state in a level is changing.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Level"/> it exposes is borrowed from the event as well. Cancelling asks the carrier
/// to keep the current weather state.
/// </remarks>
public sealed class WeatherChangeEvent : IInteropBridge<InteropWeatherChangeEvent>
{
    private InteropWeatherChangeEvent? _interop;
    private readonly BindingScope _scope;

    private WeatherChangeEvent(InteropWeatherChangeEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static WeatherChangeEvent From(InteropWeatherChangeEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new WeatherChangeEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropWeatherChangeEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(WeatherChangeEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The level whose weather is changing.</summary>
    public Level? Level =>
        Interop.AsWeatherEvent()?.getLevel() is { } level ? Level.From(level, _scope) : null;

    /// <summary>Whether the weather is being changed to raining.</summary>
    public bool ToWeatherState => Interop.toWeatherState();

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier to keep the current weather state.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
