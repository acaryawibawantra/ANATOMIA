namespace Logika.Pertanyaan;

public abstract class Pertanyaan
{
    public string Teks { get; }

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