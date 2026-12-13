namespace Logika.Models;

/// <summary>Organ yang tergabung dalam sistem pencernaan.</summary>
public sealed class OrganPencernaan : Organ
{
    public OrganPencernaan(string nama, string letak, string fungsi, string gambarPath)
        : base(nama, letak, fungsi, gambarPath)
    {
    }

    public override string JelaskanProsesUtama()
        => $"Pencernaan makanan dan penyerapan nutrisi pada {Nama}.";
}
