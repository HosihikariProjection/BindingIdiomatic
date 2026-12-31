using InteropServerCommandEvent = global::Hosihikari.Binding.Endstone.Interop.endstone.ServerCommandEvent;

namespace Hosihikari.Binding.Endstone;

/// <summary>The dedicated server console is about to run a command.</summary>
/// <remarks>
/// A callback-scoped borrowed view: it is valid only for the handler that received it. The
/// <see cref="Sender"/> it exposes is borrowed from the event as well. A replacement written to
/// <see cref="Command"/> is dispatched by the carrier; cancelling stops the command.
/// </remarks>
public sealed class ServerCommandEvent : IInteropBridge<InteropServerCommandEvent>
{
    private InteropServerCommandEvent? _interop;

    private ServerCommandEvent(InteropServerCommandEvent interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static ServerCommandEvent From(InteropServerCommandEvent interop, BindingScope scope)
    {
        ArgumentNullException.ThrowIfNull(interop);
        BindingScope.Require(scope);
        return new ServerCommandEvent(interop);
    }

    /// <inheritdoc/>
    public InteropServerCommandEvent Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(ServerCommandEvent));

    /// <summary>The native handle, or zero once invalidated.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The console command sender.</summary>
    /// <remarks>Borrowed from the event; the wrapper is valid only for this callback.</remarks>
    public CommandSender? Sender
    {
        get
        {
            var sender = Interop.getSender();
            return sender is null ? null : CommandSender.Borrow(sender.Handle);
        }
    }

    /// <summary>The command line; the carrier dispatches a replacement written here.</summary>
    public string Command
    {
        get => Interop.getCommand();
        set => Interop.setCommand(value);
    }

    /// <summary>Whether the event was cancelled.</summary>
    public bool IsCancelled => Interop.AsICancellable()?.isCancelled() ?? false;

    /// <summary>Cancels the command.</summary>
    public void Cancel() => Interop.AsICancellable()?.setCancelled(true);

    /// <summary>Invalidates this instance. The native event is untouched.</summary>
    public void Dispose() => _interop = null;
}
