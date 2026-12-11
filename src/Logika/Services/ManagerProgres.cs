using System.Globalization;

namespace Logika.Services;

/// <summary>Menyimpan dan memuat progres (skor, level) lewat IPenyimpanan.</summary>
public class ManagerProgres
{
    private const string KunciSkor = "progres.skor";
    private const string KunciLevel = "progres.level";
    private const string KunciVideo = "progres.video";
    private const string KunciKuisFinal = "progres.kuisfinal";
    private const string KunciMiniBenar = "progres.minibenar";
    private const string KunciMiniTotal = "progres.minitotal";
    private const string KunciPosisi = "progres.posisi";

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

    /// <summary>Menyimpan posisi waktu pemutaran video terakhir (detik) level ini.</summary>
    public void SimpanPosisiVideo(int level, double detik)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        _penyimpanan.Simpan(
            $"{KunciPosisi}.{level}",
            Math.Max(0, detik).ToString(CultureInfo.InvariantCulture));
    }

    /// <summary>Posisi waktu pemutaran video terakhir (detik) level ini, atau 0 bila belum ada.</summary>
    public double MuatPosisiVideo(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        return double.TryParse(
            _penyimpanan.Muat($"{KunciPosisi}.{level}"),
            NumberStyles.Float, CultureInfo.InvariantCulture, out var detik)
            ? detik
            : 0;
    }

    /// <summary>Menyimpan skor kuis final sebuah level.</summary>
    public void SimpanSkorKuisFinal(int level, int skor)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        if (skor < 0)
            throw new ArgumentOutOfRangeException(nameof(skor), "Skor tidak boleh negatif.");

        _penyimpanan.Simpan($"{KunciKuisFinal}.{level}", skor.ToString());
    }

    /// <summary>Skor kuis final sebuah level, atau -1 bila kuis final belum pernah dikerjakan.</summary>
    public int MuatSkorKuisFinal(int level)
    {
        if (level < 1)
            throw new ArgumentOutOfRangeException(nameof(level), "Level minimal 1.");

        return int.TryParse(_penyimpanan.Muat($"{KunciKuisFinal}.{level}"), out var skor) ? skor : -1;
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
        _penyimpanan.Simpan($"{KunciKuisFinal}.{level}", "-1");
        _penyimpanan.Simpan($"{KunciMiniBenar}.{level}", "0");
        _penyimpanan.Simpan($"{KunciMiniTotal}.{level}", "0");
    }
}