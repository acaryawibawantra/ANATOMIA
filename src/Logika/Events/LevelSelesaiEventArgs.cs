namespace Logika.Events;

/// <summary>
/// K6 — Data event saat sebuah level selesai dikerjakan.
/// Dipakai oleh event <c>LevelSelesai</c> di <see cref="Logika.Services.SesiBelajar"/>.
/// </summary>
public class LevelSelesaiEventArgs : EventArgs
{
    public LevelSelesaiEventArgs(int level, int skorAkhir)
    {
        Level = level;
        SkorAkhir = skorAkhir;
    }

    /// <summary>Nomor level yang baru saja selesai.</summary>
    public int Level { get; }

    /// <summary>Total skor pengguna saat level selesai.</summary>
    public int SkorAkhir { get; }
}
