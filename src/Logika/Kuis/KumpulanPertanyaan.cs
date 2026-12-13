namespace Logika.Kuis;

/// <summary>Kumpulan soal berurutan dengan pemeriksaan jawaban berdasarkan indeks.</summary>
public class KumpulanPertanyaan
{
    private readonly List<Pertanyaan> _daftar = new();

    public IReadOnlyList<Pertanyaan> Daftar => _daftar;

    public void Tambah(Pertanyaan pertanyaan)
    {
        ArgumentNullException.ThrowIfNull(pertanyaan);

        _daftar.Add(pertanyaan);
    }

    public bool PeriksaJawaban(int indeks, string jawaban)
    {
        return _daftar[indeks].PeriksaJawaban(jawaban);
    }

    public string DapatkanJawabanBenar(int indeks)
    {
        return _daftar[indeks].DapatkanJawabanBenar();
    }

    public string DapatkanInformasiPertanyaan(int indeks)
    {
        return _daftar[indeks].ToString() ?? string.Empty;
    }
}