namespace Logika.Anatomia3D;

/// <summary>Gambar hasil render beserta informasi bagian mana yang berada di tiap piksel.</summary>
public sealed class HasilRender
{
    private readonly int[] _piksel;
    private readonly short[] _bagian;

    internal HasilRender(int lebar, int tinggi, int[] piksel, short[] bagian, IReadOnlyList<PenandaTampil> penanda)
    {
        Lebar = lebar;
        Tinggi = tinggi;
        _piksel = piksel;
        _bagian = bagian;
        Penanda = penanda;
    }

    public int Lebar { get; }

    public int Tinggi { get; }

    /// <summary>Piksel ARGB baris demi baris; latar belakang transparan.</summary>
    public ReadOnlyMemory<int> Piksel => _piksel;

    public IReadOnlyList<PenandaTampil> Penanda { get; }

    /// <summary>Indeks bagian organ pada piksel tersebut, atau -1 bila latar belakang.</summary>
    public int BagianPada(int x, int y) =>
        x < 0 || y < 0 || x >= Lebar || y >= Tinggi ? -1 : _bagian[y * Lebar + x];
}
