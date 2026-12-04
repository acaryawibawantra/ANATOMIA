using Logika;
using Logika.Events;
using Logika.Exceptions;
using Logika.Kuis;
using Logika.Pemutaran;
using Logika.Penilaian;
using Logika.Services;

Console.WriteLine("=== UJI ALUR BELAJAR ANATOMIA (end-to-end) ===");
Console.WriteLine();

// Komponen disusun lewat dependency injection.
var penyimpanan = new PenyimpananMemori();
var managerSkor = new ManagerSkor(penyimpanan);
managerSkor.SkorBerubah += (_, e) =>
    Console.WriteLine($"  [event SkorBerubah] {e.SkorLama} -> {e.SkorBaru} (selisih {e.Selisih})");

// Menyusun animasi Level 1: 3 frame + 2 checkpoint (Interactive Animation Checkpoint).
var animasi = new Animasi("Level 1 — Sistem Pencernaan");
animasi.TambahFrame(new Frame("Mulut", "Makanan dikunyah dan mulai dicerna.", 5));
animasi.TambahFrame(new Frame("Kerongkongan", "Makanan didorong menuju lambung.", 4));
animasi.TambahFrame(new Frame("Lambung", "Makanan dicerna dengan bantuan asam lambung.", 6));

animasi.TambahCheckpoint(0, new PilihanGanda(
    "Organ yang memulai pencernaan makanan?",
    new[] { "Mulut", "Lambung", "Usus halus", "Hati" },
    "Mulut"));

animasi.TambahCheckpoint(2, new IsianSingkat(
    "Nama lain dari kerongkongan adalah ...",
    "Esofagus"));

var strategi = new PenilaianBerbobot();

// SesiBelajar mengimplementasikan IDisposable -> dipakai dengan 'using'.
using (var sesi = new SesiBelajar(1, animasi, managerSkor, strategi))
{
    sesi.LevelSelesai += (_, e) =>
        Console.WriteLine($"  [event LevelSelesai] Level {e.Level} selesai. Skor akhir: {e.SkorAkhir}");

    // Jawaban pengguna untuk tiap checkpoint, dikirim berurutan.
    var jawabanPengguna = new Queue<string>(new[] { "Mulut", "esofagus" });

    while (!sesi.Selesai)
    {
        sesi.Lanjut();

        if (animasi.CheckpointAktif is { } checkpoint)
        {
            string jawaban = jawabanPengguna.Dequeue();
            Console.WriteLine($"  Tanya: {checkpoint.Pertanyaan.Teks}");

            bool benar = sesi.JawabCheckpoint(jawaban, bobot: 2);
            Console.WriteLine($"  Jawab: \"{jawaban}\" -> {(benar ? "BENAR" : "SALAH")}");
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Total skor akhir: {managerSkor.Skor}");
}

// --- Uji K5: exception kustom + try/catch/finally ---
Console.WriteLine();
Console.WriteLine("=== UJI K5: EXCEPTION & LIFECYCLE ===");

var animasiUji = new Animasi("Uji Exception");
animasiUji.TambahFrame(new Frame("Jantung", "Organ pemompa darah.", 3));
animasiUji.TambahCheckpoint(0, new BenarSalah("Jantung manusia memiliki dua ruang.", false));
animasiUji.Lanjut();

try
{
    animasiUji.JawabCheckpoint("   "); // jawaban kosong -> tidak valid
}
catch (JawabanTidakValidException ex)
{
    Console.WriteLine($"  Tertangkap JawabanTidakValidException: {ex.Message}");
}
finally
{
    Console.WriteLine("  finally: blok pembersihan dijalankan.");
}

Console.WriteLine();
Console.WriteLine("=== SELESAI ===");
