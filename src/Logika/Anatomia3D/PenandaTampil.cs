namespace Logika.Anatomia3D;

/// <summary>Penanda satu bagian organ pada gambar hasil render.</summary>
/// <param name="Bagian">Indeks bagian pada model.</param>
/// <param name="Posisi">Letak penanda di layar.</param>
/// <param name="Tampak">False bila penanda tertutup bagian lain.</param>
public sealed record PenandaTampil(int Bagian, Titik2 Posisi, bool Tampak);
