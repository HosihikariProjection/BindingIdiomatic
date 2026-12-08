using InteropNativeMethods = global::Hosihikari.Binding.LeviLamina.Interop.NativeMethods;
using InteropModalForm = global::Hosihikari.Binding.LeviLamina.Interop.ll.form.ModalForm;
using InteropPlayer = global::Hosihikari.Binding.LeviLamina.Interop.Player;

namespace Hosihikari.Binding.LeviLamina;

/// <summary>Which button of a modal prompt the player chose.</summary>
public enum ModalFormSelectedButton
{
    /// <summary>The lower button (the loader's <c>false</c>).</summary>
    Lower = 0,

    /// <summary>The upper button (the loader's <c>true</c>).</summary>
    Upper = 1,
}

/// <summary>A two-button modal prompt whose answer is a boolean.</summary>
/// <remarks>
/// The loader serializes this as a modal: the upper button answers <c>true</c> and the lower
/// <c>false</c>. The callback receives two by-value optionals — the selection and the cancel
/// reason — as pointers; a response with the cancel optional set is a close.
/// </remarks>
public sealed class ModalForm : IDisposable, INativeFormSender
{
    private InteropModalForm? _form;
    private readonly BindingScope _scope;

    /// <summary>Creates a prompt with its two button labels.</summary>
    public ModalForm(
        BindingScope scope,
        string title,
        string content,
        string upperButton,
        string lowerButton
    )
    {
        _scope = BindingScope.Require(scope);
        _form =
            InteropModalForm.Create(title, content, upperButton, lowerButton)
            ?? throw new InvalidOperationException(
                $"Could not create a modal form: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
    }

    private InteropModalForm Interop =>
        _form ?? throw new ObjectDisposedException(nameof(ModalForm));

    /// <summary>The native handle, or zero once the instance was disposed.</summary>
    public nint Handle => _form?.Handle ?? 0;

    /// <summary>Sends the form and returns the session that owns it until it is answered.</summary>
    /// <param name="player">The target player.</param>
    /// <param name="onSubmit">Called with the selected button.</param>
    /// <param name="onCancel">Called when the player leaves the form without choosing.</param>
    public FormSession Show(
        InteropPlayer player,
        Action<ModalFormSelectedButton>? onSubmit = null,
        Action<FormCancelReason>? onCancel = null
    )
    {
        ArgumentNullException.ThrowIfNull(player);
        var session = new FormSession(
            player,
            this,
            s => new ModalFormWork(s, _scope, onSubmit, onCancel)
        );
        var work = session.NewWork();
        session.Begin(work);
        if (((INativeFormSender)this).SendTo(player, work) == 0)
        {
            session.Dispose();
            throw new InvalidOperationException(
                $"Could not send the form: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        }

        return session;
    }

    nint INativeFormSender.SendTo(InteropPlayer player, FormWork work) =>
        Interop.sendTo(player, work.InvokePointer, work.UserData, FormWork.ReleasePointer)
            ? 1
            : 0;

    nint INativeFormSender.SendUpdate(InteropPlayer player, FormWork work) =>
        Interop.sendUpdate(player, work.InvokePointer, work.UserData, FormWork.ReleasePointer)
            ? 1
            : 0;

    bool INativeFormSender.SupportsUpdate => true;

    bool INativeFormSender.TrySetTitle(string title) => Interop.setTitle(title) is not null;

    bool INativeFormSender.TrySetContent(string content) => Interop.setContent(content) is not null;

    /// <summary>Destroys the native form; the session calls it once the form is answered.</summary>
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
