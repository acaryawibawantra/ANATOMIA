namespace Logika.Models;

public sealed class OrganPeredaranDarah : Organ
{
    public OrganPeredaranDarah(string nama, string letak, string fungsi, string gambarPath)
        : base(nama, letak, fungsi, gambarPath)
    {
    }

    public override string JelaskanProsesUtama()
        => $"Pengaliran darah ke seluruh tubuh dan paru-paru melalui {Nama}.";
}
