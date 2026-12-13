namespace Logika.Kuis;

/// <summary>Soal pilihan ganda; jawaban benar bila sama dengan jawaban tersimpan (abaikan besar-kecil huruf).</summary>
public class PilihanGanda : Pertanyaan
{
    private readonly string _jawabanBenar;

    public IReadOnlyList<string> Pilihan { get; }

    public PilihanGanda(
        string teks,
        IEnumerable<string> pilihan,
        string jawabanBenar
    ) : base(teks)
    {
        Pilihan = pilihan.ToList().AsReadOnly();
        _jawabanBenar = jawabanBenar;
    }

    public override bool PeriksaJawaban(string jawaban)
    {
        return string.Equals(
            jawaban?.Trim(),
            _jawabanBenar,
            StringComparison.OrdinalIgnoreCase
        );
    }

    public override string DapatkanJawabanBenar()
    {
        return _jawabanBenar;
    }

    public override string ToString()
    {
        return $"Pilihan Ganda: {Teks}";
    }
}