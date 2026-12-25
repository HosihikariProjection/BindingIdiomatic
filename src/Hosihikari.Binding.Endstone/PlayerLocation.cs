namespace Hosihikari.Binding.Endstone;

/// <summary>A location snapshot: a dimension name, position and rotation.</summary>
/// <remarks>
/// A managed copy of a carrier event location. On write-back the dimension name is
/// informational: the carrier keeps its current dimension and writes the coordinates and
/// rotation in place.
/// </remarks>
public sealed class PlayerLocation
{
    /// <summary>Creates a location snapshot.</summary>
    /// <exception cref="ArgumentNullException"><paramref name="world"/> is <see langword="null"/>.</exception>
    public PlayerLocation(
        string world,
        float x,
        float y,
        float z,
        float yaw = 0.0f,
        float pitch = 0.0f
    )
    {
        World = world ?? throw new ArgumentNullException(nameof(world));
        X = x;
        Y = y;
        Z = z;
        Yaw = yaw;
        Pitch = pitch;
    }

    /// <summary>The world (dimension) name the location belongs to.</summary>
    public string World { get; }

    /// <summary>The x coordinate.</summary>
    public float X { get; }

    /// <summary>The y coordinate.</summary>
    public float Y { get; }

    /// <summary>The z coordinate.</summary>
    public float Z { get; }

    /// <summary>The yaw in degrees.</summary>
    public float Yaw { get; }

    /// <summary>The pitch in degrees.</summary>
    public float Pitch { get; }
}

/// <summary>Reads and writes the coordinates of an event's borrowed native location.</summary>
/// <remarks>
/// Endstone's <c>Location</c> starts with a dimension pointer followed by the x, y, z, pitch and
/// yaw floats; the event's <c>getFrom()</c>/<c>getTo()</c> binding returns a reference to the
/// event's own location. Writing the coordinates in place therefore updates the event without
/// constructing a native location.
/// </remarks>
internal static unsafe class LocationMemory
{
    private static readonly int XOffset = nint.Size;
    private static readonly int YOffset = XOffset + sizeof(float);
    private static readonly int ZOffset = YOffset + sizeof(float);
    private static readonly int PitchOffset = ZOffset + sizeof(float);
    private static readonly int YawOffset = PitchOffset + sizeof(float);

    /// <summary>Reads a location snapshot from the borrowed native location.</summary>
    internal static PlayerLocation Read(Location location)
    {
        ArgumentNullException.ThrowIfNull(location);
        var dimension = location.getDimension();
        return new PlayerLocation(
            dimension?.getName() ?? string.Empty,
            location.getX(),
            location.getY(),
            location.getZ(),
            location.getYaw(),
            location.getPitch()
        );
    }

    /// <summary>Writes the position and rotation into the borrowed native location in place.</summary>
    internal static void Write(Location location, PlayerLocation value)
    {
        ArgumentNullException.ThrowIfNull(location);
        ArgumentNullException.ThrowIfNull(value);
        var pointer = (byte*)location.Handle;
        if (pointer == null)
        {
            throw new ObjectDisposedException(nameof(Location));
        }

        *(float*)(pointer + XOffset) = value.X;
        *(float*)(pointer + YOffset) = value.Y;
        *(float*)(pointer + ZOffset) = value.Z;
        *(float*)(pointer + PitchOffset) = value.Pitch;
        *(float*)(pointer + YawOffset) = value.Yaw;
    }
}
