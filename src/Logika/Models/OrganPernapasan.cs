namespace Logika.Models;

public sealed class OrganPernapasan : Organ
{
    public OrganPernapasan(string nama, string letak, string fungsi, string gambarPath)
        : base(nama, letak, fungsi, gambarPath)
    {
    }
}