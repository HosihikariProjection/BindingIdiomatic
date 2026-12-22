using InteropPacketReceiveEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.PacketReceiveEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>A packet was received from a client.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// player it exposes, when there is one, is borrowed from the event as well; packets received
/// before login completes carry no player. Cancelling asks the carrier not to handle the packet.
/// </remarks>
public sealed class PacketReceiveEvent : IInteropBridge<InteropPacketReceiveEvent>
{
    private InteropPacketReceiveEvent? _interop;
    private readonly BindingScope _scope;

    private PacketReceiveEvent(InteropPacketReceiveEvent interop, BindingScope scope)
    {
        _interop = interop;
        _scope = scope;
    }

    /// <summary>Bridges an Interop wrapper.</summary>
    public static PacketReceiveEvent From(InteropPacketReceiveEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new PacketReceiveEvent(interop, BindingScope.Require(scope));
    }

    /// <inheritdoc/>
    public InteropPacketReceiveEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(PacketReceiveEvent));

    /// <summary>The native handle, or zero once the instance was invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The player that sent the packet, or <see langword="null"/> before login completes.</summary>
    public Player? Player =>
        Interop.getPlayer() is { } player ? Player.From(player, _scope) : null;

    /// <summary>The packet's id.</summary>
    public int PacketId => Interop.getPacketId();

    /// <summary>The packet's payload, excluding the header.</summary>
    public string Payload => Interop.getPayload();

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Asks the carrier not to handle the packet.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
