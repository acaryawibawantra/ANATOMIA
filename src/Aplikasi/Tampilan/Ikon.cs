using System.Drawing.Drawing2D;

namespace Aplikasi.Tampilan;

public enum JenisIkon
{
    TidakAda,
    Play,
    Pause,
    Lock,
    Centang,
    Silang,
    PanahKanan,
    PanahKiri,
    Bantuan,
    Keluar,
    Lampu,
    Ulang,
    Beranda,
    Simpan,
    Plus,
    Minus,
    Suara,
    Bisu,
}

/// <summary>Menggambar ikon garis (stroke) sederhana memakai GDI+ agar tidak butuh berkas gambar.</summary>
public static class Ikon
{
    public static void Gambar(Graphics g, JenisIkon ikon, Rectangle kotak, Color warna, float tebal = 2f)
    {
        if (ikon == JenisIkon.TidakAda)
            return;

        var modeLama = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        float s = Math.Min(kotak.Width, kotak.Height) / 24f;
        float ox = kotak.X + (kotak.Width - 24f * s) / 2f;
        float oy = kotak.Y + (kotak.Height - 24f * s) / 2f;

        PointF P(float x, float y) => new(ox + x * s, oy + y * s);

        using var pena = new Pen(warna, tebal * s * 1.15f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };

        switch (ikon)
        {
            case JenisIkon.Play:
            {
                using var jalur = new GraphicsPath();
                jalur.AddPolygon(new[] { P(7, 5), P(19, 12), P(7, 19) });
                using var kuas = new SolidBrush(warna);
                g.FillPath(kuas, jalur);
                break;
            }
            case JenisIkon.Pause:
                using (var kuas = new SolidBrush(warna))
                {
                    g.FillRectangle(kuas, P(7, 5).X, P(7, 5).Y, 4 * s, 14 * s);
                    g.FillRectangle(kuas, P(13, 5).X, P(13, 5).Y, 4 * s, 14 * s);
                }
                break;

            case JenisIkon.Lock:
                g.DrawArc(pena, P(6, 3).X, P(6, 3).Y, 12 * s, 12 * s, 180, -180);
                using (var jalur = Bulat(new RectangleF(P(4, 10).X, P(4, 10).Y, 16 * s, 11 * s), 2.5f * s))
                    g.DrawPath(pena, jalur);
                break;

            case JenisIkon.Centang:
            {
                using var jalur = new GraphicsPath();
                jalur.AddLines(new[] { P(4, 12.5f), P(9.5f, 18), P(20, 6) });
                g.DrawPath(pena, jalur);
                break;
            }
            case JenisIkon.Silang:
                g.DrawLine(pena, P(6, 6), P(18, 18));
                g.DrawLine(pena, P(18, 6), P(6, 18));
                break;

            case JenisIkon.PanahKanan:
                g.DrawLine(pena, P(5, 12), P(18, 12));
                g.DrawLine(pena, P(13, 6), P(19, 12));
                g.DrawLine(pena, P(13, 18), P(19, 12));
                break;

            case JenisIkon.PanahKiri:
                g.DrawLine(pena, P(19, 12), P(6, 12));
                g.DrawLine(pena, P(11, 6), P(5, 12));
                g.DrawLine(pena, P(11, 18), P(5, 12));
                break;

            case JenisIkon.Bantuan:
                g.DrawEllipse(pena, P(2, 2).X, P(2, 2).Y, 20 * s, 20 * s);
                using (var jalur = new GraphicsPath())
                {
                    jalur.AddArc(P(8.5f, 6f).X, P(8.5f, 6f).Y, 7 * s, 7 * s, 200, -220);
                    g.DrawPath(pena, jalur);
                }
                g.DrawLine(pena, P(12, 12.5f), P(12, 14.5f));
                using (var kuas = new SolidBrush(warna))
                    g.FillEllipse(kuas, P(10.9f, 16.4f).X, P(10.9f, 16.4f).Y, 2.2f * s, 2.2f * s);
                break;

            case JenisIkon.Keluar:
                g.DrawLine(pena, P(4, 4), P(4, 20));
                using (var jalur = new GraphicsPath())
                {
                    jalur.AddLines(new[] { P(10, 6), P(4, 6), P(4, 18), P(10, 18) });
                    g.DrawPath(pena, jalur);
                }
                g.DrawLine(pena, P(11, 12), P(20, 12));
                g.DrawLine(pena, P(16, 8), P(20, 12));
                g.DrawLine(pena, P(16, 16), P(20, 12));
                break;

            case JenisIkon.Lampu:
                using (var jalur = new GraphicsPath())
                {
                    jalur.AddArc(P(6, 2).X, P(6, 2).Y, 12 * s, 12 * s, 150, 240);
                    g.DrawPath(pena, jalur);
                }
                g.DrawLine(pena, P(9, 13), P(9, 16));
                g.DrawLine(pena, P(15, 13), P(15, 16));
                g.DrawLine(pena, P(9, 16), P(15, 16));
                g.DrawLine(pena, P(10, 19), P(14, 19));
                break;

            case JenisIkon.Ulang:
                using (var jalur = new GraphicsPath())
                {
                    jalur.AddArc(P(4, 4).X, P(4, 4).Y, 16 * s, 16 * s, 60, 260);
                    g.DrawPath(pena, jalur);
                }
                g.DrawLine(pena, P(4, 6), P(4, 12));
                g.DrawLine(pena, P(4, 6), P(10, 6));
                break;

            case JenisIkon.Beranda:
                using (var jalur = new GraphicsPath())
                {
                    jalur.AddLines(new[] { P(3, 11), P(12, 3), P(21, 11) });
                    g.DrawPath(pena, jalur);
                }
                g.DrawLine(pena, P(5, 10), P(5, 20));
                g.DrawLine(pena, P(19, 10), P(19, 20));
                g.DrawLine(pena, P(5, 20), P(19, 20));
                break;

            case JenisIkon.Simpan:
                using (var jalur = Bulat(new RectangleF(P(3, 3).X, P(3, 3).Y, 18 * s, 18 * s), 2.5f * s))
                    g.DrawPath(pena, jalur);
                g.DrawRectangle(pena, P(7, 3).X, P(7, 3).Y, 10 * s, 7 * s);
                g.DrawRectangle(pena, P(7, 14).X, P(7, 14).Y, 10 * s, 7 * s);
                break;

            case JenisIkon.Plus:
                g.DrawLine(pena, P(12, 4), P(12, 20));
                g.DrawLine(pena, P(4, 12), P(20, 12));
                break;

            case JenisIkon.Minus:
                g.DrawLine(pena, P(4, 12), P(20, 12));
                break;

            case JenisIkon.Suara:
            {
                using var jalur = new GraphicsPath();
                jalur.AddLines(new[] { P(4, 9), P(8, 9), P(13, 4), P(13, 20), P(8, 15), P(4, 15) });
                jalur.CloseFigure();
                using (var kuas = new SolidBrush(warna))
                    g.FillPath(kuas, jalur);
                g.DrawArc(pena, P(13, 7).X, P(13, 7).Y, 8 * s, 10 * s, -55, 110);
                g.DrawArc(pena, P(13, 3).X, P(13, 3).Y, 13 * s, 18 * s, -55, 110);
                break;
            }

            case JenisIkon.Bisu:
            {
                using var jalur = new GraphicsPath();
                jalur.AddLines(new[] { P(4, 9), P(8, 9), P(13, 4), P(13, 20), P(8, 15), P(4, 15) });
                jalur.CloseFigure();
                using (var kuas = new SolidBrush(warna))
                    g.FillPath(kuas, jalur);
                g.DrawLine(pena, P(16, 9), P(22, 15));
                g.DrawLine(pena, P(22, 9), P(16, 15));
                break;
            }
        }

        g.SmoothingMode = modeLama;
    }

    private static GraphicsPath Bulat(RectangleF k, float radius)
    {
        var jalur = new GraphicsPath();
        float d = Math.Min(radius * 2f, Math.Min(k.Width, k.Height));
        jalur.AddArc(k.X, k.Y, d, d, 180, 90);
        jalur.AddArc(k.Right - d, k.Y, d, d, 270, 90);
        jalur.AddArc(k.Right - d, k.Bottom - d, d, d, 0, 90);
        jalur.AddArc(k.X, k.Bottom - d, d, d, 90, 90);
        jalur.CloseFigure();
        return jalur;
    }
}
