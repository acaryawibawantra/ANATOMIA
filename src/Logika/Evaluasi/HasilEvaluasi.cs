namespace Logika.Evaluasi;

/// <summary>Ringkasan satu jawaban pada kuis final/rekap hasil.</summary>
public sealed class JawabanKuis
{
    public JawabanKuis(
        int nomor,
        string pertanyaan,
        string jawabanPengguna,
        string jawabanBenar,
        bool benar,
        string penjelasan)
    {
        if (nomor < 1)
            throw new ArgumentOutOfRangeException(nameof(nomor), "Nomor soal minimal 1.");

        Nomor = nomor;
        Pertanyaan = pertanyaan ?? string.Empty;
        JawabanPengguna = jawabanPengguna ?? string.Empty;
        JawabanBenar = jawabanBenar ?? string.Empty;
        Benar = benar;
        Penjelasan = penjelasan ?? string.Empty;
    }

    public int Nomor { get; }

    public string Pertanyaan { get; }

    public string JawabanPengguna { get; }

    public string JawabanBenar { get; }

    public bool Benar { get; }

    public string Penjelasan { get; }

    public override string ToString() => $"Soal {Nomor}: {(Benar ? "benar" : "salah")}";
}

/// <summary>
/// Hasil akhir sebuah kuis final: skor 0–100, jumlah benar, bintang, dan rekap tiap jawaban.
/// Dipakai layar Hasil untuk menampilkan ringkasan dan penjelasan jawaban yang salah.
/// </summary>
public sealed class HasilEvaluasi
{
    private readonly List<JawabanKuis> _jawaban;

    public HasilEvaluasi(
        int nomorLevel,
        string judulLevel,
        IEnumerable<JawabanKuis> jawaban,
        int jumlahBenarKuisMini = 0,
        int jumlahKuisMini = 0)
    {
        if (nomorLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel), "Nomor level minimal 1.");

        NomorLevel = nomorLevel;
        JudulLevel = judulLevel ?? string.Empty;
        _jawaban = (jawaban ?? throw new ArgumentNullException(nameof(jawaban))).ToList();
        JumlahBenarKuisMini = Math.Max(0, jumlahBenarKuisMini);
        JumlahKuisMini = Math.Max(0, jumlahKuisMini);
    }

    public int NomorLevel { get; }

    public string JudulLevel { get; }

    public IReadOnlyList<JawabanKuis> Jawaban => _jawaban.AsReadOnly();

    public int JumlahSoal => _jawaban.Count;

    public int JumlahBenar => _jawaban.Count(j => j.Benar);

    public int JumlahSalah => _jawaban.Count - JumlahBenar;

    public int JumlahBenarKuisMini { get; }

    public int JumlahKuisMini { get; }

    /// <summary>Skor kuis final dalam skala 0–100.</summary>
    public int Skor => JumlahSoal == 0 ? 0 : (int)Math.Round(100.0 * JumlahBenar / JumlahSoal);

    /// <summary>Jumlah seluruh soal level ini (kuis final + kuis mini).</summary>
    public int TotalSoal => JumlahSoal + JumlahKuisMini;

    /// <summary>Jumlah seluruh jawaban benar level ini (kuis final + kuis mini).</summary>
    public int TotalBenar => JumlahBenar + JumlahBenarKuisMini;

    /// <summary>
    /// Skor terintegrasi level ini dalam skala 0–100: tiap soal dinilai setara, baik kuis mini
    /// maupun kuis final. Inilah skor resmi satu level (ikut menentukan skor total, maks 300).
    /// </summary>
    public int SkorLevel => TotalSoal == 0 ? 0 : (int)Math.Round(100.0 * TotalBenar / TotalSoal);

    /// <summary>Bintang 0–3 berdasarkan skor level (≥90 → 3, ≥70 → 2, ≥50 → 1).</summary>
    public int Bintang => SkorLevel >= 90 ? 3 : SkorLevel >= 70 ? 2 : SkorLevel >= 50 ? 1 : 0;

    public string PesanSemangat => Bintang switch
    {
        3 => "Sempurna! Kamu menguasai materi ini.",
        2 => $"Hebat! Pelajari {JumlahSalah} soal yang salah untuk meraih 3 bintang.",
        1 => $"Bagus! Pelajari {JumlahSalah} soal yang salah untuk meraih lebih banyak bintang.",
        _ => "Jangan menyerah! Tonton ulang videonya lalu coba lagi.",
    };

    public override string ToString() => $"Skor {Skor} dari 100 ({JumlahBenar}/{JumlahSoal})";
}
