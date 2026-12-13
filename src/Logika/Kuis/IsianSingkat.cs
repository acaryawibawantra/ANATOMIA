namespace Logika.Kuis;

/// <summary>Soal isian singkat; jawaban benar bila sama dengan kunci setelah spasi dipangkas (abaikan besar-kecil huruf).</summary>
public class IsianSingkat : Pertanyaan
{
    private readonly string _jawabanBenar;

    public IsianSingkat(
        string teks,
        string jawabanBenar
    ) : base(teks)
    {
        _jawabanBenar = jawabanBenar;
    }

    public override bool PeriksaJawaban(string jawaban)
    {
        return string.Equals(
            jawaban?.Trim(),
            _jawabanBenar.Trim(),
            StringComparison.OrdinalIgnoreCase
        );
    }

    public override string DapatkanJawabanBenar()
    {
        return _jawabanBenar;
    }

    public override string ToString()
    {
        return $"Isian Singkat: {Teks}";
    }
}