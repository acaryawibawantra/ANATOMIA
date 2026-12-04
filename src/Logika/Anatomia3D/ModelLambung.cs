namespace Logika.Anatomia3D;

/// <summary>
/// Model 3D lambung yang dibangun secara prosedural: kantong melengkung berbentuk J
/// (kardia → fundus → badan → antrum → pilorus) dengan penampang pipih seperti lambung asli,
/// ditambah penanda bagian penting. Dipakai agar lambung dapat diputar-putar tanpa berkas model 3D.
/// </summary>
public sealed class ModelLambung : ModelOrgan3D
{
    private const int Segmen = 30;      // jumlah titik keliling penampang (makin besar makin halus)
    private const int Subdivisi = 4;    // jumlah irisan di tiap ruas jalur
    private const float RasioTebal = 0.62f; // lambung pipih ke arah depan-belakang (elips, bukan bulat)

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
        // Sumbu lambung: (titik, jari-jari) dari kardia, melengkung ke fundus, badan, antrum, pilorus.
        // Jari-jari dibesarkan di fundus/badan lalu mengecil menuju pilorus agar tampak seperti kantong.
        var kontrol = new (Titik3 P, float R)[]
        {
            (new Titik3(0.32f, 1.28f, 0f), 0.20f),   // kardia (pintu masuk)
            (new Titik3(-0.28f, 1.42f, 0f), 0.55f),  // fundus (kubah atas)
            (new Titik3(-0.62f, 0.82f, 0f), 0.70f),  // badan atas
            (new Titik3(-0.52f, 0.02f, 0f), 0.76f),  // badan tengah (paling lebar)
            (new Titik3(-0.02f, -0.60f, 0f), 0.60f), // badan bawah
            (new Titik3(0.58f, -0.96f, 0f), 0.40f),  // antrum
            (new Titik3(1.00f, -1.04f, 0f), 0.17f),  // pilorus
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
                // Penampang elips: lebar penuh ke samping, lebih tipis ke arah depan-belakang.
                var titik = pusat + b * (radius * cos) + n * (radius * sin * RasioTebal);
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

        TambahPenanda(Permukaan(jalur, arahB, arahN, 1, 120f), "Kardia",
            "Pintu masuk makanan dari kerongkongan ke lambung.");
        TambahPenanda(Permukaan(jalur, arahB, arahN, 4, 70f), "Fundus",
            "Bagian atas lambung yang menampung gas hasil pencernaan.");
        TambahPenanda(Permukaan(jalur, arahB, arahN, 10, 105f), "Badan lambung",
            "Bagian terbesar; makanan diaduk bersama asam lambung dan enzim.");
        TambahPenanda(Permukaan(jalur, arahB, arahN, 17, 100f), "Antrum pilorus",
            "Bagian bawah yang mengaduk makanan menjadi bubur halus (kim).");
        TambahPenanda(Permukaan(jalur, arahB, arahN, 22, 90f), "Pilorus",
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
        return pusat + arahB[indeks] * (radius * cos) + arahN[indeks] * (radius * sin * RasioTebal);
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
