namespace Logika.Anatomia3D;

/// <summary>Satu keping permukaan hasil proyeksi yang siap digambar.</summary>
public sealed class PermukaanTampil
{
    public PermukaanTampil(Titik2[] titik, float intensitas, float kedalaman)
    {
        Titik = titik;
        Intensitas = intensitas;
        Kedalaman = kedalaman;
    }

    public Titik2[] Titik { get; }

    /// <summary>Tingkat kecerahan 0 (gelap) sampai 1 (terang) hasil pencahayaan.</summary>
    public float Intensitas { get; }

    /// <summary>Kedalaman rata-rata; makin besar makin dekat ke pengamat.</summary>
    public float Kedalaman { get; }
}

/// <summary>Penanda bagian penting yang menempel pada model.</summary>
public sealed class PenandaTampil
{
    public PenandaTampil(string nama, string keterangan, Titik2 posisi, bool tampak, float kedalaman)
    {
        Nama = nama;
        Keterangan = keterangan;
        Posisi = posisi;
        Tampak = tampak;
        Kedalaman = kedalaman;
    }

    public string Nama { get; }

    public string Keterangan { get; }

    public Titik2 Posisi { get; }

    /// <summary>True bila penanda berada di sisi depan model (menghadap pengamat).</summary>
    public bool Tampak { get; }

    public float Kedalaman { get; }
}

/// <summary>Hasil proyeksi satu model: daftar permukaan + penanda bagian.</summary>
public sealed class HasilProyeksi
{
    public HasilProyeksi(IReadOnlyList<PermukaanTampil> permukaan, IReadOnlyList<PenandaTampil> penanda)
    {
        Permukaan = permukaan;
        Penanda = penanda;
    }

    public IReadOnlyList<PermukaanTampil> Permukaan { get; }

    public IReadOnlyList<PenandaTampil> Penanda { get; }
}

/// <summary>
/// Model organ 3D sederhana: kumpulan titik &amp; permukaan, diberi pencahayaan dan diproyeksikan
/// ke layar secara manual (tanpa engine 3D). Logika murni, dapat dipakai lintas platform.
/// </summary>
public abstract class ModelOrgan3D
{
    private static readonly Titik3 ArahCahaya = new Titik3(-0.35f, 0.55f, 0.76f).Normal();

    private readonly List<Titik3> _titik = new();
    private readonly List<Titik3> _pusat = new();
    private readonly List<int[]> _wajah = new();
    private readonly List<Titik3?> _normalTetap = new();
    private readonly List<(Titik3 Posisi, string Nama, string Keterangan)> _penanda = new();

    private Titik3[] _normalTitik = Array.Empty<Titik3>();
    private Titik3[] _normalWajah = Array.Empty<Titik3>();

    public float Yaw { get; private set; }

    public float Pitch { get; private set; }

    /// <summary>Menambahkan titik permukaan; <paramref name="pusat"/> adalah titik sumbu organ terdekat.</summary>
    protected int TambahTitik(Titik3 titik, Titik3 pusat)
    {
        _titik.Add(titik);
        _pusat.Add(pusat);
        return _titik.Count - 1;
    }

    /// <summary>Menambahkan permukaan; arah normal dihitung otomatis menjauhi sumbu organ.</summary>
    protected void TambahWajah(params int[] indeks)
    {
        _wajah.Add(indeks);
        _normalTetap.Add(null);
    }

    /// <summary>Menambahkan permukaan dengan arah normal tetap (dipakai untuk tutup ujung).</summary>
    protected void TambahWajah(Titik3 normal, params int[] indeks)
    {
        _wajah.Add(indeks);
        _normalTetap.Add(normal.Normal());
    }

    protected void TambahPenanda(Titik3 posisi, string nama, string keterangan) =>
        _penanda.Add((posisi, nama, keterangan));

    /// <summary>Dipanggil sekali setelah seluruh titik &amp; wajah ditambahkan untuk menghitung normal.</summary>
    protected void Selesaikan()
    {
        _normalWajah = new Titik3[_wajah.Count];

        var jumlahTitik = new Titik3[_titik.Count];
        for (int i = 0; i < _wajah.Count; i++)
        {
            var normal = _normalTetap[i] ?? NormalWajah(_wajah[i]);
            _normalWajah[i] = normal;

            foreach (int v in _wajah[i])
                jumlahTitik[v] += normal;
        }

        _normalTitik = new Titik3[_titik.Count];
        for (int i = 0; i < _titik.Count; i++)
        {
            var n = jumlahTitik[i];
            _normalTitik[i] = n.Panjang < 1e-6f ? new Titik3(0f, 0f, 1f) : n.Normal();
        }
    }

    public void Putar(float deltaYaw, float deltaPitch)
    {
        Yaw += deltaYaw;
        Pitch = Math.Clamp(Pitch + deltaPitch, -1.25f, 1.25f);
    }

    public void ResetRotasi()
    {
        Yaw = 0f;
        Pitch = 0f;
    }

    /// <summary>Memproyeksikan model ke bidang layar dengan pusat (cx, cy).</summary>
    public HasilProyeksi Proyeksikan(float skala, float cx, float cy)
    {
        int jumlah = _titik.Count;

        var putarTitik = new Titik3[jumlah];
        var putarNormal = new Titik3[jumlah];
        for (int i = 0; i < jumlah; i++)
        {
            putarTitik[i] = Putar3.Terapkan(_titik[i], Yaw, Pitch);
            putarNormal[i] = Putar3.Terapkan(_normalTitik[i], Yaw, Pitch);
        }

        var layar = new Titik2[jumlah];
        for (int i = 0; i < jumlah; i++)
            layar[i] = KeLayar(putarTitik[i], skala, cx, cy);

        var permukaan = new List<PermukaanTampil>(_wajah.Count);
        for (int w = 0; w < _wajah.Count; w++)
        {
            var normalWajah = Putar3.Terapkan(_normalWajah[w], Yaw, Pitch);
            if (normalWajah.Z <= 0f)
                continue; // sisi belakang tidak terlihat

            var indeks = _wajah[w];
            var titikLayar = new Titik2[indeks.Length];
            float kedalaman = 0f;
            float cahaya = 0f;

            for (int i = 0; i < indeks.Length; i++)
            {
                titikLayar[i] = layar[indeks[i]];
                kedalaman += putarTitik[indeks[i]].Z;
                cahaya += Math.Max(0f, Titik3.Dot(putarNormal[indeks[i]], ArahCahaya));
            }

            kedalaman /= indeks.Length;
            cahaya /= indeks.Length;

            permukaan.Add(new PermukaanTampil(titikLayar, 0.30f + 0.70f * cahaya, kedalaman));
        }

        // Urutkan dari belakang ke depan agar penumpukan permukaan benar.
        permukaan.Sort((a, b) => a.Kedalaman.CompareTo(b.Kedalaman));

        var penanda = new List<PenandaTampil>(_penanda.Count);
        foreach (var (posisi, nama, keterangan) in _penanda)
        {
            var p = Putar3.Terapkan(posisi, Yaw, Pitch);
            penanda.Add(new PenandaTampil(nama, keterangan, KeLayar(p, skala, cx, cy), p.Z > 0f, p.Z));
        }

        return new HasilProyeksi(permukaan, penanda);
    }

    private static Titik2 KeLayar(Titik3 p, float skala, float cx, float cy)
    {
        const float jarakKamera = 6f; // efek perspektif ringan
        float persp = jarakKamera / (jarakKamera + p.Z);
        return new Titik2(cx + p.X * skala * persp, cy - p.Y * skala * persp);
    }

    private Titik3 NormalWajah(int[] wajah)
    {
        var a = _titik[wajah[0]];
        var b = _titik[wajah[1]];
        var c = _titik[wajah[2]];

        var normal = Titik3.Cross(b - a, c - a).Normal();

        // Arahkan normal keluar dari sumbu organ (agar pencahayaan konsisten).
        var pusat = new Titik3(0f, 0f, 0f);
        var centroid = new Titik3(0f, 0f, 0f);
        foreach (int i in wajah)
        {
            pusat += _pusat[i];
            centroid += _titik[i];
        }

        pusat *= 1f / wajah.Length;
        centroid *= 1f / wajah.Length;

        return Titik3.Dot(normal, centroid - pusat) < 0f ? normal * -1f : normal;
    }
}
