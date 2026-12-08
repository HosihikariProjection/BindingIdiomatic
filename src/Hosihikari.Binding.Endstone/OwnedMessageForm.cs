using InteropMessageForm = global::Hosihikari.Binding.Endstone.Interop.endstone.MessageForm;
using InteropNativeMethods = global::Hosihikari.Binding.Endstone.Interop.NativeMethods;
using InteropVariantForm = global::Hosihikari.Binding.Endstone.Interop.Variant_e1e3d57e;
using InteropVariantText = global::Hosihikari.Binding.Endstone.Interop.Variant_228e24a8;

namespace Hosihikari.Binding.Endstone;

/// <summary>A two-button prompt the caller owns until it is shown.</summary>
/// <remarks>
/// The carrier serializes this as a modal with <c>button1</c>/<c>button2</c> and answers the
/// submit callback with <c>0</c> for the first button and <c>1</c> for the second. The carrier
/// copies the form when it is shown, so the caller disposes this instance right after
/// <see cref="Show"/>; the callbacks live on in the native copy.
/// </remarks>
public sealed class OwnedMessageForm : IDisposable
{
    private InteropMessageForm? _form;
    private readonly BindingScope _scope;
    private readonly FormSession _session = new();

    /// <summary>Creates a prompt with a title, body text and two button labels.</summary>
    public OwnedMessageForm(
        BindingScope scope,
        string title,
        string content,
        string button1,
        string button2
    )
    {
        _scope = BindingScope.Require(scope);
        _form =
            InteropMessageForm.Create()
            ?? throw new InvalidOperationException(
                $"Could not create a message form: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        try
        {
            SetTitle(title);
            SetContent(content);
            SetButton1(button1);
            SetButton2(button2);
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private InteropMessageForm Interop =>
        _form ?? throw new ObjectDisposedException(nameof(OwnedMessageForm));

    /// <summary>The native handle, or zero once the instance was disposed.</summary>
    public nint Handle => _form?.Handle ?? 0;

    /// <summary>Sets the title.</summary>
    public OwnedMessageForm SetTitle(string title)
    {
        var form =
            Interop.AsForm_endstone__MessageForm_()
            ?? throw new InvalidOperationException("The carrier did not expose the form base.");
        using var text = InteropVariantText.CreateString(title);
        form.setTitle(text);
        return this;
    }

    /// <summary>Sets the body text.</summary>
    public OwnedMessageForm SetContent(string content)
    {
        using var text = InteropVariantText.CreateString(content);
        Interop.setContent(text);
        return this;
    }

    /// <summary>Sets the first button label.</summary>
    public OwnedMessageForm SetButton1(string text)
    {
        using var label = InteropVariantText.CreateString(text);
        Interop.setButton1(label);
        return this;
    }

    /// <summary>Sets the second button label.</summary>
    public OwnedMessageForm SetButton2(string text)
    {
        using var label = InteropVariantText.CreateString(text);
        Interop.setButton2(label);
        return this;
    }

    /// <summary>Sets the handler for a click; it receives <c>0</c> or <c>1</c>.</summary>
    public OwnedMessageForm SetOnSubmit(Action<int> onElement)
    {
        ArgumentNullException.ThrowIfNull(onElement);
        var state = new FormSubmitWork(
            (_, element) => onElement(element),
            _scope,
            _session
        );
        Interop.setOnSubmit(FormSubmitWork.InvokePointer, state.UserData, FormSubmitWork.ReleasePointer);
        return this;
    }

    /// <summary>Sets the handler that runs when the player closes the form.</summary>
    public OwnedMessageForm SetOnClose(Action<Player> onClose)
    {
        ArgumentNullException.ThrowIfNull(onClose);
        var state = new FormCloseWork(onClose, _scope, _session);
        var form =
            Interop.AsForm_endstone__MessageForm_()
            ?? throw new InvalidOperationException("The carrier did not expose the form base.");
        form.setOnClose(FormCloseWork.InvokePointer, state.UserData, FormCloseWork.ReleasePointer);
        return this;
    }

    /// <summary>Sends the form to a player and disposes the caller's copy.</summary>
    /// <remarks>The returned session flips dead inside the submit or close callback.</remarks>
    public FormSession Show(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        using (var variant = InteropVariantForm.CreateMessageForm(Interop))
        {
            player.Interop.sendForm(variant);
        }

        Dispose();
        return _session;
    }

    /// <summary>Destroys the caller's copy. A shown form lives on in the carrier.</summary>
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
