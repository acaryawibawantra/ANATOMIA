using System.Drawing.Drawing2D;

namespace Aplikasi.Tampilan;

public enum JenisSistem
{
    Pencernaan,
    Pernapasan,
    PeredaranDarah,
}

/// <summary>
/// Ilustrasi organ bergaya vektor (GDI+) sebagai pengganti model 3D.
/// Dipakai di kartu menu, halaman materi, dan kuis agar tampilan seragam tanpa berkas gambar.
/// </summary>
public static class Ilustrasi
{
    public static JenisSistem DariNama(string? namaSistem)
    {
        string nama = (namaSistem ?? string.Empty).ToLowerInvariant();

        if (nama.Contains("napas") || nama.Contains("paru"))
            return JenisSistem.Pernapasan;

        if (nama.Contains("darah") || nama.Contains("jantung") || nama.Contains("peredaran"))
            return JenisSistem.PeredaranDarah;

        return JenisSistem.Pencernaan;
    }

    public static Color Latar(JenisSistem jenis) => jenis switch
    {
        JenisSistem.Pernapasan => Tema.LatarPernapasan,
        JenisSistem.PeredaranDarah => Tema.LatarJantung,
        _ => Tema.LatarPencernaan,
    };

    /// <summary>Warna aksen khas tiap sistem (dipakai titik header dan penyorot bagian).</summary>
    public static Color WarnaAksen(JenisSistem jenis) => jenis switch
    {
        JenisSistem.Pernapasan => Tema.Hex("#0EA5E9"),
        JenisSistem.PeredaranDarah => Tema.Hex("#E11D48"),
        _ => Tema.Hex("#D97706"),
    };

    private static readonly Dictionary<string, Image?> SimpanGambar = new();

    /// <summary>
    /// Memuat berkas gambar organ dari folder <c>Assets</c> (mis. "Images/lambung.png").
    /// Mengembalikan <c>null</c> bila berkas belum tersedia, agar pemanggil dapat memakai ilustrasi vektor.
    /// Hasil disimpan di cache supaya berkas hanya dibaca sekali.
    /// </summary>
    public static Image? MuatGambar(string? gambarPath)
    {
        if (string.IsNullOrWhiteSpace(gambarPath))
            return null;

        string relatif = gambarPath
            .Replace('/', Path.DirectorySeparatorChar)
            .Replace('\\', Path.DirectorySeparatorChar);
        string lengkap = Path.Combine(AppContext.BaseDirectory, "Assets", relatif);

        if (SimpanGambar.TryGetValue(lengkap, out var tersimpan))
            return tersimpan;

        Image? gambar = null;

        if (File.Exists(lengkap))
        {
            try
            {
                using var aliran = new FileStream(lengkap, FileMode.Open, FileAccess.Read);
                using var asli = Image.FromStream(aliran);

                // Disalin ke Bitmap agar gambar tidak bergantung pada aliran berkas yang sudah ditutup.
                gambar = new Bitmap(asli);
            }
            catch (Exception)
            {
                gambar = null;
            }
        }

        SimpanGambar[lengkap] = gambar;
        return gambar;
    }

    /// <summary>
    /// Menggambar satu organ: memakai berkas PNG bila tersedia (dipasang di tengah kotak dengan
    /// rasio tetap), jika tidak ada kembali ke ilustrasi vektor sistem.
    /// </summary>
    public static void GambarOrgan(Graphics g, string? gambarPath, JenisSistem jenisFallback, Rectangle kotak)
    {
        var gambar = MuatGambar(gambarPath);

        if (gambar is null)
        {
            Gambar(g, jenisFallback, kotak);
            return;
        }

        var mode = g.SmoothingMode;
        var interpolasi = g.InterpolationMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        float skala = Math.Min((float)kotak.Width / gambar.Width, (float)kotak.Height / gambar.Height);
        int lebar = Math.Max(1, (int)(gambar.Width * skala));
        int tinggi = Math.Max(1, (int)(gambar.Height * skala));
        int x = kotak.X + (kotak.Width - lebar) / 2;
        int y = kotak.Y + (kotak.Height - tinggi) / 2;

        g.DrawImage(gambar, new Rectangle(x, y, lebar, tinggi));

        g.InterpolationMode = interpolasi;
        g.SmoothingMode = mode;
    }

    /// <summary>Menggambar ilustrasi sistem organ pada kotak yang diberikan.</summary>
    public static void Gambar(Graphics g, JenisSistem jenis, Rectangle kotak)
    {
        var mode = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        switch (jenis)
        {
            case JenisSistem.Pernapasan:
                GambarPernapasan(g, kotak);
                break;
            case JenisSistem.PeredaranDarah:
                GambarJantung(g, kotak);
                break;
            default:
                GambarPencernaan(g, kotak);
                break;
        }

        g.SmoothingMode = mode;
    }

    private static void GambarPencernaan(Graphics g, Rectangle k)
    {
        float X(float x) => k.X + x * k.Width;
        float Y(float y) => k.Y + y * k.Height;
        float W(float w) => w * k.Width;
        float H(float h) => h * k.Height;

        using var kuasOrange = new SolidBrush(Tema.Hex("#F59E0B"));
        using var kuasOranye = new SolidBrush(Tema.Hex("#D97706"));
        using var penaKerongkongan = new Pen(Tema.Hex("#D97706"), Math.Max(2f, W(0.05f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };
        using var penaUsus = new Pen(Tema.Hex("#D97706"), Math.Max(2f, W(0.045f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };

        // Kerongkongan
        g.DrawLine(penaKerongkongan, X(0.46f), Y(0.06f), X(0.47f), Y(0.36f));

        // Lambung (kantong)
        using (var jalur = new GraphicsPath())
        {
            jalur.AddBezier(X(0.44f), Y(0.34f), X(0.72f), Y(0.34f), X(0.82f), Y(0.52f), X(0.66f), Y(0.66f));
            jalur.AddBezier(X(0.66f), Y(0.66f), X(0.55f), Y(0.74f), X(0.38f), Y(0.62f), X(0.40f), Y(0.44f));
            jalur.CloseFigure();
            g.FillPath(kuasOrange, jalur);
        }

        // Kilau lambung
        using (var pena = new Pen(Tema.Hex("#FFD58A"), Math.Max(2f, W(0.03f))))
            g.DrawArc(pena, X(0.50f), Y(0.42f), W(0.16f), H(0.16f), 40, 200);

        // Usus (lekukan)
        using (var jalur = new GraphicsPath())
        {
            jalur.AddBezier(X(0.42f), Y(0.68f), X(0.30f), Y(0.78f), X(0.55f), Y(0.78f), X(0.45f), Y(0.88f));
            jalur.AddBezier(X(0.45f), Y(0.88f), X(0.36f), Y(0.95f), X(0.58f), Y(0.92f), X(0.62f), Y(0.86f));
            g.DrawPath(penaUsus, jalur);
        }
    }

    private static void GambarPernapasan(Graphics g, Rectangle k)
    {
        float X(float x) => k.X + x * k.Width;
        float Y(float y) => k.Y + y * k.Height;
        float W(float w) => w * k.Width;
        float H(float h) => h * k.Height;

        using var kuasParu = new SolidBrush(Tema.Hex("#0EA5E9"));
        using var penaSaluran = new Pen(Tema.Hex("#38B2E8"), Math.Max(2f, W(0.035f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };

        // Trakea
        g.DrawLine(penaSaluran, X(0.5f), Y(0.05f), X(0.5f), Y(0.30f));
        // Bronkus
        g.DrawLine(penaSaluran, X(0.5f), Y(0.30f), X(0.34f), Y(0.40f));
        g.DrawLine(penaSaluran, X(0.5f), Y(0.30f), X(0.66f), Y(0.40f));

        // Paru-paru kiri & kanan
        g.FillEllipse(kuasParu, X(0.12f), Y(0.30f), W(0.34f), H(0.52f));
        g.FillEllipse(kuasParu, X(0.54f), Y(0.30f), W(0.34f), H(0.52f));

        // Garis alveolus
        using var penaAlveolus = new Pen(Tema.Hex("#BDE6F8"), Math.Max(1.5f, W(0.02f)));
        g.DrawArc(penaAlveolus, X(0.18f), Y(0.48f), W(0.22f), H(0.18f), 20, 220);
        g.DrawArc(penaAlveolus, X(0.60f), Y(0.48f), W(0.22f), H(0.18f), 160, 220);
    }

    private static void GambarJantung(Graphics g, Rectangle k)
    {
        float X(float x) => k.X + x * k.Width;
        float Y(float y) => k.Y + y * k.Height;
        float W(float w) => w * k.Width;
        float H(float h) => h * k.Height;

        using var kuasJantung = new SolidBrush(Tema.Hex("#E11D48"));
        using var penaAorta = new Pen(Tema.Hex("#3B82F6"), Math.Max(2f, W(0.05f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };
        using var penaArteri = new Pen(Tema.Hex("#BE123C"), Math.Max(2f, W(0.055f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };
        using var penaVena = new Pen(Tema.Hex("#60A5FA"), Math.Max(2f, W(0.045f)))
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
        };

        // Pembuluh
        g.DrawLine(penaAorta, X(0.46f), Y(0.08f), X(0.46f), Y(0.38f));
        g.DrawArc(penaVena, X(0.52f), Y(0.10f), W(0.26f), H(0.18f), 180, 160);
        g.DrawLine(penaArteri, X(0.60f), Y(0.12f), X(0.72f), Y(0.24f));

        // Dua cuping + ujung bawah (bentuk hati sederhana)
        g.FillEllipse(kuasJantung, X(0.16f), Y(0.30f), W(0.36f), H(0.36f));
        g.FillEllipse(kuasJantung, X(0.48f), Y(0.30f), W(0.36f), H(0.36f));

        using (var jalur = new GraphicsPath())
        {
            jalur.AddPolygon(new[]
            {
                new PointF(X(0.18f), Y(0.46f)),
                new PointF(X(0.82f), Y(0.46f)),
                new PointF(X(0.50f), Y(0.92f)),
            });
            g.FillPath(kuasJantung, jalur);
        }

        // Kilau
        using var kuasKilau = new SolidBrush(Tema.Hex("#FB7185"));
        g.FillEllipse(kuasKilau, X(0.28f), Y(0.40f), W(0.12f), H(0.16f));

        // Alur pembuluh jantung
        using var penaAlur = new Pen(Tema.Hex("#9F1239"), Math.Max(1.5f, W(0.022f)));
        g.DrawLine(penaAlur, X(0.50f), Y(0.44f), X(0.50f), Y(0.82f));
    }
}
