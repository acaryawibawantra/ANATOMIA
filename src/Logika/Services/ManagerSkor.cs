using Logika.Events;

namespace Logika.Services;

/// <summary>
/// K4 (DI) &amp; K6 (Event) — Mengelola skor pengguna dan memicu event saat skor berubah.
/// Skor disimpan lewat <see cref="IPenyimpanan"/> (dependency injection), sehingga
/// cara penyimpanan bisa diganti tanpa mengubah kelas ini.
/// </summary>
public class ManagerSkor
{
    private const string KunciSkor = "skor.total";

    private readonly IPenyimpanan _penyimpanan;
    private int _skor;

    public ManagerSkor(IPenyimpanan penyimpanan)
    {
        _penyimpanan = penyimpanan ?? throw new ArgumentNullException(nameof(penyimpanan));
        _skor = int.TryParse(_penyimpanan.Muat(KunciSkor), out var tersimpan) ? tersimpan : 0;
    }

    /// <summary>Dipicu setiap kali skor berubah (bertambah atau direset).</summary>
    public event EventHandler<SkorBerubahEventArgs>? SkorBerubah;

    /// <summary>Total skor pengguna saat ini.</summary>
    public int Skor => _skor;

    /// <summary>Menambah skor sebanyak <paramref name="poin"/> lalu menyimpannya.</summary>
    public void TambahSkor(int poin)
    {
        if (poin <= 0)
            throw new ArgumentOutOfRangeException(nameof(poin), "Poin tambahan harus lebih dari 0.");

        int lama = _skor;
        _skor += poin;
        _penyimpanan.Simpan(KunciSkor, _skor.ToString());
        SkorBerubah?.Invoke(this, new SkorBerubahEventArgs(lama, _skor));
    }

    /// <summary>Mengembalikan skor ke 0 dan menyimpannya.</summary>
    public void Reset()
    {
        int lama = _skor;
        _skor = 0;
        _penyimpanan.Simpan(KunciSkor, "0");

        if (lama != 0)
            SkorBerubah?.Invoke(this, new SkorBerubahEventArgs(lama, _skor));
    }
}
