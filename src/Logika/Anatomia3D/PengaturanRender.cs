namespace Logika.Anatomia3D;

/// <summary>Ukuran kanvas dan cara model digambar.</summary>
/// <param name="Lebar">Lebar gambar (piksel).</param>
/// <param name="Tinggi">Tinggi gambar (piksel).</param>
/// <param name="PusatX">Posisi mendatar pusat model.</param>
/// <param name="PusatY">Posisi tegak pusat model.</param>
/// <param name="Skala">Jari-jari model dalam piksel.</param>
/// <param name="Cuplikan">Cuplikan per piksel tiap arah: 1 = cepat, 2 = tepi halus.</param>
/// <param name="BagianTerpilih">Indeks bagian yang disorot, atau -1 bila tidak ada.</param>
public sealed record PengaturanRender(
    int Lebar, int Tinggi, float PusatX, float PusatY, float Skala, int Cuplikan = 2, int BagianTerpilih = -1);
