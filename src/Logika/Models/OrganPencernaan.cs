
namespace Logika.Models;

public sealed class OrganPencernaan : Organ
{
    public OrganPencernaan(string nama, string letak, string fungsi, string gambarPath)
        : base(nama, letak, fungsi, gambarPath)
    {
    }
}