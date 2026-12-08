using InteropNativeMethods = global::Hosihikari.Binding.LeviLamina.Interop.NativeMethods;
using InteropPlayer = global::Hosihikari.Binding.LeviLamina.Interop.Player;
using InteropSimpleForm = global::Hosihikari.Binding.LeviLamina.Interop.ll.form.SimpleForm;

namespace Hosihikari.Binding.LeviLamina;

/// <summary>Which button of a message form the player clicked.</summary>
public enum MessageFormButton
{
    /// <summary>The first (left) button.</summary>
    Button1 = 0,

    /// <summary>The second (right) button.</summary>
    Button2 = 1,
}

/// <summary>A two-button prompt the caller owns until it is shown.</summary>
/// <remarks>
/// LeviLamina has no message form class, so this is the loader's simple form carrying exactly
/// two buttons. The wire then reports the clicked button index directly (no other elements
/// shift it). The session owns the native form until the response, exactly like
/// <see cref="ActionForm"/>.
/// </remarks>
public sealed class MessageForm : IDisposable, INativeFormSender
{
    private static readonly int[] ElementToButton = [0, 1];

    private InteropSimpleForm? _form;
    private readonly BindingScope _scope;

    /// <summary>Creates a prompt with its two button labels.</summary>
    public MessageForm(
        BindingScope scope,
        string title,
        string content,
        string button1,
        string button2
    )
    {
        _scope = BindingScope.Require(scope);
        _form =
            InteropSimpleForm.Create(title, content)
            ?? throw new InvalidOperationException(
                $"Could not create a message form: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        try
        {
            AppendButton(button1);
            AppendButton(button2);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private InteropSimpleForm Interop =>
        _form ?? throw new ObjectDisposedException(nameof(MessageForm));

    /// <summary>The native handle, or zero once the instance was disposed.</summary>
    public nint Handle => _form?.Handle ?? 0;

    private void AppendButton(string text)
    {
        _ =
            Interop.appendButton(text, FormTrampoline.ButtonPointer, 0, 0)
            ?? throw new InvalidOperationException(
                $"Could not add a button: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
    }

    /// <summary>Sends the form and returns the session that owns it until it is answered.</summary>
    /// <param name="player">The target player.</param>
    /// <param name="onSubmit">Called with the clicked button.</param>
    /// <param name="onCancel">Called when the player leaves the form without choosing.</param>
    public FormSession Show(
        InteropPlayer player,
        Action<MessageFormButton>? onSubmit = null,
        Action<FormCancelReason>? onCancel = null
    )
    {
        ArgumentNullException.ThrowIfNull(player);
        var session = new FormSession(
            player,
            this,
            s =>
                new IndexFormWork(
                    s,
                    _scope,
                    ElementToButton,
                    onSubmit is null ? null : index => onSubmit((MessageFormButton)index),
                    onCancel
                )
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
