namespace Logika.Penilaian;

/// <summary>Kontrak cara menghitung skor satu jawaban (pola Strategy).</summary>
public interface IStrategiPenilaian
{
    /// <param name="benar">Apakah jawaban pengguna benar.</param>
    /// <param name="bobot">Tingkat kesulitan soal (1 sampai 3).</param>
    int HitungSkor(bool benar, int bobot);
}