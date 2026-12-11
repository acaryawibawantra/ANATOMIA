namespace Logika.Exceptions;

/// <summary>
/// K5 — Exception saat jawaban pengguna tidak valid (mis. kosong).
/// Dilempar mis. oleh <see cref="Logika.Pemutaran.Animasi.JawabCheckpoint"/>.
/// </summary>
public class JawabanTidakValidException : Exception
{
    /// <summary>Membuat exception dengan pesan bawaan.</summary>
    public JawabanTidakValidException()
        : base("Jawaban tidak valid.")
    {
    }

    /// <summary>Membuat exception dengan pesan khusus.</summary>
    public JawabanTidakValidException(string pesan)
        : base(pesan)
    {
    }

    /// <summary>Membuat exception sekaligus menyimpan jawaban yang bermasalah.</summary>
    public JawabanTidakValidException(string pesan, string? jawaban)
        : base(pesan)
    {
        Jawaban = jawaban;
    }

    /// <summary>Membuat exception dengan penyebab (inner exception).</summary>
    public JawabanTidakValidException(string pesan, Exception penyebab)
        : base(pesan, penyebab)
    {
    }

    /// <summary>Membuat exception sekaligus menyimpan jawaban bermasalah dan penyebabnya.</summary>
    public JawabanTidakValidException(string pesan, string? jawaban, Exception penyebab)
        : base(pesan, penyebab)
    {
        Jawaban = jawaban;
    }

    /// <summary>Jawaban yang dianggap tidak valid, bila ada.</summary>
    public string? Jawaban { get; }
}
