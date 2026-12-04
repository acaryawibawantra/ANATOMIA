namespace Logika.Pemutaran;

/// <summary>
/// K6 — Satu frame/segmen dalam animasi pembelajaran.
/// Satu frame mewakili satu potongan penjelasan (judul, narasi, durasi).
/// </summary>
public class Frame
{
    private string _judul = string.Empty;
    private string _narasi = string.Empty;
    private double _durasiDetik;

    public Frame(string judul, string narasi, double durasiDetik)
    {
        Judul = judul;
        Narasi = narasi;
        DurasiDetik = durasiDetik;
    }

    /// <summary>Judul singkat frame ini.</summary>
    public string Judul
    {
        get => _judul;
        private set => _judul = Wajib(value, nameof(Judul));
    }

    /// <summary>Narasi/penjelasan yang ditampilkan pada frame ini.</summary>
    public string Narasi
    {
        get => _narasi;
        private set => _narasi = Wajib(value, nameof(Narasi));
    }

    /// <summary>Durasi frame dalam detik (harus lebih dari 0).</summary>
    public double DurasiDetik
    {
        get => _durasiDetik;
        private set
        {
            if (value <= 0)
                throw new ArgumentOutOfRangeException(nameof(DurasiDetik), "Durasi frame harus lebih dari 0 detik.");

            _durasiDetik = value;
        }
    }

    public override string ToString() => $"{Judul} ({DurasiDetik:0.#} dtk)";

    private static string Wajib(string nilai, string namaParameter)
    {
        if (string.IsNullOrWhiteSpace(nilai))
            throw new ArgumentException($"{namaParameter} tidak boleh kosong.", namaParameter);

        return nilai.Trim();
    }
}
