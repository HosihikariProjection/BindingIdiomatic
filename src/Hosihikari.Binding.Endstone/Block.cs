using InteropBlock = global::Hosihikari.Binding.Endstone.Interop.endstone.Block;

namespace Hosihikari.Binding.Endstone;

/// <summary>A block in a level.</summary>
/// <remarks>
/// A block reached from an event is borrowed: disposing that instance only invalidates the
/// wrapper and leaves the native block untouched. Blocks returned by <see cref="Clone"/>,
/// <see cref="GetRelative(int)"/>, <see cref="BlockState.Block"/>, or a dimension lookup are
/// owned: disposing them destroys the native block. The Interop wrapper carries that ownership
/// flag, so a single Idiomatic type covers both paths.
/// </remarks>
public sealed class Block : IDisposable, IInteropBridge<InteropBlock>
{
    private InteropBlock? _interop;

    private Block(InteropBlock interop) => _interop = interop;

    /// <summary>Bridges an Interop wrapper.</summary>
    public static Block From(InteropBlock interop)
    {
        ArgumentNullException.ThrowIfNull(interop);
        return new Block(interop);
    }

    /// <inheritdoc/>
    public InteropBlock Interop => _interop ?? throw new ObjectDisposedException(nameof(Block));

    /// <summary>The native handle, or zero once disposed.</summary>
    public nint Handle => _interop?.Handle ?? 0;

    /// <summary>The block's identifier, for example <c>minecraft:stone</c>.</summary>
    public string Type => Interop.getType();

    /// <summary>The block's x coordinate.</summary>
    public int X => Interop.getX();

    /// <summary>The block's y coordinate.</summary>
    public int Y => Interop.getY();

    /// <summary>The block's z coordinate.</summary>
    public int Z => Interop.getZ();

    /// <summary>The dimension containing the block.</summary>
    /// <remarks>Borrowed from the native block; the <c>Dimension</c> remains the Interop wrapper.</remarks>
    public Dimension? Dimension => Interop.getDimension();

    /// <summary>A snapshot of the block's data.</summary>
    /// <remarks>The returned snapshot is owned by the caller and must be disposed.</remarks>
    public BlockData? Data =>
        Interop.getData() is { } data ? BlockData.From(data) : null;

    /// <summary>Captures the block's current state as an owned snapshot.</summary>
    public BlockState? CaptureState() =>
        Interop.captureState() is { } state ? BlockState.From(state) : null;

    /// <summary>Copies the block into a new owned block.</summary>
    public Block? Clone() => Interop.clone() is { } clone ? Block.From(clone) : null;

    /// <summary>Gets the adjacent block on the given face.</summary>
    public Block? GetRelative(int face) =>
        Interop.getRelative(face) is { } relative ? Block.From(relative) : null;

    /// <summary>Gets the block across the given face at a distance.</summary>
    public Block? GetRelative(int face, int distance) =>
        Interop.getRelative(face, distance) is { } relative ? Block.From(relative) : null;

    /// <summary>Gets the block at an offset from this one.</summary>
    public Block? GetRelative(int offsetX, int offsetY, int offsetZ) =>
        Interop.getRelative(offsetX, offsetY, offsetZ) is { } relative
            ? Block.From(relative)
            : null;

    /// <summary>Replaces the block's data.</summary>
    public void SetData(BlockData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        Interop.setData(data.Interop);
    }

    /// <summary>Replaces the block's data, optionally applying physics.</summary>
    public void SetData(BlockData data, bool applyPhysics)
    {
        ArgumentNullException.ThrowIfNull(data);
        Interop.setData(data.Interop, applyPhysics);
    }

    /// <summary>Replaces the block's type.</summary>
    public void SetType(string type)
    {
        ArgumentNullException.ThrowIfNull(type);
        Interop.setType(type);
    }

    /// <summary>Replaces the block's type, optionally applying physics.</summary>
    public void SetType(string type, bool applyPhysics)
    {
        ArgumentNullException.ThrowIfNull(type);
        Interop.setType(type, applyPhysics);
    }

    /// <summary>Destroys the native block when owned, or invalidates this wrapper when borrowed.</summary>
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
