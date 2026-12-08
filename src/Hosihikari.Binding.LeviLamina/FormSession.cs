using System.Runtime.InteropServices;
using InteropPlayer = global::Hosihikari.Binding.LeviLamina.Interop.Player;

namespace Hosihikari.Binding.LeviLamina;

/// <summary>A sent form the caller can update until it is answered.</summary>
/// <remarks>
/// The carrier keeps its own copy of the handler but not of the form, so the session owns the
/// native form until the response or <see cref="Dispose"/>. The response marks the session dead
/// before the callbacks run — <see cref="IsLive"/> is already false inside them — and disposes
/// the form exactly once. Callbacks still arrive after <see cref="Dispose"/>: disposing only
/// stops further updates.
/// <para>
/// A player who never answers keeps the form and its callback state until process end; the
/// carrier has no cleanup for a leaving player. An update without an open view still sends a
/// packet (the carrier does not report the difference), so <see cref="TryUpdate"/> means
/// "issued", not "accepted".
/// </para>
/// </remarks>
public sealed class FormSession : IDisposable
{
    private readonly object _gate = new();
    private readonly InteropPlayer _player;
    private readonly INativeFormSender _sender;
    private readonly Func<FormSession, FormWork> _newWork;
    private FormWork? _work;

    internal FormSession(
        InteropPlayer player,
        INativeFormSender sender,
        Func<FormSession, FormWork> newWork
    )
    {
        _player = player;
        _sender = sender;
        _newWork = newWork;
    }

    /// <summary>Whether the form can still be answered and updated.</summary>
    public bool IsLive
    {
        get
        {
            lock (_gate)
            {
                return _work is not null;
            }
        }
    }

    /// <summary>Whether the form's kind supports updates at all.</summary>
    public bool SupportsUpdate => _sender.SupportsUpdate;

    /// <summary>Re-sends the form in place, optionally with new text.</summary>
    /// <param name="content">The new body text, or <c>null</c> to keep it.</param>
    /// <param name="title">The new title, or <c>null</c> to keep it.</param>
    /// <returns><c>true</c> when the update was issued; <c>false</c> when the form is dead.</returns>
    public bool TryUpdate(string? content = null, string? title = null)
    {
        if (!_sender.SupportsUpdate)
        {
            return false;
        }

        lock (_gate)
        {
            if (_work is null)
            {
                return false;
            }

            if (content is not null && !_sender.TrySetContent(content))
            {
                return false;
            }

            if (title is not null && !_sender.TrySetTitle(title))
            {
                return false;
            }

            var work = _newWork(this);
            if (_sender.SendUpdate(_player, work) == 0)
            {
                // The shim may have registered the handler before the failure, so the work
                // handle is deliberately not freed; a later response routes through it.
                return false;
            }

            _work = work;
            return true;
        }
    }

    internal FormWork NewWork() => _newWork(this);

    internal void Begin(FormWork work)
    {
        lock (_gate)
        {
            _work = work;
        }
    }

    /// <summary>Marks the form answered and releases the native copy.</summary>
    internal void MarkAnswered()
    {
        lock (_gate)
        {
            if (_work is null)
            {
                return;
            }

            _work = null;
            _sender.Dispose();
        }
    }

    /// <inheritdoc/>
    public void Dispose() => MarkAnswered();
}

/// <summary>The native side of one form kind, so the session stays kind-agnostic.</summary>
internal interface INativeFormSender : IDisposable
{
    bool SupportsUpdate { get; }

    /// <summary>Sends the form; zero when the shim returned no object.</summary>
    nint SendTo(InteropPlayer player, FormWork work);

    /// <summary>Re-sends the form; zero when the shim returned no object.</summary>
    nint SendUpdate(InteropPlayer player, FormWork work);

    bool TrySetTitle(string title);

    bool TrySetContent(string content);
}

/// <summary>One response registration; owns the managed handle the carrier releases.</summary>
internal abstract class FormWork
{
    private readonly GCHandle _self;
    private readonly FormSession _session;
    private readonly BindingScope _scope;

    protected FormWork(FormSession session, BindingScope scope)
    {
        _session = session;
        _scope = scope;
        _self = GCHandle.Alloc(this);
    }

    /// <summary>The invoke pointer matching this work's registration shape.</summary>
    internal abstract nint InvokePointer { get; }

    internal nint UserData => GCHandle.ToIntPtr(_self);

    internal static unsafe nint ReleasePointer =>
        (nint)(delegate* unmanaged<nint, void>)&FormTrampoline.Release;

    protected void MarkAnswered() => _session.MarkAnswered();

    protected void Report(Delegate? handler, Exception exception)
    {
        if (handler is not null)
        {
            _scope.Report(new BindingError(handler, exception));
        }
    }
}

/// <summary>An index-shaped response: element ordinal plus the cancel optional.</summary>
internal sealed class IndexFormWork : FormWork
{
    private readonly Action<int>? _onSubmit;
    private readonly Action<FormCancelReason>? _onCancel;
    private readonly int[] _elementToButton;

    internal IndexFormWork(
        FormSession session,
        BindingScope scope,
        int[] elementToButton,
        Action<int>? onSubmit,
        Action<FormCancelReason>? onCancel
    )
        : base(session, scope)
    {
        _elementToButton = elementToButton;
        _onSubmit = onSubmit;
        _onCancel = onCancel;
    }

    internal override unsafe nint InvokePointer =>
        (nint)(delegate* unmanaged<nint, nint, int, nint, void>)&FormTrampoline.IndexInvoke;

    internal unsafe void Run(int index, nint cancelReason)
    {
        // The shim passes `addressof` of a by-value `std::optional<uchar>`. MSVC lays the value
        // out at offset 0 and `_Has_value` at offset 1 (`_Optional_destruct_base`), so the reason
        // is only read when the second byte says there is one.
        var cancelled = cancelReason != 0 && ((byte*)cancelReason)[1] != 0;
        try
        {
            MarkAnswered();
            if (cancelled)
            {
                _onCancel?.Invoke((FormCancelReason)((byte*)cancelReason)[0]);
                return;
            }

            // The wire value is the element ordinal; the contract reports button ordinals.
            if (index >= 0 && index < _elementToButton.Length && _elementToButton[index] >= 0)
            {
                _onSubmit?.Invoke(_elementToButton[index]);
            }
        }
        catch (Exception exception)
        {
            Report(cancelled ? _onCancel : _onSubmit, exception);
        }
    }
}

/// <summary>A modal response: the selected-button optional plus the cancel optional.</summary>
internal sealed class ModalFormWork : FormWork
{
    private readonly Action<ModalFormSelectedButton>? _onSubmit;
    private readonly Action<FormCancelReason>? _onCancel;

    internal ModalFormWork(
        FormSession session,
        BindingScope scope,
        Action<ModalFormSelectedButton>? onSubmit,
        Action<FormCancelReason>? onCancel
    )
        : base(session, scope)
    {
        _onSubmit = onSubmit;
        _onCancel = onCancel;
    }

    internal override unsafe nint InvokePointer =>
        (nint)(delegate* unmanaged<nint, nint, nint, nint, void>)&FormTrampoline.ModalInvoke;

    internal unsafe void Run(nint selectedButton, nint cancelReason)
    {
        var cancelled = cancelReason != 0 && ((byte*)cancelReason)[1] != 0;
        try
        {
            MarkAnswered();
            if (cancelled)
            {
                _onCancel?.Invoke((FormCancelReason)((byte*)cancelReason)[0]);
                return;
            }

            if (selectedButton != 0 && ((byte*)selectedButton)[1] != 0)
            {
                _onSubmit?.Invoke(
                    ((byte*)selectedButton)[0] != 0
                        ? ModalFormSelectedButton.Upper
                        : ModalFormSelectedButton.Lower
                );
            }
        }
        catch (Exception exception)
        {
            Report(cancelled ? _onCancel : _onSubmit, exception);
        }
    }
}

internal static class FormTrampoline
{
    [UnmanagedCallersOnly]
    internal static void IndexInvoke(nint userData, nint player, int index, nint cancelReason)
    {
        if (GCHandle.FromIntPtr(userData).Target is IndexFormWork work)
        {
            work.Run(index, cancelReason);
        }
    }

    [UnmanagedCallersOnly]
    internal static void ModalInvoke(
        nint userData,
        nint player,
        nint selectedButton,
        nint cancelReason
    )
    {
        if (GCHandle.FromIntPtr(userData).Target is ModalFormWork work)
        {
            work.Run(selectedButton, cancelReason);
        }
    }

    [UnmanagedCallersOnly]
    internal static void Button(nint userData, nint player) { }

    /// <summary>The shared no-op button callback; the send callback decides what a click means.</summary>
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
