using Logika.Kuis;

namespace Logika.Pemutaran;

/// <summary>
/// K6 — Titik berhenti dalam animasi yang memunculkan pertanyaan interaktif.
/// Inti keunikan aplikasi: Interactive Animation Checkpoint.
/// </summary>
public class Checkpoint
{
    public Checkpoint(int indeksFrame, Pertanyaan pertanyaan)
    {
        if (indeksFrame < 0)
            throw new ArgumentOutOfRangeException(nameof(indeksFrame), "Indeks frame tidak boleh negatif.");

        IndeksFrame = indeksFrame;
        Pertanyaan = pertanyaan ?? throw new ArgumentNullException(nameof(pertanyaan));
    }

    /// <summary>Indeks frame tempat animasi berhenti.</summary>
    public int IndeksFrame { get; }

    /// <summary>Pertanyaan yang muncul saat checkpoint tercapai.</summary>
    public Pertanyaan Pertanyaan { get; }

    /// <summary>Apakah checkpoint ini sudah dijawab pengguna.</summary>
    public bool SudahDijawab { get; private set; }

    /// <summary>Menandai checkpoint sudah dijawab sehingga animasi boleh lanjut.</summary>
    public void TandaiDijawab() => SudahDijawab = true;

    /// <summary>Mengembalikan checkpoint ke keadaan belum dijawab (untuk mengulang level).</summary>
    public void Reset() => SudahDijawab = false;

    public override string ToString() => $"Checkpoint @frame {IndeksFrame}: {Pertanyaan.Teks}";
}
