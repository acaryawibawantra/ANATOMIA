using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Aplikasi.Tampilan;

/// <summary>
/// Design token ANATOMIA + pemuat font.
/// Palet "atlas medis": navy tinta sebagai struktur, kertas gading sebagai latar,
/// dan satu aksen merah sebagai penekanan. Judul memakai serif (nuansa buku anatomi),
/// isi memakai Nunito agar tetap ramah dibaca.
/// </summary>
public static class Tema
{
    // ---- Warna inti ----
    public static readonly Color LatarHalaman = Hex("#F5F2EC");
    public static readonly Color Header = Hex("#12293C");
    public static readonly Color Primer = Hex("#16324A");
    public static readonly Color Aksen = Hex("#C0392B");
    public static readonly Color Bintang = Hex("#D9A441");
    public static readonly Color NetralTerang = Hex("#EFEAE0");
    public static readonly Color NetralGaris = Hex("#E0D8CB");
    public static readonly Color Benar = Hex("#1E8A5B");
    public static readonly Color Salah = Hex("#B3261E");
    public static readonly Color TeksUtama = Hex("#17303F");
    public static readonly Color TeksSekunder = Hex("#5C6B78");
    public static readonly Color TealLembut = Hex("#E7EEF3");
    public static readonly Color GarisSekunder = Hex("#CFC6B8");
    public static readonly Color IkonTerkunci = Hex("#A2ABB4");
    public static readonly Color BintangKosong = Hex("#E1D8C9");
    public static readonly Color PilNomor = Hex("#12293C");
    public static readonly Color ChipDipilih = Hex("#F6E0DD");
    public static readonly Color Putih = Color.White;

    // Latar ilustrasi per sistem.
    public static readonly Color LatarPencernaan = Hex("#F4EAD8");
    public static readonly Color LatarPernapasan = Hex("#E3EDF2");
    public static readonly Color LatarJantung = Hex("#F3E1DE");

    // Warna organ pada ilustrasi vektor — nada "atlas", tidak menyala.
    public static readonly Color OrganPencernaan = Hex("#C0743C");
    public static readonly Color OrganPencernaanGelap = Hex("#9C5A28");
    public static readonly Color OrganPencernaanTerang = Hex("#E2B27C");
    public static readonly Color OrganPernapasan = Hex("#4A7C93");
    public static readonly Color OrganPernapasanTerang = Hex("#9CC2D2");
    public static readonly Color OrganDarah = Hex("#A63642");
    public static readonly Color OrganDarahGelap = Hex("#7E2630");
    public static readonly Color OrganDarahTerang = Hex("#C9737B");
    public static readonly Color Pembuluh = Hex("#4A6FA5");

    // Latar umpan balik.
    public static readonly Color LatarBenar = Hex("#DDEFE4");
    public static readonly Color LatarSalah = Hex("#F5DFDC");
    public static readonly Color LatarPenjelasan = Hex("#F7F4EE");

    public static readonly Color WarnaBayangan = Hex("#12293C");

    // ---- Ukuran bentuk (skala radius, tidak semuanya pill) ----
    public const int RadiusKartu = 16;
    public const int RadiusTombol = 10;
    public const int RadiusKecil = 6;

    // ---- Font ----
    private static readonly PrivateFontCollection _kolek = new();
    private static FontFamily _judul;      // serif display untuk judul
    private static FontFamily _isi;        // Nunito Medium (w500)
    private static FontFamily _isiSemi;    // Nunito SemiBold (w600)
    private static FontFamily _isiTebal;   // Nunito Bold (w700)
    private static FontFamily _isiX;       // Nunito ExtraBold (w800)

    static Tema()
    {
        var sans = FontSistem("Segoe UI") ?? FontSistem("Arial") ?? FontFamily.GenericSansSerif;
        var serif = FontSistem("Constantia") ?? FontSistem("Cambria") ?? FontSistem("Georgia")
            ?? FontSistem("Palatino Linotype") ?? FontSistem("Times New Roman") ?? FontFamily.GenericSerif;

        _judul = serif;
        _isi = sans;
        _isiSemi = sans;
        _isiTebal = sans;
        _isiX = sans;

        try
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts");
            foreach (var nama in new[]
                     {
                         "Nunito-500.ttf", "Nunito-600.ttf", "Nunito-700.ttf", "Nunito-800.ttf",
                     })
            {
                string berkas = Path.Combine(folder, nama);
                if (File.Exists(berkas))
                    _kolek.AddFontFile(berkas);
            }

            _isi = CariKelompok("Nunito Medium") ?? _isi;
            _isiSemi = CariKelompok("Nunito SemiBold") ?? _isiSemi;
            _isiTebal = CariKelompok("Nunito") ?? _isiTebal;
            _isiX = CariKelompok("Nunito ExtraBold") ?? _isiX;
        }
        catch (Exception)
        {
            // Bila font tidak dapat dimuat, aplikasi tetap berjalan memakai font sistem.
        }
    }

    private static FontFamily? FontSistem(string nama)
    {
        try
        {
            return new FontFamily(nama);
        }
        catch (Exception)
        {
            return null;
        }
    }

    private static FontFamily? CariKelompok(string nama)
    {
        foreach (var keluarga in _kolek.Families)
        {
            if (string.Equals(keluarga.Name, nama, StringComparison.OrdinalIgnoreCase))
                return keluarga;
        }

        return null;
    }

    // ---- Pabrik font (ukuran dalam piksel agar sesuai desain 1366×768) ----
    public static Font Judul(float px) => new(_judul, px, FontStyle.Regular, GraphicsUnit.Pixel);

    public static Font JudulTebal(float px) => new(_judul, px, FontStyle.Bold, GraphicsUnit.Pixel);

    public static Font Isi(float px) => new(_isi, px, FontStyle.Regular, GraphicsUnit.Pixel);

    public static Font IsiSemi(float px) => new(_isiSemi, px, FontStyle.Regular, GraphicsUnit.Pixel);

    public static Font IsiTebal(float px) => new(_isiTebal, px, FontStyle.Regular, GraphicsUnit.Pixel);

    public static Font IsiExtra(float px) => new(_isiX, px, FontStyle.Regular, GraphicsUnit.Pixel);

    // ---- Utilitas gambar ----
    public static Color Hex(string nilai)
    {
        string s = nilai.TrimStart('#');
        return Color.FromArgb(
            255,
            Convert.ToInt32(s.Substring(0, 2), 16),
            Convert.ToInt32(s.Substring(2, 2), 16),
            Convert.ToInt32(s.Substring(4, 2), 16));
    }

    /// <summary>Membentuk jalur persegi panjang bersudut tumpul.</summary>
    public static GraphicsPath JalurBulat(Rectangle kotak, int radius)
    {
        var jalur = new GraphicsPath();

        if (radius <= 0)
        {
            jalur.AddRectangle(kotak);
            return jalur;
        }

        int d = Math.Min(radius * 2, Math.Min(kotak.Width, kotak.Height));
        var busur = new Rectangle(kotak.Location, new Size(d, d));

        jalur.AddArc(busur, 180, 90);
        busur.X = kotak.Right - d;
        jalur.AddArc(busur, 270, 90);
        busur.Y = kotak.Bottom - d;
        jalur.AddArc(busur, 0, 90);
        busur.X = kotak.Left;
        jalur.AddArc(busur, 90, 90);
        jalur.CloseFigure();
        return jalur;
    }

    /// <summary>Menggambar persegi bersudut tumpul dengan isi dan garis opsional.</summary>
    public static void GambarBulat(Graphics g, Rectangle kotak, int radius, Color isi, Color? garis = null, float tebalGaris = 1.5f)
    {
        using var jalur = JalurBulat(kotak, radius);
        using var kuas = new SolidBrush(isi);
        g.FillPath(kuas, jalur);

        if (garis is { } warnaGaris)
        {
            using var pena = new Pen(warnaGaris, tebalGaris);
            g.DrawPath(pena, jalur);
        }
    }

    /// <summary>
    /// Bayangan berlapis ber-offset ke bawah. Beberapa jalur saling menumpuk sehingga
    /// menghasilkan gradasi lunak tanpa perlu blur — memberi kesan kedalaman pada kartu.
    /// </summary>
    public static void GambarBayangan(Graphics g, Rectangle kotak, int radius, int sebar = 7, int geserY = 5)
    {
        var mode = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        for (int i = sebar; i >= 1; i--)
        {
            var lapis = new Rectangle(kotak.X - i, kotak.Y - i + geserY, kotak.Width + i * 2, kotak.Height + i * 2);
            using var jalur = JalurBulat(lapis, radius + i);
            using var kuas = new SolidBrush(Color.FromArgb(6, WarnaBayangan));
            g.FillPath(kuas, jalur);
        }

        g.SmoothingMode = mode;
    }
}
