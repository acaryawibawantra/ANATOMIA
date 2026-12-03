namespace Logika.Services;

/// <summary>Menyimpan dan memuat progres (skor, level) lewat IPenyimpanan.</summary>
public class ManagerProgres
{
    private const string KunciSkor = "progres.skor";
    private const string KunciLevel = "progres.level";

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
}