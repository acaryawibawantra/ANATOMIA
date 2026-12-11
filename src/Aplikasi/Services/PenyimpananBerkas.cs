using System.Diagnostics;
using System.Text.Json;
using Logika;

namespace Aplikasi.Services;

/// <summary>
/// KERANGKA (sudah disediakan): IPenyimpanan di atas berkas JSON di folder %AppData%\&lt;namaAplikasi&gt;.
/// Data hanya tersimpan di komputer pengguna (tidak dikirim ke mana pun), sehingga tidak ada data pribadi
/// yang kita kumpulkan.
/// </summary>
public class PenyimpananBerkas : IPenyimpanan
{
    private readonly string _jalur;
    private readonly Dictionary<string, string> _data;

    public PenyimpananBerkas(string namaAplikasi)
    {
        var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), namaAplikasi);
        Directory.CreateDirectory(folder);
        _jalur = Path.Combine(folder, "progres.json");
        _data = Baca();
    }

    public string? Muat(string kunci) => _data.TryGetValue(kunci, out var nilai) ? nilai : null;

    public void Simpan(string kunci, string nilai)
    {
        _data[kunci] = nilai;
        try
        {
            File.WriteAllText(_jalur, JsonSerializer.Serialize(_data));
        }
        catch (IOException ex)
        {
            // Progres tidak tersimpan, tetapi aplikasi tetap berjalan dan pengguna diberi tahu lewat log.
            Debug.WriteLine($"Progres tidak dapat disimpan ke {_jalur}: {ex.Message}");
        }
    }

    private Dictionary<string, string> Baca()
    {
        try
        {
            if (File.Exists(_jalur))
                return JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText(_jalur)) ?? new();
        }
        catch (Exception e) when (e is IOException or JsonException)
        {
            // Berkas rusak atau tidak terbaca: mulai dari progres kosong, bukan menghentikan aplikasi.
            Debug.WriteLine($"Berkas progres rusak ({_jalur}): {e.Message}");
        }

        return new();
    }
}
