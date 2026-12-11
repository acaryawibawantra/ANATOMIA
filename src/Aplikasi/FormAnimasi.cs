using System.Drawing.Drawing2D;
using Aplikasi.Konten;
using Aplikasi.Tampilan;
using Logika.Events;
using Logika.Kuis;
using Logika.Pemutaran;
using Logika.Services;

namespace Aplikasi;

/// <summary>
/// Layar 3 — Video + Kuis Mini (Figma 9:208) dan Umpan Balik Kuis Mini (Figma 9:275).
/// Animasi diputar sebagai "video" frame demi frame. Di tiap checkpoint video berhenti
/// dan memunculkan pop-up kuis mini; setelah dijawab, umpan balik tampil lalu video lanjut.
/// </summary>
public class FormAnimasi : FormLayar
{
    private const int HeaderTinggi = 80;
    private const int BobotCheckpoint = 2;
    private const int PanggungX = 32;
    private const int PanggungY = 104;
    private const int PanggungLebar = 1302;
    private const int PanggungTinggi = 640;
    private const int VideoTinggi = 576;

    private const int PopupLebar = 600;
    private const int PopupPad = 24;
    private const int PopupIsi = PopupLebar - PopupPad * 2;

    private readonly KonteksAplikasi _konteks;
    private readonly LevelKonten _level;
    private readonly JenisSistem _jenis;
    private readonly Color _warnaLatar;
    private readonly SesiBelajar _sesi;
    private readonly System.Windows.Forms.Timer _timer = new();
    private readonly System.Windows.Forms.Timer _tungguVideo = new() { Interval = 6000 };

    private readonly PanggungVideo _panggung = new();
    private readonly Tombol _btnPutar = new();
    private readonly Tombol _btnUlang = new();
    private readonly Tombol _btnSuara = new();
    private readonly Label _lblWaktu = new();
    private readonly GarisWaktu _garisWaktu = new();
    private readonly Chip _chipCounter = new();

    private readonly List<OpsiJawaban> _opsi = new();
    private readonly List<string> _nilaiOpsi = new();
    private readonly HashSet<Checkpoint> _sudahDipicu = new();

    private readonly string? _jalurVideo;
    private PemutarVideo? _pemutar;
    private bool _modeVideo;
    private double _posisiLanjut;
    private bool _tawarkanLanjut;
    private double _posisiTersimpan;

    private Kartu? _popup;
    private Kartu? _panelSelesai;
    private Kartu? _tawaranLanjut;
    private Label? _catatan;
    private TextBox? _kotakIsian;
    private Pertanyaan? _pertanyaanAktif;
    private Checkpoint? _checkpointAktif;
    private int _ySetelahOpsi;
    private int _miniTotal;
    private int _miniBenar;
    private bool _sedangMain;
    private bool _selesai;

    public FormAnimasi(KonteksAplikasi konteks, LevelKonten level)
    {
        _konteks = konteks ?? throw new ArgumentNullException(nameof(konteks));
        _level = level ?? throw new ArgumentNullException(nameof(level));
        _jenis = Ilustrasi.DariNama(level.Sistem.Nama);
        _warnaLatar = Ilustrasi.Latar(_jenis);
        _sesi = new SesiBelajar(level.NomorLevel, level.Animasi, konteks.Skor, konteks.Strategi);
        _jalurVideo = CariJalurVideo(level);
        _modeVideo = _jalurVideo is not null;

        // Siapkan tawaran "lanjutkan dari posisi terakhir" bila pernah berhenti di tengah video.
        if (_modeVideo && !konteks.Progres.VideoSelesai(level.NomorLevel))
        {
            double tersimpan = konteks.Progres.MuatPosisiVideo(level.NomorLevel);
            if (tersimpan >= 10)
            {
                _posisiLanjut = tersimpan;
                _posisiTersimpan = tersimpan;
                _tawarkanLanjut = true;
            }
        }

        Text = $"ANATOMIA — Video {_level.JudulSingkat}";
        KeyPreview = true; // agar shortcut pemutar (Spasi/←/→/R) diterima form lebih dulu

        BangunHeader();
        BangunPanggung();

        _sesi.Animasi.CheckpointTercapai += SaatCheckpointTercapai;
        _timer.Tick += (_, _) => { _timer.Stop(); Maju(); };
        _tungguVideo.Tick += (_, _) => SaatTungguVideoHabis();

        _sesi.Animasi.Mulai();

        if (_modeVideo)
        {
            BangunPemutar();
            Load += (_, _) => SaatFormDimuat();
        }
        else
        {
            AktifkanModeAnimasi();
        }
    }

    /// <summary>
    /// Menentukan jalur berkas video MP4 level ini di folder Assets/Videos.
    /// Mengembalikan null bila level belum punya video (mis. level 3) atau berkasnya tidak ada.
    /// </summary>
    private static string? CariJalurVideo(LevelKonten level)
    {
        if (level.BerkasVideo is null)
            return null;

        var jalur = Path.Combine(AppContext.BaseDirectory, "Assets", "Videos", level.BerkasVideo);
        return File.Exists(jalur) ? jalur : null;
    }

    // ---------------------------------------------------------------- Header

    private void BangunHeader()
    {
        var header = BuatHeader(HeaderTinggi);

        var btnMateri = TombolBaru("Materi", GayaTombol.Terang, JenisIkon.Beranda, 32, 16, 118, 48, Tema.Header);
        btnMateri.Click += (_, _) => Close();

        var judul = new Label
        {
            Text = $"Video — {_level.JudulSingkat}",
            Font = Tema.Judul(24),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(170, 0),
            Size = new Size(880, HeaderTinggi),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        _chipCounter.Size = new Size(180, 32);
        _chipCounter.Location = new Point(1154, 24);
        _chipCounter.WarnaIsi = Color.White;
        _chipCounter.WarnaTeks = Tema.TeksUtama;
        _chipCounter.WarnaSekitar = Tema.Header;
        PerbaruiCounter();

        header.Controls.Add(btnMateri);
        header.Controls.Add(judul);
        header.Controls.Add(_chipCounter);
        Controls.Add(header);
    }

    private void PerbaruiCounter()
    {
        int total = _level.Animasi.DaftarCheckpoint.Count;
        _chipCounter.Text = $"Kuis mini {_miniTotal} / {total}";
    }

    // ---------------------------------------------------------------- Panggung

    private void BangunPanggung()
    {
        _panggung.Location = new Point(PanggungX, PanggungY);
        _panggung.Size = new Size(PanggungLebar, PanggungTinggi);
        _panggung.Jenis = _jenis;
        _panggung.WarnaVideo = _warnaLatar;
        _panggung.WarnaSekitar = Tema.LatarHalaman;

        _btnPutar.Location = new Point(16, VideoTinggi + 8);
        _btnPutar.Size = new Size(48, 48);
        _btnPutar.Radius = 24;
        _btnPutar.Gaya = GayaTombol.Terang;
        _btnPutar.Text = string.Empty;
        _btnPutar.IkonJenis = JenisIkon.Play;
        _btnPutar.WarnaSekitar = Tema.Header;
        _btnPutar.Click += (_, _) => AlihkanPutar();

        _lblWaktu.Location = new Point(76, VideoTinggi);
        _lblWaktu.Size = new Size(120, 64);
        _lblWaktu.Font = Tema.Isi(16);
        _lblWaktu.ForeColor = Color.White;
        _lblWaktu.BackColor = Tema.Header;
        _lblWaktu.TextAlign = ContentAlignment.MiddleLeft;

        _garisWaktu.Location = new Point(200, VideoTinggi + 16);
        _garisWaktu.Size = new Size(926, 32);
        _garisWaktu.WarnaSekitar = Tema.Header;
        // Klik pada garis waktu untuk melompat ke detik tertentu (seek).
        _garisWaktu.MouseClick += (_, e) => LompatKeFraksi(e.X / (double)Math.Max(1, _garisWaktu.Width));

        // Tombol suara: menyalakan/mematikan bisu (hanya aktif saat mode video).
        _btnSuara.Location = new Point(1142, VideoTinggi + 8);
        _btnSuara.Size = new Size(48, 48);
        _btnSuara.Radius = 24;
        _btnSuara.Gaya = GayaTombol.Terang;
        _btnSuara.Text = string.Empty;
        _btnSuara.IkonJenis = JenisIkon.Suara;
        _btnSuara.WarnaSekitar = Tema.Header;
        _btnSuara.Visible = false;
        _btnSuara.Click += (_, _) => AlihkanSuara();

        // Tombol ulangi: memutar video dari awal (hanya aktif saat mode video).
        _btnUlang.Location = new Point(1206, VideoTinggi + 8);
        _btnUlang.Size = new Size(80, 48);
        _btnUlang.Gaya = GayaTombol.Terang;
        _btnUlang.Text = "Ulangi";
        _btnUlang.Font = Tema.IsiTebal(16);
        _btnUlang.IkonJenis = JenisIkon.Ulang;
        _btnUlang.WarnaSekitar = Tema.Header;
        _btnUlang.Visible = false;
        _btnUlang.Click += (_, _) => UlangiVideo();

        _panggung.Controls.Add(_btnPutar);
        _panggung.Controls.Add(_lblWaktu);
        _panggung.Controls.Add(_garisWaktu);
        _panggung.Controls.Add(_btnSuara);
        _panggung.Controls.Add(_btnUlang);
        Controls.Add(_panggung);
    }

    private void PerbaruiTombolPutar()
    {
        _btnPutar.IkonJenis = _sedangMain ? JenisIkon.Pause : JenisIkon.Play;
        _btnPutar.Invalidate();
    }

    // ---------------------------------------------------------------- Video MP4

    private void BangunPemutar()
    {
        _pemutar = new PemutarVideo
        {
            Location = new Point(PanggungX, PanggungY),
            Size = new Size(PanggungLebar, VideoTinggi),
        };
        _pemutar.VideoSiap += (_, _) => MulaiVideo();
        _pemutar.PosisiBerubah += SaatPosisiBerubah;
        _pemutar.VideoSelesai += (_, _) => SelesaikanVideo();
        _pemutar.Gagal += SaatVideoGagal;

        // Pemutar ditempel langsung ke form (bukan ke PanggungVideo yang menggambar sendiri),
        // supaya permukaan native LibVLC tidak tertimpa oleh gambar kustom WinForms.
        Controls.Add(_pemutar);
        _pemutar.BringToFront();

        _btnUlang.Visible = true;
        _btnSuara.Visible = true;
        PerbaruiTombolSuara();
    }

    /// <summary>Memuat berkas video setelah jendela siap, lalu memutarnya otomatis.</summary>
    private void SaatFormDimuat()
    {
        if (_pemutar is null || !_pemutar.Muat(_jalurVideo!))
        {
            if (_pemutar?.Galat is { } galat)
                MessageBox.Show(this,
                    $"Pemutar video tidak bisa dijalankan ({galat}). Aplikasi beralih ke animasi bawaan.",
                    "Video bermasalah", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            AktifkanModeAnimasi();
            return;
        }

        // Berjaga-jaga: bila video tak kunjung terbuka, kembali ke animasi bawaan.
        _tungguVideo.Start();
    }

    private void SaatTungguVideoHabis()
    {
        _tungguVideo.Stop();

        if (_pemutar is null || _pemutar.Siap)
            return;

        MessageBox.Show(this,
            "Video tidak bisa dibuka pada perangkat ini. Aplikasi beralih ke animasi bawaan.",
            "Video bermasalah", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        AktifkanModeAnimasi();
    }

    /// <summary>
    /// Memutar ulang dari awal. Checkpoint yang sudah dijawab tetap dilewati agar tidak dihitung dobel;
    /// panel akhir ditutup bila sedang tampil.
    /// </summary>
    private void UlangiVideo()
    {
        if (_checkpointAktif is not null || _tawaranLanjut is not null)
            return;

        _panelSelesai?.Dispose();
        _panelSelesai = null;
        _selesai = false;

        if (_modeVideo && _pemutar is not null)
        {
            _sudahDipicu.Clear();
            _pemutar.Visible = true;
            _pemutar.AturPosisi(0);
            _pemutar.Putar();
            _sedangMain = true;
            PerbaruiTombolPutar();
            PerbaruiTampilanVideo(0);
            return;
        }

        _sesi.Animasi.PutarUlang();
        _sedangMain = true;
        PerbaruiTombolPutar();
        PerbaruiTampilan();
        Jadwalkan();
    }

    /// <summary>Melompat ke posisi waktu tertentu pada garis waktu (fraksi 0–1).</summary>
    private void LompatKeFraksi(double fraksi)
    {
        if (_checkpointAktif is not null || _tawaranLanjut is not null || !_modeVideo || _pemutar is null || _pemutar.Durasi <= 0)
            return;

        _pemutar.AturPosisi(Math.Clamp(fraksi, 0, 1) * _pemutar.Durasi);
    }

    /// <summary>Menggeser posisi video sebesar beberapa detik (relatif dari posisi sekarang).</summary>
    private void LompatDetik(double detik)
    {
        if (_checkpointAktif is not null || _tawaranLanjut is not null || !_modeVideo || _pemutar is null || _pemutar.Durasi <= 0)
            return;

        _pemutar.AturPosisi(Math.Clamp(_pemutar.Posisi + detik, 0, _pemutar.Durasi));
    }

    /// <summary>Menyalakan/mematikan bisu audio.</summary>
    private void AlihkanSuara()
    {
        if (_pemutar is null)
            return;

        _pemutar.AlihkanBisu();
        PerbaruiTombolSuara();
    }

    /// <summary>Mengubah volume audio (0–100).</summary>
    private void AturVolume(int nilai)
    {
        if (_pemutar is null)
            return;

        _pemutar.AturVolume(nilai);
        PerbaruiTombolSuara();
    }

    private void PerbaruiTombolSuara()
    {
        _btnSuara.IkonJenis = _pemutar?.Bisu == true ? JenisIkon.Bisu : JenisIkon.Suara;
        _btnSuara.Invalidate();
    }

    /// <summary>Shortcut pemutar video: Spasi = putar/jeda, ←/→ = ±5 detik, R = ulangi, ↑/↓ = volume.</summary>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (_checkpointAktif is not null || _tawaranLanjut is not null || !_modeVideo || _pemutar is null)
            return;

        switch (e.KeyCode)
        {
            case Keys.Space:
                AlihkanPutar();
                break;
            case Keys.Left:
                LompatDetik(-5);
                break;
            case Keys.Right:
                LompatDetik(5);
                break;
            case Keys.R:
                UlangiVideo();
                break;
            case Keys.Up:
                AturVolume(_pemutar.Volume + 10);
                break;
            case Keys.Down:
                AturVolume(_pemutar.Volume - 10);
                break;
            default:
                return;
        }

        e.Handled = true;
        e.SuppressKeyPress = true;
    }

    private void MulaiVideo()
    {
        if (_pemutar is null)
            return;

        _tungguVideo.Stop();
        _pemutar.Putar();
        _sedangMain = true;
        PerbaruiTombolPutar();
        PerbaruiTampilanVideo(_pemutar.Posisi);

        if (_tawarkanLanjut)
        {
            _tawarkanLanjut = false;
            TawarkanLanjutkan();
        }
    }

    /// <summary>Menawarkan melanjutkan video dari posisi terakhir yang tersimpan.</summary>
    private void TawarkanLanjutkan()
    {
        if (_pemutar is null || _posisiLanjut <= 0 || _tawaranLanjut is not null)
            return;

        _pemutar.Jeda();
        _sedangMain = false;
        PerbaruiTombolPutar();
        _panggung.Scrim = true;
        _panggung.Invalidate();

        const int lebar = 560;
        const int tinggi = 236;
        var kartu = new Kartu
        {
            Location = new Point((PanggungLebar - lebar) / 2, (VideoTinggi - tinggi) / 2),
            Size = new Size(lebar, tinggi),
            WarnaIsi = Color.White,
            WarnaGaris = null,
            Radius = Tema.RadiusKartu,
            WarnaSekitar = Campur(_warnaLatar, Tema.TeksUtama, 0.5),
        };

        var judul = new Label
        {
            Text = "Lanjutkan menonton?",
            Font = Tema.Judul(26),
            ForeColor = Tema.TeksUtama,
            BackColor = Color.White,
            Location = new Point(24, 24),
            Size = new Size(lebar - 48, 40),
            TextAlign = ContentAlignment.MiddleCenter,
        };

        var sub = new Label
        {
            Text = $"Kamu terakhir berhenti di {Waktu(_posisiLanjut)}. Mau lanjut dari sana?",
            Font = Tema.Isi(16),
            ForeColor = Tema.TeksSekunder,
            BackColor = Color.White,
            Location = new Point(24, 68),
            Size = new Size(lebar - 48, 48),
            TextAlign = ContentAlignment.TopCenter,
        };

        var btnLanjut = new Tombol
        {
            Location = new Point(24, tinggi - 76),
            Size = new Size((lebar - 60) / 2, 52),
            Text = $"Lanjut di {Waktu(_posisiLanjut)}",
            Gaya = GayaTombol.Primer,
            IkonJenis = JenisIkon.Play,
            WarnaSekitar = Color.White,
        };
        btnLanjut.Click += (_, _) => SelesaikanTawaranLanjut(true);

        var btnAwal = new Tombol
        {
            Location = new Point(24 + (lebar - 60) / 2 + 12, tinggi - 76),
            Size = new Size((lebar - 60) / 2, 52),
            Text = "Mulai dari awal",
            Gaya = GayaTombol.Terang,
            IkonJenis = JenisIkon.Ulang,
            WarnaSekitar = Color.White,
        };
        btnAwal.Click += (_, _) => SelesaikanTawaranLanjut(false);

        kartu.Controls.Add(judul);
        kartu.Controls.Add(sub);
        kartu.Controls.Add(btnLanjut);
        kartu.Controls.Add(btnAwal);

        _tawaranLanjut = kartu;
        _panggung.Controls.Add(kartu);
        kartu.BringToFront();
    }

    /// <summary>Menutup tawaran lanjut dan memulai video dari posisi terakhir atau dari awal.</summary>
    private void SelesaikanTawaranLanjut(bool lanjut)
    {
        _tawaranLanjut?.Dispose();
        _tawaranLanjut = null;
        _panggung.Scrim = false;
        _panggung.Invalidate();

        if (_pemutar is null)
            return;

        double tujuan = lanjut ? Math.Min(_posisiLanjut, _pemutar.Durasi) : 0;
        _pemutar.AturPosisi(tujuan);
        _pemutar.Putar();
        _sedangMain = true;
        PerbaruiTombolPutar();
        PerbaruiTampilanVideo(tujuan);
    }

    /// <summary>Kembali ke animasi bawaan (mis. video level ini belum tersedia/gagal dibuka).</summary>
    private void AktifkanModeAnimasi()
    {
        _tungguVideo.Stop();
        _modeVideo = false;
        _btnUlang.Visible = false;
        _btnSuara.Visible = false;

        if (_pemutar is not null)
        {
            _pemutar.Visible = false;
            _pemutar.Dispose();
            _pemutar = null;
        }

        _sesi.Animasi.Mulai();
        _sedangMain = true;
        PerbaruiTombolPutar();
        PerbaruiTampilan();
        Jadwalkan();
    }

    private void SaatVideoGagal(object? pengirim, string pesan)
    {
        MessageBox.Show(this,
            $"Video tidak bisa diputar ({pesan}). Aplikasi beralih ke animasi bawaan.",
            "Video bermasalah", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        AktifkanModeAnimasi();
    }

    /// <summary>
    /// Pemantauan posisi video: bila sudah melewati waktu kuis mini yang belum dijawab,
    /// video dijeda dan checkpoint dimunculkan (memakai alur penilaian yang sama).
    /// </summary>
    private void SaatPosisiBerubah(object? pengirim, double detik)
    {
        if (_selesai)
            return;

        // Simpan posisi terakhir (diborong tiap ~2 detik agar tidak terlalu sering menulis).
        if (Math.Abs(detik - _posisiTersimpan) >= 2)
        {
            _posisiTersimpan = detik;
            _konteks.Progres.SimpanPosisiVideo(_level.NomorLevel, detik);
        }

        if (_checkpointAktif is null)
        {
            var checkpoint = CariCheckpointVideo(detik);
            if (checkpoint is not null)
            {
                _sudahDipicu.Add(checkpoint);
                _pemutar?.Jeda();
                _sedangMain = false;
                PerbaruiTombolPutar();
                _sesi.Animasi.AktifkanCheckpoint(checkpoint);
            }
        }

        PerbaruiTampilanVideo(detik);
    }

    private Checkpoint? CariCheckpointVideo(double detik)
    {
        foreach (var checkpoint in _level.Animasi.DaftarCheckpoint)
        {
            if (checkpoint.SudahDijawab || _sudahDipicu.Contains(checkpoint))
                continue;

            if (checkpoint.DetikMuncul is double muncul && detik >= muncul)
                return checkpoint;
        }

        return null;
    }

    private void PerbaruiTampilanVideo(double detik)
    {
        double total = _pemutar?.Durasi ?? 0;
        if (total <= 0)
            return;

        _garisWaktu.Progres = detik / total;
        _garisWaktu.Penanda.Clear();
        foreach (var checkpoint in _level.Animasi.DaftarCheckpoint)
        {
            if (checkpoint.DetikMuncul is not double muncul)
                continue;

            _garisWaktu.Penanda.Add((muncul / total, checkpoint.SudahDijawab));
        }

        _garisWaktu.Invalidate();
        _lblWaktu.Text = $"{Waktu(detik)} / {Waktu(total)}";

        var frame = FrameUntukDetik(detik);
        if (frame is not null)
        {
            _panggung.JudulFrame = frame.Judul;
            _panggung.Narasi = frame.Narasi;
            _panggung.Invalidate();
        }
    }

    /// <summary>Frame animasi yang paling relevan untuk waktu video saat ini (untuk teks di balik kuis).</summary>
    private Frame? FrameUntukDetik(double detik)
    {
        var frames = _level.Animasi.DaftarFrame;
        int indeks = 0;

        foreach (var checkpoint in _level.Animasi.DaftarCheckpoint)
        {
            if (checkpoint.DetikMuncul is double muncul && detik >= muncul)
                indeks = checkpoint.IndeksFrame;
        }

        return indeks < frames.Count ? frames[indeks] : null;
    }

    // ---------------------------------------------------------------- Pemutaran

    private void AlihkanPutar()
    {
        if (_checkpointAktif is not null || _tawaranLanjut is not null)
            return;

        if (_modeVideo && _pemutar is not null)
        {
            _pemutar.Alihkan();
            _sedangMain = _pemutar.SedangMemutar;
            PerbaruiTombolPutar();
            return;
        }

        _sedangMain = !_sedangMain;

        if (_sedangMain)
            Jadwalkan();
        else
            _timer.Stop();

        PerbaruiTombolPutar();
    }

    private void Jadwalkan()
    {
        if (_selesai || _modeVideo || _checkpointAktif is not null || !_sedangMain)
            return;

        var frames = _sesi.Animasi.DaftarFrame;
        int indeks = _sesi.Animasi.IndeksSekarang;

        if (indeks >= frames.Count)
        {
            SelesaikanVideo();
            return;
        }

        _timer.Interval = Math.Max(900, (int)(frames[indeks].DurasiDetik * 1000));
        _timer.Start();
    }

    private void Maju()
    {
        if (_selesai || _modeVideo || _checkpointAktif is not null)
            return;

        if (_sesi.Animasi.Selesai)
        {
            SelesaikanVideo();
            return;
        }

        // Lanjut() dapat memicu CheckpointTercapai; pop-up ditangani di SaatCheckpointTercapai.
        _sesi.Lanjut();

        if (_checkpointAktif is not null)
            return;

        PerbaruiTampilan();

        if (_sesi.Animasi.Selesai)
        {
            SelesaikanVideo();
            return;
        }

        Jadwalkan();
    }

    private void PerbaruiTampilan()
    {
        var frames = _sesi.Animasi.DaftarFrame;
        int indeks = _sesi.Animasi.IndeksSekarang;
        double durasiTotal = frames.Sum(f => f.DurasiDetik);

        if (indeks < frames.Count)
        {
            _panggung.JudulFrame = frames[indeks].Judul;
            _panggung.Narasi = frames[indeks].Narasi;
        }
        else
        {
            _panggung.JudulFrame = "Selesai";
            _panggung.Narasi = "Seluruh materi sudah diputar.";
        }

        double mulai = 0;
        for (int i = 0; i < indeks && i < frames.Count; i++)
            mulai += frames[i].DurasiDetik;

        _panggung.Invalidate();

        _garisWaktu.Progres = durasiTotal <= 0 ? 0 : mulai / durasiTotal;
        _garisWaktu.Penanda.Clear();
        foreach (var cp in _level.Animasi.DaftarCheckpoint)
        {
            double awal = 0;
            for (int i = 0; i < cp.IndeksFrame && i < frames.Count; i++)
                awal += frames[i].DurasiDetik;

            _garisWaktu.Penanda.Add((durasiTotal <= 0 ? 0 : awal / durasiTotal, cp.SudahDijawab));
        }

        _garisWaktu.Invalidate();
        _lblWaktu.Text = $"{Waktu(mulai)} / {Waktu(durasiTotal)}";
    }

    private static string Waktu(double detik)
    {
        int total = (int)Math.Round(detik);
        return $"{total / 60:00}:{total % 60:00}";
    }

    // ---------------------------------------------------------------- Kuis mini

    private void SaatCheckpointTercapai(object? pengirim, CheckpointTercapaiEventArgs e)
    {
        _timer.Stop();

        var checkpoint = _sesi.Animasi.CheckpointAktif;
        if (checkpoint is null)
            return;

        _checkpointAktif = checkpoint;
        _pertanyaanAktif = checkpoint.Pertanyaan;
        _miniTotal++;
        PerbaruiCounter();

        // Sembunyikan permukaan video supaya pop-up kuis (kontrol WinForms) tampil di atasnya.
        if (_pemutar is not null)
            _pemutar.Visible = false;

        BangunPopup(checkpoint.Pertanyaan);
        _panggung.Scrim = true;
        _panggung.Invalidate();

        if (_modeVideo)
            PerbaruiTampilanVideo(_pemutar?.Posisi ?? 0);
        else
            PerbaruiTampilan();
    }

    private void BangunPopup(Pertanyaan pertanyaan)
    {
        _popup?.Dispose();
        _opsi.Clear();
        _nilaiOpsi.Clear();
        _catatan = null;
        _kotakIsian = null;

        var pilihan = PilihanDari(pertanyaan);
        int y = PopupPad;

        var chip = new Chip
        {
            Location = new Point(PopupPad, y),
            Size = new Size(400, 28),
            Text = $"KUIS MINI {_miniTotal} DARI {_level.Animasi.DaftarCheckpoint.Count} · VIDEO DIJEDA",
            WarnaIsi = Tema.ChipDipilih,
            WarnaTeks = Tema.Aksen,
            WarnaSekitar = Color.White,
        };
        y += 28 + 16;

        var lblTanya = new Label
        {
            Text = pertanyaan.Teks,
            Font = Tema.Judul(24),
            ForeColor = Tema.TeksUtama,
            BackColor = Color.White,
            Location = new Point(PopupPad, y),
            Size = new Size(PopupIsi, 76),
        };
        y += 76 + 12;

        var isi = new List<Control> { chip, lblTanya };

        if (pilihan.Count > 0)
        {
            foreach (var (huruf, teks, nilai) in pilihan)
            {
                var opsi = new OpsiJawaban
                {
                    Location = new Point(PopupPad, y),
                    Size = new Size(PopupIsi, 64),
                    Huruf = huruf,
                    Text = teks,
                    WarnaSekitar = Color.White,
                };
                opsi.Click += (_, _) => Jawab(opsi, nilai);

                _opsi.Add(opsi);
                _nilaiOpsi.Add(nilai);
                isi.Add(opsi);
                y += 64 + 8;
            }

            y -= 8;
        }
        else
        {
            _kotakIsian = new TextBox
            {
                Location = new Point(PopupPad, y),
                Size = new Size(PopupIsi, 34),
                Font = Tema.Isi(18),
                BorderStyle = BorderStyle.FixedSingle,
            };
            isi.Add(_kotakIsian);
            y += 34 + 8;

            var btnJawab = new Tombol
            {
                Location = new Point(PopupPad, y),
                Size = new Size(PopupIsi, 48),
                Text = "Jawab",
                Gaya = GayaTombol.Primer,
                IkonJenis = JenisIkon.Centang,
                WarnaSekitar = Color.White,
            };
            btnJawab.Click += (_, _) => Jawab(_kotakIsian, _kotakIsian.Text.Trim());
            isi.Add(btnJawab);
            y += 48;
        }

        y += 16;
        _ySetelahOpsi = y;

        var catatan = new Label
        {
            Text = "Video lanjut otomatis setelah kamu menjawab.",
            Font = Tema.Isi(14),
            ForeColor = Tema.TeksSekunder,
            BackColor = Color.White,
            Location = new Point(PopupPad, y),
            Size = new Size(PopupIsi, 22),
            TextAlign = ContentAlignment.MiddleCenter,
        };
        isi.Add(catatan);
        _catatan = catatan;
        y += 22 + PopupPad;

        TampilkanPopup(isi, y);
    }

    private void Jawab(Control sumber, string jawaban)
    {
        if (_checkpointAktif is null || _pertanyaanAktif is null)
            return;

        if (string.IsNullOrWhiteSpace(jawaban))
        {
            MessageBox.Show(this, "Pilih atau isi jawaban terlebih dahulu.", "Jawaban belum diisi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        bool benar = _sesi.JawabCheckpoint(jawaban, BobotCheckpoint);

        if (benar)
            _miniBenar++;

        TampilkanUmpanBalik(benar, jawaban);

        if (sumber is TextBox kotak)
            kotak.Enabled = false;
    }

    private void TampilkanUmpanBalik(bool benar, string jawaban)
    {
        if (_popup is null || _pertanyaanAktif is null)
            return;

        foreach (var opsi in _opsi)
            opsi.Enabled = false;

        for (int i = 0; i < _opsi.Count; i++)
        {
            var opsi = _opsi[i];

            if (_pertanyaanAktif.PeriksaJawaban(_nilaiOpsi[i]))
            {
                opsi.Keadaan = KeadaanOpsi.Benar;
                opsi.TampilkanStatus = true;
            }
            else if (string.Equals(_nilaiOpsi[i], jawaban, StringComparison.OrdinalIgnoreCase))
            {
                opsi.Keadaan = KeadaanOpsi.Salah;
                opsi.TampilkanStatus = true;
            }
            else
            {
                opsi.Keadaan = KeadaanOpsi.Redup;
            }

            opsi.Invalidate();
        }

        // Perbarui chip judul menjadi status jawaban.
        var chipJudul = _popup.Controls.OfType<Chip>().FirstOrDefault();
        if (chipJudul is not null)
        {
            chipJudul.Text = benar ? "TEPAT SEKALI" : "BELUM TEPAT";
            chipJudul.WarnaIsi = benar ? Tema.LatarBenar : Tema.LatarSalah;
            chipJudul.WarnaTeks = benar ? Tema.Benar : Tema.Salah;
            chipJudul.Invalidate();
        }

        int y = _ySetelahOpsi;
        Color warnaKotak = benar ? Tema.LatarBenar : Tema.LatarSalah;

        // Catatan "video lanjut otomatis" digantikan kotak umpan balik agar tidak tumpang tindih.
        if (_catatan is not null)
        {
            _catatan.Dispose();
            _catatan = null;
        }

        string pesan = benar
            ? $"Tepat sekali! {_pertanyaanAktif.Penjelasan}"
            : $"Belum tepat. Jawaban benar: {_pertanyaanAktif.DapatkanJawabanBenar()}. {_pertanyaanAktif.Penjelasan}";

        // Ukur tinggi teks umpan balik agar seluruh keterangan tampil tanpa terpotong.
        var fontUmpanBalik = Tema.Isi(15);
        int lebarTeks = PopupIsi - 64;
        Size ukuranTeks = TextRenderer.MeasureText(
            pesan,
            fontUmpanBalik,
            new Size(lebarTeks - 4, int.MaxValue),
            TextFormatFlags.WordBreak);
        int tinggiTeks = ukuranTeks.Height + 4;
        int tinggiKotak = Math.Max(76, tinggiTeks + 16);

        var kotak = new Kartu
        {
            Location = new Point(PopupPad, y),
            Size = new Size(PopupIsi, tinggiKotak),
            WarnaIsi = warnaKotak,
            WarnaGaris = null,
            Radius = Tema.RadiusKecil,
            WarnaSekitar = Color.White,
        };

        var ikon = new KotakIkon
        {
            Location = new Point(16, (tinggiKotak - 22) / 2),
            Size = new Size(22, 22),
            WarnaIsi = warnaKotak,
            WarnaGaris = null,
            WarnaKonten = Tema.Bintang,
            IkonJenis = JenisIkon.Lampu,
            Radius = 0,
            WarnaSekitar = warnaKotak,
        };

        var lbl = new Label
        {
            Text = pesan,
            Font = fontUmpanBalik,
            ForeColor = Tema.TeksUtama,
            BackColor = warnaKotak,
            AutoSize = false,
            Location = new Point(48, (tinggiKotak - tinggiTeks) / 2),
            Size = new Size(lebarTeks, tinggiTeks),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        kotak.Controls.Add(ikon);
        kotak.Controls.Add(lbl);
        _popup.Controls.Add(kotak);
        kotak.BringToFront();

        y += tinggiKotak + 16;

        var btnLanjut = new Tombol
        {
            Location = new Point(PopupPad, y),
            Size = new Size(PopupIsi, 48),
            Text = "Lanjutkan video",
            Gaya = GayaTombol.Primer,
            IkonJenis = JenisIkon.Play,
            WarnaSekitar = Color.White,
        };
        btnLanjut.Click += (_, _) => LanjutkanVideo();
        _popup.Controls.Add(btnLanjut);
        btnLanjut.BringToFront();

        int tinggi = y + 48 + PopupPad;
        int posisiY = Math.Max(8, (VideoTinggi - tinggi) / 2);

        // Jaga seluruh kartu tetap berada di dalam panggung.
        if (posisiY + tinggi > PanggungTinggi - 8)
            posisiY = Math.Max(8, PanggungTinggi - 8 - tinggi);

        _popup.Size = new Size(PopupLebar, tinggi);
        _popup.Location = new Point((PanggungLebar - PopupLebar) / 2, posisiY);
    }

    private void TampilkanPopup(IEnumerable<Control> isi, int tinggi)
    {
        _popup = new Kartu
        {
            Size = new Size(PopupLebar, tinggi),
            Location = new Point((PanggungLebar - PopupLebar) / 2, Math.Max(8, (VideoTinggi - tinggi) / 2)),
            WarnaIsi = Color.White,
            WarnaGaris = null,
            Radius = Tema.RadiusKartu,
            WarnaSekitar = Campur(_warnaLatar, Tema.TeksUtama, 0.5),
        };

        _popup.Controls.AddRange(isi.ToArray());
        _panggung.Controls.Add(_popup);
        _popup.BringToFront();
    }

    private void LanjutkanVideo()
    {
        _popup?.Dispose();
        _popup = null;
        _opsi.Clear();
        _nilaiOpsi.Clear();
        _catatan = null;
        _kotakIsian = null;
        _checkpointAktif = null;
        _pertanyaanAktif = null;

        _panggung.Scrim = false;
        _panggung.Invalidate();

        if (_modeVideo && _pemutar is not null)
        {
            _pemutar.Visible = true;
            _pemutar.Putar();
            _sedangMain = true;
            PerbaruiTombolPutar();
            PerbaruiTampilanVideo(_pemutar.Posisi);
            return;
        }

        PerbaruiTampilan();
        Jadwalkan();
    }

    private static List<(string Huruf, string Teks, string Nilai)> PilihanDari(Pertanyaan pertanyaan)
    {
        var daftar = new List<(string, string, string)>();
        string[] huruf = { "A", "B", "C", "D", "E" };

        switch (pertanyaan)
        {
            case PilihanGanda pg:
                for (int i = 0; i < pg.Pilihan.Count && i < huruf.Length; i++)
                    daftar.Add((huruf[i], pg.Pilihan[i], pg.Pilihan[i]));
                break;

            case BenarSalah:
                daftar.Add(("A", "Benar", "true"));
                daftar.Add(("B", "Salah", "false"));
                break;
        }

        return daftar;
    }

    // ---------------------------------------------------------------- Selesai

    private void SelesaikanVideo()
    {
        if (_selesai)
            return;

        _selesai = true;
        _timer.Stop();

        _konteks.Progres.SimpanVideoSelesai(_level.NomorLevel);
        _konteks.Progres.SimpanKuisMini(_level.NomorLevel, _miniBenar, _miniTotal);
        _konteks.Progres.SimpanPosisiVideo(_level.NomorLevel, 0);

        if (_pemutar is not null)
        {
            _pemutar.Jeda();
            _sedangMain = false;
            PerbaruiTombolPutar();
            // Sembunyikan permukaan native supaya panel pilihan tampil di atasnya.
            _pemutar.Visible = false;
        }
        else
        {
            PerbaruiTampilan();
        }

        TampilkanPanelSelesai();
    }

    /// <summary>
    /// Panel akhir pemutaran: menawarkan putar ulang atau lanjut ke kuis final
    /// (menggantikan penutupan otomatis agar pengguna bisa menonton ulang dulu).
    /// </summary>
    private void TampilkanPanelSelesai()
    {
        _panelSelesai?.Dispose();

        var isi = new List<Control>();
        int y = PopupPad;

        var chip = new Chip
        {
            Location = new Point(PopupPad, y),
            Size = new Size(400, 28),
            Text = "VIDEO SELESAI",
            WarnaIsi = Tema.ChipDipilih,
            WarnaTeks = Tema.Aksen,
            WarnaSekitar = Color.White,
        };
        isi.Add(chip);
        y += 28 + 16;

        var judul = new Label
        {
            Text = "Materi selesai diputar",
            Font = Tema.Judul(24),
            ForeColor = Tema.TeksUtama,
            BackColor = Color.White,
            Location = new Point(PopupPad, y),
            Size = new Size(PopupIsi, 40),
        };
        isi.Add(judul);
        y += 40 + 8;

        var ringkas = new Label
        {
            Text = $"Kuis mini benar {_miniBenar} dari {_miniTotal}. " +
                   "Ulangi video bila masih ada yang belum jelas, atau lanjut ke kuis final.",
            Font = Tema.Isi(16),
            ForeColor = Tema.TeksSekunder,
            BackColor = Color.White,
            Location = new Point(PopupPad, y),
            Size = new Size(PopupIsi, 56),
        };
        isi.Add(ringkas);
        y += 56 + 16;

        var btnUlang = new Tombol
        {
            Location = new Point(PopupPad, y),
            Size = new Size(PopupIsi, 48),
            Text = "Putar ulang video",
            Gaya = GayaTombol.Sekunder,
            IkonJenis = JenisIkon.Ulang,
            WarnaSekitar = Color.White,
        };
        btnUlang.Click += (_, _) => UlangiVideo();
        isi.Add(btnUlang);
        y += 48 + 8;

        var btnLanjut = new Tombol
        {
            Location = new Point(PopupPad, y),
            Size = new Size(PopupIsi, 48),
            Text = "Lanjut kuis final",
            Gaya = GayaTombol.Primer,
            IkonJenis = JenisIkon.PanahKanan,
            WarnaSekitar = Color.White,
        };
        btnLanjut.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };
        isi.Add(btnLanjut);
        y += 48 + PopupPad;

        _panelSelesai = new Kartu
        {
            Size = new Size(PopupLebar, y),
            Location = new Point(
                (PanggungLebar - PopupLebar) / 2,
                Math.Max(8, (VideoTinggi - y) / 2)),
            WarnaIsi = Color.White,
            WarnaGaris = null,
            Radius = Tema.RadiusKartu,
            WarnaSekitar = Campur(_warnaLatar, Tema.TeksUtama, 0.5),
        };

        _panelSelesai.Controls.AddRange(isi.ToArray());
        _panggung.Controls.Add(_panelSelesai);
        _panelSelesai.BringToFront();
    }

    private static Color Campur(Color a, Color b, double t)
        => Color.FromArgb(
            255,
            (int)(a.R + (b.R - a.R) * t),
            (int)(a.G + (b.G - a.G) * t),
            (int)(a.B + (b.B - a.B) * t));

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        // Simpan posisi terakhir saat pengguna keluar di tengah video.
        if (!_selesai && _modeVideo && _pemutar is not null)
            _konteks.Progres.SimpanPosisiVideo(_level.NomorLevel, _pemutar.Posisi);

        base.OnFormClosing(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();
            _tungguVideo.Stop();
            _tungguVideo.Dispose();

            _sesi.Animasi.CheckpointTercapai -= SaatCheckpointTercapai;
            _sesi.Dispose();

            _pemutar?.Dispose();
            _pemutar = null;
        }

        base.Dispose(disposing);
    }

    /// <summary>Panggung video: latar gelap, area tayangan, ilustrasi, narasi, dan scrim pop-up.</summary>
    private sealed class PanggungVideo : KontrolDasar
    {
        public JenisSistem Jenis { get; set; }

        public Color WarnaVideo { get; set; } = Color.White;

        public string JudulFrame { get; set; } = string.Empty;

        public string Narasi { get; set; } = string.Empty;

        public bool Scrim { get; set; }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(WarnaSekitar);

            var bar = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            Tema.GambarBulat(g, bar, Tema.RadiusKartu, Tema.Header);

            var video = new Rectangle(0, 0, Width, VideoTinggi);

            using (var jalur = Tema.JalurBulat(video, Tema.RadiusKartu))
            using (var kuas = new SolidBrush(WarnaVideo))
                g.FillPath(kuas, jalur);

            using (var kuas = new SolidBrush(WarnaVideo))
                g.FillRectangle(kuas, video.X, video.Bottom - Tema.RadiusKartu, video.Width, Tema.RadiusKartu);

            Ilustrasi.Gambar(g, Jenis, new Rectangle(Width / 2 - 160, 118, 320, 320));

            TextRenderer.DrawText(
                g, JudulFrame, Tema.Judul(30),
                new Rectangle(60, 40, Math.Max(1, Width - 120), 44), Tema.TeksUtama,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(
                g, Narasi, Tema.Isi(19),
                new Rectangle(180, 462, Math.Max(1, Width - 360), 80), Tema.TeksSekunder,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.WordBreak);

            if (Scrim)
            {
                using var kuas = new SolidBrush(Color.FromArgb(128, Tema.TeksUtama));
                g.FillRectangle(kuas, video);
            }
        }
    }

    /// <summary>Garis waktu video dengan penanda posisi kuis mini.</summary>
    private sealed class GarisWaktu : KontrolDasar
    {
        private double _progres;

        public List<(double Posisi, bool Selesai)> Penanda { get; } = new();

        public double Progres
        {
            get => _progres;
            set { _progres = Math.Clamp(value, 0, 1); Invalidate(); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(WarnaSekitar);

            const int tebal = 6;
            int y = (Height - tebal) / 2;

            Tema.GambarBulat(g, new Rectangle(0, y, Math.Max(1, Width), tebal), tebal / 2,
                Color.FromArgb(70, 255, 255, 255));

            int w = (int)(Width * _progres);
            if (w > 2)
                Tema.GambarBulat(g, new Rectangle(0, y, w, tebal), tebal / 2, Color.White);

            foreach (var (posisi, selesai) in Penanda)
            {
                const int d = 16;
                int x = Math.Clamp((int)(Width * posisi) - d / 2, 0, Math.Max(0, Width - d));
                var lingk = new Rectangle(x, (Height - d) / 2, d, d);

                using (var kuas = new SolidBrush(selesai ? Tema.Benar : Color.White))
                    g.FillEllipse(kuas, lingk);

                using var pena = new Pen(selesai ? Tema.Benar : Tema.Aksen, 2f);
                g.DrawEllipse(pena, lingk);
            }
        }
    }
}
