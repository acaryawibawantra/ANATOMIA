namespace Logika.Anatomia3D;

/// <summary>Satu bagian organ: jaring segitiga berwarna beserta nama, keterangan, dan titik penandanya.</summary>
public sealed class BagianOrgan
{
    private readonly Titik3[] _titik;
    private readonly Titik3[] _normal;
    private readonly int[] _indeks;

    public BagianOrgan(
        string nama, string keterangan, int warna, bool adaPenanda, Titik3 posisiPenanda,
        Titik3[] titik, Titik3[] normal, int[] indeks)
    {
        if (string.IsNullOrWhiteSpace(nama))
            throw new ArgumentException("Nama bagian wajib diisi.", nameof(nama));
        ArgumentNullException.ThrowIfNull(titik);
        ArgumentNullException.ThrowIfNull(normal);
        ArgumentNullException.ThrowIfNull(indeks);
        if (titik.Length != normal.Length)
            throw new ArgumentException("Jumlah normal harus sama dengan jumlah titik.", nameof(normal));
        if (indeks.Length % 3 != 0 || indeks.Any(i => i < 0 || i >= titik.Length))
            throw new ArgumentException("Daftar segitiga tidak valid.", nameof(indeks));

        Nama = nama;
        Keterangan = keterangan ?? string.Empty;
        Warna = warna;
        AdaPenanda = adaPenanda;
        PosisiPenanda = posisiPenanda;
        _titik = (Titik3[])titik.Clone();
        _normal = (Titik3[])normal.Clone();
        _indeks = (int[])indeks.Clone();
    }

    public string Nama { get; }

    public string Keterangan { get; }

    /// <summary>Warna dasar bagian dalam bentuk 0xRRGGBB.</summary>
    public int Warna { get; }

    public bool AdaPenanda { get; }

    public Titik3 PosisiPenanda { get; }

    public IReadOnlyList<Titik3> Titik => _titik;

    public IReadOnlyList<Titik3> Normal => _normal;

    /// <summary>Tiga indeks titik untuk tiap segitiga.</summary>
    public IReadOnlyList<int> Indeks => _indeks;

    public int JumlahSegitiga => _indeks.Length / 3;
}
