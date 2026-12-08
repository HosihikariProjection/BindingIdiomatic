using System.Runtime.InteropServices;

namespace Hosihikari.Binding.Endstone;

/// <summary>One ended form response carrying the player only.</summary>
internal sealed class FormClickWork
{
    private readonly GCHandle _self;
    private readonly BindingScope _scope;
    private readonly FormSession _session;
    private Action<Player>? _handler;

    internal FormClickWork(Action<Player> handler, BindingScope scope, FormSession session)
    {
        _handler = handler;
        _scope = scope;
        _session = session;
        _self = GCHandle.Alloc(this);
    }

    internal nint UserData => GCHandle.ToIntPtr(_self);

    internal static unsafe nint InvokePointer =>
        (nint)(delegate* unmanaged<nint, nint, void>)&FormTrampoline.Click;

    internal static unsafe nint ReleasePointer =>
        (nint)(delegate* unmanaged<nint, void>)&FormTrampoline.Release;

    internal void Run(nint player)
    {
        var handler = _handler;
        _session.MarkAnswered();
        if (handler is null)
        {
            return;
        }

        try
        {
            handler(Player.From(InteropPlayer.Borrow(player), _scope));
        }
        catch (Exception exception)
        {
            _scope.Report(new BindingError(handler, exception));
        }
    }
}

/// <summary>A submit response carrying the player and the element ordinal.</summary>
internal sealed class FormSubmitWork
{
    private readonly GCHandle _self;
    private readonly BindingScope _scope;
    private readonly FormSession _session;
    private Action<Player, int>? _handler;

    internal FormSubmitWork(Action<Player, int> handler, BindingScope scope, FormSession session)
    {
        _handler = handler;
        _scope = scope;
        _session = session;
        _self = GCHandle.Alloc(this);
    }

    internal nint UserData => GCHandle.ToIntPtr(_self);

    internal static unsafe nint InvokePointer =>
        (nint)(delegate* unmanaged<nint, nint, int, void>)&FormTrampoline.Submit;

    internal static unsafe nint ReleasePointer =>
        (nint)(delegate* unmanaged<nint, void>)&FormTrampoline.Release;

    internal void Run(nint player, int element)
    {
        var handler = _handler;
        _session.MarkAnswered();
        if (handler is null)
        {
            return;
        }

        try
        {
            handler(Player.From(InteropPlayer.Borrow(player), _scope), element);
        }
        catch (Exception exception)
        {
            _scope.Report(new BindingError(handler, exception));
        }
    }
}

/// <summary>A close response carrying the player only.</summary>
internal sealed class FormCloseWork
{
    private readonly GCHandle _self;
    private readonly BindingScope _scope;
    private readonly FormSession _session;
    private Action<Player>? _handler;

    internal FormCloseWork(Action<Player> handler, BindingScope scope, FormSession session)
    {
        _handler = handler;
        _scope = scope;
        _session = session;
        _self = GCHandle.Alloc(this);
    }

    internal nint UserData => GCHandle.ToIntPtr(_self);

    internal static unsafe nint InvokePointer =>
        (nint)(delegate* unmanaged<nint, nint, void>)&FormTrampoline.Close;

    internal static unsafe nint ReleasePointer =>
        (nint)(delegate* unmanaged<nint, void>)&FormTrampoline.Release;

    internal void Run(nint player)
    {
        var handler = _handler;
        _session.MarkAnswered();
        if (handler is null)
        {
            return;
        }

        try
        {
            handler(Player.From(InteropPlayer.Borrow(player), _scope));
        }
        catch (Exception exception)
        {
            _scope.Report(new BindingError(handler, exception));
        }
    }
}

internal static class FormTrampoline
{
    [UnmanagedCallersOnly]
    internal static void Click(nint userData, nint player)
    {
        if (GCHandle.FromIntPtr(userData).Target is FormClickWork work)
        {
            work.Run(player);
        }
    }

    [UnmanagedCallersOnly]
    internal static void Submit(nint userData, nint player, int element)
    {
        if (GCHandle.FromIntPtr(userData).Target is FormSubmitWork work)
        {
            work.Run(player, element);
        }
    }

    [UnmanagedCallersOnly]
    internal static void Close(nint userData, nint player)
    {
        if (GCHandle.FromIntPtr(userData).Target is FormCloseWork work)
        {
            work.Run(player);
        }
    }

    [UnmanagedCallersOnly]
    internal static void Button(nint userData, nint player) { }

    /// <summary>The shared no-op button callback; the form's submit callback decides.</summary>
    internal static unsafe nint ButtonPointer =>
        (nint)(delegate* unmanaged<nint, nint, void>)&Button;

    [UnmanagedCallersOnly]
    internal static void Release(nint userData)
    {
        var handle = GCHandle.FromIntPtr(userData);
        if (handle.IsAllocated)
        {
            handle.Free();
        }
    }
}
