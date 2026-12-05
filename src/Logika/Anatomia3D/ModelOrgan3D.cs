namespace Logika.Anatomia3D;

/// <summary>Model 3D satu organ: kumpulan bagian berwarna dan sudut pandangnya saat ini.</summary>
public sealed class ModelOrgan3D
{
    private const float BatasPitch = 1.35f;
    private const float YawAwal = 0.25f;
    private const float PitchAwal = 0.08f;

    private readonly List<BagianOrgan> _bagian;

    public ModelOrgan3D(IEnumerable<BagianOrgan> bagian)
    {
        ArgumentNullException.ThrowIfNull(bagian);
        _bagian = bagian.ToList();
        if (_bagian.Count == 0)
            throw new ArgumentException("Model harus punya minimal satu bagian.", nameof(bagian));
    }

    public IReadOnlyList<BagianOrgan> Bagian => _bagian.AsReadOnly();

    /// <summary>Sudut putar mengelilingi sumbu tegak (radian).</summary>
    public float Yaw { get; private set; } = YawAwal;

    /// <summary>Sudut dongak/tunduk (radian), dibatasi agar organ tidak terbalik.</summary>
    public float Pitch { get; private set; } = PitchAwal;

    public void Putar(float deltaYaw, float deltaPitch)
    {
        Yaw += deltaYaw;
        Pitch = Math.Clamp(Pitch + deltaPitch, -BatasPitch, BatasPitch);
    }

    public void ResetRotasi()
    {
        Yaw = YawAwal;
        Pitch = PitchAwal;
    }
}
