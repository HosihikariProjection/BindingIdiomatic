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
/// the packet is sent, so the caller does not dispose this instance after <see cref="Show"/>:
/// the returned session owns it until the response. The send callback runs exactly once — with
/// the clicked button index, or (as a cancel) with the reason and element ordinal <c>-1</c>.
/// <para>
/// The wire reports the clicked <em>element</em> ordinal, and non-button elements shift it, so
/// the adapter keeps an element-to-button map and the callback reports button ordinals.
/// Every button callback is the same static no-op: the carrier still invokes a populated button
/// callback before the form callback, so a second dispatch would duplicate the click.
/// </para>
/// </remarks>
public sealed class ActionForm : IDisposable, INativeFormSender
{
    private InteropSimpleForm? _form;
    private readonly BindingScope _scope;
    private readonly List<int> _elementToButton = [];
    private int _nextButton;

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

    /// <summary>Adds a title bar; it takes an element slot but no button slot.</summary>
    public ActionForm AddHeader(string text)
    {
        _ =
            Interop.appendHeader(text)
            ?? throw new InvalidOperationException(
                $"Could not add a header: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        _elementToButton.Add(-1);
        return this;
    }

    /// <summary>Adds plain text; it takes an element slot but no button slot.</summary>
    public ActionForm AddLabel(string text)
    {
        _ =
            Interop.appendLabel(text)
            ?? throw new InvalidOperationException(
                $"Could not add a label: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        _elementToButton.Add(-1);
        return this;
    }

    /// <summary>Adds a horizontal rule; it takes an element slot but no button slot.</summary>
    public ActionForm AddDivider()
    {
        _ =
            Interop.appendDivider()
            ?? throw new InvalidOperationException(
                $"Could not add a divider: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        _elementToButton.Add(-1);
        return this;
    }

    /// <summary>Adds a button; <paramref name="icon"/> is a texture path shown on it.</summary>
    public ActionForm AddButton(string text, string? icon = null)
    {
        var form = Interop;
        var appended = string.IsNullOrEmpty(icon)
            ? form.appendButton(text, FormTrampoline.ButtonPointer, 0, 0)
            : form.appendButton(text, icon, "path", FormTrampoline.ButtonPointer, 0, 0);
        if (appended is null)
        {
            throw new InvalidOperationException(
                $"Could not add a button: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        }

        _elementToButton.Add(_nextButton++);
        return this;
    }

    /// <summary>Sends the form and returns the session that owns it until it is answered.</summary>
    /// <param name="player">The target player.</param>
    /// <param name="onSubmit">Called with the zero-based clicked button index.</param>
    /// <param name="onCancel">Called when the player leaves the form without choosing.</param>
    public FormSession Show(
        InteropPlayer player,
        Action<int>? onSubmit = null,
        Action<FormCancelReason>? onCancel = null
    )
    {
        ArgumentNullException.ThrowIfNull(player);
        var map = _elementToButton.ToArray();
        var session = new FormSession(
            player,
            this,
            s => new IndexFormWork(s, _scope, map, onSubmit, onCancel)
        );
        var work = session.NewWork();
        session.Begin(work);
        if (((INativeFormSender)this).SendTo(player, work) == 0)
        {
            // The work handle is deliberately not freed here: the failure can happen after the
            // shim handed the closure to native code, which may still release it. One leaked
            // handle is better than a double free.
            session.Dispose();
            throw new InvalidOperationException(
                $"Could not send the form: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        }

        return session;
    }

    nint INativeFormSender.SendTo(InteropPlayer player, FormWork work) =>
        Interop.sendTo(player, work.InvokePointer, work.UserData, FormWork.ReleasePointer)?.Handle
        ?? 0;

    nint INativeFormSender.SendUpdate(InteropPlayer player, FormWork work) =>
        Interop.sendUpdate(player, work.InvokePointer, work.UserData, FormWork.ReleasePointer)
            ?.Handle
        ?? 0;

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
