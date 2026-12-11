using System.Drawing.Drawing2D;
using Aplikasi.Konten;
using Aplikasi.Tampilan;
using Logika.Evaluasi;
using Logika.Kuis;
using Logika.Models;

namespace Aplikasi;

/// <summary>
/// Layar 4 — Kuis Final (Figma 10:264).
/// Menampilkan soal satu per satu dengan penanda kemajuan, pilihan jawaban adaptif
/// (pilihan ganda / benar-salah / isian singkat), navigasi sebelumnya-berikutnya,
/// lalu menghitung hasil dan membuka layar Hasil.
/// </summary>
public class FormKuisFinal : FormLayar
{
    private const int HeaderTinggi = 80;
    private const int KontenX = 56;
    private const int KontenLebar = 1254;
    private const int OpsiY = 402;
    private const int NavY = 648;

    private readonly KonteksAplikasi _konteks;
    private readonly LevelKonten _level;
    private readonly IReadOnlyList<Pertanyaan> _soal;
    private readonly JenisSistem _jenis;
    private readonly Color _warnaLatar;
    private readonly string?[] _jawaban;

    private readonly Chip _chipCounter = new();
    private readonly SegmenProgres _segmen = new();
    private readonly KanvasSoal _kanvas = new();
    private readonly Chip _chipSoal = new();
    private readonly Label _lblPertanyaan = new();
    private readonly List<OpsiJawaban> _opsi = new();
    private readonly List<string> _nilaiOpsi = new();
    private readonly List<Control> _dinamis = new();
    private readonly Tombol _btnSebelumnya = new();
    private readonly Tombol _btnBerikutnya = new();

    private TextBox? _kotakIsian;
    private int _indeks;

    public FormKuisFinal(KonteksAplikasi konteks, LevelKonten level)
    {
        _konteks = konteks ?? throw new ArgumentNullException(nameof(konteks));
        _level = level ?? throw new ArgumentNullException(nameof(level));
        _soal = level.KuisFinal;
        _jenis = Ilustrasi.DariNama(level.Sistem.Nama);
        _warnaLatar = Ilustrasi.Latar(_jenis);
        _jawaban = new string?[_soal.Count];

        Text = $"ANATOMIA — Kuis Final {_level.JudulSingkat}";

        BangunHeader();
        BangunProgres();
        BangunKartuSoal();
        BangunNavigasi();

        if (_soal.Count == 0)
        {
            Shown += (_, _) =>
            {
                MessageBox.Show(this, "Bank soal kuis final untuk level ini belum tersedia.",
                    "Kuis final", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.OK;
                Close();
            };
            return;
        }

        Tampilkan(0);
    }

    // ---------------------------------------------------------------- Header

    private void BangunHeader()
    {
        var header = BuatHeader(HeaderTinggi);

        var btnKeluar = TombolBaru("Keluar", GayaTombol.Terang, JenisIkon.Keluar, 32, 16, 118, 48, Tema.Header);
        btnKeluar.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        var judul = new Label
        {
            Text = $"Kuis Final — {_level.JudulSingkat}",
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

        header.Controls.Add(btnKeluar);
        header.Controls.Add(TitikHeader(152, 33, Ilustrasi.WarnaAksen(_jenis)));
        header.Controls.Add(judul);
        header.Controls.Add(_chipCounter);
        Controls.Add(header);
    }

    // ---------------------------------------------------------------- Penanda kemajuan

    private void BangunProgres()
    {
        _segmen.Location = new Point(KontenX, 112);
        _segmen.Size = new Size(KontenLebar, 10);
        _segmen.Jumlah = Math.Max(1, _soal.Count);
        _segmen.WarnaSekitar = Tema.LatarHalaman;
        Controls.Add(_segmen);
    }

    // ---------------------------------------------------------------- Kartu soal

    private void BangunKartuSoal()
    {
        var kartu = new Kartu
        {
            Location = new Point(KontenX, 146),
            Size = new Size(KontenLebar, 232),
            WarnaIsi = Color.White,
            WarnaGaris = null,
            PakaiBayangan = true,
            WarnaSekitar = Tema.LatarHalaman,
        };

        _kanvas.Location = new Point(24, 28);
        _kanvas.Size = new Size(180, 176);
        _kanvas.Jenis = _jenis;
        _kanvas.WarnaIsi = _warnaLatar;
        _kanvas.WarnaSekitar = Color.White;

        _chipSoal.Location = new Point(228, 30);
        _chipSoal.Size = new Size(420, 28);
        _chipSoal.WarnaIsi = Tema.ChipDipilih;
        _chipSoal.WarnaTeks = Tema.Aksen;
        _chipSoal.WarnaSekitar = Color.White;

        _lblPertanyaan.Font = Tema.Judul(30);
        _lblPertanyaan.ForeColor = Tema.TeksUtama;
        _lblPertanyaan.BackColor = Color.White;
        _lblPertanyaan.Location = new Point(228, 70);
        _lblPertanyaan.Size = new Size(KontenLebar - 228 - 40, 140);
        _lblPertanyaan.TextAlign = ContentAlignment.TopLeft;

        kartu.Controls.Add(_kanvas);
        kartu.Controls.Add(_chipSoal);
        kartu.Controls.Add(_lblPertanyaan);
        Controls.Add(kartu);
    }

    // ---------------------------------------------------------------- Navigasi

    private void BangunNavigasi()
    {
        _btnSebelumnya.Location = new Point(KontenX, NavY);
        _btnSebelumnya.Size = new Size(200, 48);
        _btnSebelumnya.Text = "Sebelumnya";
        _btnSebelumnya.Gaya = GayaTombol.Sekunder;
        _btnSebelumnya.IkonJenis = JenisIkon.PanahKiri;
        _btnSebelumnya.WarnaSekitar = Tema.LatarHalaman;
        _btnSebelumnya.Click += (_, _) => Mundur();

        var petunjuk = new Label
        {
            Text = "Jawaban bisa diubah sebelum menekan Selesai.",
            Font = Tema.Isi(16),
            ForeColor = Tema.TeksSekunder,
            BackColor = Color.Transparent,
            Location = new Point(272, NavY),
            Size = new Size(822, 48),
            TextAlign = ContentAlignment.MiddleCenter,
        };

        _btnBerikutnya.Location = new Point(1110, NavY);
        _btnBerikutnya.Size = new Size(200, 48);
        _btnBerikutnya.Gaya = GayaTombol.Primer;
        _btnBerikutnya.IkonJenis = JenisIkon.PanahKanan;
        _btnBerikutnya.WarnaSekitar = Tema.LatarHalaman;
        _btnBerikutnya.Click += (_, _) => Maju();

        Controls.Add(_btnSebelumnya);
        Controls.Add(petunjuk);
        Controls.Add(_btnBerikutnya);
    }

    // ---------------------------------------------------------------- Menampilkan soal

    private void Tampilkan(int indeks)
    {
        if (_soal.Count == 0)
            return;

        _indeks = Math.Clamp(indeks, 0, _soal.Count - 1);
        BersihkanDinamis();

        var pertanyaan = _soal[_indeks];
        bool terakhir = _indeks == _soal.Count - 1;

        _segmen.Aktif = _indeks;
        _segmen.Terjawab = JumlahTerjawab();

        _chipCounter.Text = $"Soal {_indeks + 1} dari {_soal.Count}";
        _chipCounter.Invalidate();

        _chipSoal.Text = $"SOAL {_indeks + 1} · {JenisSoal(pertanyaan)}";
        _chipSoal.Invalidate();

        _lblPertanyaan.Text = pertanyaan.Teks;

        _btnSebelumnya.Enabled = _indeks > 0;
        _btnBerikutnya.Text = terakhir ? "Lihat hasil" : "Soal berikutnya";
        _btnBerikutnya.IkonJenis = terakhir ? JenisIkon.Centang : JenisIkon.PanahKanan;
        _btnBerikutnya.Invalidate();

        var pilihan = PilihanDari(pertanyaan);
        if (pilihan.Count > 0)
            BangunOpsi(pilihan, _jawaban[_indeks]);
        else
            BangunIsian(_jawaban[_indeks]);
    }

    private void BangunOpsi(List<(string Huruf, string Teks, string Nilai)> pilihan, string? terpilih)
    {
        const int gap = 28;
        int lebarKolom = (KontenLebar - gap) / 2;

        for (int i = 0; i < pilihan.Count; i++)
        {
            var (huruf, teks, nilai) = pilihan[i];
            int kolom = i % 2;
            int baris = i / 2;

            var opsi = new OpsiJawaban
            {
                Location = new Point(KontenX + kolom * (lebarKolom + gap), OpsiY + baris * (64 + 16)),
                Size = new Size(lebarKolom, 64),
                Huruf = huruf,
                Text = teks,
                WarnaSekitar = Tema.LatarHalaman,
            };
            opsi.Click += (_, _) => PilihOpsi(nilai);

            _opsi.Add(opsi);
            _nilaiOpsi.Add(nilai);
            _dinamis.Add(opsi);
            Controls.Add(opsi);
        }

        if (!string.IsNullOrEmpty(terpilih))
            TandaiTerpilih(terpilih);
    }

    private void BangunIsian(string? nilai)
    {
        _kotakIsian = new TextBox
        {
            Location = new Point(KontenX, OpsiY),
            Size = new Size(KontenLebar, 42),
            Font = Tema.Isi(20),
            BorderStyle = BorderStyle.FixedSingle,
            PlaceholderText = "Tulis jawabanmu di sini…",
        };

        if (!string.IsNullOrEmpty(nilai))
            _kotakIsian.Text = nilai;

        _kotakIsian.TextChanged += (_, _) =>
        {
            if (_indeks >= 0 && _indeks < _jawaban.Length)
                _jawaban[_indeks] = _kotakIsian.Text;

            _segmen.Terjawab = JumlahTerjawab();
        };

        _dinamis.Add(_kotakIsian);
        Controls.Add(_kotakIsian);
    }

    private void BersihkanDinamis()
    {
        foreach (var kendali in _dinamis)
        {
            Controls.Remove(kendali);
            kendali.Dispose();
        }

        _dinamis.Clear();
        _opsi.Clear();
        _nilaiOpsi.Clear();
        _kotakIsian = null;
    }

    private void PilihOpsi(string nilai)
    {
        if (_indeks < 0 || _indeks >= _jawaban.Length)
            return;

        _jawaban[_indeks] = nilai;
        TandaiTerpilih(nilai);
        _segmen.Terjawab = JumlahTerjawab();
    }

    private void TandaiTerpilih(string nilai)
    {
        for (int i = 0; i < _opsi.Count; i++)
        {
            _opsi[i].Keadaan = string.Equals(_nilaiOpsi[i], nilai, StringComparison.OrdinalIgnoreCase)
                ? KeadaanOpsi.Dipilih
                : KeadaanOpsi.Default;
            _opsi[i].Invalidate();
        }
    }

    // ---------------------------------------------------------------- Navigasi soal

    private void Mundur()
    {
        if (_indeks > 0)
            Tampilkan(_indeks - 1);
    }

    private void Maju()
    {
        if (_soal.Count == 0)
            return;

        if (string.IsNullOrWhiteSpace(_jawaban[_indeks]))
        {
            MessageBox.Show(this, "Pilih atau isi jawaban dulu ya.", "Belum dijawab",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_indeks == _soal.Count - 1)
        {
            Selesaikan();
            return;
        }

        Tampilkan(_indeks + 1);
    }

    // ---------------------------------------------------------------- Penyelesaian

    private void Selesaikan()
    {
        int kosong = Array.FindIndex(_jawaban, j => string.IsNullOrWhiteSpace(j));
        if (kosong >= 0)
        {
            MessageBox.Show(this, $"Masih ada soal yang belum dijawab (soal {kosong + 1}).",
                "Belum lengkap", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            Tampilkan(kosong);
            return;
        }

        var rekap = new List<JawabanKuis>();
        for (int i = 0; i < _soal.Count; i++)
        {
            var pertanyaan = _soal[i];
            string jawaban = _jawaban[i] ?? string.Empty;

            rekap.Add(new JawabanKuis(
                i + 1,
                pertanyaan.Teks,
                jawaban,
                pertanyaan.DapatkanJawabanBenar(),
                pertanyaan.PeriksaJawaban(jawaban),
                pertanyaan.Penjelasan));
        }

        var (benarMini, totalMini) = _konteks.Progres.MuatKuisMini(_level.NomorLevel);
        var hasil = new HasilEvaluasi(_level.NomorLevel, _level.Judul, rekap, benarMini, totalMini);

        _konteks.Progres.SimpanKuisFinal(_level.NomorLevel, hasil.JumlahBenar, hasil.JumlahSoal);

        using var formHasil = new FormHasil(_konteks, _level, hasil);
        var pilihan = formHasil.ShowDialog(this);

        if (pilihan == DialogResult.Retry)
        {
            Array.Clear(_jawaban);
            Tampilkan(0);
            return;
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    // ---------------------------------------------------------------- Data soal

    private static string JenisSoal(Pertanyaan pertanyaan) => pertanyaan switch
    {
        BenarSalah => "BENAR / SALAH",
        IsianSingkat => "ISIAN SINGKAT",
        _ => "PILIHAN GANDA",
    };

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

    private int JumlahTerjawab()
    {
        int jumlah = 0;
        foreach (var jawaban in _jawaban)
        {
            if (!string.IsNullOrWhiteSpace(jawaban))
                jumlah++;
        }

        return jumlah;
    }

    /// <summary>Kanvas ilustrasi sistem organ yang menyertai tiap soal.</summary>
    private sealed class KanvasSoal : KontrolDasar
    {
        private const int Dasar = 150;

        public KanvasSoal()
        {
            DoubleBuffered = true;
        }

        public JenisSistem Jenis { get; set; }

        public Color WarnaIsi { get; set; } = Color.White;

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            Tema.GambarBulat(g, kotak, Tema.RadiusKartu, WarnaIsi);

            int sisi = Math.Min(Dasar, Math.Min(Width, Height) - 16);
            var area = new Rectangle((Width - sisi) / 2, (Height - sisi) / 2, sisi, sisi);
            Ilustrasi.Gambar(g, Jenis, area);
        }
    }
}
