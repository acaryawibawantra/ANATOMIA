namespace Logika.Anatomia3D;

/// <summary>
/// Model 3D lambung yang dibangun secara prosedural: tabung melengkung (kardia → fundus → badan →
/// antrum → pilorus) dengan penampang membulat, ditambah penanda bagian penting.
/// Dipakai agar lambung dapat diputar-putar tanpa perlu berkas model 3D.
/// </summary>
public sealed class ModelLambung : ModelOrgan3D
{
    private const int Segmen = 20;
    private const int Subdivisi = 3;

    private ModelLambung()
    {
    }

    /// <summary>Mengembalikan model 3D untuk organ tertentu, atau <c>null</c> bila belum tersedia.</summary>
    public static ModelOrgan3D? UntukOrgan(string? namaOrgan)
    {
        if (string.IsNullOrWhiteSpace(namaOrgan))
            return null;

        string nama = namaOrgan.ToLowerInvariant();
        if (nama.Contains("lambung"))
            return Buat();

        return null;
    }

    private static ModelLambung Buat()
    {
        var model = new ModelLambung();
        model.Susun();
        return model;
    }

    private void Susun()
    {
        // Sumbu lambung: (titik, jari-jari) dari kardia menuju pilorus.
        var kontrol = new (Titik3 P, float R)[]
        {
            (new Titik3(0.10f, 1.45f, 0f), 0.24f),   // kardia (pintu masuk)
            (new Titik3(-0.55f, 1.15f, 0.06f), 0.62f), // fundus (kubah atas)
            (new Titik3(-0.45f, 0.55f, 0.10f), 0.66f), // badan atas
            (new Titik3(-0.10f, -0.05f, 0.06f), 0.62f), // badan tengah
            (new Titik3(0.35f, -0.55f, 0f), 0.52f),   // badan bawah
            (new Titik3(0.78f, -0.90f, -0.04f), 0.36f), // antrum pilorus
            (new Titik3(1.05f, -1.05f, -0.06f), 0.20f), // pilorus
        };

        var jalur = SampelJalur(kontrol);

        // Bangun cincin penampang sepanjang jalur.
        var cincin = new List<int[]>();
        var tangen = new Titik3[jalur.Count];
        var arahB = new Titik3[jalur.Count];
        var arahN = new Titik3[jalur.Count];

        for (int i = 0; i < jalur.Count; i++)
        {
            var (pusat, radius) = jalur[i];
            var sebelum = jalur[Math.Max(i - 1, 0)].P;
            var sesudah = jalur[Math.Min(i + 1, jalur.Count - 1)].P;
            var t = (sesudah - sebelum).Normal();

            var b = Titik3.Cross(t, new Titik3(0f, 0f, 1f));
            if (b.Panjang < 1e-4f)
                b = Titik3.Cross(t, new Titik3(0f, 1f, 0f));
            b = b.Normal();
            var n = Titik3.Cross(b, t).Normal();

            tangen[i] = t;
            arahB[i] = b;
            arahN[i] = n;

            var ring = new int[Segmen];
            for (int s = 0; s < Segmen; s++)
            {
                double sudut = 2 * Math.PI * s / Segmen;
                float cos = (float)Math.Cos(sudut);
                float sin = (float)Math.Sin(sudut);
                var titik = pusat + b * (radius * cos) + n * (radius * sin);
                ring[s] = TambahTitik(titik, pusat);
            }

            cincin.Add(ring);
        }

        // Sambung cincin menjadi permukaan tabung.
        for (int i = 0; i < cincin.Count - 1; i++)
        {
            var kiri = cincin[i];
            var kanan = cincin[i + 1];
            for (int s = 0; s < Segmen; s++)
            {
                int s2 = (s + 1) % Segmen;
                TambahWajah(kiri[s], kiri[s2], kanan[s2], kanan[s]);
            }
        }

        TambahTutup(cincin[0], jalur[0].P, tangen[0] * -1f);
        TambahTutup(cincin[^1], jalur[^1].P, tangen[^1]);

        TambahPenanda(Permukaan(jalur, arahB, arahN, 1, 125f), "Kardia",
            "Pintu masuk makanan dari kerongkongan ke lambung.");
        TambahPenanda(Permukaan(jalur, arahB, arahN, 3, 65f), "Fundus",
            "Bagian atas lambung yang menampung gas hasil pencernaan.");
        TambahPenanda(Permukaan(jalur, arahB, arahN, 9, 105f), "Badan lambung",
            "Bagian terbesar; makanan diaduk bersama asam lambung dan enzim.");
        TambahPenanda(Permukaan(jalur, arahB, arahN, 15, 100f), "Antrum pilorus",
            "Bagian bawah yang mengaduk makanan menjadi bubur halus (kim).");
        TambahPenanda(Permukaan(jalur, arahB, arahN, 18, 90f), "Pilorus",
            "Katup otot yang mengatur makanan keluar menuju usus halus.");

        Selesaikan();
    }

    private void TambahTutup(int[] ring, Titik3 pusatRing, Titik3 arahKeluar)
    {
        int tengah = TambahTitik(pusatRing, pusatRing);
        for (int s = 0; s < Segmen; s++)
        {
            int s2 = (s + 1) % Segmen;
            TambahWajah(arahKeluar, tengah, ring[s], ring[s2]);
        }
    }

    private static Titik3 Permukaan(
        List<(Titik3 P, float R)> jalur, Titik3[] arahB, Titik3[] arahN, int indeks, float derajat)
    {
        var (pusat, radius) = jalur[indeks];
        double sudut = derajat * Math.PI / 180.0;
        float cos = (float)Math.Cos(sudut);
        float sin = (float)Math.Sin(sudut);
        return pusat + arahB[indeks] * (radius * cos) + arahN[indeks] * (radius * sin);
    }

    private static List<(Titik3 P, float R)> SampelJalur((Titik3 P, float R)[] kontrol)
    {
        int n = kontrol.Length;
        var hasil = new List<(Titik3, float)>();

        for (int i = 0; i < n - 1; i++)
        {
            var p0 = kontrol[Math.Max(i - 1, 0)];
            var p1 = kontrol[i];
            var p2 = kontrol[i + 1];
            var p3 = kontrol[Math.Min(i + 2, n - 1)];

            for (int s = 0; s < Subdivisi; s++)
            {
                float t = s / (float)Subdivisi;
                hasil.Add((
                    CatmullRom(p0.P, p1.P, p2.P, p3.P, t),
                    CatmullRom(p0.R, p1.R, p2.R, p3.R, t)));
            }
        }

        hasil.Add(kontrol[n - 1]);
        return hasil;
    }

    private static Titik3 CatmullRom(Titik3 p0, Titik3 p1, Titik3 p2, Titik3 p3, float t) => new(
        CatmullRom(p0.X, p1.X, p2.X, p3.X, t),
        CatmullRom(p0.Y, p1.Y, p2.Y, p3.Y, t),
        CatmullRom(p0.Z, p1.Z, p2.Z, p3.Z, t));

    private static float CatmullRom(float p0, float p1, float p2, float p3, float t)
    {
        float t2 = t * t;
        float t3 = t2 * t;
        return 0.5f * (
            2 * p1
            + (-p0 + p2) * t
            + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t2
            + (-p0 + 3 * p1 - 3 * p2 + p3) * t3);
    }
}
