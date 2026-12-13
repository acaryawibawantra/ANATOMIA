namespace Logika.Models;

/// <summary>Satu sistem organ (mis. pencernaan) yang menampung daftar organ anggotanya (komposisi, K2).</summary>
public sealed class SistemOrgan
{
    private readonly List<Organ> _daftarOrgan = new();
    private string _nama = string.Empty;
    private string _deskripsi = string.Empty;

    public SistemOrgan(string nama, string deskripsi, IEnumerable<Organ>? organAwal = null)
    {
        Nama = nama;
        Deskripsi = deskripsi;

        if (organAwal is not null)
        {
            foreach (var organ in organAwal)
            {
                TambahOrgan(organ);
            }
        }
    }

    public string Nama
    {
        get => _nama;
        private set => _nama = ValidasiWajib(value, nameof(Nama));
    }

    public string Deskripsi
    {
        get => _deskripsi;
        private set => _deskripsi = ValidasiWajib(value, nameof(Deskripsi));
    }

    public IReadOnlyList<Organ> DaftarOrgan => _daftarOrgan.AsReadOnly();

    public void TambahOrgan(Organ organ)
    {
        if (organ is null)
        {
            throw new ArgumentException("Organ tidak boleh null.", nameof(organ));
        }

        if (_daftarOrgan.Contains(organ))
        {
            throw new ArgumentException("Organ sudah terdaftar di dalam sistem organ.", nameof(organ));
        }

        _daftarOrgan.Add(organ);
    }

    public override string ToString() => $"{Nama} ({DaftarOrgan.Count} organ)";

    private static string ValidasiWajib(string nilai, string namaParameter)
    {
        if (string.IsNullOrWhiteSpace(nilai))
        {
            throw new ArgumentException($"{namaParameter} tidak boleh kosong.", namaParameter);
        }

        return nilai.Trim();
    }
}
