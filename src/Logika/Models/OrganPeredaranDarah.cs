namespace Logika.Models;

/// <summary>Organ yang tergabung dalam sistem peredaran darah.</summary>
public sealed class OrganPeredaranDarah : Organ
{
    public OrganPeredaranDarah(string nama, string letak, string fungsi, string gambarPath)
        : base(nama, letak, fungsi, gambarPath)
    {
    }

    public override string JelaskanProsesUtama()
        => $"Pengaliran darah ke seluruh tubuh dan paru-paru melalui {Nama}.";
}
