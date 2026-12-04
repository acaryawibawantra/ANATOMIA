using System.Drawing.Drawing2D;

namespace Aplikasi.Tampilan;

/// <summary>Kartu materi satu organ pada menu utama (ilustrasi, judul, level, progres, bintang, CTA).</summary>
public class KartuOrgan : KontrolDasar
{
    private bool _hover;

    public KartuOrgan()
    {
        Size = new Size(402, 367);
        Cursor = Cursors.Hand;
    }

    public string Judul { get; set; } = "Sistem Organ";

    public int NomorLevel { get; set; } = 1;

    public JenisSistem Jenis { get; set; } = JenisSistem.Pencernaan;

    public string ChipTeks { get; set; } = "BARU";

    public string TeksProgres { get; set; } = "Belum dimulai";

    public double Rasio { get; set; }

    public int BintangTerisi { get; set; }

    public int BintangJumlah { get; set; } = 3;

    public string TeksCta { get; set; } = "Mulai";

    public bool Terkunci { get; set; }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hover = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hover = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(WarnaSekitar);

        int pad = 16;
        var kartu = new Rectangle(1, 1, Math.Max(1, Width - 2), Math.Max(1, Height - 2));

        // Bayangan lunak + badan kartu
        for (int i = 4; i >= 1; i--)
        {
            var lapis = new Rectangle(kartu.X, kartu.Y + i, kartu.Width, kartu.Height);
            using var jalur = Tema.JalurBulat(lapis, Tema.RadiusKartu);
            using var kuas = new SolidBrush(Color.FromArgb(3, Tema.WarnaBayangan));
            g.FillPath(kuas, jalur);
        }

        Color isi = Terkunci ? Tema.NetralTerang : Color.White;
        Tema.GambarBulat(g, kartu, Tema.RadiusKartu, isi, Tema.NetralGaris, 1.5f);

        // Ilustrasi
        var areaIlustrasi = new Rectangle(pad, pad, Width - pad * 2, 190);
        using (var jalur = Tema.JalurBulat(areaIlustrasi, 12))
        using (var kuas = new SolidBrush(Ilustrasi.Latar(Jenis)))
            g.FillPath(kuas, jalur);

        int iw = 200;
        int ih = 160;
        Ilustrasi.Gambar(
            g, Jenis,
            new Rectangle(
                areaIlustrasi.X + (areaIlustrasi.Width - iw) / 2,
                areaIlustrasi.Y + (areaIlustrasi.Height - ih) / 2,
                iw, ih));

        if (Terkunci)
        {
            using var kuas = new SolidBrush(Color.FromArgb(168, WarnaSekitar));
            using var jalur = Tema.JalurBulat(areaIlustrasi, 12);
            g.FillPath(kuas, jalur);

            var lencana = new Rectangle(areaIlustrasi.Right - 80, areaIlustrasi.Bottom - 78, 64, 64);
            using (var kuasLingkar = new SolidBrush(Color.White))
                g.FillEllipse(kuasLingkar, lencana);
            Ikon.Gambar(g, JenisIkon.Lock, new Rectangle(lencana.X + 18, lencana.Y + 18, 28, 28), Tema.TeksSekunder, 2.2f);
        }
        else if (_hover)
        {
            using var pena = new Pen(Color.FromArgb(90, Tema.Primer), 2.5f);
            using var jalur = Tema.JalurBulat(areaIlustrasi, 12);
            g.DrawPath(pena, jalur);
        }

        // Badan kartu
        int y = areaIlustrasi.Bottom + 16;
        int x = pad + 4;
        int lebarIsi = Width - (pad + 4) * 2;

        // Baris judul
        TextRenderer.DrawText(
            g, Judul, Tema.Judul(24),
            new Rectangle(x, y, lebarIsi - 96, 30), Tema.TeksUtama,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        var warnaChip = Terkunci ? Color.White : Tema.TealLembut;
        var warnaChipTeks = Terkunci ? Tema.TeksSekunder : Tema.Primer;
        GambarChip(g, ChipTeks, new Rectangle(x + lebarIsi, y + 2, 0, 26), warnaChip, warnaChipTeks);

        // Progres
        y += 42;
        TextRenderer.DrawText(
            g, TeksProgres, Tema.Isi(16),
            new Rectangle(x, y, lebarIsi, 22), Tema.TeksSekunder,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        y += 30;
        var track = new Rectangle(x, y, lebarIsi, 10);
        Tema.GambarBulat(g, track, 5, Terkunci ? Tema.NetralGaris : Tema.NetralTerang);
        if (!Terkunci && Rasio > 0)
        {
            int w = (int)(lebarIsi * Math.Clamp(Rasio, 0, 1));
            if (w > 2)
                Tema.GambarBulat(g, new Rectangle(x, y, w, 10), 5, Tema.Primer);
        }

        // Footer: bintang + CTA
        y += 26;
        for (int i = 0; i < BintangJumlah; i++)
        {
            var bintang = new Rectangle(x + i * 32, y, 28, 28);
            Bentuk.Bintang(g, bintang, i < BintangTerisi ? Tema.Bintang : Tema.BintangKosong);
        }

        if (Terkunci)
        {
            var catatan = new Rectangle(x + lebarIsi - 240, y, 240, 24);
            Ikon.Gambar(g, JenisIkon.Lock, new Rectangle(catatan.Right - 228, catatan.Y + 2, 20, 20), Tema.IkonTerkunci, 2f);
            TextRenderer.DrawText(
                g, $"Selesaikan Level {NomorLevel} dulu", Tema.IsiExtra(16),
                new Rectangle(catatan.X, catatan.Y, catatan.Width - 24, catatan.Height), Tema.IkonTerkunci,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        }
        else
        {
            var ukuran = TextRenderer.MeasureText(g, TeksCta, Tema.IsiExtra(18), new Size(int.MaxValue, 24), TextFormatFlags.NoPadding);
            int lebarCta = ukuran.Width + 24;
            var cta = new Rectangle(x + lebarIsi - lebarCta, y, lebarCta, 24);
            TextRenderer.DrawText(
                g, TeksCta, Tema.IsiExtra(18),
                new Rectangle(cta.X, cta.Y, cta.Width - 24, cta.Height), Tema.Primer,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            Ikon.Gambar(g, JenisIkon.PanahKanan, new Rectangle(cta.Right - 20, cta.Y + 2, 20, 20), Tema.Primer, 2f);
        }
    }

    private static void GambarChip(Graphics g, string teks, Rectangle kanan, Color isi, Color warnaTeks)
    {
        var ukuran = TextRenderer.MeasureText(g, teks, Tema.IsiTebal(14), new Size(int.MaxValue, 18), TextFormatFlags.NoPadding);
        int lebar = ukuran.Width + 24;
        var kotak = new Rectangle(kanan.X - lebar, kanan.Y, lebar, kanan.Height);
        Tema.GambarBulat(g, kotak, kotak.Height / 2, isi);
        TextRenderer.DrawText(
            g, teks, Tema.IsiTebal(14), kotak, warnaTeks,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
    }
}
