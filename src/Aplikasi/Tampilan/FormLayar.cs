using System.Drawing.Drawing2D;

namespace Aplikasi.Tampilan;

/// <summary>
/// Kerangka layar ANATOMIA: ukuran tetap 1366 × 768 sesuai desain Figma,
/// ditambah pembantu tata letak (judul, tombol, header) agar tiap form konsisten.
/// </summary>
public abstract class FormLayar : Form
{
    public const int Lebar = 1366;
    public const int Tinggi = 768;

    protected FormLayar()
    {
        AutoScaleMode = AutoScaleMode.None;
        ClientSize = new Size(Lebar, Tinggi);
        // MinimumSize mencakup bingkai jendela, sehingga area klien tidak lebih kecil dari desain.
        MinimumSize = new Size(Lebar + 16, Tinggi + 39);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Tema.LatarHalaman;
        Font = Tema.Isi(16);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        DoubleBuffered = true;
    }

    /// <summary>Label teks sederhana dengan latar transparan (mengikuti gambar induknya).</summary>
    protected static Label Teks(
        string teks,
        Font font,
        Color warna,
        int x,
        int y,
        int lebar,
        int tinggi,
        ContentAlignment rata = ContentAlignment.MiddleLeft)
    {
        return new Label
        {
            Text = teks,
            Font = font,
            ForeColor = warna,
            BackColor = Color.Transparent,
            Location = new Point(x, y),
            Size = new Size(lebar, tinggi),
            TextAlign = rata,
            AutoSize = false,
        };
    }

    /// <summary>Membuat tombol bergaya ANATOMIA.</summary>
    protected static Tombol TombolBaru(
        string teks,
        GayaTombol gaya,
        JenisIkon ikon,
        int x,
        int y,
        int lebar,
        int tinggi = 48,
        Color? sekitar = null)
    {
        return new Tombol
        {
            Text = teks,
            Gaya = gaya,
            IkonJenis = ikon,
            Location = new Point(x, y),
            Size = new Size(lebar, tinggi),
            WarnaSekitar = sekitar ?? Tema.LatarHalaman,
        };
    }

    /// <summary>Panel header berwarna tinta (navy) dengan garis pemisah halus di bawahnya.</summary>
    protected static Panel BuatHeader(int tinggi)
    {
        var header = new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(Lebar, tinggi),
            BackColor = Tema.Header,
        };

        // Garis tipis sebagai pemisah lembut antara header dan isi halaman.
        header.Controls.Add(new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 2,
            BackColor = Tema.Primer,
        });

        return header;
    }

    /// <summary>Lingkaran kecil penanda warna organ di header (mis. merah = peredaran darah).</summary>
    protected static Lencana TitikHeader(int x, int y, Color warna)
    {
        return new Lencana
        {
            Location = new Point(x, y),
            Size = new Size(14, 14),
            WarnaIsi = warna,
            WarnaSekitar = Tema.Header,
        };
    }

    /// <summary>Menampilkan bantuan singkat dalam dialog bergaya ANATOMIA (bukan kotak standar Windows).</summary>
    protected void TampilkanBantuan(string judul, string isi)
    {
        using var dialog = new DialogBantuan(judul, isi);
        dialog.ShowDialog(this);
    }
}

/// <summary>
/// Dialog bantuan tanpa bingkai jendela bawaan: kartu putih bersudut tumpul dengan
/// aksen merah tipis di atas judul, agar selaras dengan tampilan "atlas medis".
/// </summary>
public class DialogBantuan : Form
{
    private const int Sudut = 18;

    private readonly string _judul;
    private readonly string _isi;

    public DialogBantuan(string judul, string isi)
    {
        _judul = judul;
        _isi = isi;

        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        BackColor = Color.White;
        ClientSize = new Size(620, 384);
        DoubleBuffered = true;
        KeyPreview = true;
        Font = Tema.Isi(16);

        var tombol = new Tombol
        {
            Text = "Mengerti",
            Gaya = GayaTombol.Primer,
            Size = new Size(170, 46),
            Location = new Point((ClientSize.Width - 170) / 2, ClientSize.Height - 78),
            WarnaSekitar = Color.White,
        };
        tombol.Click += (_, _) => Close();
        Controls.Add(tombol);

        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
        Resize += (_, _) => PerbaruiBentuk();
        PerbaruiBentuk();
    }

    private void PerbaruiBentuk()
    {
        using var jalur = Tema.JalurBulat(new Rectangle(0, 0, Width, Height), Sudut);
        Region = new Region(jalur);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        using (var pena = new Pen(Tema.NetralGaris, 1f))
        using (var jalur = Tema.JalurBulat(new Rectangle(0, 0, Width - 1, Height - 1), Sudut))
            g.DrawPath(pena, jalur);

        using (var kuas = new SolidBrush(Tema.Aksen))
            g.FillRectangle(kuas, 40, 44, 44, 4);

        TextRenderer.DrawText(
            g, _judul, Tema.JudulTebal(30),
            new Rectangle(40, 60, Width - 80, 42), Tema.TeksUtama,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

        TextRenderer.DrawText(
            g, _isi, Tema.Isi(17),
            new Rectangle(40, 114, Width - 80, Height - 114 - 96), Tema.TeksSekunder,
            TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak);

        base.OnPaint(e);
    }
}
