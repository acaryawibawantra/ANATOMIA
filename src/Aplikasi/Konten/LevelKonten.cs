using Logika.Kuis;
using Logika.Models;
using Logika.Pemutaran;

namespace Aplikasi.Konten;

/// <summary>
/// Satu level pembelajaran ANATOMIA: judul, sistem organ (dipakai halaman materi 3D/2D),
/// animasi berisi frame + checkpoint (Interactive Animation Checkpoint), dan bank soal
/// kuis final yang muncul setelah video selesai.
/// Kelas ini hanya wadah data; seluruh perilaku berada di proyek Logika.
/// </summary>
public sealed class LevelKonten
{
    private readonly List<Pertanyaan> _kuisFinal;

    public LevelKonten(
        int nomorLevel,
        string judul,
        SistemOrgan sistem,
        Animasi animasi,
        IEnumerable<Pertanyaan>? kuisFinal = null,
        string? berkasVideo = null)
    {
        if (nomorLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel), "Nomor level minimal 1.");

        NomorLevel = nomorLevel;
        Judul = judul ?? throw new ArgumentNullException(nameof(judul));
        Sistem = sistem ?? throw new ArgumentNullException(nameof(sistem));
        Animasi = animasi ?? throw new ArgumentNullException(nameof(animasi));
        _kuisFinal = kuisFinal?.ToList() ?? new List<Pertanyaan>();
        BerkasVideo = string.IsNullOrWhiteSpace(berkasVideo) ? null : berkasVideo.Trim();
    }

    public int NomorLevel { get; }

    public string Judul { get; }

    public SistemOrgan Sistem { get; }

    public Animasi Animasi { get; }

    /// <summary>
    /// Nama berkas video MP4 level ini (mis. "pencernaan.mp4") di folder Assets/Videos.
    /// Bila null, video belum tersedia sehingga aplikasi memakai animasi bawaan.
    /// </summary>
    public string? BerkasVideo { get; }

    /// <summary>Bank soal kuis final level ini (10 butir).</summary>
    public IReadOnlyList<Pertanyaan> KuisFinal => _kuisFinal.AsReadOnly();

    /// <summary>Judul singkat yang ramah untuk kartu menu (mis. "Pencernaan").</summary>
    public string JudulSingkat => Sistem.Nama.Replace("Sistem ", string.Empty).Trim();

    public override string ToString() => $"Level {NomorLevel} — {Judul}";
}
