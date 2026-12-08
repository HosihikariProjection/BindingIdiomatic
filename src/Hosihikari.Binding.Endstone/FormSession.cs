using System.Runtime.InteropServices;

namespace Hosihikari.Binding.Endstone;

/// <summary>A sent form, kept only as a liveness flag.</summary>
/// <remarks>
/// Endstone copies the form into the carrier on <see cref="OwnedActionForm.Show"/> and
/// <see cref="OwnedMessageForm.Show"/>, so the adapter already disposed its own copy before the
/// call returns. The session therefore owns nothing; it flips dead inside the submit and close
/// callbacks, before they reach the caller. Endstone has no form-side update, so
/// <see cref="SupportsUpdate"/> is always false.
/// </remarks>
public sealed class FormSession : IDisposable
{
    private int _live = 1;

    /// <summary>Whether the form has not been answered yet.</summary>
    public bool IsLive => Volatile.Read(ref _live) != 0;

    /// <summary>Always false: the carrier has no update path.</summary>
    public bool SupportsUpdate => false;

    /// <summary>Always false; the carrier has no update path.</summary>
    public bool TryUpdate(string? content = null, string? title = null) => false;

    internal void MarkAnswered() => Interlocked.Exchange(ref _live, 0);

    /// <inheritdoc/>
    public void Dispose() => MarkAnswered();
}
