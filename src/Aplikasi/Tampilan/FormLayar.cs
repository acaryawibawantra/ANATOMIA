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

    /// <summary>Panel header berwarna gelap (#0F4C5C).</summary>
    protected static Panel BuatHeader(int tinggi)
    {
        return new Panel
        {
            Location = new Point(0, 0),
            Size = new Size(Lebar, tinggi),
            BackColor = Tema.Header,
        };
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

    /// <summary>Menampilkan bantuan singkat di dalam aplikasi.</summary>
    protected void TampilkanBantuan(string judul, string isi)
    {
        MessageBox.Show(this, isi, judul, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
