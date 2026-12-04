namespace Logika.Exceptions;

/// <summary>
/// K5 — Exception saat berkas data (mis. progres/konten) rusak atau tidak bisa dibaca.
/// </summary>
public class BerkasRusakException : Exception
{
    /// <summary>Membuat exception dengan pesan bawaan.</summary>
    public BerkasRusakException()
        : base("Berkas data rusak atau tidak dapat dibaca.")
    {
    }

    /// <summary>Membuat exception dengan pesan khusus.</summary>
    public BerkasRusakException(string pesan)
        : base(pesan)
    {
    }

    /// <summary>Membuat exception sekaligus menyimpan jalur berkas yang bermasalah.</summary>
    public BerkasRusakException(string pesan, string? jalurBerkas)
        : base(pesan)
    {
        JalurBerkas = jalurBerkas;
    }

    /// <summary>Membuat exception dengan penyebab (inner exception).</summary>
    public BerkasRusakException(string pesan, Exception penyebab)
        : base(pesan, penyebab)
    {
    }

    /// <summary>Jalur berkas yang rusak, bila diketahui.</summary>
    public string? JalurBerkas { get; }
}
