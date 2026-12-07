using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Logika.Anatomia3D;

namespace Aplikasi.Tampilan;

/// <summary>Argumen saat penanda bagian organ diklik pada kanvas 3D.</summary>
public sealed class PenandaDiklikEventArgs : EventArgs
{
    public PenandaDiklikEventArgs(string nama, string keterangan)
    {
        Nama = nama;
        Keterangan = keterangan;
    }

    public string Nama { get; }

    public string Keterangan { get; }
}

/// <summary>
/// Kanvas ilustrasi organ. Mode 3D menampilkan model yang dapat diputar dengan menyeret mouse
/// beserta penanda bagian penting (klik untuk menyorot bagian); mode 2D menampilkan berkas PNG organ atau ilustrasi vektor.
/// </summary>
public sealed class KanvasOrgan : KontrolDasar
{
    private const int Dasar = 420;
    private const float Sensitivitas = 0.011f;
    private const int ToleransiPenanda = 16;
    private const int ToleransiKlik = 4;
    private const int TinggiChip = 30;
    private const float JariJariModel = 262f;
    private const int BatasKiriLabel = 332;

    private readonly PerenderOrgan _perender = new();
    private readonly List<(PointF Posisi, int Bagian)> _penandaLayar = new();
    private readonly List<Rectangle> _chip = new();

    private ModelOrgan3D? _model;
    private HasilRender? _hasil;
    private Bitmap? _gambar;
    private bool _perluRender = true;
    private float _zoom = 1f;
    private bool _mode3D;
    private bool _tekan;
    private bool _seret;
    private Point _titikAwal;
    private Point _titikSeret;
    private int _terpilih = -1;

    public KanvasOrgan()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.Selectable, true); // agar roda mouse bisa dipakai untuk zoom
    }

    public JenisSistem Jenis { get; set; }

    /// <summary>Berkas gambar organ untuk mode 2D (mis. "Images/lambung.png").</summary>
    public string? GambarPath { get; set; }

    public Color WarnaIsi { get; set; } = Color.White;

    public Color WarnaPenanda { get; set; } = Tema.Aksen;

    /// <summary>Model 3D organ terpilih. Bila <c>null</c>, hanya tampilan 2D yang tersedia.</summary>
    public ModelOrgan3D? Model
    {
        get => _model;
        set
        {
            _model = value;
            _terpilih = -1;
            PerbaruiKursor();
            GambarUlang();
        }
    }

    /// <summary>True = pengguna memilih mode 3D (tetap butuh model tersedia agar benar-benar aktif).</summary>
    public bool Mode3D
    {
        get => _mode3D;
        set
        {
            _mode3D = value;
            PerbaruiKursor();
            Invalidate();
        }
    }

    public float Zoom
    {
        get => _zoom;
        set { _zoom = Math.Clamp(value, 0.6f, 1.8f); GambarUlang(); }
    }

    /// <summary>Dipicu saat pengguna mengklik penanda bagian pada organ 3D.</summary>
    public event EventHandler<PenandaDiklikEventArgs>? PenandaDiklik;

    /// <summary>Mengembalikan zoom dan sudut putar ke keadaan awal.</summary>
    public void ResetTampilan()
    {
        _zoom = 1f;
        _model?.ResetRotasi();
        _terpilih = -1;
        GambarUlang();
    }

    private bool ModeAktif => _mode3D && _model is not null;

    private void GambarUlang()
    {
        _perluRender = true;
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        Tema.GambarBulat(g, kotak, Tema.RadiusKartu, WarnaIsi);

        if (ModeAktif)
        {
            GambarModel3D(g);
            return;
        }

        _penandaLayar.Clear();

        int sisi = (int)(Dasar * _zoom);
        int cx = Width / 2 + 70;
        int cy = Height / 2 + 10;
        var area = new Rectangle(cx - sisi / 2, cy - sisi / 2, sisi, sisi);

        Ilustrasi.GambarOrgan(g, GambarPath, Jenis, area);
    }

    private void GambarModel3D(Graphics g)
    {
        if (_perluRender || _gambar is null || _gambar.Size != Size)
            RenderModel();

        g.DrawImageUnscaled(_gambar!, 0, 0);
        GambarPenanda(g);

        TextRenderer.DrawText(g, "Model: BodyParts3D © DBCLS · HuBMAP (CC BY 4.0)", Tema.Isi(12),
            new Rectangle(Width - 380, Height - 28, 364, 20), Tema.TeksSekunder,
            TextFormatFlags.Right | TextFormatFlags.NoPadding);
    }

    private void RenderModel()
    {
        // Pusat digeser ke kanan agar organ tidak tertutup daftar hotspot.
        var pengaturan = new PengaturanRender(
            Math.Max(1, Width), Math.Max(1, Height),
            Width / 2f + 168f, Height / 2f + 6f, JariJariModel * _zoom,
            _seret ? 1 : 2, // saat diseret digambar cepat, setelah dilepas dihaluskan
            _terpilih);

        _hasil = _perender.Render(_model!, pengaturan);

        _gambar?.Dispose();
        _gambar = new Bitmap(_hasil.Lebar, _hasil.Tinggi, PixelFormat.Format32bppArgb);
        var data = _gambar.LockBits(new Rectangle(Point.Empty, _gambar.Size), ImageLockMode.WriteOnly, _gambar.PixelFormat);
        try
        {
            var piksel = _hasil.Piksel.ToArray();
            Marshal.Copy(piksel, 0, data.Scan0, piksel.Length);
        }
        finally
        {
            _gambar.UnlockBits(data);
        }

        _perluRender = false;
    }

    private void GambarPenanda(Graphics g)
    {
        _penandaLayar.Clear();
        _chip.Clear();
        if (_hasil is null || _model is null)
            return;

        var font = Tema.IsiTebal(15);

        // Bagian terpilih digambar terakhir agar labelnya berada paling atas.
        foreach (var penanda in _hasil.Penanda.OrderBy(p => p.Bagian == _terpilih))
        {
            var titik = new PointF(penanda.Posisi.X, penanda.Posisi.Y);
            _penandaLayar.Add((titik, penanda.Bagian));
            bool terpilih = penanda.Bagian == _terpilih;

            if (!penanda.Tampak)
            {
                using var samar = new Pen(Color.FromArgb(150, WarnaPenanda), 2f);
                g.DrawEllipse(samar, titik.X - 5f, titik.Y - 5f, 10f, 10f);
                continue;
            }

            var warna = terpilih ? Tema.Aksen : WarnaPenanda;
            var nama = _model.Bagian[penanda.Bagian].Nama;
            int lebarChip = TextRenderer.MeasureText(g, nama, font).Width + 22;

            bool keKiri = titik.X < _hasil.Lebar / 2f + 168f;
            if (titik.X > Width - (lebarChip + 44))
                keKiri = true;

            var chip = CariTempatChip(titik, lebarChip, keKiri);
            var ujung = new PointF(keKiri ? chip.Right : chip.Left, chip.Top + chip.Height / 2f);

            using (var pena = new Pen(warna, 2f))
                g.DrawLine(pena, titik, ujung);

            Tema.GambarBulat(g, chip, TinggiChip / 2, terpilih ? Tema.Aksen : Color.White, terpilih ? null : warna, 2f);
            TextRenderer.DrawText(g, nama, font, chip,
                terpilih ? Color.White : Tema.TeksUtama,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            var bulat = new RectangleF(titik.X - 6f, titik.Y - 6f, 12f, 12f);
            using (var kuas = new SolidBrush(warna))
                g.FillEllipse(kuas, bulat);
            using (var pena = new Pen(Color.White, 2.5f))
                g.DrawEllipse(pena, bulat);
        }
    }

    /// <summary>Mencari posisi label di samping penanda yang tidak menimpa label lain.</summary>
    private Rectangle CariTempatChip(PointF titik, int lebar, bool keKiri)
    {
        const int jarak = 34;
        int x = (int)(keKiri ? titik.X - jarak - lebar : titik.X + jarak);
        // Sisi kiri kanvas ditempati daftar hotspot, sudut kanan atas ditempati tombol zoom.
        x = Math.Clamp(x, BatasKiriLabel, Math.Max(BatasKiriLabel, Width - lebar - 4));
        int batasAtas = x + lebar > Width - 76 ? 172 : 12;
        int batasBawah = Math.Max(batasAtas, Height - TinggiChip - 36);
        var chip = new Rectangle(x, 0, lebar, TinggiChip);

        for (int langkah = 0; langkah < 24; langkah++)
        {
            int geser = (langkah + 1) / 2 * (TinggiChip + 4) * (langkah % 2 == 0 ? 1 : -1);
            chip.Y = Math.Clamp((int)titik.Y - TinggiChip / 2 + geser, batasAtas, batasBawah);
            if (!_chip.Any(lain => lain.IntersectsWith(chip)))
                break;
        }

        _chip.Add(chip);
        return chip;
    }

    /// <summary>Bagian organ di bawah kursor: lewat penanda, labelnya, atau permukaannya; -1 bila tidak ada.</summary>
    private int CariBagian(Point posisi)
    {
        foreach (var p in _penandaLayar)
        {
            float dx = p.Posisi.X - posisi.X;
            float dy = p.Posisi.Y - posisi.Y;
            if (dx * dx + dy * dy <= (float)ToleransiPenanda * ToleransiPenanda)
                return p.Bagian;
        }

        return _hasil?.BagianPada(posisi.X, posisi.Y) ?? -1;
    }

    private void Pilih(int bagian)
    {
        _terpilih = bagian == _terpilih ? -1 : bagian;
        if (_terpilih >= 0 && _model is not null)
        {
            var terpilih = _model.Bagian[_terpilih];
            PenandaDiklik?.Invoke(this, new PenandaDiklikEventArgs(terpilih.Nama, terpilih.Keterangan));
        }

        GambarUlang();
    }

    private void PerbaruiKursor(Point? posisi = null)
    {
        if (!ModeAktif)
        {
            Cursor = Cursors.Default;
            return;
        }

        if (_seret)
        {
            Cursor = Cursors.SizeAll;
            return;
        }

        Cursor = posisi is { } p && CariBagian(p) >= 0 ? Cursors.Hand : Cursors.SizeAll;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (ModeAktif && e.Button == MouseButtons.Left)
        {
            Focus();
            _tekan = true;
            _titikAwal = _titikSeret = e.Location;
        }

        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_tekan && !_seret &&
            (Math.Abs(e.X - _titikAwal.X) > ToleransiKlik || Math.Abs(e.Y - _titikAwal.Y) > ToleransiKlik))
        {
            _seret = true;
            Cursor = Cursors.SizeAll;
        }

        if (_seret && _model is not null)
        {
            float dx = e.X - _titikSeret.X;
            float dy = e.Y - _titikSeret.Y;
            _titikSeret = e.Location;

            _model.Putar(dx * Sensitivitas, dy * Sensitivitas);
            GambarUlang();
            return;
        }

        PerbaruiKursor(e.Location);
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (_tekan && ModeAktif)
        {
            if (_seret)
            {
                _seret = false;
                GambarUlang();
            }
            else
            {
                Pilih(CariBagian(e.Location));
            }
        }

        _tekan = _seret = false;
        PerbaruiKursor(e.Location);
        base.OnMouseUp(e);
    }

    protected override void OnMouseWheel(MouseEventArgs e)
    {
        if (ModeAktif)
            Zoom += e.Delta > 0 ? 0.1f : -0.1f;

        base.OnMouseWheel(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _gambar?.Dispose();

        base.Dispose(disposing);
    }
}
