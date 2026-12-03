using Logika;
using Logika.Penilaian;
using Logika.Services;

var penyimpanan = new PenyimpananMemori();
var progres = new ManagerProgres(penyimpanan);

Console.WriteLine($"Skor awal: {progres.MuatSkor()}, level awal: {progres.MuatLevel()}");

progres.SimpanSkor(40);
progres.SimpanLevel(2);
Console.WriteLine($"Setelah simpan: {progres.MuatSkor()}, level {progres.MuatLevel()}");

IStrategiPenilaian[] strategi = { new PenilaianBiasa(), new PenilaianBerbobot() };
foreach (var s in strategi)
    Console.WriteLine($"{s.GetType().Name}: benar bobot 3 = {s.HitungSkor(true, 3)}");

try { progres.SimpanSkor(-5); }
catch (ArgumentException e) { Console.WriteLine("Ditolak: " + e.Message); }