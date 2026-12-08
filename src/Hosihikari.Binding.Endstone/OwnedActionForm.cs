using InteropActionForm = global::Hosihikari.Binding.Endstone.Interop.endstone.ActionForm;
using InteropNativeMethods = global::Hosihikari.Binding.Endstone.Interop.NativeMethods;
using InteropVariantForm = global::Hosihikari.Binding.Endstone.Interop.Variant_e1e3d57e;
using InteropVariantText = global::Hosihikari.Binding.Endstone.Interop.Variant_228e24a8;

namespace Hosihikari.Binding.Endstone;

/// <summary>An action form the caller owns until it is shown.</summary>
/// <remarks>
/// The carrier copies the form when it is shown, so the caller disposes this instance right
/// after <see cref="Show"/>; the callbacks live on in the native copy.
/// <para>
/// The submit callback reports the clicked <em>element</em> ordinal, and the carrier's
/// per-button callbacks compare it against a counter that only counts buttons — they miss once
/// a header, label or divider sits in front. Dispatch therefore goes through
/// <see cref="SetOnSubmit"/>; buttons only carry the shared no-op callback.
/// </para>
/// </remarks>
public sealed class OwnedActionForm : IDisposable
{
    private InteropActionForm? _form;
    private readonly BindingScope _scope;
    private readonly FormSession _session = new();

    /// <summary>Creates a form with a title and content.</summary>
    public OwnedActionForm(BindingScope scope, string title, string content)
    {
        _scope = BindingScope.Require(scope);
        _form =
            InteropActionForm.Create()
            ?? throw new InvalidOperationException(
                $"Could not create an action form: {InteropNativeMethods.GetLastError() ?? "the shim returned no object."}"
            );
        SetTitle(title);
        SetContent(content);
    }

    private InteropActionForm Interop =>
        _form ?? throw new ObjectDisposedException(nameof(OwnedActionForm));

    /// <summary>The native handle, or zero once the instance was disposed.</summary>
    public nint Handle => _form?.Handle ?? 0;

    /// <summary>Sets the title.</summary>
    public OwnedActionForm SetTitle(string title)
    {
        var form =
            Interop.AsForm_endstone__ActionForm_()
            ?? throw new InvalidOperationException("The carrier did not expose the form base.");
        using var text = InteropVariantText.CreateString(title);
        form.setTitle(text);
        return this;
    }

    /// <summary>Sets the body text.</summary>
    public OwnedActionForm SetContent(string content)
    {
        using var text = InteropVariantText.CreateString(content);
        Interop.setContent(text);
        return this;
    }

    /// <summary>Adds a button; the handler runs when the player clicks it.</summary>
    public OwnedActionForm AddButton(string text, string? icon, Action<Player> onClick)
    {
        ArgumentNullException.ThrowIfNull(onClick);
        var state = new FormClickWork(onClick, _scope, _session);
        using var label = InteropVariantText.CreateString(text);
        Interop.addButton(
            label,
            icon,
            FormClickWork.InvokePointer,
            state.UserData,
            FormClickWork.ReleasePointer
        );
        return this;
    }

    /// <summary>Adds a button whose click is delivered through <see cref="SetOnSubmit"/>.</summary>
    public OwnedActionForm AddButton(string text, string? icon = null)
    {
        using var label = InteropVariantText.CreateString(text);
        Interop.addButton(label, icon, FormTrampoline.ButtonPointer, 0, 0);
        return this;
    }

    /// <summary>Adds a title bar; it takes an element slot.</summary>
    public OwnedActionForm AddHeader(string text)
    {
        using var label = InteropVariantText.CreateString(text);
        Interop.addHeader(label);
        return this;
    }

    /// <summary>Adds plain text; it takes an element slot.</summary>
    public OwnedActionForm AddLabel(string text)
    {
        using var label = InteropVariantText.CreateString(text);
        Interop.addLabel(label);
        return this;
    }

    /// <summary>Adds a horizontal rule; it takes an element slot.</summary>
    public OwnedActionForm AddDivider()
    {
        Interop.addDivider();
        return this;
    }

    /// <summary>Sets the handler for a click; it receives the raw element ordinal.</summary>
    public OwnedActionForm SetOnSubmit(Action<int> onElement)
    {
        ArgumentNullException.ThrowIfNull(onElement);
        var state = new FormSubmitWork(
            (_, element) => onElement(element),
            _scope,
            _session
        );
        Interop.setOnSubmit(
            FormSubmitWork.InvokePointer,
            state.UserData,
            FormSubmitWork.ReleasePointer
        );
        return this;
    }

    /// <summary>Sets the handler that runs when the player closes the form.</summary>
    public OwnedActionForm SetOnClose(Action<Player> onClose)
    {
        ArgumentNullException.ThrowIfNull(onClose);
        var state = new FormCloseWork(onClose, _scope, _session);
        var form =
            Interop.AsForm_endstone__ActionForm_()
            ?? throw new InvalidOperationException("The carrier did not expose the form base.");
        form.setOnClose(FormCloseWork.InvokePointer, state.UserData, FormCloseWork.ReleasePointer);
        return this;
    }

    /// <summary>Sends the form to a player and disposes the caller's copy.</summary>
    /// <remarks>The returned session flips dead inside the submit or close callback.</remarks>
    public FormSession Show(Player player)
    {
        ArgumentNullException.ThrowIfNull(player);
        using (var variant = InteropVariantForm.CreateActionForm(Interop))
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
