using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Aplikasi.Tampilan;

/// <summary>
/// Design token ANATOMIA (diambil dari Figma) + pemuat font custom (Baloo 2 &amp; Nunito).
/// Seluruh warna, ukuran, jarak, dan bentuk dikumpulkan di sini agar tampilan konsisten.
/// </summary>
public static class Tema
{
    // ---- Warna inti ----
    public static readonly Color LatarHalaman = Hex("#FFF8EF");
    public static readonly Color Header = Hex("#0F4C5C");
    public static readonly Color Primer = Hex("#0F766E");
    public static readonly Color Aksen = Hex("#F2665E");
    public static readonly Color Bintang = Hex("#F5B301");
    public static readonly Color NetralTerang = Hex("#F4EEE6");
    public static readonly Color NetralGaris = Hex("#E7DED3");
    public static readonly Color Benar = Hex("#16A34A");
    public static readonly Color Salah = Hex("#DC2626");
    public static readonly Color TeksUtama = Hex("#1F2A37");
    public static readonly Color TeksSekunder = Hex("#5B6575");
    public static readonly Color TealLembut = Hex("#D5F0EC");
    public static readonly Color GarisSekunder = Hex("#CBBFB0");
    public static readonly Color IkonTerkunci = Hex("#9AA3AF");
    public static readonly Color BintangKosong = Hex("#E5DCCF");
    public static readonly Color PilNomor = Hex("#0F4C5C");
    public static readonly Color ChipDipilih = Hex("#FDE3E1");
    public static readonly Color Putih = Color.White;

    // Latar ilustrasi per sistem.
    public static readonly Color LatarPencernaan = Hex("#FEF0D3");
    public static readonly Color LatarPernapasan = Hex("#DDF2FC");
    public static readonly Color LatarJantung = Hex("#FCE1E7");

    // Latar umpan balik.
    public static readonly Color LatarBenar = Hex("#DCF5E3");
    public static readonly Color LatarSalah = Hex("#FDE2E2");
    public static readonly Color LatarPenjelasan = Hex("#FFF8EF");

    public static readonly Color WarnaBayangan = Color.FromArgb(20, 0x3B, 0x2A, 0x14); // #3B2A14 a≈0.08

    // ---- Ukuran bentuk ----
    public const int RadiusKartu = 20;
    public const int RadiusTombol = 12;
    public const int RadiusKecil = 8;

    // ---- Font custom ----
    private static readonly PrivateFontCollection _kolek = new();
    private static FontFamily _judul;      // Baloo 2 (w700)
    private static FontFamily _judulX;     // Baloo 2 ExtraBold (w800)
    private static FontFamily _isi;        // Nunito Medium (w500)
    private static FontFamily _isiSemi;    // Nunito SemiBold (w600)
    private static FontFamily _isiTebal;   // Nunito Bold (w700)
    private static FontFamily _isiX;       // Nunito ExtraBold (w800)

    static Tema()
    {
        _judul = new FontFamily("Segoe UI");
        _judulX = _judul;
        _isi = _judul;
        _isiSemi = _judul;
        _isiTebal = _judul;
        _isiX = _judul;

        try
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Assets", "Fonts");
            foreach (var nama in new[]
                     {
                         "Baloo2-700.ttf", "Baloo2-800.ttf",
                         "Nunito-500.ttf", "Nunito-600.ttf", "Nunito-700.ttf", "Nunito-800.ttf",
                     })
            {
                string berkas = Path.Combine(folder, nama);
                if (File.Exists(berkas))
                    _kolek.AddFontFile(berkas);
            }

            _judul = CariKelompok("Baloo 2") ?? _judul;
            _judulX = CariKelompok("Baloo 2 ExtraBold") ?? _judulX;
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

    public static Font JudulTebal(float px) => new(_judulX, px, FontStyle.Regular, GraphicsUnit.Pixel);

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

    /// <summary>Menggambar bayangan lunak sederhana di bawah kartu.</summary>
    public static void GambarBayangan(Graphics g, Rectangle kotak, int radius)
    {
        for (int i = 4; i >= 1; i--)
        {
            var lapis = new Rectangle(kotak.X - i, kotak.Y + i, kotak.Width + i * 2, kotak.Height + i);
            using var jalur = JalurBulat(lapis, radius + i);
            using var kuas = new SolidBrush(Color.FromArgb(4, WarnaBayangan));
            g.FillPath(kuas, jalur);
        }
    }
}
