namespace Logika.Services;

/// <summary>Menyimpan dan memuat progres (skor, level) lewat IPenyimpanan.</summary>
public class ManagerProgres
{
    private const string KunciSkor = "progres.skor";
    private const string KunciLevel = "progres.level";
    private const string KunciVideo = "progres.video";
    private const string KunciFinalBenar = "progres.finalbenar";
    private const string KunciFinalTotal = "progres.finaltotal";
    private const string KunciMiniBenar = "progres.minibenar";
    private const string KunciMiniTotal = "progres.minitotal";

    private readonly IPenyimpanan _penyimpanan;

    public ManagerProgres(IPenyimpanan penyimpanan)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
    }

    public void SimpanSkor(int skor)
    {
        if (skor < 0)
            throw new ArgumentOutOfRangeException(nameof(skor), "Skor tidak boleh negatif.");

        _penyimpanan.Simpan(KunciSkor, skor.ToString());
    }

    public int MuatSkor()
    {
        return int.TryParse(_penyimpanan.Muat(KunciSkor), out var skor) ? skor : 0;
    }

    public void SimpanLevel(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        _penyimpanan.Simpan(KunciLevel, level.ToString());
    }

    public int MuatLevel()
    {
        return int.TryParse(_penyimpanan.Muat(KunciLevel), out var level) ? level : 1;
    }

    /// <summary>Menandai bahwa video animasi level ini sudah selesai ditonton.</summary>
    public void SimpanVideoSelesai(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        _penyimpanan.Simpan($"{KunciVideo}.{level}", "1");
    }

    /// <summary>Apakah video animasi level ini sudah selesai ditonton. Kuis final terkunci bila belum.</summary>
    public bool VideoSelesai(int level)
    {
        return _penyimpanan.Muat($"{KunciVideo}.{level}") == "1";
    }

    /// <summary>Menyimpan hasil kuis final (jawaban benar dari total) sebuah level.</summary>
    public void SimpanKuisFinal(int level, int benar, int total)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        if (benar < 0 || total < 0)
            throw new ArgumentOutOfRangeException(nameof(benar), "Jumlah benar/total tidak boleh negatif.");

        _penyimpanan.Simpan($"{KunciFinalBenar}.{level}", benar.ToString());
        _penyimpanan.Simpan($"{KunciFinalTotal}.{level}", total.ToString());
    }

    /// <summary>Hasil kuis final sebuah level. Bila belum pernah dikerjakan, mengembalikan (0, 0).</summary>
    public (int Benar, int Total) MuatKuisFinal(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        int benar = int.TryParse(_penyimpanan.Muat($"{KunciFinalBenar}.{level}"), out var b) ? b : 0;
        int total = int.TryParse(_penyimpanan.Muat($"{KunciFinalTotal}.{level}"), out var t) ? t : 0;
        return (benar, total);
    }

    /// <summary>Apakah kuis final level ini sudah pernah dikerjakan.</summary>
    public bool KuisFinalSelesai(int level) => MuatKuisFinal(level).Total > 0;

    /// <summary>
    /// Skor terintegrasi sebuah level (0–100): tiap soal dinilai setara, baik kuis mini
    /// maupun kuis final. Mengembalikan -1 bila kuis final level ini belum dikerjakan.
    /// </summary>
    public int HitungSkorLevel(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        var (finalBenar, finalTotal) = MuatKuisFinal(level);
        if (finalTotal <= 0)
            return -1;

        var (miniBenar, miniTotal) = MuatKuisMini(level);
        int total = finalTotal + miniTotal;
        int benar = finalBenar + miniBenar;
        return total <= 0 ? 0 : (int)Math.Round(100.0 * benar / total);
    }

    /// <summary>Menyimpan hasil kuis mini (jawaban benar dari total) sebuah level.</summary>
    public void SimpanKuisMini(int level, int benar, int total)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        if (benar < 0 || total < 0)
            throw new ArgumentOutOfRangeException(nameof(benar), "Jumlah benar/total tidak boleh negatif.");

        _penyimpanan.Simpan($"{KunciMiniBenar}.{level}", benar.ToString());
        _penyimpanan.Simpan($"{KunciMiniTotal}.{level}", total.ToString());
    }

    /// <summary>Hasil kuis mini sebuah level. Bila belum pernah, mengembalikan (0, 0).</summary>
    public (int Benar, int Total) MuatKuisMini(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        int benar = int.TryParse(_penyimpanan.Muat($"{KunciMiniBenar}.{level}"), out var b) ? b : 0;
        int total = int.TryParse(_penyimpanan.Muat($"{KunciMiniTotal}.{level}"), out var t) ? t : 0;
        return (benar, total);
    }

    /// <summary>
    /// Menghapus progres sebuah level (video, kuis mini, kuis final) supaya bisa diulang dari awal.
    /// </summary>
    public void ResetLevel(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        _penyimpanan.Simpan($"{KunciVideo}.{level}", "0");
        _penyimpanan.Simpan($"{KunciFinalBenar}.{level}", "0");
        _penyimpanan.Simpan($"{KunciFinalTotal}.{level}", "0");
        _penyimpanan.Simpan($"{KunciMiniBenar}.{level}", "0");
        _penyimpanan.Simpan($"{KunciMiniTotal}.{level}", "0");
    }
}