using Logika.Kuis;

namespace Logika.Pemutaran;

/// <summary>
/// K6 — Titik berhenti dalam animasi yang memunculkan pertanyaan interaktif.
/// Inti keunikan aplikasi: Interactive Animation Checkpoint.
/// </summary>
public class Checkpoint
{
    /// <summary>
    /// Membuat checkpoint tanpa penanda waktu video (dipicu dari urutan frame animasi bawaan).
    /// Konstruktor berantai ini memusatkan validasi pada satu tempat (K5).
    /// </summary>
    public Checkpoint(int indeksFrame, Pertanyaan pertanyaan)
        : this(indeksFrame, pertanyaan, null)
    {
    }

    public Checkpoint(int indeksFrame, Pertanyaan pertanyaan, double? detikMuncul)
    {
        if (indeksFrame < 0)
            throw new ArgumentOutOfRangeException(nameof(indeksFrame), "Indeks frame tidak boleh negatif.");

        if (detikMuncul is < 0)
            throw new ArgumentOutOfRangeException(nameof(detikMuncul), "Detik muncul tidak boleh negatif.");

        IndeksFrame = indeksFrame;
        Pertanyaan = pertanyaan ?? throw new ArgumentNullException(nameof(pertanyaan));
        DetikMuncul = detikMuncul;
    }

    /// <summary>Indeks frame tempat animasi berhenti.</summary>
    public int IndeksFrame { get; }

    /// <summary>
    /// Penanda waktu (detik) saat kuis mini harus muncul ketika level diputar sebagai video
    /// eksternal. Bila null, checkpoint hanya dipicu dari urutan frame animasi bawaan.
    /// </summary>
    public double? DetikMuncul { get; }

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
