namespace Logika.Events;

/// <summary>
/// K6 — Data event saat skor pengguna berubah.
/// Dipakai oleh event <c>SkorBerubah</c> di <see cref="Logika.Services.ManagerSkor"/>.
/// </summary>
public class SkorBerubahEventArgs : EventArgs
{
    public SkorBerubahEventArgs(int skorLama, int skorBaru)
    {
        SkorLama = skorLama;
        SkorBaru = skorBaru;
    }

    /// <summary>Skor sebelum perubahan.</summary>
    public int SkorLama { get; }

    /// <summary>Skor setelah perubahan.</summary>
    public int SkorBaru { get; }

    /// <summary>Selisih antara skor baru dan skor lama.</summary>
    public int Selisih => SkorBaru - SkorLama;
}
