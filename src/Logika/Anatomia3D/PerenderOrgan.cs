namespace Logika.Anatomia3D;

/// <summary>
/// Menggambar model organ menjadi deretan piksel dengan teknik z-buffer: untuk tiap piksel disimpan
/// kedalaman terdekat, sehingga bagian yang saling menembus tetap tampil benar.
/// Saat satu bagian disorot, bagian lain digambar tembus pandang.
/// </summary>
public sealed class PerenderOrgan
{
    private const float ToleransiPenanda = 0.045f;

    private static readonly Titik3 CahayaUtama = new Titik3(-0.5f, 0.6f, 0.75f).Normal();
    private static readonly Titik3 CahayaIsi = new Titik3(0.8f, -0.1f, 0.4f).Normal();
    private static readonly Titik3 ArahKilau = (CahayaUtama + new Titik3(0f, 0f, 1f)).Normal();

    /// <summary>Titik yang sudah diputar, diproyeksikan, dan diberi warna.</summary>
    private readonly record struct Sudut(float X, float Y, float Z, float Merah, float Hijau, float Biru);

    private sealed class Penyangga
    {
        public Penyangga(int lebar, int tinggi)
        {
            Lebar = lebar;
            Tinggi = tinggi;
            Kedalaman = new float[lebar * tinggi];
            Warna = new int[lebar * tinggi];
            Bagian = new short[lebar * tinggi];
            Array.Fill(Kedalaman, float.MinValue);
            Array.Fill(Bagian, (short)-1);
        }

        public int Lebar { get; }
        public int Tinggi { get; }
        public float[] Kedalaman { get; }
        public int[] Warna { get; }
        public short[] Bagian { get; }
    }

    public HasilRender Render(ModelOrgan3D model, PengaturanRender p)
    {
        ArgumentNullException.ThrowIfNull(model);
        ArgumentNullException.ThrowIfNull(p);
        if (p.Lebar <= 0 || p.Tinggi <= 0)
            throw new ArgumentException("Ukuran gambar harus positif.", nameof(p));

        int cuplikan = Math.Clamp(p.Cuplikan, 1, 3);
        var penyangga = new Penyangga(p.Lebar * cuplikan, p.Tinggi * cuplikan);
        var sudut = model.Bagian.Select(b => Siapkan(b, model, p, cuplikan)).ToArray();

        // Gambar dibagi menjadi pita mendatar yang dikerjakan bersamaan agar putaran terasa lancar.
        int pita = Math.Max(1, Environment.ProcessorCount);
        int tinggiPita = (penyangga.Tinggi + pita - 1) / pita;
        Parallel.For(0, pita, n =>
        {
            int atas = n * tinggiPita;
            int bawah = Math.Min(penyangga.Tinggi, atas + tinggiPita) - 1;
            for (int b = 0; b < sudut.Length; b++)
            {
                bool tembus = p.BagianTerpilih >= 0 && p.BagianTerpilih != b;
                var indeks = model.Bagian[b].Indeks;
                for (int i = 0; i < indeks.Count; i += 3)
                    IsiSegitiga(penyangga, sudut[b][indeks[i]], sudut[b][indeks[i + 1]], sudut[b][indeks[i + 2]],
                        (short)b, tembus, atas, bawah);
            }
        });

        var penanda = CariPenanda(model, p, cuplikan, penyangga);
        var (piksel, bagian) = Perkecil(penyangga, p.Lebar, p.Tinggi, cuplikan);
        return new HasilRender(p.Lebar, p.Tinggi, piksel, bagian, penanda);
    }

    private static Sudut[] Siapkan(BagianOrgan bagian, ModelOrgan3D model, PengaturanRender p, int cuplikan)
    {
        float merah = (bagian.Warna >> 16) & 255;
        float hijau = (bagian.Warna >> 8) & 255;
        float biru = bagian.Warna & 255;
        float skala = p.Skala * cuplikan;

        var hasil = new Sudut[bagian.Titik.Count];
        for (int i = 0; i < hasil.Length; i++)
        {
            var titik = Putar3.Terapkan(bagian.Titik[i], model.Yaw, model.Pitch);
            var normal = Putar3.Terapkan(bagian.Normal[i], model.Yaw, model.Pitch);
            if (normal.Z < 0f)
                normal *= -1f; // permukaan dua sisi: bagian dalam pipa tetap terang

            float utama = Math.Max(0f, Titik3.Dot(normal, CahayaUtama));
            float isi = Math.Max(0f, Titik3.Dot(normal, CahayaIsi));
            float terang = (0.42f + 0.56f * utama + 0.18f * isi) * (0.75f + 0.25f * normal.Z);
            float kilau = MathF.Pow(Math.Max(0f, Titik3.Dot(normal, ArahKilau)), 28f) * 50f;

            hasil[i] = new Sudut(
                p.PusatX * cuplikan + titik.X * skala,
                p.PusatY * cuplikan - titik.Y * skala,
                titik.Z,
                Math.Min(255f, merah * terang + kilau),
                Math.Min(255f, hijau * terang + kilau),
                Math.Min(255f, biru * terang + kilau));
        }

        return hasil;
    }

    private static void IsiSegitiga(
        Penyangga s, in Sudut a, in Sudut b, in Sudut c, short bagian, bool tembus, int atas, int bawah)
    {
        int y0 = Math.Max(atas, (int)MathF.Floor(MathF.Min(a.Y, MathF.Min(b.Y, c.Y))));
        int y1 = Math.Min(bawah, (int)MathF.Ceiling(MathF.Max(a.Y, MathF.Max(b.Y, c.Y))));
        if (y0 > y1)
            return;

        float luas = (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        if (MathF.Abs(luas) < 1e-6f)
            return;

        int x0 = Math.Max(0, (int)MathF.Floor(MathF.Min(a.X, MathF.Min(b.X, c.X))));
        int x1 = Math.Min(s.Lebar - 1, (int)MathF.Ceiling(MathF.Max(a.X, MathF.Max(b.X, c.X))));
        float balik = 1f / luas;

        for (int y = y0; y <= y1; y++)
        {
            for (int x = x0; x <= x1; x++)
            {
                // Tembus pandang: hanya satu dari empat cuplikan yang diisi.
                if (tembus && ((x & 1) != 0 || (y & 1) != 0))
                    continue;

                float px = x + 0.5f, py = y + 0.5f;
                float u = ((b.X - px) * (c.Y - py) - (b.Y - py) * (c.X - px)) * balik;
                float v = ((c.X - px) * (a.Y - py) - (c.Y - py) * (a.X - px)) * balik;
                float w = 1f - u - v;
                if (u < -1e-4f || v < -1e-4f || w < -1e-4f)
                    continue;

                float z = u * a.Z + v * b.Z + w * c.Z;
                int i = y * s.Lebar + x;
                if (z <= s.Kedalaman[i])
                    continue;

                int merah = (int)Math.Clamp(u * a.Merah + v * b.Merah + w * c.Merah, 0f, 255f);
                int hijau = (int)Math.Clamp(u * a.Hijau + v * b.Hijau + w * c.Hijau, 0f, 255f);
                int biru = (int)Math.Clamp(u * a.Biru + v * b.Biru + w * c.Biru, 0f, 255f);

                s.Kedalaman[i] = z;
                s.Warna[i] = (merah << 16) | (hijau << 8) | biru;
                s.Bagian[i] = bagian;
            }
        }
    }

    private static List<PenandaTampil> CariPenanda(ModelOrgan3D model, PengaturanRender p, int cuplikan, Penyangga s)
    {
        var hasil = new List<PenandaTampil>();
        for (int b = 0; b < model.Bagian.Count; b++)
        {
            var bagian = model.Bagian[b];
            if (!bagian.AdaPenanda)
                continue;

            var t = Putar3.Terapkan(bagian.PosisiPenanda, model.Yaw, model.Pitch);
            var layar = new Titik2(p.PusatX + t.X * p.Skala, p.PusatY - t.Y * p.Skala);
            int x = (int)(layar.X * cuplikan), y = (int)(layar.Y * cuplikan);
            bool diDalam = x >= 0 && y >= 0 && x < s.Lebar && y < s.Tinggi;
            bool tampak = diDalam &&
                (p.BagianTerpilih == b || s.Kedalaman[y * s.Lebar + x] <= t.Z + ToleransiPenanda);

            hasil.Add(new PenandaTampil(b, layar, tampak));
        }

        return hasil;
    }

    private static (int[] Piksel, short[] Bagian) Perkecil(Penyangga s, int lebar, int tinggi, int cuplikan)
    {
        var piksel = new int[lebar * tinggi];
        var bagian = new short[lebar * tinggi];
        Parallel.For(0, tinggi, y =>
        {
            for (int x = 0; x < lebar; x++)
            {
                int merah = 0, hijau = 0, biru = 0, isi = 0;
                short pemilik = -1;
                for (int dy = 0; dy < cuplikan; dy++)
                {
                    for (int dx = 0; dx < cuplikan; dx++)
                    {
                        int i = (y * cuplikan + dy) * s.Lebar + x * cuplikan + dx;
                        if (s.Bagian[i] < 0)
                            continue;
                        merah += (s.Warna[i] >> 16) & 255;
                        hijau += (s.Warna[i] >> 8) & 255;
                        biru += s.Warna[i] & 255;
                        pemilik = s.Bagian[i];
                        isi++;
                    }
                }

                bagian[y * lebar + x] = pemilik;
                if (isi > 0)
                {
                    int alfa = 255 * isi / (cuplikan * cuplikan);
                    piksel[y * lebar + x] = (alfa << 24) | ((merah / isi) << 16) | ((hijau / isi) << 8) | (biru / isi);
                }
            }
        });
        return (piksel, bagian);
    }
}
