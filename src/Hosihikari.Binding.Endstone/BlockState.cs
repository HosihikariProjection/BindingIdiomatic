using InteropBlockState = global::Hosihikari.Binding.Endstone.Interop.endstone.BlockState;

namespace Hosihikari.Binding.Endstone;

/// <summary>A snapshot of a block's state.</summary>
/// <remarks>
/// A state reached from a block-place event is borrowed: disposing that instance only
/// invalidates the wrapper and leaves the native state untouched. A state returned by
/// <see cref="Block.CaptureState"/> is owned: disposing it destroys the native snapshot.
/// The Interop wrapper carries that ownership flag, so a single Idiomatic type covers both paths.
/// </remarks>
public sealed class BlockState : IDisposable, IInteropBridge<InteropBlockState>
{
    private InteropBlockState? _interop;

    private BlockState(InteropBlockState interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static BlockState From(InteropBlockState interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new BlockState(interop);
    }

    /// <inheritdoc/>
    public InteropBlockState Interop =>
        _interop ?? throw new ObjectDisposedException(nameof(BlockState));

    /// <summary>The native handle, or zero once disposed.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The block identifier, for example <c>minecraft:stone</c>.</summary>
    public string Type => Interop.getType();

    /// <summary>The block's x coordinate.</summary>
    public int X => Interop.getX();

    /// <summary>The block's y coordinate.</summary>
    public int Y => Interop.getY();

    /// <summary>The block's z coordinate.</summary>
    public int Z => Interop.getZ();

    /// <summary>The dimension containing the block.</summary>
    /// <remarks>Borrowed from the native state; the <c>Dimension</c> remains the Interop wrapper.</remarks>
    public Dimension? Dimension => Interop.getDimension();

    /// <summary>The block behind this state as an owned wrapper.</summary>
    public Block? Block => Interop.getBlock() is { } block ? Block.From(block) : null;

    /// <summary>A snapshot of the state's block data.</summary>
    /// <remarks>The returned snapshot is owned by the caller and must be disposed.</remarks>
    public BlockData? Data =>
        Interop.getData() is { } data ? BlockData.From(data) : null;

    /// <summary>Replaces the state's block data.</summary>
    public void SetData(BlockData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        Interop.setData(data.Interop);
    }

    /// <summary>Replaces the state's block type.</summary>
    public void SetType(string type)
    {
        ArgumentNullException.ThrowIfNull(type);
        Interop.setType(type);
    }

    /// <summary>Applies the state to the world.</summary>
    public bool Update() => Interop.update();

    /// <summary>Applies the state to the world, optionally forcing the update.</summary>
    public bool Update(bool force) => Interop.update(force);

    /// <summary>Applies the state to the world with force and physics options.</summary>
    public bool Update(bool force, bool applyPhysics) => Interop.update(force, applyPhysics);

    /// <summary>Destroys the native state when owned, or invalidates this wrapper when borrowed.</summary>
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
