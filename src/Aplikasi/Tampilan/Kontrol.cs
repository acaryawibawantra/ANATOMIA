using System.Drawing.Drawing2D;

namespace Aplikasi.Tampilan;

/// <summary>Bentuk dasar tambahan (bintang, dsb.).</summary>
public static class Bentuk
{
    public static void Bintang(Graphics g, RectangleF kotak, Color warna)
    {
        float cx = kotak.X + kotak.Width / 2f;
        float cy = kotak.Y + kotak.Height / 2f;
        float luar = Math.Min(kotak.Width, kotak.Height) / 2f;
        float dalam = luar * 0.42f;

        var titik = new PointF[10];
        for (int i = 0; i < 10; i++)
        {
            double sudut = -Math.PI / 2 + i * Math.PI / 5;
            float r = i % 2 == 0 ? luar : dalam;
            titik[i] = new PointF(cx + (float)(Math.Cos(sudut) * r), cy + (float)(Math.Sin(sudut) * r));
        }

        using var kuas = new SolidBrush(warna);
        g.FillPolygon(kuas, titik);
    }
}

/// <summary>Basis kontrol kustom dengan gambar ganda &amp; latar bersih.</summary>
public abstract class KontrolDasar : Control
{
    protected KontrolDasar()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.UserPaint |
            ControlStyles.ResizeRedraw,
            true);
        WarnaSekitar = Tema.LatarHalaman;
    }

    /// <summary>Warna latar di belakang sudut tumpul kontrol ini.</summary>
    public Color WarnaSekitar { get; set; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(WarnaSekitar);
    }
}

/// <summary>Panel berbentuk kartu bersudut tumpul dengan garis (dan bayangan opsional).</summary>
public class Kartu : Panel
{
    public Kartu()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        WarnaSekitar = Tema.LatarHalaman;
    }

    public Color WarnaSekitar { get; set; }

    public Color WarnaIsi { get; set; } = Color.White;

    public Color? WarnaGaris { get; set; } = Tema.NetralGaris;

    public float TebalGaris { get; set; } = 1.5f;

    public int Radius { get; set; } = Tema.RadiusKartu;

    public bool PakaiBayangan { get; set; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.Clear(WarnaSekitar);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        var isi = new Rectangle(1, 1, Math.Max(1, Width - 2), Math.Max(1, Height - 2));

        if (PakaiBayangan)
        {
            for (int i = 4; i >= 1; i--)
            {
                var lapis = new Rectangle(isi.X - i + 1, isi.Y + i - 1, isi.Width + i, isi.Height + i - 1);
                using var jalur = Tema.JalurBulat(lapis, Radius);
                using var kuas = new SolidBrush(Color.FromArgb(3, Tema.WarnaBayangan));
                g.FillPath(kuas, jalur);
            }
        }

        Tema.GambarBulat(g, isi, Radius, WarnaIsi, WarnaGaris, TebalGaris);
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        Invalidate();
    }
}

public enum GayaTombol
{
    Primer,
    Sekunder,
    Aksen,
    Terang,
}

/// <summary>Tombol bergaya ANATOMIA (sudut tumpul, ikon opsional, label tebal).</summary>
public class Tombol : Button
{
    private bool _hover;
    private bool _tekan;

    public Tombol()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        UseVisualStyleBackColor = false;
        Font = Tema.IsiExtra(18);
        WarnaSekitar = Tema.LatarHalaman;
        ForeColor = Tema.TeksUtama;
        Height = 48;
    }

    public GayaTombol Gaya { get; set; } = GayaTombol.Primer;

    public JenisIkon IkonJenis { get; set; } = JenisIkon.TidakAda;

    public int Radius { get; set; } = Tema.RadiusTombol;

    public Color WarnaSekitar { get; set; }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        pevent.Graphics.Clear(WarnaSekitar);
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }

    protected override void OnMouseLeave(EventArgs e) { _hover = false; _tekan = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseDown(MouseEventArgs mevent) { _tekan = true; Invalidate(); base.OnMouseDown(mevent); }

    protected override void OnMouseUp(MouseEventArgs mevent) { _tekan = false; Invalidate(); base.OnMouseUp(mevent); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        var (isi, garis, warnaTeks) = Palet();

        if (!Enabled)
        {
            isi = Tema.NetralTerang;
            garis = Tema.NetralGaris;
            warnaTeks = Tema.IkonTerkunci;
        }
        else if (_tekan)
            isi = Gelapkan(isi, 0.9f);
        else if (_hover)
            isi = Gelapkan(isi, 0.95f);

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        Tema.GambarBulat(g, kotak, Radius, isi, garis, 2f);

        // Susun ikon + label di tengah.
        int ukuranIkon = 20;
        int gap = 8;
        bool adaIkon = IkonJenis != JenisIkon.TidakAda;
        var ukuranTeks = TextRenderer.MeasureText(g, Text, Font, new Size(int.MaxValue, Height), TextFormatFlags.NoPadding);
        int total = ukuranTeks.Width + (adaIkon ? ukuranIkon + gap : 0);
        int x = (Width - total) / 2;
        int tengah = Height / 2;

        if (adaIkon)
        {
            var kotakIkon = new Rectangle(x, tengah - ukuranIkon / 2, ukuranIkon, ukuranIkon);
            Ikon.Gambar(g, IkonJenis, kotakIkon, warnaTeks);
            x += ukuranIkon + gap;
        }

        TextRenderer.DrawText(
            g, Text, Font,
            new Rectangle(x, 0, Math.Max(1, Width - x), Height),
            warnaTeks,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }

    private (Color Isi, Color? Garis, Color Teks) Palet()
    {
        return Gaya switch
        {
            GayaTombol.Sekunder => (Color.White, Tema.GarisSekunder, Tema.TeksUtama),
            GayaTombol.Aksen => (Tema.Aksen, (Color?)null, Color.White),
            GayaTombol.Terang => (Color.White, (Color?)null, Tema.TeksUtama),
            _ => (Tema.Primer, (Color?)null, Color.White),
        };
    }

    private static Color Gelapkan(Color c, float faktor)
        => Color.FromArgb(c.A, (int)(c.R * faktor), (int)(c.G * faktor), (int)(c.B * faktor));
}

/// <summary>Label kecil berbentuk pil (chip).</summary>
public class Chip : KontrolDasar
{
    public Chip()
    {
        Font = Tema.IsiTebal(14);
        WarnaIsi = Tema.NetralTerang;
        WarnaTeks = Tema.TeksSekunder;
    }

    public Color WarnaIsi { get; set; }

    public Color WarnaTeks { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        Tema.GambarBulat(g, kotak, Height / 2, WarnaIsi);

        TextRenderer.DrawText(
            g, Text, Font, new Rectangle(0, 0, Width, Height), WarnaTeks,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

/// <summary>Bilah kemajuan bersudut tumpul.</summary>
public class BilahProgres : KontrolDasar
{
    private double _nilai;

    public BilahProgres()
    {
        Height = 10;
        WarnaIsi = Tema.Primer;
        WarnaTrack = Tema.NetralTerang;
    }

    public double Nilai
    {
        get => _nilai;
        set { _nilai = Math.Clamp(value, 0, 1); Invalidate(); }
    }

    public Color WarnaIsi { get; set; }

    public Color WarnaTrack { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        var track = new Rectangle(0, 0, Math.Max(1, Width), Math.Max(1, Height));
        Tema.GambarBulat(g, track, Height / 2, WarnaTrack);

        int lebar = (int)(Width * _nilai);
        if (lebar > 1)
        {
            var isi = new Rectangle(0, 0, lebar, Height);
            Tema.GambarBulat(g, isi, Height / 2, WarnaIsi);
        }
    }
}

/// <summary>Deret bintang penilaian (terisi &amp; kosong).</summary>
public class BarisBintang : KontrolDasar
{
    private int _terisi;
    private int _jumlah = 3;

    public BarisBintang()
    {
        Ukuran = 28;
        WarnaPenuh = Tema.Bintang;
        WarnaKosong = Tema.BintangKosong;
    }

    public int Jumlah
    {
        get => _jumlah;
        set { _jumlah = Math.Max(1, value); Invalidate(); }
    }

    public int Terisi
    {
        get => _terisi;
        set { _terisi = Math.Clamp(value, 0, _jumlah); Invalidate(); }
    }

    public int Ukuran { get; set; }

    public int Jarak { get; set; } = 4;

    public Color WarnaPenuh { get; set; }

    public Color WarnaKosong { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        for (int i = 0; i < Jumlah; i++)
        {
            var kotak = new Rectangle(i * (Ukuran + Jarak), (Height - Ukuran) / 2, Ukuran, Ukuran);
            Bentuk.Bintang(g, kotak, i < _terisi ? WarnaPenuh : WarnaKosong);
        }
    }
}

public enum KeadaanOpsi
{
    Default,
    Dipilih,
    Benar,
    Salah,
    Redup,
}

/// <summary>Baris pilihan jawaban (badge huruf + teks + status benar/salah).</summary>
public class OpsiJawaban : KontrolDasar
{
    private KeadaanOpsi _keadaan = KeadaanOpsi.Default;
    private bool _hover;

    public OpsiJawaban()
    {
        Height = 64;
        Font = Tema.IsiSemi(22);
        Cursor = Cursors.Hand;
    }

    public string Huruf { get; set; } = "A";

    public KeadaanOpsi Keadaan
    {
        get => _keadaan;
        set { _keadaan = value; Invalidate(); }
    }

    public bool TampilkanStatus { get; set; }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }

    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        var (isi, garis, warnaBadge, warnaTeks) = Palet();
        if (_hover && _keadaan == KeadaanOpsi.Default)
            isi = Tema.LatarHalaman;

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        Tema.GambarBulat(g, kotak, Tema.RadiusTombol, isi, garis, 2f);

        // Badge huruf
        int d = 40;
        var badge = new Rectangle(12, (Height - d) / 2, d, d);
        using (var kuas = new SolidBrush(warnaBadge))
            g.FillEllipse(kuas, badge);

        TextRenderer.DrawText(
            g, Huruf, Tema.IsiExtra(18),
            new Rectangle(badge.X, badge.Y, badge.Width, badge.Height),
            warnaBadge == Color.White || warnaBadge == Tema.TealLembut ? Tema.Primer : Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        int sisaKanan = TampilkanStatus ? 48 : 12;
        TextRenderer.DrawText(
            g, Text, Font,
            new Rectangle(badge.Right + 16, 0, Math.Max(1, Width - badge.Right - 16 - sisaKanan), Height),
            warnaTeks,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        if (TampilkanStatus)
        {
            var ikon = _keadaan == KeadaanOpsi.Benar ? JenisIkon.Centang : JenisIkon.Silang;
            var warnaIkon = _keadaan == KeadaanOpsi.Benar ? Tema.Benar : Tema.Salah;
            Ikon.Gambar(g, ikon, new Rectangle(Width - 40, (Height - 24) / 2, 24, 24), warnaIkon, 2.4f);
        }
    }

    private (Color Isi, Color? Garis, Color Badge, Color Teks) Palet()
    {
        return _keadaan switch
        {
            KeadaanOpsi.Dipilih => (Tema.TealLembut, Tema.Primer, Tema.Primer, Tema.TeksUtama),
            KeadaanOpsi.Benar => (Tema.LatarBenar, Tema.Benar, Tema.Benar, Tema.TeksUtama),
            KeadaanOpsi.Salah => (Tema.LatarSalah, Tema.Salah, Tema.Salah, Tema.TeksUtama),
            KeadaanOpsi.Redup => (Color.White, Tema.NetralGaris, Tema.TealLembut, Tema.TeksSekunder),
            _ => (Color.White, Tema.NetralGaris, Tema.TealLembut, Tema.TeksUtama),
        };
    }
}

/// <summary>Pil hotspot bernomor untuk halaman materi.</summary>
public class Hotspot : KontrolDasar
{
    private bool _aktif;
    private bool _hover;

    public Hotspot()
    {
        Height = 36;
        Font = Tema.IsiTebal(19);
        Cursor = Cursors.Hand;
    }

    public string No { get; set; } = "1";

    public bool Aktif
    {
        get => _aktif;
        set { _aktif = value; Invalidate(); }
    }

    protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }

    protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        bool sorot = _aktif || _hover;
        Color isi = _aktif ? Tema.Aksen : Color.White;
        Color warnaTeks = _aktif ? Color.White : Tema.TeksUtama;

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        Tema.GambarBulat(g, kotak, kotak.Height / 2, isi, _aktif ? null : Tema.NetralGaris, 1.5f);

        int d = 28;
        var badge = new Rectangle(4, (Height - d) / 2, d, d);
        using (var kuas = new SolidBrush(_aktif ? Color.White : Tema.PilNomor))
            g.FillEllipse(kuas, badge);

        TextRenderer.DrawText(
            g, No, Tema.IsiTebal(14),
            new Rectangle(badge.X, badge.Y, badge.Width, badge.Height),
            _aktif ? Tema.Aksen : Color.White,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        TextRenderer.DrawText(
            g, Text, Font,
            new Rectangle(badge.Right + 8, 0, Math.Max(1, Width - badge.Right - 12), Height),
            warnaTeks,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

        _ = sorot;
    }
}

/// <summary>Toggle dua segmen (mis. 3D / 2D).</summary>
public class SegmenGanda : KontrolDasar
{
    private int _terpilih;

    public SegmenGanda()
    {
        Height = 48;
        Font = Tema.IsiExtra(18);
        Cursor = Cursors.Hand;
    }

    public string Kiri { get; set; } = "3D";

    public string Kanan { get; set; } = "2D";

    public int Terpilih
    {
        get => _terpilih;
        set { _terpilih = value == 1 ? 1 : 0; Invalidate(); }
    }

    public event EventHandler? TerpilihBerubah;

    protected override void OnMouseClick(MouseEventArgs e)
    {
        Terpilih = e.X < Width / 2 ? 0 : 1;
        TerpilihBerubah?.Invoke(this, EventArgs.Empty);
        base.OnMouseClick(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        var luar = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        Tema.GambarBulat(g, luar, luar.Height / 2, Color.White);

        int pad = 4;
        int lebar = (Width - pad * 2 - 4) / 2;
        var kiri = new Rectangle(pad, pad, lebar, Height - pad * 2);
        var kanan = new Rectangle(kiri.Right + 4, pad, lebar, Height - pad * 2);

        Segmen(g, kiri, Kiri, _terpilih == 0);
        Segmen(g, kanan, Kanan, _terpilih == 1);
    }

    private void Segmen(Graphics g, Rectangle kotak, string teks, bool aktif)
    {
        if (aktif)
            Tema.GambarBulat(g, kotak, kotak.Height / 2, Tema.Primer);

        TextRenderer.DrawText(
            g, teks, Font, kotak,
            aktif ? Color.White : Tema.TeksSekunder,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}

/// <summary>Lingkaran/lencana kecil berisi ikon atau huruf (mis. badge langkah).</summary>
public class Lencana : KontrolDasar
{
    public Lencana()
    {
        WarnaIsi = Tema.Primer;
        WarnaKonten = Color.White;
    }

    public Color WarnaIsi { get; set; }

    public Color WarnaKonten { get; set; }

    public JenisIkon IkonJenis { get; set; } = JenisIkon.TidakAda;

    public string Huruf { get; set; } = string.Empty;

    public Font? FontHuruf { get; set; }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        using (var kuas = new SolidBrush(WarnaIsi))
            g.FillEllipse(kuas, kotak);

        if (IkonJenis != JenisIkon.TidakAda)
        {
            int d = (int)(Math.Min(Width, Height) * 0.55);
            Ikon.Gambar(g, IkonJenis, new Rectangle((Width - d) / 2, (Height - d) / 2, d, d), WarnaKonten, 2.2f);
        }
        else if (!string.IsNullOrEmpty(Huruf))
        {
            TextRenderer.DrawText(
                g, Huruf, FontHuruf ?? Tema.IsiExtra(18), kotak, WarnaKonten,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}
