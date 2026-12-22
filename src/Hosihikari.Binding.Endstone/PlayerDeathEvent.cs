using InteropPlayerDeathEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PlayerDeathEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A player died.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player and damage source it exposes are borrowed from the event as well.
/// </remarks>
public sealed class PlayerDeathEvent : IInteropBridge<InteropPlayerDeathEvent>
{
    private InteropPlayerDeathEvent? _interop;
    private readonly BindingScope _scope;

    private PlayerDeathEvent(InteropPlayerDeathEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PlayerDeathEvent From(InteropPlayerDeathEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PlayerDeathEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPlayerDeathEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PlayerDeathEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player that died.</summary>
    public Player? Player =>
        Interop.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The damage that killed the player.</summary>
    public DamageSource? DamageSource =>
        Interop.AsActorDeathEvent()?.getDamageSource() is { } source
            ? DamageSource.From(source)
            : null;

    /// <summary>
    /// The death message: a literal message or a translation key such as
    /// <c>death.attack.mob</c>, or <see langword="null"/> when the event carries no message.
    /// </summary>
    /// <remarks>The message is not translated; its translation parameters are in <see cref="DeathMessageParameters"/>.</remarks>
    public string? DeathMessage
    {
        get
        {
            using var message = Interop.getDeathMessage();
            if (message is null)
            {
                return null;
            }

            if (message.IsString)
            {
                return message.AsString();
            }

            using var translatable = message.AsTranslatable();
            return translatable?.getText();
        }
    }

    /// <summary>
    /// The translation parameters of <see cref="DeathMessage"/> in order; empty for a literal
    /// message or when the event carries none.
    /// </summary>
    public IReadOnlyList<string> DeathMessageParameters
    {
        get
        {
            using var message = Interop.getDeathMessage();
            if (message is null || !message.IsTranslatable)
            {
                return Array.Empty<string>();
            }

            using var translatable = message.AsTranslatable();
            return translatable is null
                ? Array.Empty<string>()
                : translatable.getParameters();
        }
    }

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
