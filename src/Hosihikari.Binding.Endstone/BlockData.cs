using System.Collections.ObjectModel;
using InteropBlockData = global::Hosihikari.Binding.Endstone.Interop.endstone.BlockData;

namespace Hosihikari.Binding.Endstone;

/// <summary>An owned snapshot of block data: type, runtime id and block states.</summary>
/// <remarks>
/// Returned by <see cref="Block.Data"/> and <see cref="BlockState.Data"/>; dispose it when done.
/// </remarks>
public sealed class BlockData : IDisposable, IInteropBridge<InteropBlockData>
{
    private InteropBlockData? _interop;

    private BlockData(InteropBlockData interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static BlockData From(InteropBlockData interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new BlockData(interop);
    }

    /// <inheritdoc/>
    public InteropBlockData Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(BlockData));

    /// <summary>The native handle, or zero once disposed.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The block identifier, for example <c>minecraft:stone</c>.</summary>
    public string Type => Interop.getType();

    /// <summary>The block's runtime id.</summary>
    public uint RuntimeId => Interop.getRuntimeId();

    /// <summary>The block states as a sorted, read-only snapshot.</summary>
    /// <remarks>
    /// Each native variant is released after its value is read. Values are the bool, string or
    /// int the variant holds; unknown variant kinds are skipped.
    /// </remarks>
    public IReadOnlyDictionary<string, object> BlockStates
    {
        get
        {
            var sorted = new SortedDictionary<string, object>(StringComparer.Ordinal);
            foreach (var pair in Interop.getBlockStates())
            {
                using var variant = pair.Value;
                object? value = variant.Index switch
                {
                    0 => variant.AsBool(),
                    1 => variant.AsString(),
                    2 => variant.AsInt32(),
                    _ => null,
                };
                if (value is not null)
                {
                    sorted[pair.Key] = value;
                }
            }

            return new ReadOnlyDictionary<string, object>(sorted);
        }
    }

    /// <summary>Destroys the native block data.</summary>
    public void Dispose()
    {
        var interop = _interop;
        if (interop is null)
        {
            return;
        }

        _interop = null;
        interop.DisposeIfDisposable();
    }
}
