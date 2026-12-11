using System.Drawing.Drawing2D;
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
    private readonly RingkasanProgres _ringkasan = new();

    public FormUtama(KonteksAplikasi konteks)
    {
        _konteks = konteks ?? throw new ArgumentNullException(nameof(konteks));

        Text = "ANATOMIA — Belajar Anatomi Tubuh Manusia";

        BangunHeader();
        BangunKonten();
        BangunRingkasan();
        BangunFooter();
        PerbaruiKartu();
        PerbaruiRingkasan();

        _konteks.Skor.SkorBerubah += SaatSkorBerubah;
    }

    private void BangunHeader()
    {
        var header = BuatHeader(HeaderTinggi);

        header.Controls.Add(Teks("ANATOMIA", Tema.Judul(30), Color.White, 56, 16, 340, 38));
        header.Controls.Add(Teks("Jelajahi tubuh manusia lewat animasi", Tema.Isi(16),
            Tema.TealLembut, 56, 54, 340, 18));

        var btnBantuan = TombolBaru("Cara Memakai", GayaTombol.Terang, JenisIkon.Bantuan, 984, 20, 189, 48, Tema.Header);
        btnBantuan.Click += (_, _) => TampilkanBantuan("Cara Memakai",
            "1. Pilih satu sistem organ di menu utama.\n" +
            "2. Pelajari bagian-bagiannya di halaman materi 3D.\n" +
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
        Controls.Add(Teks("Pelajari organnya lewat tampilan 3D, tonton videonya, lalu uji dirimu di kuis final.",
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

    /// <summary>Kartu ringkasan progres total di bawah daftar kartu organ.</summary>
    private void BangunRingkasan()
    {
        _ringkasan.Location = new Point(56, 612);
        _ringkasan.Size = new Size(Lebar - 112, 84);
        _ringkasan.WarnaSekitar = Tema.LatarHalaman;
        Controls.Add(_ringkasan);
    }

    private void PerbaruiRingkasan()
    {
        int total = _konteks.Katalog.Count;
        int selesai = 0;
        int skorTotal = 0;

        foreach (var level in _konteks.Katalog)
        {
            int skorLevel = _konteks.Progres.HitungSkorLevel(level.NomorLevel);
            if (skorLevel >= 0)
            {
                selesai++;
                skorTotal += skorLevel;
            }
        }

        _ringkasan.LevelTotal = total;
        _ringkasan.LevelSelesai = selesai;
        _ringkasan.SkorTotal = skorTotal;
        _ringkasan.SkorMaks = total * 100;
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
            int skorLevel = _konteks.Progres.HitungSkorLevel(level.NomorLevel);

            if (skorLevel >= 0)
            {
                kartu.ChipTeks = "SELESAI";
                kartu.TeksProgres = $"Video ✓ · Skor {skorLevel}/100";
                kartu.Rasio = 1;
                kartu.BintangTerisi = Bintang(skorLevel);
                kartu.TeksCta = "Buka materi";
            }
            else if (videoSelesai)
            {
                kartu.ChipTeks = "SEDANG";
                kartu.TeksProgres = "Video ✓ · Kuis final belum";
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
        PerbaruiRingkasan();
    }

    private void SaatSkorBerubah(object? pengirim, SkorBerubahEventArgs e)
    {
        PerbaruiKartu();
        PerbaruiRingkasan();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _konteks.Skor.SkorBerubah -= SaatSkorBerubah;

        base.Dispose(disposing);
    }

    /// <summary>Kartu ringkasan progres total (skor + jumlah level selesai) dengan progress bar.</summary>
    private sealed class RingkasanProgres : KontrolDasar
    {
        private int _skorTotal;
        private int _skorMaks = 100;
        private int _levelSelesai;
        private int _levelTotal = 1;

        public int SkorTotal
        {
            get => _skorTotal;
            set { _skorTotal = value; Invalidate(); }
        }

        public int SkorMaks
        {
            get => _skorMaks;
            set { _skorMaks = Math.Max(1, value); Invalidate(); }
        }

        public int LevelSelesai
        {
            get => _levelSelesai;
            set { _levelSelesai = value; Invalidate(); }
        }

        public int LevelTotal
        {
            get => _levelTotal;
            set { _levelTotal = Math.Max(1, value); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(WarnaSekitar);

            var kartu = new Rectangle(1, 1, Math.Max(1, Width - 2), Math.Max(1, Height - 2));
            Tema.GambarBulat(g, kartu, Tema.RadiusKartu, Color.White, Tema.NetralGaris, 1.5f);

            // Kiri: judul + progress bar.
            TextRenderer.DrawText(g, "Progres belajar", Tema.JudulTebal(22),
                new Rectangle(28, 12, 500, 28), Tema.TeksUtama,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            const int xBar = 28;
            const int yBar = 52;
            const int wBar = 700;
            const int hBar = 12;

            Tema.GambarBulat(g, new Rectangle(xBar, yBar, wBar, hBar), hBar / 2, Tema.NetralTerang);

            double rasio = Math.Clamp((double)LevelSelesai / LevelTotal, 0, 1);
            int isiW = (int)(wBar * rasio);
            if (isiW > hBar)
                Tema.GambarBulat(g, new Rectangle(xBar, yBar, isiW, hBar), hBar / 2, Tema.Primer);

            // Kanan: statistik.
            GambarStat(g, "Skor total", $"{SkorTotal}/{SkorMaks}", Width - 386);
            GambarStat(g, "Level selesai", $"{LevelSelesai}/{LevelTotal}", Width - 196);
        }

        private static void GambarStat(Graphics g, string label, string nilai, int x)
        {
            TextRenderer.DrawText(g, label, Tema.Isi(15),
                new Rectangle(x, 14, 170, 20), Tema.TeksSekunder,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            TextRenderer.DrawText(g, nilai, Tema.JudulTebal(30),
                new Rectangle(x, 36, 170, 38), Tema.Primer,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
