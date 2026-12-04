namespace Logika.Penilaian;

/// <summary>Benar dapat 10, salah dapat 0, tanpa memandang bobot.</summary>
public class PenilaianBiasa : IStrategiPenilaian
{
    private const int SkorBenar = 10;

    public int HitungSkor(bool benar, int bobot)
    {
        if (bobot < 1 || bobot > 3)
            throw new ArgumentOutOfRangeException(nameof(bobot), "Bobot harus 1 sampai 3.");

        return benar ? SkorBenar : 0;
    }
}