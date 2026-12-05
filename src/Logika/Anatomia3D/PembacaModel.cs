using System.Text;
using Logika.Exceptions;

namespace Logika.Anatomia3D;

/// <summary>
/// Membaca berkas model organ (*.org). Susunan berkas: "ORG1", jumlah bagian, lalu untuk tiap bagian
/// nama, keterangan, warna, penanda, daftar titik (posisi + normal), dan daftar segitiga.
/// </summary>
public static class PembacaModel
{
    private const int BatasBagian = 64;
    private const int BatasUnsur = 1_000_000;
    private const int BatasTeks = 2000;

    /// <exception cref="BerkasRusakException">Isi berkas tidak sesuai susunan model.</exception>
    public static ModelOrgan3D Muat(Stream sumber)
    {
        ArgumentNullException.ThrowIfNull(sumber);

        try
        {
            using var baca = new BinaryReader(sumber, Encoding.UTF8, leaveOpen: true);

            if (Encoding.ASCII.GetString(baca.ReadBytes(4)) != "ORG1")
                throw new BerkasRusakException("Berkas bukan model organ ANATOMIA.");

            int jumlah = BacaJumlah(baca, BatasBagian);
            var daftar = new List<BagianOrgan>(jumlah);
            for (int i = 0; i < jumlah; i++)
                daftar.Add(BacaBagian(baca));

            return new ModelOrgan3D(daftar);
        }
        catch (EndOfStreamException ex)
        {
            throw new BerkasRusakException("Berkas model terpotong.", ex);
        }
        catch (ArgumentException ex)
        {
            throw new BerkasRusakException("Isi berkas model tidak valid.", ex);
        }
    }

    private static BagianOrgan BacaBagian(BinaryReader baca)
    {
        string nama = BacaTeks(baca);
        string keterangan = BacaTeks(baca);
        int warna = (int)baca.ReadUInt32();
        bool adaPenanda = baca.ReadByte() != 0;
        var penanda = BacaTitik(baca);

        int jumlahTitik = BacaJumlah(baca, BatasUnsur);
        var titik = new Titik3[jumlahTitik];
        var normal = new Titik3[jumlahTitik];
        for (int i = 0; i < jumlahTitik; i++)
        {
            titik[i] = BacaTitik(baca);
            normal[i] = BacaTitik(baca);
        }

        var indeks = new int[BacaJumlah(baca, BatasUnsur) * 3];
        for (int i = 0; i < indeks.Length; i++)
            indeks[i] = baca.ReadInt32();

        return new BagianOrgan(nama, keterangan, warna, adaPenanda, penanda, titik, normal, indeks);
    }

    private static Titik3 BacaTitik(BinaryReader baca) =>
        new(baca.ReadSingle(), baca.ReadSingle(), baca.ReadSingle());

    private static string BacaTeks(BinaryReader baca) =>
        Encoding.UTF8.GetString(baca.ReadBytes(BacaJumlah(baca, BatasTeks)));

    private static int BacaJumlah(BinaryReader baca, int batas)
    {
        int n = baca.ReadInt32();
        if (n < 0 || n > batas)
            throw new BerkasRusakException("Jumlah data pada berkas model tidak masuk akal.");
        return n;
    }
}
