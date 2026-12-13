namespace Logika.Kuis;

/// <summary>Soal benar/salah; jawaban diurai sebagai nilai boolean lalu dibandingkan dengan kunci.</summary>
public class BenarSalah : Pertanyaan
{
    private readonly bool _jawabanBenar;

    public BenarSalah(
        string teks,
        bool jawabanBenar
    ) : base(teks)
    {
        _jawabanBenar = jawabanBenar;
    }

    public override bool PeriksaJawaban(string jawaban)
    {
        return bool.TryParse(jawaban, out bool hasil)
            && hasil == _jawabanBenar;
    }

    public override string DapatkanJawabanBenar()
    {
        return _jawabanBenar ? "Benar" : "Salah";
    }

    public override string ToString()
    {
        return $"Benar/Salah: {Teks}";
    }
}