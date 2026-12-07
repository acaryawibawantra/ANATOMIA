using Logika.Penilaian;
using Logika.Services;

namespace Aplikasi;

/// <summary>
/// Konteks bersama aplikasi (katalog level, manajer skor &amp; progres, strategi penilaian)
/// yang diteruskan ke setiap form. Ini wujud dependency injection sederhana (K4).
/// </summary>
public sealed class KonteksAplikasi
{
    public KonteksAplikasi(IReadOnlyList<Konten.LevelKonten> katalog, ManagerSkor skor, ManagerProgres progres)
    {
        Katalog = katalog ?? throw new ArgumentNullException(nameof(katalog));
        Skor = skor ?? throw new ArgumentNullException(nameof(skor));
        Progres = progres ?? throw new ArgumentNullException(nameof(progres));
    }

    public IReadOnlyList<Konten.LevelKonten> Katalog { get; }

    public ManagerSkor Skor { get; }

    public ManagerProgres Progres { get; }

    public IStrategiPenilaian Strategi { get; } = new PenilaianBerbobot();
}
