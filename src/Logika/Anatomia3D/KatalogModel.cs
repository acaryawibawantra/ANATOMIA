namespace Logika.Anatomia3D;

/// <summary>Menentukan berkas model 3D untuk sebuah nama organ.</summary>
public static class KatalogModel
{
    private static readonly (string Kata, string Berkas)[] Daftar =
    {
        ("mulut", "mulut.org"),
        ("kerongkongan", "kerongkongan.org"),
        ("lambung", "lambung.org"),
        ("usus halus", "usus-halus.org"),
        ("hidung", "hidung.org"),
        ("trakea", "trakea.org"),
        ("paru", "paru-paru.org"),
        ("jantung", "jantung.org"),
        ("arteri", "arteri.org"),
        ("vena", "vena.org"),
    };

    /// <summary>Nama berkas model, atau <c>null</c> bila organ belum punya model.</summary>
    public static string? NamaBerkas(string? namaOrgan)
    {
        if (string.IsNullOrWhiteSpace(namaOrgan))
            return null;

        foreach (var (kata, berkas) in Daftar)
        {
            if (namaOrgan.StartsWith(kata, StringComparison.OrdinalIgnoreCase))
                return berkas;
        }

        return null;
    }
}
