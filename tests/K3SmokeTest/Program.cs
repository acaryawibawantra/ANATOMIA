
using Logika.Pertanyaan;

Console.WriteLine("=== TEST K3 ANATOMIA ===");
Console.WriteLine();

// Membuat bank pertanyaan
var bank = new KumpulanPertanyaan();

// Menambahkan 3 jenis pertanyaan
bank.Tambah(new PilihanGanda(
    "Apa nama tulang paha?",
    new List<string>
    {
        "Tibia",
        "Femur",
        "Fibula",
        "Humerus"
    },
    "Femur"
));

bank.Tambah(new BenarSalah(
    "Jantung memiliki empat ruang.",
    true
));

bank.Tambah(new IsianSingkat(
    "Organ yang memompa darah?",
    "Jantung"
));

// TEST 1: Jawaban benar
Console.WriteLine("=== JAWABAN BENAR ===");

Console.WriteLine(bank.PeriksaJawaban(0, "Femur"));
Console.WriteLine(bank.PeriksaJawaban(1, "true"));
Console.WriteLine(bank.PeriksaJawaban(2, "Jantung"));

// TEST 2: Jawaban salah
Console.WriteLine();
Console.WriteLine("=== JAWABAN SALAH ===");

Console.WriteLine(bank.PeriksaJawaban(0, "Tibia"));
Console.WriteLine(bank.PeriksaJawaban(1, "false"));
Console.WriteLine(bank.PeriksaJawaban(2, "Paru-paru"));

// TEST 3: Polimorfisme melalui tipe induk
Console.WriteLine();
Console.WriteLine("=== POLIMORFISME ===");

foreach (Pertanyaan pertanyaan in bank.Daftar)
{
    Console.WriteLine(pertanyaan.ToString());

    Console.WriteLine(
        "Jawaban benar: " +
        pertanyaan.DapatkanJawabanBenar()
    );

    Console.WriteLine();
}

Console.WriteLine("=== TEST SELESAI ===");
