namespace Logika.Models;

/// <summary>Basis abstrak sebuah organ tubuh (nama, letak, fungsi, gambar, dan daftar bagian).</summary>
public abstract class Organ
{
    private readonly List<string> _daftarBagian = new();
    private string _nama = string.Empty;
    private string _letak = string.Empty;
    private string _fungsi = string.Empty;
    private string _gambarPath = string.Empty;

    protected Organ(string nama, string letak, string fungsi, string gambarPath)
    {
        Nama = nama;
        Letak = letak;
        Fungsi = fungsi;
        GambarPath = gambarPath;
    }

    public string Nama
    {
        get => _nama;
        private set => _nama = ValidasiWajib(value, nameof(Nama));
    }

    public string Letak
    {
        get => _letak;
        private set => _letak = ValidasiWajib(value, nameof(Letak));
    }

    public string Fungsi
    {
        get => _fungsi;
        private set => _fungsi = ValidasiWajib(value, nameof(Fungsi));
    }

    public string GambarPath
    {
        get => _gambarPath;
        private set => _gambarPath = ValidasiWajib(value, nameof(GambarPath));
    }

    public IReadOnlyList<string> DaftarBagian => _daftarBagian.AsReadOnly();

    public void TambahBagian(string bagian)
    {
        string nilai = ValidasiWajib(bagian, nameof(bagian));

        if (_daftarBagian.Contains(nilai))
        {
            throw new ArgumentException($"Bagian '{nilai}' sudah terdaftar pada organ ini.", nameof(bagian));
        }

        _daftarBagian.Add(nilai);
    }

    /// <summary>Menjelaskan proses utama organ ini. Di-override oleh tiap turunan.</summary>
    public abstract string JelaskanProsesUtama();

    public override string ToString() => $"{Nama} ({Letak})";

    protected static string ValidasiWajib(string nilai, string namaParameter)
    {
        if (string.IsNullOrWhiteSpace(nilai))
        {
            throw new ArgumentException($"{namaParameter} tidak boleh kosong.", namaParameter);
        }

        return nilai.Trim();
    }
}
