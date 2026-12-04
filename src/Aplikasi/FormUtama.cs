using Aplikasi.Konten;
using Aplikasi.Tampilan;
using Logika.Events;

namespace Aplikasi;

/// <summary>
/// Layar 1 — Menu Utama (Figma 5:27).
/// Menampilkan satu kartu per sistem organ beserta status progres (chip, bintang, CTA),
/// header brand, dan footer catatan penyimpanan otomatis.
/// </summary>
public class FormUtama : FormLayar
{
    private const int HeaderTinggi = 88;

    private readonly KonteksAplikasi _konteks;
    private readonly List<(LevelKonten Level, KartuOrgan Kartu)> _kartu = new();

    public FormUtama(KonteksAplikasi konteks)
    {
        _konteks = konteks ?? throw new ArgumentNullException(nameof(konteks));

        Text = "ANATOMIA — Belajar Anatomi Tubuh Manusia";

        BangunHeader();
        BangunKonten();
        BangunFooter();
        PerbaruiKartu();

        _konteks.Skor.SkorBerubah += SaatSkorBerubah;
    }

    private void BangunHeader()
    {
        var header = BuatHeader(HeaderTinggi);

        var logo = new KotakIkon
        {
            Location = new Point(56, 20),
            Size = new Size(48, 48),
            WarnaIsi = Tema.Aksen,
            Radius = Tema.RadiusTombol,
            Huruf = "A",
            FontHuruf = Tema.Judul(30),
            WarnaSekitar = Tema.Header,
        };

        header.Controls.Add(logo);
        header.Controls.Add(Teks("ANATOMIA", Tema.Judul(30), Color.White, 120, 16, 269, 38));
        header.Controls.Add(Teks("Jelajahi tubuh manusia lewat animasi", Tema.Isi(16),
            Tema.TealLembut, 120, 54, 320, 18));

        var btnBantuan = TombolBaru("Cara Memakai", GayaTombol.Terang, JenisIkon.Bantuan, 984, 20, 189, 48, Tema.Header);
        btnBantuan.Click += (_, _) => TampilkanBantuan("Cara Memakai",
            "1. Pilih satu sistem organ di menu utama.\n" +
            "2. Pelajari bagian-bagiannya di halaman materi (3D/2D).\n" +
            "3. Tonton video; kuis mini akan muncul di tengah video.\n" +
            "4. Kerjakan kuis final setelah video selesai.\n" +
            "5. Lihat hasil dan penjelasan di layar Hasil.");

        var btnKeluar = TombolBaru("Keluar", GayaTombol.Terang, JenisIkon.Keluar, 1185, 20, 125, 48, Tema.Header);
        btnKeluar.Click += (_, _) => Close();

        header.Controls.Add(btnBantuan);
        header.Controls.Add(btnKeluar);
        Controls.Add(header);
    }

    private void BangunKonten()
    {
        Controls.Add(Teks("Pilih sistem organ yang ingin kamu pelajari", Tema.JudulTebal(40),
            Tema.TeksUtama, 56, 128, 900, 48));
        Controls.Add(Teks("Pelajari organnya lewat tampilan 3D/2D, tonton videonya, lalu uji dirimu di kuis final.",
            Tema.Isi(19), Tema.TeksSekunder, 56, 180, 900, 27));

        int x = 56;
        foreach (var level in _konteks.Katalog)
        {
            var kartu = new KartuOrgan
            {
                Location = new Point(x, 231),
                Judul = level.JudulSingkat,
                NomorLevel = level.NomorLevel,
                Jenis = Ilustrasi.DariNama(level.Sistem.Nama),
            };

            var levelTertutup = level;
            kartu.Click += (_, _) => BukaLevel(levelTertutup);

            _kartu.Add((level, kartu));
            Controls.Add(kartu);
            x += 402 + 24;
        }
    }

    private void BangunFooter()
    {
        var footer = new Panel
        {
            Location = new Point(0, 712),
            Size = new Size(Lebar, 56),
            BackColor = Tema.NetralTerang,
        };

        var ikon = new KotakIkon
        {
            Location = new Point(56, 730),
            Size = new Size(20, 20),
            WarnaIsi = Tema.NetralTerang,
            WarnaGaris = null,
            IkonJenis = JenisIkon.Simpan,
            WarnaKonten = Tema.TeksSekunder,
            Radius = 0,
            WarnaSekitar = Tema.NetralTerang,
        };

        footer.Controls.Add(ikon);
        footer.Controls.Add(Teks("Progres tersimpan otomatis di komputer ini. Tidak perlu akun dan tidak perlu internet.",
            Tema.Isi(16), Tema.TeksSekunder, 88, 729, 800, 22));
        Controls.Add(footer);
    }

    private void PerbaruiKartu()
    {
        foreach (var (level, kartu) in _kartu)
        {
            bool videoSelesai = _konteks.Progres.VideoSelesai(level.NomorLevel);
            int skorFinal = _konteks.Progres.MuatSkorKuisFinal(level.NomorLevel);

            if (skorFinal >= 0)
            {
                kartu.ChipTeks = "SELESAI";
                kartu.TeksProgres = $"Video selesai · Kuis {skorFinal}/100";
                kartu.Rasio = 1;
                kartu.BintangTerisi = Bintang(skorFinal);
                kartu.TeksCta = "Buka materi";
            }
            else if (videoSelesai)
            {
                kartu.ChipTeks = "SEDANG";
                kartu.TeksProgres = "Video selesai · Kuis belum";
                kartu.Rasio = 0.5;
                kartu.BintangTerisi = 0;
                kartu.TeksCta = "Lanjutkan";
            }
            else
            {
                kartu.ChipTeks = "BARU";
                kartu.TeksProgres = "Belum dimulai";
                kartu.Rasio = 0;
                kartu.BintangTerisi = 0;
                kartu.TeksCta = "Mulai";
            }

            kartu.Terkunci = false;
            kartu.Invalidate();
        }
    }

    private static int Bintang(int skor) => skor >= 90 ? 3 : skor >= 70 ? 2 : skor >= 50 ? 1 : 0;

    private void BukaLevel(LevelKonten level)
    {
        using var form = new FormVisualisasiAnatomi(_konteks, level);
        form.ShowDialog(this);
        PerbaruiKartu();
    }

    private void SaatSkorBerubah(object? pengirim, SkorBerubahEventArgs e) => PerbaruiKartu();

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _konteks.Skor.SkorBerubah -= SaatSkorBerubah;

        base.Dispose(disposing);
    }
}
