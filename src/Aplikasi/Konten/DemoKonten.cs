using Logika.Kuis;
using Logika.Models;
using Logika.Pemutaran;

namespace Aplikasi.Konten;

/// <summary>
/// Konten pembelajaran 3 level (Pencernaan, Pernapasan, Peredaran Darah).
/// Setiap level berisi sistem organ, animasi dengan 3–4 checkpoint kuis mini,
/// dan bank kuis final berisi 10 butir (pilihan ganda, benar/salah, isian singkat).
/// Soal checkpoint dan kuis final sengaja dibuat berbeda agar tidak mengulang butir yang sama.
/// Total isi: 17 organ + 10 kuis mini + 30 soal kuis final = 57 butir.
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

        var ususBesar = new OrganPencernaan("Usus Besar", "Rongga perut bagian bawah", "Menyerap air dan membentuk sisa makanan", "Images/usus-besar.png");
        ususBesar.TambahBagian("Kolon");
        ususBesar.TambahBagian("Rektum");

        var hati = new OrganPencernaan("Hati", "Rongga perut kanan atas", "Menghasilkan empedu untuk membantu pencernaan lemak", "Images/hati.png");
        hati.TambahBagian("Lobus kanan");
        hati.TambahBagian("Lobus kiri");
        hati.TambahBagian("Kantung empedu");

        var pankreas = new OrganPencernaan("Pankreas", "Rongga perut, di belakang lambung", "Menghasilkan enzim pencernaan dan hormon insulin", "Images/pankreas.png");
        pankreas.TambahBagian("Enzim pencernaan");
        pankreas.TambahBagian("Insulin");

        var sistem = new SistemOrgan(
            "Sistem Pencernaan",
            "Mengolah makanan menjadi energi dan nutrisi bagi tubuh.",
            new Organ[] { mulut, kerongkongan, lambung, ususHalus, ususBesar, hati, pankreas });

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
        }, detikMuncul: 44.0);

        animasi.TambahCheckpoint(1, new IsianSingkat(
            "Nama lain dari kerongkongan adalah ...",
            "Esofagus")
        {
            Penjelasan = "Kerongkongan disebut juga esofagus, saluran yang mendorong makanan ke lambung.",
        }, detikMuncul: 71.5);

        animasi.TambahCheckpoint(2, new IsianSingkat(
            "Enzim di lambung yang memecah protein disebut ...",
            "Pepsin")
        {
            Penjelasan = "Lambung menghasilkan asam lambung dan enzim pepsin. Pepsin memecah protein menjadi bagian yang lebih kecil.",
        }, detikMuncul: 98.0);

        animasi.TambahCheckpoint(3, new PilihanGanda(
            "Zat yang diserap usus halus untuk diedarkan ke seluruh tubuh adalah ...",
            new[] { "Sari-sari makanan", "Udara", "Darah", "Air liur" },
            "Sari-sari makanan")
        {
            Penjelasan = "Usus halus menyerap sari-sari makanan yang kemudian diedarkan darah ke seluruh tubuh.",
        }, detikMuncul: 122.5);

        var kuisFinal = new List<Pertanyaan>
        {
            new PilihanGanda("Saluran yang menghubungkan mulut dengan lambung adalah ...",
                new[] { "Kerongkongan", "Trakea", "Usus halus", "Lambung" }, "Kerongkongan")
            { Penjelasan = "Setelah ditelan, makanan melewati kerongkongan (esofagus) menuju lambung." },

            new PilihanGanda("Zat di dalam mulut yang memecah zat tepung adalah ...",
                new[] { "Air liur", "Asam lambung", "Empedu", "Pepsin" }, "Air liur")
            { Penjelasan = "Air liur mengandung enzim yang mulai memecah zat tepung menjadi gula sederhana." },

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

            new PilihanGanda("Sari-sari makanan yang diserap usus halus diedarkan ke seluruh tubuh oleh ...",
                new[] { "Darah", "Air liur", "Udara", "Enzim" }, "Darah")
            { Penjelasan = "Sari-sari makanan masuk ke aliran darah lalu diedarkan ke seluruh tubuh." },

            new IsianSingkat("Bagian usus halus yang pertama setelah lambung disebut usus ...", "Dua belas jari")
            { Penjelasan = "Usus dua belas jari (duodenum) adalah bagian pertama usus halus setelah lambung." },
        };

        return new LevelKonten(1, "Sistem Pencernaan", sistem, animasi, kuisFinal, "pencernaan.mp4");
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

        var bronkus = new OrganPernapasan("Bronkus", "Rongga dada", "Membagi udara ke paru-paru kiri dan kanan", "Images/bronkus.png");
        bronkus.TambahBagian("Bronkus kiri");
        bronkus.TambahBagian("Bronkus kanan");

        var diafragma = new OrganPernapasan("Diafragma", "Dasar rongga dada", "Membantu pernapasan dengan bergerak naik dan turun", "Images/diafragma.png");
        diafragma.TambahBagian("Otot diafragma");

        var sistem = new SistemOrgan(
            "Sistem Pernapasan",
            "Memasukkan oksigen dan membuang karbon dioksida dari tubuh.",
            new Organ[] { hidung, trakea, paruParu, bronkus, diafragma });

        var animasi = new Animasi("Level 2 — Sistem Pernapasan");
        animasi.TambahFrame(new Frame("Hidung", "Udara masuk, disaring rambut hidung dan dihangatkan.", 5));
        animasi.TambahFrame(new Frame("Trakea", "Udara bergerak turun melewati batang tenggorokan.", 4));
        animasi.TambahFrame(new Frame("Paru-paru", "Di alveolus, oksigen masuk ke darah dan karbon dioksida keluar.", 7));

        animasi.TambahCheckpoint(0, new BenarSalah(
            "Rambut hidung berfungsi menyaring kotoran dari udara yang masuk.",
            true)
        {
            Penjelasan = "Rambut hidung dan selaput lendir menyaring debu serta menghangatkan udara yang masuk.",
        }, detikMuncul: 31.0);

        animasi.TambahCheckpoint(1, new PilihanGanda(
            "Saluran yang menghubungkan hidung dengan paru-paru adalah ...",
            new[] { "Trakea", "Esofagus", "Alveolus", "Diafragma" },
            "Trakea")
        {
            Penjelasan = "Trakea (batang tenggorokan) menyalurkan udara dari hidung menuju paru-paru.",
        }, detikMuncul: 50.5);

        animasi.TambahCheckpoint(2, new PilihanGanda(
            "Tempat pertukaran oksigen dan karbon dioksida di paru-paru adalah ...",
            new[] { "Alveolus", "Bronkus", "Trakea", "Diafragma" },
            "Alveolus")
        {
            Penjelasan = "Di alveolus, oksigen masuk ke darah dan karbon dioksida dikeluarkan.",
        }, detikMuncul: 87.0);

        var kuisFinal = new List<Pertanyaan>
        {
            new PilihanGanda("Organ pernapasan yang pertama dilalui udara saat masuk ke tubuh adalah ...",
                new[] { "Hidung", "Trakea", "Paru-paru", "Diafragma" }, "Hidung")
            { Penjelasan = "Udara pertama kali masuk melalui hidung sebelum menuju saluran napas berikutnya." },

            new PilihanGanda("Selaput lendir di dalam hidung berfungsi untuk ...",
                new[] { "Menghangatkan dan melembapkan udara", "Menyerap oksigen", "Menghasilkan karbon dioksida", "Memompa darah" }, "Menghangatkan dan melembapkan udara")
            { Penjelasan = "Selaput lendir menghangatkan dan melembapkan udara agar nyaman masuk ke paru-paru." },

            new PilihanGanda("Trakea tetap terbuka karena dindingnya diperkuat oleh ...",
                new[] { "Cincin tulang rawan", "Otot polos", "Selaput lendir", "Alveolus" }, "Cincin tulang rawan")
            { Penjelasan = "Cincin tulang rawan menjaga trakea tetap terbuka agar udara lancar mengalir." },

            new BenarSalah("Paru-paru manusia terletak di dalam rongga dada dan dilindungi tulang rusuk.", true)
            { Penjelasan = "Paru-paru berada di rongga dada dan terlindungi oleh tulang rusuk." },

            new BenarSalah("Bronkus adalah cabang trakea menuju paru-paru.", true)
            { Penjelasan = "Trakea bercabang menjadi dua bronkus yang menuju paru-paru kiri dan kanan." },

            new IsianSingkat("Gas yang dibutuhkan tubuh untuk bernapas adalah ...", "Oksigen")
            { Penjelasan = "Tubuh membutuhkan oksigen untuk menghasilkan energi melalui pernapasan." },

            new PilihanGanda("Gas yang dikeluarkan tubuh saat bernapas adalah ...",
                new[] { "Karbon dioksida", "Oksigen", "Nitrogen", "Helium" }, "Karbon dioksida")
            { Penjelasan = "Saat bernapas, tubuh mengambil oksigen dan membuang karbon dioksida." },

            new BenarSalah("Diafragma membantu proses pernapasan dengan bergerak naik dan turun.", true)
            { Penjelasan = "Gerakan diafragma mengubah volume rongga dada sehingga udara masuk dan keluar." },

            new PilihanGanda("Fungsi utama sistem pernapasan adalah ...",
                new[] { "Mengambil oksigen dan membuang karbon dioksida", "Mencerna makanan", "Memompa darah", "Menyerap nutrisi" }, "Mengambil oksigen dan membuang karbon dioksida")
            { Penjelasan = "Sistem pernapasan memasukkan oksigen dan mengeluarkan karbon dioksida dari tubuh." },

            new PilihanGanda("Dinding alveolus sangat tipis sehingga memudahkan ...",
                new[] { "Pertukaran gas", "Penyerapan makanan", "Pemompaan darah", "Penyaringan udara" }, "Pertukaran gas")
            { Penjelasan = "Dinding alveolus tipis agar oksigen dan karbon dioksida mudah bertukar dengan darah." },
        };

        return new LevelKonten(2, "Sistem Pernapasan", sistem, animasi, kuisFinal, "pernapasan.mp4");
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

        var kapiler = new OrganPeredaranDarah("Kapiler", "Seluruh jaringan tubuh", "Tempat pertukaran oksigen, nutrisi, dan sisa metabolisme", "Images/kapiler.png");
        kapiler.TambahBagian("Dinding tipis");

        var darah = new OrganPeredaranDarah("Darah", "Seluruh tubuh", "Mengangkut oksigen, nutrisi, dan sisa metabolisme", "Images/darah.png");
        darah.TambahBagian("Sel darah merah");
        darah.TambahBagian("Plasma darah");

        var sistem = new SistemOrgan(
            "Sistem Peredaran Darah",
            "Mengalirkan darah, oksigen dan nutrisi ke seluruh tubuh.",
            new Organ[] { jantung, arteri, vena, kapiler, darah });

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
        }, detikMuncul: 54.0);

        animasi.TambahCheckpoint(1, new PilihanGanda(
            "Pembuluh yang membawa darah keluar dari jantung disebut ...",
            new[] { "Arteri", "Vena", "Kapiler", "Alveolus" },
            "Arteri")
        {
            Penjelasan = "Arteri membawa darah keluar dari jantung menuju seluruh tubuh.",
        }, detikMuncul: 98.5);

        animasi.TambahCheckpoint(2, new BenarSalah(
            "Vena adalah pembuluh darah yang membawa darah menuju jantung.",
            true)
        {
            Penjelasan = "Vena membawa darah kembali ke jantung, sedangkan arteri membawa darah keluar dari jantung.",
        }, detikMuncul: 128.0);

        var kuisFinal = new List<Pertanyaan>
        {
            new PilihanGanda("Ruang jantung yang memompa darah ke seluruh tubuh adalah ...",
                new[] { "Bilik kiri", "Bilik kanan", "Serambi kiri", "Serambi kanan" }, "Bilik kiri")
            { Penjelasan = "Bilik kiri berotot tebal karena memompa darah kaya oksigen ke seluruh tubuh." },

            new PilihanGanda("Pembuluh darah terbesar yang keluar dari jantung adalah ...",
                new[] { "Aorta", "Vena cava", "Arteri pulmonalis", "Kapiler" }, "Aorta")
            { Penjelasan = "Aorta adalah pembuluh terbesar yang membawa darah dari bilik kiri ke seluruh tubuh." },

            new PilihanGanda("Ruang jantung yang menerima darah dari seluruh tubuh adalah ...",
                new[] { "Serambi kanan", "Serambi kiri", "Bilik kanan", "Bilik kiri" }, "Serambi kanan")
            { Penjelasan = "Serambi kanan menerima darah yang kembali dari seluruh tubuh melalui vena cava." },

            new PilihanGanda("Pembuluh yang membawa darah menuju paru-paru adalah ...",
                new[] { "Arteri pulmonalis", "Aorta", "Vena cava", "Arteri" }, "Arteri pulmonalis")
            { Penjelasan = "Arteri pulmonalis membawa darah ke paru-paru untuk mengambil oksigen." },

            new IsianSingkat("Ruang jantung yang memompa darah menuju paru-paru adalah bilik ...", "Kanan")
            { Penjelasan = "Bilik kanan memompa darah menuju paru-paru untuk mengambil oksigen." },

            new PilihanGanda("Pembuluh darah terkecil yang menghubungkan arteri dan vena disebut ...",
                new[] { "Kapiler", "Aorta", "Vena cava", "Arteri pulmonalis" }, "Kapiler")
            { Penjelasan = "Kapiler adalah pembuluh terkecil tempat pertukaran zat antara darah dan jaringan." },

            new PilihanGanda("Darah dari seluruh tubuh yang miskin oksigen masuk ke jantung melalui ...",
                new[] { "Vena cava", "Aorta", "Arteri pulmonalis", "Kapiler" }, "Vena cava")
            { Penjelasan = "Vena cava membawa darah dari seluruh tubuh menuju serambi kanan jantung." },

            new PilihanGanda("Fungsi utama darah dalam tubuh adalah ...",
                new[] { "Mengangkut oksigen dan nutrisi", "Mencerna makanan", "Menyaring udara", "Menghasilkan empedu" }, "Mengangkut oksigen dan nutrisi")
            { Penjelasan = "Darah mengangkut oksigen dan nutrisi ke seluruh sel serta membawa sisa metabolisme." },

            new BenarSalah("Bilik jantung berfungsi memompa darah keluar dari jantung.", true)
            { Penjelasan = "Bilik (ventrikel) memompa darah keluar dari jantung menuju paru-paru atau seluruh tubuh." },

            new BenarSalah("Serambi jantung berfungsi menerima darah yang masuk ke jantung.", true)
            { Penjelasan = "Serambi (atrium) menerima darah yang masuk ke jantung sebelum diteruskan ke bilik." },
        };

        return new LevelKonten(3, "Sistem Peredaran Darah", sistem, animasi, kuisFinal, "darah.mp4");
    }
}
