using System.Diagnostics;
using Logika.Anatomia3D;
using Logika.Exceptions;

namespace Aplikasi.Services;

/// <summary>Memuat model 3D dari folder aset dan menyimpannya agar tidak dibaca berulang.</summary>
public static class GudangModel
{
    private static readonly Dictionary<string, ModelOrgan3D?> Simpanan = new();

    /// <summary>Model organ, atau <c>null</c> bila tidak tersedia (tampilan 2D dipakai sebagai gantinya).</summary>
    public static ModelOrgan3D? Ambil(string namaOrgan)
    {
        var berkas = KatalogModel.NamaBerkas(namaOrgan);
        if (berkas is null)
            return null;

        if (!Simpanan.TryGetValue(berkas, out var model))
            Simpanan[berkas] = model = Muat(Path.Combine(AppContext.BaseDirectory, "Assets", "Models", berkas));

        model?.ResetRotasi();
        return model;
    }

    private static ModelOrgan3D? Muat(string jalur)
    {
        try
        {
            using var aliran = File.OpenRead(jalur);
            return PembacaModel.Muat(aliran);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or BerkasRusakException)
        {
            Debug.WriteLine($"Model 3D tidak dapat dimuat ({jalur}): {ex.Message}");
            return null;
        }
    }
}
