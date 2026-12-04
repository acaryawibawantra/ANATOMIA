namespace Logika.Kuis;

public abstract class Pertanyaan
{
    public string Teks { get; }

    /// <summary>
    /// Penjelasan singkat yang ditampilkan setelah soal dijawab (umpan balik kuis mini
    /// dan rekap jawaban pada layar Hasil). Boleh kosong.
    /// </summary>
    public string Penjelasan { get; init; } = string.Empty;

    protected Pertanyaan(string teks)
    {
        Teks = teks;
    }

    // Polimorfisme 1
    public abstract bool PeriksaJawaban(string jawaban);

    // Polimorfisme 2
    public abstract string DapatkanJawabanBenar();

    // Method konkret
    public override string ToString()
    {
        return Teks;
    }
}