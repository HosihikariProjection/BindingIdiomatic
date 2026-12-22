namespace Hosihikari.Binding.Endstone;

/// <summary>Reads actor state flags through the Endstone shim.</summary>
internal static class ActorStates
{
    private static readonly object Gate = new();
    private static IActorStateBridge? s_bridge;

    internal static IActorStateBridge? BridgeOverride { get; set; }

    internal static (bool Sheared, bool Leashed) Read(nint actor)
    {
        var bridge = BridgeOverride ?? ResolveBridge();
        var status = bridge.Read(actor, out var sheared, out var leashed);
        return status switch
        {
            ActorStateStatus.Ok => (sheared, leashed),
            _ => throw Failure(status, bridge.LastError()),
        };
    }

    private static IActorStateBridge ResolveBridge()
    {
        lock (Gate)
        {
            return s_bridge ??= new EndstoneActorStateBridge(
                EndstoneActorStateBridge.DefaultPath
            );
        }
    }

    private static Exception Failure(ActorStateStatus status, string? detail)
    {
        var suffix = string.IsNullOrEmpty(detail) ? string.Empty : $" {detail}";
        return status switch
        {
            ActorStateStatus.InvalidArgument => new ArgumentException(
                $"The actor is not valid.{suffix}"
            ),
            ActorStateStatus.WrongThread => new InvalidOperationException(
                $"Actor state can only be read on the server thread.{suffix}"
            ),
            ActorStateStatus.InternalError => new InvalidOperationException(
                $"The actor state read failed.{suffix}"
            ),
            _ => new InvalidOperationException(
                $"The actor state read returned status {(int)status}.{suffix}"
            ),
        };
    }
}
