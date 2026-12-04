using System.Drawing.Drawing2D;

namespace Aplikasi.Tampilan;

/// <summary>Kotak bersudut tumpul berisi huruf atau ikon (mis. logo mark "A" dan badge kecil).</summary>
public class KotakIkon : KontrolDasar
{
    public KotakIkon()
    {
        WarnaIsi = Tema.Primer;
        WarnaKonten = Color.White;
        Radius = Tema.RadiusKecil;
    }

    public Color WarnaIsi { get; set; }

    public Color WarnaKonten { get; set; }

    public Color? WarnaGaris { get; set; }

    public int Radius { get; set; }

    public string Huruf { get; set; } = string.Empty;

    public Font? FontHuruf { get; set; }

    public JenisIkon IkonJenis { get; set; } = JenisIkon.TidakAda;

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        Tema.GambarBulat(g, kotak, Radius, WarnaIsi, WarnaGaris, 2f);

        if (IkonJenis != JenisIkon.TidakAda)
        {
            int d = (int)(Math.Min(Width, Height) * 0.6);
            Ikon.Gambar(g, IkonJenis, new Rectangle((Width - d) / 2, (Height - d) / 2, d, d), WarnaKonten, 2.2f);
        }
        else if (!string.IsNullOrEmpty(Huruf))
        {
            TextRenderer.DrawText(
                g, Huruf, FontHuruf ?? Tema.Judul(30), kotak, WarnaKonten,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
    }
}

public enum KeadaanLangkah
{
    Selesai,
    Sekarang,
    Terkunci,
}

/// <summary>Butir langkah (Step Item) pada side panel halaman materi.</summary>
public class LangkahItem : KontrolDasar
{
    private KeadaanLangkah _keadaan = KeadaanLangkah.Terkunci;

    public LangkahItem()
    {
        Height = 75;
    }

    public KeadaanLangkah Keadaan
    {
        get => _keadaan;
        set { _keadaan = value; Invalidate(); }
    }

    public string Judul { get; set; } = "Langkah";

    public string Keterangan { get; set; } = "Keterangan";

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));

        Color isi;
        Color? garis = null;
        Color warnaBadge;
        Color warnaBadgeKonten;
        JenisIkon ikon;
        Color warnaJudul = Tema.TeksUtama;
        Color warnaSub = Tema.TeksSekunder;

        switch (_keadaan)
        {
            case KeadaanLangkah.Selesai:
                isi = Tema.LatarBenar;
                warnaBadge = Tema.Benar;
                warnaBadgeKonten = Color.White;
                ikon = JenisIkon.Centang;
                break;
            case KeadaanLangkah.Sekarang:
                isi = Tema.TealLembut;
                garis = Tema.Primer;
                warnaBadge = Tema.Primer;
                warnaBadgeKonten = Color.White;
                ikon = JenisIkon.Play;
                break;
            default:
                isi = Tema.NetralTerang;
                warnaBadge = Color.White;
                warnaBadgeKonten = Tema.IkonTerkunci;
                ikon = JenisIkon.Lock;
                warnaJudul = Tema.TeksSekunder;
                warnaSub = Tema.IkonTerkunci;
                break;
        }

        Tema.GambarBulat(g, kotak, Tema.RadiusTombol, isi, garis, 2f);

        int d = 44;
        var badge = new Rectangle(12, (Height - d) / 2, d, d);
        using (var kuas = new SolidBrush(warnaBadge))
            g.FillEllipse(kuas, badge);
        Ikon.Gambar(g, ikon, new Rectangle(badge.X + 12, badge.Y + 12, 20, 20), warnaBadgeKonten, 2.2f);

        int x = badge.Right + 12;
        int lebar = Width - x - 16;

        int judulH = 27;
        int subH = Math.Max(22, Height - judulH - 26);
        int atas = Math.Max(6, (Height - (judulH + 2 + subH)) / 2);

        TextRenderer.DrawText(
            g, Judul, Tema.IsiTebal(19), new Rectangle(x, atas, lebar, judulH), warnaJudul,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        TextRenderer.DrawText(
            g, Keterangan, Tema.Isi(16), new Rectangle(x, atas + judulH + 2, lebar, subH), warnaSub,
            TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak);
    }
}

/// <summary>Baris rekap jawaban pada layar Hasil (status + chip soal + judul + penjelasan).</summary>
public class BarisRekap : KontrolDasar
{
    public BarisRekap()
    {
        Height = 75;
    }

    public string Chip { get; set; } = "SOAL 1";

    public string Judul { get; set; } = "Judul soal";

    private bool _benar = true;
    private string _penjelasan = string.Empty;

    public bool Benar
    {
        get => _benar;
        set { _benar = value; PerbaruiTinggi(); }
    }

    public string Penjelasan
    {
        get => _penjelasan;
        set { _penjelasan = value ?? string.Empty; PerbaruiTinggi(); }
    }

    /// <summary>Tinggi baris mengikuti isi: 75 px bila benar, 116 px bila salah + penjelasan.</summary>
    private void PerbaruiTinggi()
    {
        int tinggi = !_benar && !string.IsNullOrWhiteSpace(_penjelasan) ? 116 : 75;

        if (Height != tinggi)
            Height = tinggi;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        bool adaPenjelasan = !_benar && !string.IsNullOrWhiteSpace(_penjelasan);

        var kotak = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        Tema.GambarBulat(g, kotak, Tema.RadiusTombol, Color.White, Tema.NetralGaris, 1.5f);

        // Badge status
        var badge = new Rectangle(20, 16, 40, 40);
        using (var kuas = new SolidBrush(Benar ? Tema.LatarBenar : Tema.LatarSalah))
            g.FillEllipse(kuas, badge);
        Ikon.Gambar(
            g, Benar ? JenisIkon.Centang : JenisIkon.Silang,
            new Rectangle(badge.X + 9, badge.Y + 9, 22, 22),
            Benar ? Tema.Benar : Tema.Salah, 2.2f);

        int x = badge.Right + 16;
        int lebar = Width - x - 20;

        // Chip soal
        var ukuranChip = TextRenderer.MeasureText(g, Chip, Tema.IsiTebal(14), new Size(int.MaxValue, 18), TextFormatFlags.NoPadding);
        var chip = new Rectangle(x, badge.Y, ukuranChip.Width + 16, 26);
        Tema.GambarBulat(g, chip, Tema.RadiusKecil, Tema.NetralTerang);
        TextRenderer.DrawText(g, Chip, Tema.IsiTebal(14), chip, Tema.TeksSekunder,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        TextRenderer.DrawText(
            g, Judul, Tema.IsiTebal(19),
            new Rectangle(chip.Right + 12, badge.Y, lebar - (chip.Width + 12), 27), Tema.TeksUtama,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

        if (adaPenjelasan)
        {
            var panel = new Rectangle(x, badge.Bottom + 8, lebar, 46);
            Tema.GambarBulat(g, panel, Tema.RadiusKecil, Tema.LatarPenjelasan);
            Ikon.Gambar(g, JenisIkon.Lampu, new Rectangle(panel.X + 12, panel.Y + 13, 20, 20), Tema.Bintang, 2f);
            TextRenderer.DrawText(
                g, Penjelasan, Tema.Isi(16),
                new Rectangle(panel.X + 40, panel.Y + 4, panel.Width - 52, panel.Height - 8), Tema.TeksUtama,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }
    }
}

/// <summary>Deret segmen nomor soal sebagai penanda kemajuan kuis final.</summary>
public class SegmenProgres : KontrolDasar
{
    private int _jumlah = 10;
    private int _terjawab;
    private int _aktif;

    public SegmenProgres()
    {
        Height = 10;
    }

    public int Jumlah
    {
        get => _jumlah;
        set { _jumlah = Math.Max(1, value); Invalidate(); }
    }

    /// <summary>Banyak soal yang sudah dijawab (diwarnai hijau).</summary>
    public int Terjawab
    {
        get => _terjawab;
        set { _terjawab = Math.Clamp(value, 0, _jumlah); Invalidate(); }
    }

    /// <summary>Indeks soal yang sedang ditampilkan (diwarnai aksen).</summary>
    public int Aktif
    {
        get => _aktif;
        set { _aktif = Math.Clamp(value, 0, _jumlah - 1); Invalidate(); }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        int gap = 8;
        int lebar = Math.Max(4, (Width - (_jumlah - 1) * gap) / _jumlah);

        for (int i = 0; i < _jumlah; i++)
        {
            var kotak = new Rectangle(i * (lebar + gap), 0, lebar, Height);
            Color warna = i == _aktif ? Tema.Aksen
                : i < _terjawab ? Tema.Primer
                : Tema.NetralGaris;
            Tema.GambarBulat(g, kotak, Height / 2, warna);
        }
    }
}
