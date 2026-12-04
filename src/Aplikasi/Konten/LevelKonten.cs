using Logika.Models;
using Logika.Pemutaran;

namespace Aplikasi.Konten;

/// <summary>
/// Satu level pembelajaran ANATOMIA: judul, sistem organ (dipakai form visualisasi 2D)
/// dan animasi berisi frame + checkpoint (Interactive Animation Checkpoint).
/// Kelas ini hanya wadah data; seluruh perilaku berada di proyek Logika.
/// </summary>
public sealed class LevelKonten
{
    public LevelKonten(int nomorLevel, string judul, SistemOrgan sistem, Animasi animasi)
    {
        if (nomorLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel), "Nomor level minimal 1.");

        NomorLevel = nomorLevel;
        Judul = judul ?? throw new ArgumentNullException(nameof(judul));
        Sistem = sistem ?? throw new ArgumentNullException(nameof(sistem));
        Animasi = animasi ?? throw new ArgumentNullException(nameof(animasi));
    }

    public int NomorLevel { get; }

    public string Judul { get; }

    public SistemOrgan Sistem { get; }

    public Animasi Animasi { get; }

    public override string ToString() => $"Level {NomorLevel} — {Judul}";
}
