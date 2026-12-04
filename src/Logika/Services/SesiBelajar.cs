using Logika.Events;
using Logika.Pemutaran;
using Logika.Penilaian;

namespace Logika.Services;

/// <summary>
/// K5 (lifecycle) &amp; alur belajar — Mengorkestrasi satu sesi belajar dari awal sampai akhir:
/// menjalankan animasi, memunculkan checkpoint, menilai jawaban, menambah skor,
/// lalu menutup sesi dengan rapi (event <see cref="LevelSelesai"/>).
/// Kelas ini mengimplementasikan <see cref="IDisposable"/> agar langganan event dibersihkan
/// saat sesi berakhir.
/// </summary>
public class SesiBelajar : IDisposable
{
    private readonly ManagerSkor _skor;
    private readonly IStrategiPenilaian _strategi;
    private bool _dibuang;

    public SesiBelajar(int nomorLevel, Animasi animasi, ManagerSkor skor, IStrategiPenilaian strategi)
    {
        if (nomorLevel < 1)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel), "Nomor level minimal 1.");

        NomorLevel = nomorLevel;
        Animasi = animasi ?? throw new ArgumentNullException(nameof(animasi));
        _skor = skor ?? throw new ArgumentNullException(nameof(skor));
        _strategi = strategi ?? throw new ArgumentNullException(nameof(strategi));

        Animasi.AnimasiSelesai += SaatAnimasiSelesai;
    }

    /// <summary>Dipicu saat seluruh level selesai dikerjakan.</summary>
    public event EventHandler<LevelSelesaiEventArgs>? LevelSelesai;

    /// <summary>Nomor level sesi ini.</summary>
    public int NomorLevel { get; }

    /// <summary>Animasi yang dipakai pada sesi ini.</summary>
    public Animasi Animasi { get; }

    /// <summary>Manajer skor yang dipakai pada sesi ini.</summary>
    public ManagerSkor Skor => _skor;

    /// <summary>Apakah level sudah selesai.</summary>
    public bool Selesai { get; private set; }

    /// <summary>Memajukan animasi satu langkah.</summary>
    public void Lanjut()
    {
        if (_dibuang)
            throw new ObjectDisposedException(nameof(SesiBelajar));

        Animasi.Lanjut();
    }

    /// <summary>
    /// Menjawab checkpoint yang sedang aktif. Skor dihitung memakai strategi penilaian
    /// yang disuntikkan, lalu ditambahkan ke <see cref="ManagerSkor"/>.
    /// </summary>
    /// <returns>true bila jawaban benar.</returns>
    public bool JawabCheckpoint(string jawaban, int bobot)
    {
        if (_dibuang)
            throw new ObjectDisposedException(nameof(SesiBelajar));

        bool benar = Animasi.JawabCheckpoint(jawaban);
        int poin = _strategi.HitungSkor(benar, bobot);

        if (poin > 0)
            _skor.TambahSkor(poin);

        return benar;
    }

    private void SaatAnimasiSelesai(object? pengirim, EventArgs e)
    {
        Selesai = true;
        LevelSelesai?.Invoke(this, new LevelSelesaiEventArgs(NomorLevel, _skor.Skor));
    }

    /// <summary>Membersihkan langganan event saat sesi tidak lagi dipakai.</summary>
    public void Dispose()
    {
        if (_dibuang)
            return;

        Animasi.AnimasiSelesai -= SaatAnimasiSelesai;
        _dibuang = true;
        GC.SuppressFinalize(this);
    }
}
