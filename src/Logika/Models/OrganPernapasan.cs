namespace Logika.Models;

/// <summary>Organ yang tergabung dalam sistem pernapasan.</summary>
public sealed class OrganPernapasan : Organ
{
    public OrganPernapasan(string nama, string letak, string fungsi, string gambarPath)
        : base(nama, letak, fungsi, gambarPath)
    {
    }

    public override string JelaskanProsesUtama()
        => $"Pertukaran udara dan gas (oksigen dan karbon dioksida) pada {Nama}.";
}
