namespace Logika.Penilaian;

/// <summary>Benar dapat 10 dikali bobot soal, salah dapat 0.</summary>
public class PenilaianBerbobot : IStrategiPenilaian
{
    private const int SkorDasar = 10;

    public int HitungSkor(bool benar, int bobot)
    {
        if (bobot < 1 || bobot > 3)
            throw new ArgumentOutOfRangeException(nameof(bobot), "Bobot harus 1 sampai 3.");

        return benar ? SkorDasar * bobot : 0;
    }
}