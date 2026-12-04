using Logika.Kuis;
using Logika.Models;
using Logika.Pemutaran;

namespace Aplikasi.Konten;

/// <summary>
/// Konten contoh untuk menjalankan aplikasi. Konten lengkap (3 level, minimal 30 butir)
/// disediakan lewat issue #15; berkas ini dipakai agar UI dapat dicoba terlebih dahulu.
/// </summary>
public static class DemoKonten
{
    /// <summary>Mengembalikan seluruh level yang tersedia di aplikasi.</summary>
    public static IReadOnlyList<LevelKonten> Semua() => new List<LevelKonten>
    {
        LevelPencernaan(),
        LevelPernapasan(),
        LevelPeredaranDarah(),
    };

    private static LevelKonten LevelPencernaan()
    {
        var mulut = new OrganPencernaan("Mulut", "Kepala", "Mengunyah dan memulai pencernaan makanan", "Images/mulut.png");
        mulut.TambahBagian("Gigi");
        mulut.TambahBagian("Lidah");
        mulut.TambahBagian("Air liur");

        var kerongkongan = new OrganPencernaan("Kerongkongan (Esofagus)", "Leher", "Mendorong makanan menuju lambung", "Images/kerongkongan.png");
        kerongkongan.TambahBagian("Otot polos");

        var lambung = new OrganPencernaan("Lambung", "Rongga perut kiri atas", "Mencerna makanan dengan asam dan enzim", "Images/lambung.png");
        lambung.TambahBagian("Asam lambung");
        lambung.TambahBagian("Enzim pepsin");

        var ususHalus = new OrganPencernaan("Usus Halus", "Rongga perut", "Menyerap sari-sari makanan", "Images/usus-halus.png");
        ususHalus.TambahBagian("Usus dua belas jari");
        ususHalus.TambahBagian("Usus kosong");
        ususHalus.TambahBagian("Usus penyerapan");

        var sistem = new SistemOrgan(
            "Sistem Pencernaan",
            "Mengolah makanan menjadi energi dan nutrisi bagi tubuh.",
            new Organ[] { mulut, kerongkongan, lambung, ususHalus });

        var animasi = new Animasi("Level 1 — Sistem Pencernaan");
        animasi.TambahFrame(new Frame("Mulut", "Makanan dikunyah oleh gigi dan dicampur air liur.", 6));
        animasi.TambahFrame(new Frame("Kerongkongan", "Makanan didorong oleh otot menuju lambung.", 5));
        animasi.TambahFrame(new Frame("Lambung", "Makanan dicerna oleh asam lambung dan enzim.", 6));

        animasi.TambahCheckpoint(0, new PilihanGanda(
            "Organ yang memulai proses pencernaan makanan adalah ...",
            new[] { "Mulut", "Lambung", "Kerongkongan", "Usus halus" },
            "Mulut"));

        animasi.TambahCheckpoint(2, new IsianSingkat(
            "Nama lain dari kerongkongan adalah ...",
            "Esofagus"));

        return new LevelKonten(1, "Sistem Pencernaan", sistem, animasi);
    }

    private static LevelKonten LevelPernapasan()
    {
        var hidung = new OrganPernapasan("Hidung", "Wajah", "Menyaring dan menghangatkan udara yang masuk", "Images/hidung.png");
        hidung.TambahBagian("Rambut hidung");
        hidung.TambahBagian("Selaput lendir");

        var trakea = new OrganPernapasan("Trakea (Batok Tenggorokan)", "Leher", "Menyalurkan udara menuju paru-paru", "Images/trakea.png");
        trakea.TambahBagian("Cincin tulang rawan");

        var paruParu = new OrganPernapasan("Paru-paru", "Rongga dada", "Tempat pertukaran oksigen dan karbon dioksida", "Images/paru-paru.png");
        paruParu.TambahBagian("Bronkus");
        paruParu.TambahBagian("Alveolus");

        var sistem = new SistemOrgan(
            "Sistem Pernapasan",
            "Memasukkan oksigen dan membuang karbon dioksida dari tubuh.",
            new Organ[] { hidung, trakea, paruParu });

        var animasi = new Animasi("Level 2 — Sistem Pernapasan");
        animasi.TambahFrame(new Frame("Hidung", "Udara masuk, disaring rambut hidung dan dihangatkan.", 5));
        animasi.TambahFrame(new Frame("Trakea", "Udara bergerak turun melewati batang tenggorokan.", 4));
        animasi.TambahFrame(new Frame("Paru-paru", "Di alveolus, oksigen masuk ke darah dan karbon dioksida keluar.", 7));

        animasi.TambahCheckpoint(0, new BenarSalah(
            "Rambut hidung berfungsi menyaring kotoran dari udara yang masuk.",
            true));

        animasi.TambahCheckpoint(2, new PilihanGanda(
            "Tempat pertukaran oksigen dan karbon dioksida di paru-paru adalah ...",
            new[] { "Alveolus", "Bronkus", "Trakea", "Diafragma" },
            "Alveolus"));

        return new LevelKonten(2, "Sistem Pernapasan", sistem, animasi);
    }

    private static LevelKonten LevelPeredaranDarah()
    {
        var jantung = new OrganPeredaranDarah("Jantung", "Rongga dada kiri", "Memompa darah ke seluruh tubuh", "Images/jantung.png");
        jantung.TambahBagian("Serambi kanan");
        jantung.TambahBagian("Serambi kiri");
        jantung.TambahBagian("Bilik kanan");
        jantung.TambahBagian("Bilik kiri");

        var arteri = new OrganPeredaranDarah("Arteri", "Seluruh tubuh", "Membawa darah kaya oksigen keluar dari jantung", "Images/arteri.png");
        arteri.TambahBagian("Aorta");

        var vena = new OrganPeredaranDarah("Vena", "Seluruh tubuh", "Membawa darah menuju jantung", "Images/vena.png");
        vena.TambahBagian("Vena cava");

        var sistem = new SistemOrgan(
            "Sistem Peredaran Darah",
            "Mengalirkan darah, oksigen dan nutrisi ke seluruh tubuh.",
            new Organ[] { jantung, arteri, vena });

        var animasi = new Animasi("Level 3 — Sistem Peredaran Darah");
        animasi.TambahFrame(new Frame("Jantung", "Jantung memompa darah keluar melalui arteri.", 6));
        animasi.TambahFrame(new Frame("Arteri", "Arteri mengantar darah kaya oksigen ke seluruh tubuh.", 5));
        animasi.TambahFrame(new Frame("Vena", "Vena membawa darah kembali ke jantung.", 5));

        animasi.TambahCheckpoint(0, new PilihanGanda(
            "Jantung manusia memiliki berapa ruang?",
            new[] { "Dua", "Tiga", "Empat", "Lima" },
            "Empat"));

        animasi.TambahCheckpoint(2, new BenarSalah(
            "Vena adalah pembuluh darah yang membawa darah menuju jantung.",
            true));

        return new LevelKonten(3, "Sistem Peredaran Darah", sistem, animasi);
    }
}
