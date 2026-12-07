using System.Runtime.InteropServices;
using InteropNativeMethods = global::Hosihikari.Binding.LeviLamina.Interop.NativeMethods;
using InteropPlayer = global::Hosihikari.Binding.LeviLamina.Interop.Player;
using InteropSimpleForm = global::Hosihikari.Binding.LeviLamina.Interop.ll.form.SimpleForm;

namespace Hosihikari.Binding.LeviLamina;

/// <summary>Why the player left a form without choosing.</summary>
public enum FormCancelReason : byte
{
    /// <summary>The player closed the form.</summary>
    UserClosed = 0,

    /// <summary>The player was moved to another screen before answering.</summary>
    UserBusy = 1,
}

/// <summary>A simple button-list form the caller owns until it is shown.</summary>
/// <remarks>
/// The carrier serializes the form and moves its handler into the server's form registry before
/// the packet is sent, so the caller disposes this instance right after <see cref="Show"/>; the
/// handler dies with the response. The send callback runs exactly once — with the clicked button
/// index, or (as a cancel) with the reason and index <c>-1</c>.
/// <para>
/// Every button callback is the same static no-op: the carrier still invokes a populated button
/// callback before the form callback, so a second dispatch would duplicate the click.
/// A player who never answers leaves the callback state and its handle behind — the carrier has
/// no cleanup for a leaving player, and the id is never reused.
/// </para>
/// </remarks>
public sealed class ActionForm : IDisposable
{
    private InteropSimpleForm? _form;
    private readonly BindingScope _scope;

    /// <summary>Creates a form with a title and body text.</summary>
    public ActionForm(BindingScope scope, string title, string content)
    {
        _scope = BindingScope.Require(scope);
        _form =
            InteropSimpleForm.Create(title, content)
            ?? throw new InvalidOperationException(
                $"Could not create an action form: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
    }

    private InteropSimpleForm Interop =>
        _form ?? throw new ObjectDisposedException(nameof(ActionForm));

    /// <summary>The native handle, or zero once the instance was disposed.</summary>
    public nint Handle => _form?.Handle ?? 0;

    /// <summary>Adds a button; <paramref name="icon"/> is a texture path shown on it.</summary>
    public ActionForm AddButton(string text, string? icon = null)
    {
        var form = Interop;
        var appended = string.IsNullOrEmpty(icon)
            ? form.appendButton(text, FormTrampoline.ButtonPointer, 0, 0)
            : form.appendButton(text, icon, "path", FormTrampoline.ButtonPointer, 0, 0);
        return appended is null
            ? throw new InvalidOperationException(
                $"Could not add a button: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            )
            : this;
    }

    /// <summary>Sends the form to a player; the carrier keeps its own copy of the handler.</summary>
    /// <param name="player">The target player.</param>
    /// <param name="onSubmit">Called with the zero-based clicked button index.</param>
    /// <param name="onCancel">Called when the player leaves the form without choosing.</param>
    public void Show(
        InteropPlayer player,
        Action<int>? onSubmit = null,
        Action<FormCancelReason>? onCancel = null
    )
    {
        ArgumentNullException.ThrowIfNull(player);
        var work = new FormWork(onSubmit, onCancel, _scope);
        if (
            Interop.sendTo(player, FormWork.InvokePointer, work.UserData, FormWork.ReleasePointer)
            is null
        )
        {
            // The work handle is deliberately not freed here: the failure can happen after the
            // shim handed the closure to native code, which may still release it. One leaked
            // handle is better than a double free.
            throw new InvalidOperationException(
                $"Could not send the form: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        }
    }

    /// <summary>Destroys the caller's copy. A sent form lives on in the carrier.</summary>
    public void Dispose()
    {
        var form = _form;
        if (form is null)
        {
            return;
        }

        _form = null;
        form.Dispose();
    }
}

internal sealed class FormWork
{
    private readonly GCHandle _self;
    private readonly BindingScope _scope;
    private readonly Action<int>? _onSubmit;
    private readonly Action<FormCancelReason>? _onCancel;

    internal FormWork(Action<int>? onSubmit, Action<FormCancelReason>? onCancel, BindingScope scope)
    {
        _onSubmit = onSubmit;
        _onCancel = onCancel;
        _scope = scope;
        _self = GCHandle.Alloc(this);
    }

    internal nint UserData => GCHandle.ToIntPtr(_self);

    internal static unsafe nint InvokePointer =>
        (nint)(delegate* unmanaged<nint, nint, int, nint, void>)&FormTrampoline.Invoke;

    internal static unsafe nint ReleasePointer =>
        (nint)(delegate* unmanaged<nint, void>)&FormTrampoline.Release;

    internal unsafe void Run(int index, nint cancelReason)
    {
        // The shim passes `addressof` of a by-value `std::optional<uchar>`. MSVC lays the value
        // out at offset 0 and `_Has_value` at offset 1 (`_Optional_destruct_base`), so the reason
        // is only read when the second byte says there is one.
        var cancelled = cancelReason != 0 && ((byte*)cancelReason)[1] != 0;
        try
        {
            if (cancelled)
            {
                _onCancel?.Invoke((FormCancelReason)((byte*)cancelReason)[0]);
            }
            else if (index >= 0)
            {
                _onSubmit?.Invoke(index);
            }
        }
        catch (Exception exception)
        {
            Delegate? handler = cancelled ? _onCancel : _onSubmit;
            if (handler is not null)
            {
                _scope.Report(new BindingError(handler, exception));
            }
        }
    }
}

internal static class FormTrampoline
{
    [UnmanagedCallersOnly]
    internal static void Invoke(nint userData, nint player, int index, nint cancelReason)
    {
        if (GCHandle.FromIntPtr(userData).Target is FormWork work)
        {
            work.Run(index, cancelReason);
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
