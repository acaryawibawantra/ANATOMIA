using System.Drawing.Drawing2D;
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
/// beserta penanda bagian penting; mode 2D menampilkan berkas PNG organ atau ilustrasi vektor.
/// </summary>
public sealed class KanvasOrgan : KontrolDasar
{
    private const int Dasar = 420;
    private const float Sensitivitas = 0.011f;
    private const int ToleransiPenanda = 16;
    private const int TinggiChip = 30;

    private readonly List<(PointF Posisi, string Nama, string Keterangan)> _penandaLayar = new();

    private ModelOrgan3D? _model;
    private HasilProyeksi? _hasil;
    private float _zoom = 1f;
    private bool _mode3D;
    private bool _seret;
    private Point _titikSeret;
    private string? _penandaTerpilih;

    public KanvasOrgan()
    {
        DoubleBuffered = true;
    }

    public JenisSistem Jenis { get; set; }

    /// <summary>Berkas gambar organ untuk mode 2D (mis. "Images/lambung.png").</summary>
    public string? GambarPath { get; set; }

    public Color WarnaIsi { get; set; } = Color.White;

    public Color WarnaOrganGelap { get; set; } = Tema.Hex("#9A4E06");

    public Color WarnaOrganTerang { get; set; } = Tema.Hex("#F8C471");

    public Color WarnaPenanda { get; set; } = Tema.Aksen;

    /// <summary>Model 3D organ terpilih. Bila <c>null</c>, hanya tampilan 2D yang tersedia.</summary>
    public ModelOrgan3D? Model
    {
        get => _model;
        set
        {
            _model = value;
            _penandaTerpilih = null;
            PerbaruiKursor();
            Invalidate();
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
        set { _zoom = Math.Clamp(value, 0.6f, 1.8f); Invalidate(); }
    }

    /// <summary>Dipicu saat pengguna mengklik penanda bagian pada organ 3D.</summary>
    public event EventHandler<PenandaDiklikEventArgs>? PenandaDiklik;

    /// <summary>Mengembalikan zoom dan sudut putar ke keadaan awal.</summary>
    public void ResetTampilan()
    {
        _zoom = 1f;
        _model?.ResetRotasi();
        _penandaTerpilih = null;
        Invalidate();
    }

    private bool ModeAktif => _mode3D && _model is not null;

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
        // Skala & pusat diatur agar organ tidak terpotong di semua sudut putar
        // dan tidak tertutup daftar hotspot di sebelah kiri.
        float skala = Dasar * _zoom * 0.375f;
        float cx = Width / 2f + 168f;
        float cy = Height / 2f + 6f;

        _hasil = _model!.Proyeksikan(skala, cx, cy);

        foreach (var permukaan in _hasil.Permukaan)
        {
            var warna = WarnaIntensitas(permukaan.Intensitas);
            var titik = new PointF[permukaan.Titik.Length];
            for (int i = 0; i < titik.Length; i++)
                titik[i] = new PointF(permukaan.Titik[i].X, permukaan.Titik[i].Y);

            using var kuas = new SolidBrush(warna);
            g.FillPolygon(kuas, titik);

            // Garis sewarna menutup celah tipis antar-permukaan akibat anti-aliasing.
            using var pena = new Pen(warna, 1f);
            g.DrawPolygon(pena, titik);
        }

        _penandaLayar.Clear();
        GambarPenanda(g);
    }

    private void GambarPenanda(Graphics g)
    {
        if (_hasil is null)
            return;

        var font = Tema.IsiTebal(15);

        foreach (var penanda in _hasil.Penanda)
        {
            if (!penanda.Tampak)
                continue;

            var titik = new PointF(penanda.Posisi.X, penanda.Posisi.Y);
            _penandaLayar.Add((titik, penanda.Nama, penanda.Keterangan));

            bool terpilih = string.Equals(penanda.Nama, _penandaTerpilih, StringComparison.Ordinal);
            var warna = terpilih ? Tema.Aksen : WarnaPenanda;

            var ukuran = TextRenderer.MeasureText(g, penanda.Nama, font);
            int lebarChip = ukuran.Width + 22;

            bool keKiri = titik.X > Width - (lebarChip + 44);
            const int panjang = 26;
            var ujung = new PointF(titik.X + (keKiri ? -panjang : panjang), titik.Y);

            using (var pena = new Pen(warna, 2f))
                g.DrawLine(pena, titik.X, titik.Y, ujung.X, ujung.Y);

            int chipX = keKiri ? (int)ujung.X - lebarChip : (int)ujung.X;
            int chipY = Math.Clamp((int)ujung.Y - TinggiChip / 2, 4, Math.Max(4, Height - TinggiChip - 4));
            var chip = new Rectangle(chipX, chipY, lebarChip, TinggiChip);

            Tema.GambarBulat(g, chip, TinggiChip / 2, terpilih ? Tema.Aksen : Color.White, terpilih ? null : warna, 2f);
            TextRenderer.DrawText(g, penanda.Nama, font, chip,
                terpilih ? Color.White : Tema.TeksUtama,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            var bulat = new RectangleF(titik.X - 7f, titik.Y - 7f, 14f, 14f);
            using (var kuas = new SolidBrush(warna))
                g.FillEllipse(kuas, bulat);
            using (var pena = new Pen(Color.White, 2.5f))
                g.DrawEllipse(pena, bulat);
        }
    }

    private Color WarnaIntensitas(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        int r = (int)(WarnaOrganGelap.R + (WarnaOrganTerang.R - WarnaOrganGelap.R) * t);
        int hijau = (int)(WarnaOrganGelap.G + (WarnaOrganTerang.G - WarnaOrganGelap.G) * t);
        int b = (int)(WarnaOrganGelap.B + (WarnaOrganTerang.B - WarnaOrganGelap.B) * t);
        return Color.FromArgb(r, hijau, b);
    }

    private (PointF Posisi, string Nama, string Keterangan)? CariPenanda(Point posisi)
    {
        foreach (var p in _penandaLayar)
        {
            float dx = p.Posisi.X - posisi.X;
            float dy = p.Posisi.Y - posisi.Y;
            if (dx * dx + dy * dy <= (float)ToleransiPenanda * ToleransiPenanda)
                return p;
        }

        return null;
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

        Cursor = posisi is { } p && CariPenanda(p).HasValue ? Cursors.Hand : Cursors.SizeAll;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (ModeAktif && e.Button == MouseButtons.Left)
        {
            var kena = CariPenanda(e.Location);
            if (kena is { } penanda)
            {
                _penandaTerpilih = penanda.Nama;
                PenandaDiklik?.Invoke(this, new PenandaDiklikEventArgs(penanda.Nama, penanda.Keterangan));
                Invalidate();
                return;
            }

            _seret = true;
            _titikSeret = e.Location;
            Cursor = Cursors.SizeAll;
        }

        base.OnMouseDown(e);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        if (_seret && _model is not null)
        {
            float dx = e.X - _titikSeret.X;
            float dy = e.Y - _titikSeret.Y;
            _titikSeret = e.Location;

            _model.Putar(dx * Sensitivitas, dy * Sensitivitas);
            Invalidate();
            return;
        }

        PerbaruiKursor(e.Location);
        base.OnMouseMove(e);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        _seret = false;
        PerbaruiKursor(e.Location);
        base.OnMouseUp(e);
    }
}
