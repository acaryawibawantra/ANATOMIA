namespace Logika.Anatomia3D;

/// <summary>Titik pada bidang layar (hasil proyeksi), tanpa ketergantungan Windows.</summary>
public readonly record struct Titik2(float X, float Y);

/// <summary>Titik dalam ruang 3D model (x kanan, y atas, z menuju pengamat).</summary>
public readonly record struct Titik3(float X, float Y, float Z)
{
    public static Titik3 operator +(Titik3 a, Titik3 b) => new(a.X + b.X, a.Y + b.Y, a.Z + b.Z);

    public static Titik3 operator -(Titik3 a, Titik3 b) => new(a.X - b.X, a.Y - b.Y, a.Z - b.Z);

    public static Titik3 operator *(Titik3 a, float s) => new(a.X * s, a.Y * s, a.Z * s);

    public float Panjang => MathF.Sqrt(X * X + Y * Y + Z * Z);

    /// <summary>Vektor satuan; mengembalikan vektor nol bila panjangnya nyaris nol.</summary>
    public Titik3 Normal()
    {
        float p = Panjang;
        return p < 1e-6f ? new Titik3(0f, 0f, 0f) : new Titik3(X / p, Y / p, Z / p);
    }

    public static float Dot(Titik3 a, Titik3 b) => a.X * b.X + a.Y * b.Y + a.Z * b.Z;

    public static Titik3 Cross(Titik3 a, Titik3 b) => new(
        a.Y * b.Z - a.Z * b.Y,
        a.Z * b.X - a.X * b.Z,
        a.X * b.Y - a.Y * b.X);
}

/// <summary>Rotasi sederhana (yaw mengelilingi sumbu Y, lalu pitch mengelilingi sumbu X).</summary>
public static class Putar3
{
    public static Titik3 Terapkan(Titik3 p, float yaw, float pitch)
    {
        float cy = MathF.Cos(yaw);
        float sy = MathF.Sin(yaw);
        float cx = MathF.Cos(pitch);
        float sx = MathF.Sin(pitch);

        float x1 = p.X * cy + p.Z * sy;
        float z1 = -p.X * sy + p.Z * cy;

        return new Titik3(x1, p.Y * cx - z1 * sx, p.Y * sx + z1 * cx);
    }
}
