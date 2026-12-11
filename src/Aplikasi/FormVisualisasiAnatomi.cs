using System.Drawing.Drawing2D;
using Aplikasi.Konten;
using Aplikasi.Services;
using Aplikasi.Tampilan;
using Logika.Models;

namespace Aplikasi;

/// <summary>
/// Layar 2 — Halaman Materi 3D (Figma 8:227).
/// Viewer ilustrasi organ lengkap dengan hotspot bernomor di kiri, serta panel kanan
/// berisi "Info bagian" (bagian yang dipilih) dan "Alur kuis" (langkah + tombol CTA).
/// </summary>
public class FormVisualisasiAnatomi : FormLayar
{
    private const int HeaderTinggi = 80;
    private const int ViewerX = 32;
    private const int ViewerY = 104;
    private const int ViewerLebar = 858;
    private const int ViewerTinggi = 640;
    private const int PanelX = 914;
    private const int PanelLebar = 420;

    private readonly KonteksAplikasi _konteks;
    private readonly LevelKonten _level;
    private readonly JenisSistem _jenis;
    private readonly Color _warnaLatar;
    private readonly IReadOnlyList<Organ> _daftarOrgan;

    private readonly KanvasOrgan _kanvas = new();
    private readonly List<Hotspot> _hotspot = new();
    private readonly Chip _petunjuk = new();

    private readonly Label _lblJudulHeader = new();
    private readonly Chip _chipBagian = new();
    private readonly Label _lblNamaBagian = new();
    private readonly Label _lblDeskripsi = new();
    private readonly Label _lblFakta = new();

    private readonly LangkahItem _langkahVideo = new();
    private readonly LangkahItem _langkahKuis = new();
    private readonly Tombol _btnCta = new();
    private readonly Tombol _btnUlangAwal = new();

    private int _terpilih;

    public FormVisualisasiAnatomi(KonteksAplikasi konteks, LevelKonten level)
    {
        _konteks = konteks ?? throw new ArgumentNullException(nameof(konteks));
        _level = level ?? throw new ArgumentNullException(nameof(level));
        _jenis = Ilustrasi.DariNama(level.Sistem.Nama);
        _warnaLatar = Ilustrasi.Latar(_jenis);
        _daftarOrgan = level.Sistem.DaftarOrgan;

        Text = $"ANATOMIA — {_level.Judul}";

        BangunHeader();
        BangunViewer();
        BangunPanelInfo();
        BangunPanelAlur();

        PilihBagian(0);
        PerbaruiAlur();
    }

    // ---------------------------------------------------------------- Header

    private void BangunHeader()
    {
        var header = BuatHeader(HeaderTinggi);

        var btnMenu = TombolBaru("Menu", GayaTombol.Terang, JenisIkon.Beranda, 32, 16, 118, 48, Tema.Header);
        btnMenu.Click += (_, _) => Close();

        var titik = TitikHeader(170, 33, Ilustrasi.WarnaAksen(_jenis));

        _lblJudulHeader.Text = _level.JudulSingkat;
        _lblJudulHeader.Font = Tema.Judul(24);
        _lblJudulHeader.ForeColor = Color.White;
        _lblJudulHeader.BackColor = Color.Transparent;
        _lblJudulHeader.Location = new Point(194, 0);
        _lblJudulHeader.Size = new Size(760, HeaderTinggi);
        _lblJudulHeader.TextAlign = ContentAlignment.MiddleLeft;

        var btnPetunjuk = TombolBaru("Petunjuk", GayaTombol.Terang, JenisIkon.Bantuan, 1204, 16, 130, 48, Tema.Header);
        btnPetunjuk.Click += (_, _) => TampilkanBantuan("Petunjuk halaman materi",
            "Klik daftar bernomor di sebelah kiri untuk memilih organ.\n" +
            "Seret organ untuk memutarnya. Klik bagiannya untuk menyorot dan membaca keterangannya; klik lagi untuk batal.\n" +
            "Gunakan tombol + / − untuk memperbesar tampilan, dan tombol ↺ untuk mengembalikannya.\n" +
            "Setelah paham, tekan tombol di panel kanan untuk menonton video dan kuis mini.");

        header.Controls.Add(btnMenu);
        header.Controls.Add(titik);
        header.Controls.Add(_lblJudulHeader);
        header.Controls.Add(btnPetunjuk);
        Controls.Add(header);
    }

    // ---------------------------------------------------------------- Viewer

    private void BangunViewer()
    {
        _kanvas.Location = new Point(ViewerX, ViewerY);
        _kanvas.Size = new Size(ViewerLebar, ViewerTinggi);
        _kanvas.Jenis = _jenis;
        _kanvas.WarnaIsi = _warnaLatar;
        _kanvas.WarnaSekitar = Tema.LatarHalaman;
        _kanvas.WarnaPenanda = Tema.Aksen;
        _kanvas.Mode3D = true;
        _kanvas.PenandaDiklik += TampilkanPenanda;

        // Kontrol tampilan (perbesar, perkecil, kembalikan) — 52 × 148.
        var btnPlus = new KotakIkon
        {
            Location = new Point(790, 16),
            Size = new Size(52, 44),
            WarnaIsi = Color.White,
            WarnaGaris = Tema.NetralGaris,
            WarnaKonten = Tema.TeksUtama,
            IkonJenis = JenisIkon.Plus,
            Radius = Tema.RadiusKecil,
            WarnaSekitar = _warnaLatar,
        };
        btnPlus.Click += (_, _) => _kanvas.Zoom += 0.2f;

        var btnMinus = new KotakIkon
        {
            Location = new Point(790, 68),
            Size = new Size(52, 44),
            WarnaIsi = Color.White,
            WarnaGaris = Tema.NetralGaris,
            WarnaKonten = Tema.TeksUtama,
            IkonJenis = JenisIkon.Minus,
            Radius = Tema.RadiusKecil,
            WarnaSekitar = _warnaLatar,
        };
        btnMinus.Click += (_, _) => _kanvas.Zoom -= 0.2f;

        var btnReset = new KotakIkon
        {
            Location = new Point(790, 120),
            Size = new Size(52, 44),
            WarnaIsi = Color.White,
            WarnaGaris = Tema.NetralGaris,
            WarnaKonten = Tema.TeksUtama,
            IkonJenis = JenisIkon.Ulang,
            Radius = Tema.RadiusKecil,
            WarnaSekitar = _warnaLatar,
        };
        btnReset.Click += (_, _) => _kanvas.ResetTampilan();

        _kanvas.Controls.Add(btnPlus);
        _kanvas.Controls.Add(btnMinus);
        _kanvas.Controls.Add(btnReset);

        // Hotspot bernomor untuk tiap bagian organ.
        for (int i = 0; i < _daftarOrgan.Count; i++)
        {
            int indeks = i;
            var hotspot = new Hotspot
            {
                Location = new Point(24, 110 + i * 52),
                Size = new Size(300, 40),
                No = (i + 1).ToString(),
                Text = _daftarOrgan[i].Nama,
                WarnaSekitar = _warnaLatar,
            };
            hotspot.Click += (_, _) => PilihBagian(indeks);

            _hotspot.Add(hotspot);
            _kanvas.Controls.Add(hotspot);
        }

        // Petunjuk interaksi di bagian bawah viewer.
        _petunjuk.Text = "Seret untuk memutar; klik bagian untuk menyorotnya.";
        _petunjuk.Location = new Point(24, ViewerTinggi - 56);
        _petunjuk.Size = new Size(430, 36);
        _petunjuk.WarnaIsi = Color.White;
        _petunjuk.WarnaTeks = Tema.TeksSekunder;
        _petunjuk.WarnaSekitar = _warnaLatar;
        _kanvas.Controls.Add(_petunjuk);

        Controls.Add(_kanvas);
    }

    private void PilihBagian(int indeks)
    {
        if (indeks < 0 || indeks >= _daftarOrgan.Count)
            return;

        _terpilih = indeks;

        for (int i = 0; i < _hotspot.Count; i++)
            _hotspot[i].Aktif = i == indeks;

        var organ = _daftarOrgan[indeks];
        _kanvas.GambarPath = organ.GambarPath;
        _kanvas.Model = GudangModel.Ambil(organ.Nama);
        _kanvas.Invalidate();
        _lblJudulHeader.Text = $"{_level.JudulSingkat} · {organ.Nama}";
        _chipBagian.Text = $"BAGIAN {indeks + 1} · DIPILIH";
        _lblNamaBagian.Text = organ.Nama;
        _lblDeskripsi.Text = organ.JelaskanProsesUtama();
        _lblFakta.Text = $"Letak: {organ.Letak}. Fungsi: {organ.Fungsi}.";
    }

    // ---------------------------------------------------------------- Panel info

    private void BangunPanelInfo()
    {
        var kartu = new Kartu
        {
            Location = new Point(PanelX, ViewerY),
            Size = new Size(PanelLebar, 257),
            WarnaIsi = Color.White,
            WarnaSekitar = Tema.LatarHalaman,
        };

        _chipBagian.Location = new Point(20, 18);
        _chipBagian.Size = new Size(210, 28);
        _chipBagian.WarnaIsi = Tema.ChipDipilih;
        _chipBagian.WarnaTeks = Tema.Aksen;
        _chipBagian.WarnaSekitar = Color.White;

        _lblNamaBagian.Font = Tema.Judul(30);
        _lblNamaBagian.ForeColor = Tema.TeksUtama;
        _lblNamaBagian.BackColor = Color.White;
        _lblNamaBagian.Location = new Point(20, 52);
        _lblNamaBagian.Size = new Size(380, 42);
        _lblNamaBagian.TextAlign = ContentAlignment.MiddleLeft;
        _lblNamaBagian.AutoEllipsis = true;

        _lblDeskripsi.Font = Tema.Isi(16);
        _lblDeskripsi.ForeColor = Tema.TeksSekunder;
        _lblDeskripsi.BackColor = Color.White;
        _lblDeskripsi.Location = new Point(20, 100);
        _lblDeskripsi.Size = new Size(380, 76);

        var kotakFakta = new Kartu
        {
            Location = new Point(20, 188),
            Size = new Size(380, 50),
            WarnaIsi = Tema.LatarPenjelasan,
            WarnaGaris = null,
            Radius = Tema.RadiusKecil,
            WarnaSekitar = Color.White,
        };

        _lblFakta.Font = Tema.Isi(14);
        _lblFakta.ForeColor = Tema.TeksUtama;
        _lblFakta.BackColor = Tema.LatarPenjelasan;
        _lblFakta.Location = new Point(14, 4);
        _lblFakta.Size = new Size(352, 42);
        kotakFakta.Controls.Add(_lblFakta);

        kartu.Controls.Add(_chipBagian);
        kartu.Controls.Add(_lblNamaBagian);
        kartu.Controls.Add(_lblDeskripsi);
        kartu.Controls.Add(kotakFakta);
        Controls.Add(kartu);
    }

    // ---------------------------------------------------------------- Panel alur

    private void BangunPanelAlur()
    {
        var kartu = new Kartu
        {
            Location = new Point(PanelX, ViewerY + 257 + 16),
            Size = new Size(PanelLebar, 367),
            WarnaIsi = Color.White,
            WarnaSekitar = Tema.LatarHalaman,
        };

        var judul = new Label
        {
            Text = "Uji pemahamanmu",
            Font = Tema.Judul(24),
            ForeColor = Tema.TeksUtama,
            BackColor = Color.White,
            Location = new Point(20, 18),
            Size = new Size(380, 34),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        _langkahVideo.Location = new Point(20, 64);
        _langkahVideo.Size = new Size(380, 75);
        _langkahVideo.Judul = "Tonton video + kuis mini";
        _langkahVideo.Keterangan = "Video berhenti dan menanyaimu di beberapa bagian.";
        _langkahVideo.WarnaSekitar = Color.White;

        _langkahKuis.Location = new Point(20, 147);
        _langkahKuis.Size = new Size(380, 75);
        _langkahKuis.Judul = "Kerjakan kuis final";
        _langkahKuis.Keterangan = "10 soal campuran untuk mengukur pemahamanmu.";
        _langkahKuis.WarnaSekitar = Color.White;

        _btnCta.Location = new Point(20, 250);
        _btnCta.Size = new Size(380, 48);
        _btnCta.WarnaSekitar = Color.White;
        _btnCta.Click += (_, _) => BukaAlur();

        _btnUlangAwal.Location = new Point(20, 306);
        _btnUlangAwal.Size = new Size(380, 48);
        _btnUlangAwal.Text = "Ulangi dari awal";
        _btnUlangAwal.Gaya = GayaTombol.Sekunder;
        _btnUlangAwal.IkonJenis = JenisIkon.Ulang;
        _btnUlangAwal.WarnaSekitar = Color.White;
        _btnUlangAwal.Visible = false;
        _btnUlangAwal.Click += (_, _) => UlangiDariAwal();

        kartu.Controls.Add(judul);
        kartu.Controls.Add(_langkahVideo);
        kartu.Controls.Add(_langkahKuis);
        kartu.Controls.Add(_btnCta);
        kartu.Controls.Add(_btnUlangAwal);
        Controls.Add(kartu);
    }

    private void PerbaruiAlur()
    {
        bool videoSelesai = _konteks.Progres.VideoSelesai(_level.NomorLevel);
        int skorLevel = _konteks.Progres.HitungSkorLevel(_level.NomorLevel);

        _btnUlangAwal.Visible = skorLevel >= 0;

        if (!videoSelesai)
        {
            _langkahVideo.Keadaan = KeadaanLangkah.Sekarang;
            _langkahKuis.Keadaan = KeadaanLangkah.Terkunci;
            _btnCta.Text = "Tonton video & kuis mini";
            _btnCta.Gaya = GayaTombol.Primer;
            _btnCta.IkonJenis = JenisIkon.Play;
        }
        else if (skorLevel < 0)
        {
            _langkahVideo.Keadaan = KeadaanLangkah.Selesai;
            _langkahKuis.Keadaan = KeadaanLangkah.Sekarang;
            _btnCta.Text = "Kerjakan kuis final";
            _btnCta.Gaya = GayaTombol.Primer;
            _btnCta.IkonJenis = JenisIkon.PanahKanan;
        }
        else
        {
            _langkahVideo.Keadaan = KeadaanLangkah.Selesai;
            _langkahKuis.Keadaan = KeadaanLangkah.Selesai;
            _btnCta.Text = $"Ulangi kuis final · skor level {skorLevel}";
            _btnCta.Gaya = GayaTombol.Sekunder;
            _btnCta.IkonJenis = JenisIkon.Ulang;
        }

        _btnCta.Invalidate();
    }

    /// <summary>Mereset progres level ini lalu memulai lagi dari video + kuis mini.</summary>
    private void UlangiDariAwal()
    {
        var konfirmasi = MessageBox.Show(
            this,
            "Ulangi dari awal? Progres video dan kuis level ini akan direset, lalu kamu menonton video lagi dari awal.",
            "Ulangi dari awal",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (konfirmasi != DialogResult.Yes)
            return;

        _konteks.Progres.ResetLevel(_level.NomorLevel);
        PerbaruiAlur();

        using var video = new FormAnimasi(_konteks, _level);
        video.ShowDialog(this);

        PerbaruiAlur();
    }

    private void BukaAlur()
    {
        if (!_konteks.Progres.VideoSelesai(_level.NomorLevel))
        {
            using var video = new FormAnimasi(_konteks, _level);
            video.ShowDialog(this);
        }
        else
        {
            using var kuis = new FormKuisFinal(_konteks, _level);
            kuis.ShowDialog(this);
        }

        PerbaruiAlur();
    }

    /// <summary>Menampilkan keterangan bagian organ yang diklik pada model 3D.</summary>
    private void TampilkanPenanda(object? pengirim, PenandaDiklikEventArgs e)
    {
        _chipBagian.Text = "BAGIAN · DIPILIH";
        _lblNamaBagian.Text = e.Nama;
        _lblDeskripsi.Text = e.Keterangan;
        _lblFakta.Text = "Klik bagian yang sama untuk batal menyorot, atau pilih organ lain di kiri.";
    }
}
