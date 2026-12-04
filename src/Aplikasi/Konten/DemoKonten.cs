using Logika.Kuis;
using Logika.Models;
using Logika.Pemutaran;

namespace Aplikasi.Konten;

/// <summary>
/// Konten contoh untuk menjalankan aplikasi. Konten lengkap (3 level, minimal 30 butir)
/// disediakan lewat issue #15; berkas ini dipakai agar UI dapat dicoba terlebih dahulu.
/// Setiap level berisi animasi (frame + 2 checkpoint) dan bank kuis final 10 butir.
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
        animasi.TambahFrame(new Frame("Usus Halus", "Sari-sari makanan diserap di usus halus.", 5));

        animasi.TambahCheckpoint(0, new PilihanGanda(
            "Organ yang memulai proses pencernaan makanan adalah ...",
            new[] { "Mulut", "Lambung", "Kerongkongan", "Usus halus" },
            "Mulut")
        {
            Penjelasan = "Pencernaan dimulai di mulut. Gigi mengunyah makanan dan air liur memecah zat tepung.",
        });

        animasi.TambahCheckpoint(2, new IsianSingkat(
            "Nama lain dari kerongkongan adalah ...",
            "Esofagus")
        {
            Penjelasan = "Kerongkongan disebut juga esofagus, saluran yang mendorong makanan ke lambung.",
        });

        animasi.TambahCheckpoint(3, new PilihanGanda(
            "Zat yang diserap usus halus untuk diedarkan ke seluruh tubuh adalah ...",
            new[] { "Sari-sari makanan", "Udara", "Darah", "Air liur" },
            "Sari-sari makanan")
        {
            Penjelasan = "Usus halus menyerap sari-sari makanan yang kemudian diedarkan darah ke seluruh tubuh.",
        });

        var kuisFinal = new List<Pertanyaan>
        {
            new PilihanGanda("Organ yang memulai proses pencernaan makanan adalah ...",
                new[] { "Mulut", "Lambung", "Kerongkongan", "Usus halus" }, "Mulut")
            { Penjelasan = "Di mulut, gigi mengunyah dan air liur memecah zat tepung sehingga pencernaan dimulai." },

            new PilihanGanda("Nama lain dari kerongkongan adalah ...",
                new[] { "Esofagus", "Trakea", "Duodenum", "Alveolus" }, "Esofagus")
            { Penjelasan = "Kerongkongan disebut esofagus. Trakea adalah saluran napas, duodenum bagian usus halus." },

            new PilihanGanda("Lambung mencerna makanan dengan bantuan ...",
                new[] { "Asam lambung dan enzim", "Air liur", "Empedu", "Oksigen" }, "Asam lambung dan enzim")
            { Penjelasan = "Lambung menghasilkan asam lambung dan enzim pepsin untuk memecah makanan." },

            new PilihanGanda("Penyerapan sari-sari makanan terjadi di ...",
                new[] { "Usus halus", "Lambung", "Kerongkongan", "Mulut" }, "Usus halus")
            { Penjelasan = "Sari-sari makanan diserap di usus halus, lalu diedarkan darah ke seluruh tubuh." },

            new BenarSalah("Gigi dan lidah membantu proses pencernaan di dalam mulut.", true)
            { Penjelasan = "Gigi mengunyah makanan dan lidah mengaduknya agar mudah ditelan." },

            new BenarSalah("Kerongkongan mendorong makanan menuju lambung dengan gerakan otot.", true)
            { Penjelasan = "Otot kerongkongan bergerak meremas (peristaltik) untuk mendorong makanan ke lambung." },

            new IsianSingkat("Enzim di lambung yang memecah protein disebut ...", "Pepsin")
            { Penjelasan = "Pepsin adalah enzim di lambung yang memecah protein menjadi bagian lebih kecil." },

            new PilihanGanda("Urutan organ pencernaan yang benar adalah ...",
                new[] { "Mulut → kerongkongan → lambung → usus halus", "Mulut → lambung → kerongkongan → usus halus", "Mulut → usus halus → lambung → kerongkongan", "Lambung → mulut → kerongkongan → usus halus" },
                "Mulut → kerongkongan → lambung → usus halus")
            { Penjelasan = "Makanan melewati mulut, kerongkongan, lambung, lalu usus halus secara berurutan." },

            new BenarSalah("Usus halus adalah tempat penyerapan nutrisi ke dalam darah.", true)
            { Penjelasan = "Nutrisi hasil pencernaan diserap dinding usus halus dan masuk ke aliran darah." },

            new IsianSingkat("Bagian usus halus yang pertama setelah lambung disebut usus ...", "Dua belas jari")
            { Penjelasan = "Usus dua belas jari (duodenum) adalah bagian pertama usus halus setelah lambung." },
        };

        return new LevelKonten(1, "Sistem Pencernaan", sistem, animasi, kuisFinal);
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
            true)
        {
            Penjelasan = "Rambut hidung dan selaput lendir menyaring debu serta menghangatkan udara yang masuk.",
        });

        animasi.TambahCheckpoint(2, new PilihanGanda(
            "Tempat pertukaran oksigen dan karbon dioksida di paru-paru adalah ...",
            new[] { "Alveolus", "Bronkus", "Trakea", "Diafragma" },
            "Alveolus")
        {
            Penjelasan = "Di alveolus, oksigen masuk ke darah dan karbon dioksida dikeluarkan.",
        });

        animasi.TambahCheckpoint(1, new PilihanGanda(
            "Saluran yang menghubungkan hidung dengan paru-paru adalah ...",
            new[] { "Trakea", "Esofagus", "Alveolus", "Diafragma" },
            "Trakea")
        {
            Penjelasan = "Trakea (batang tenggorokan) menyalurkan udara dari hidung menuju paru-paru.",
        });

        var kuisFinal = new List<Pertanyaan>
        {
            new BenarSalah("Rambut hidung berfungsi menyaring kotoran dari udara yang masuk.", true)
            { Penjelasan = "Rambut hidung menyaring debu, selaput lendir menghangatkan dan melembapkan udara." },

            new PilihanGanda("Tempat pertukaran oksigen dan karbon dioksida di paru-paru adalah ...",
                new[] { "Alveolus", "Bronkus", "Trakea", "Diafragma" }, "Alveolus")
            { Penjelasan = "Alveolus adalah kantung kecil di paru-paru tempat pertukaran gas terjadi." },

            new PilihanGanda("Saluran yang menghubungkan hidung dengan paru-paru disebut ...",
                new[] { "Trakea", "Esofagus", "Alveolus", "Diafragma" }, "Trakea")
            { Penjelasan = "Trakea atau batang tenggorokan menyalurkan udara dari hidung menuju paru-paru." },

            new PilihanGanda("Udara yang masuk melalui hidung akan ...",
                new[] { "Disaring dan dihangatkan", "Langsung masuk lambung", "Berubah menjadi karbon dioksida", "Dibawa oleh darah lebih dulu" }, "Disaring dan dihangatkan")
            { Penjelasan = "Hidung menyaring, menghangatkan, dan melembapkan udara sebelum masuk ke saluran napas." },

            new BenarSalah("Bronkus adalah cabang trakea menuju paru-paru.", true)
            { Penjelasan = "Trakea bercabang menjadi dua bronkus yang menuju paru-paru kiri dan kanan." },

            new IsianSingkat("Pertukaran gas terjadi di kantung kecil bernama ...", "Alveolus")
            { Penjelasan = "Pertukaran oksigen dan karbon dioksida terjadi di alveolus." },

            new PilihanGanda("Gas yang dikeluarkan tubuh saat bernapas adalah ...",
                new[] { "Karbon dioksida", "Oksigen", "Nitrogen", "Helium" }, "Karbon dioksida")
            { Penjelasan = "Tubuh mengambil oksigen dan membuang karbon dioksida saat bernapas." },

            new BenarSalah("Diafragma membantu proses pernapasan dengan bergerak naik dan turun.", true)
            { Penjelasan = "Gerakan diafragma mengubah volume rongga dada sehingga udara masuk dan keluar." },

            new PilihanGanda("Fungsi utama sistem pernapasan adalah ...",
                new[] { "Mengambil oksigen dan membuang karbon dioksida", "Mencerna makanan", "Memompa darah", "Menyerap nutrisi" }, "Mengambil oksigen dan membuang karbon dioksida")
            { Penjelasan = "Sistem pernapasan memasukkan oksigen dan mengeluarkan karbon dioksida dari tubuh." },

            new IsianSingkat("Cabang trakea yang menuju paru-paru disebut ...", "Bronkus")
            { Penjelasan = "Bronkus adalah cabang trakea yang mengantar udara ke masing-masing paru-paru." },
        };

        return new LevelKonten(2, "Sistem Pernapasan", sistem, animasi, kuisFinal);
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
            "Empat")
        {
            Penjelasan = "Jantung punya 4 ruang: serambi kanan, serambi kiri, bilik kanan, dan bilik kiri.",
        });

        animasi.TambahCheckpoint(2, new BenarSalah(
            "Vena adalah pembuluh darah yang membawa darah menuju jantung.",
            true)
        {
            Penjelasan = "Vena membawa darah kembali ke jantung, sedangkan arteri membawa darah keluar dari jantung.",
        });

        animasi.TambahCheckpoint(1, new PilihanGanda(
            "Pembuluh yang membawa darah keluar dari jantung disebut ...",
            new[] { "Arteri", "Vena", "Kapiler", "Alveolus" },
            "Arteri")
        {
            Penjelasan = "Arteri membawa darah keluar dari jantung menuju seluruh tubuh.",
        });

        var kuisFinal = new List<Pertanyaan>
        {
            new PilihanGanda("Jantung manusia memiliki berapa ruang?",
                new[] { "Dua", "Tiga", "Empat", "Lima" }, "Empat")
            { Penjelasan = "Jantung memiliki 4 ruang: serambi kanan, serambi kiri, bilik kanan, dan bilik kiri." },

            new BenarSalah("Vena adalah pembuluh darah yang membawa darah menuju jantung.", true)
            { Penjelasan = "Vena membawa darah kembali menuju jantung, bukan keluar dari jantung." },

            new PilihanGanda("Pembuluh yang membawa darah kaya oksigen dari jantung ke seluruh tubuh adalah ...",
                new[] { "Arteri", "Vena", "Kapiler", "Alveolus" }, "Arteri")
            { Penjelasan = "Arteri membawa darah kaya oksigen keluar dari jantung menuju seluruh tubuh." },

            new PilihanGanda("Ruang jantung yang memompa darah ke seluruh tubuh adalah ...",
                new[] { "Bilik kiri", "Bilik kanan", "Serambi kiri", "Serambi kanan" }, "Bilik kiri")
            { Penjelasan = "Bilik kiri berotot tebal karena memompa darah kaya oksigen ke seluruh tubuh." },

            new PilihanGanda("Pembuluh darah terbesar yang keluar dari jantung adalah ...",
                new[] { "Aorta", "Vena cava", "Arteri pulmonalis", "Kapiler" }, "Aorta")
            { Penjelasan = "Aorta adalah pembuluh terbesar yang membawa darah dari bilik kiri ke seluruh tubuh." },

            new IsianSingkat("Pembuluh yang membawa darah kembali ke jantung disebut ...", "Vena")
            { Penjelasan = "Vena membawa darah yang sudah sedikit oksigen kembali ke jantung." },

            new BenarSalah("Darah dari bilik kiri kaya oksigen lalu dipompa ke seluruh tubuh.", true)
            { Penjelasan = "Bilik kiri memompa darah kaya oksigen melalui aorta ke seluruh tubuh." },

            new PilihanGanda("Ruang jantung yang menerima darah dari seluruh tubuh adalah ...",
                new[] { "Serambi kanan", "Serambi kiri", "Bilik kanan", "Bilik kiri" }, "Serambi kanan")
            { Penjelasan = "Serambi kanan menerima darah yang kembali dari seluruh tubuh melalui vena cava." },

            new PilihanGanda("Pembuluh yang membawa darah menuju paru-paru adalah ...",
                new[] { "Arteri pulmonalis", "Aorta", "Vena cava", "Arteri" }, "Arteri pulmonalis")
            { Penjelasan = "Arteri pulmonalis membawa darah ke paru-paru untuk mengambil oksigen." },

            new BenarSalah("Jantung memompa darah agar oksigen dan nutrisi sampai ke seluruh tubuh.", true)
            { Penjelasan = "Jantung memompa darah yang membawa oksigen dan nutrisi ke seluruh sel tubuh." },
        };

        return new LevelKonten(3, "Sistem Peredaran Darah", sistem, animasi, kuisFinal);
    }
}
