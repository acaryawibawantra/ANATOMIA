using Aplikasi.Konten;
using Aplikasi.Services;
using Logika;
using Logika.Services;

namespace Aplikasi;

/// <summary>Titik masuk aplikasi: merakit penyimpanan, manajer, dan konteks lalu membuka menu utama.</summary>
internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Dependency injection sederhana: seluruh form memakai penyimpanan yang sama.
        // PenyimpananBerkas menulis ke %AppData%\ANATOMIA (tidak mengirim data ke mana pun).
        IPenyimpanan penyimpanan = new PenyimpananBerkas("ANATOMIA");
        var managerSkor = new ManagerSkor(penyimpanan);
        var managerProgres = new ManagerProgres(penyimpanan);

        var konteks = new KonteksAplikasi(DemoKonten.Semua(), managerSkor, managerProgres);

        Application.Run(new FormUtama(konteks));
    }
}
