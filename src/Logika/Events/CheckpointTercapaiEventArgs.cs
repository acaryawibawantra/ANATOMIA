namespace Logika.Events;

/// <summary>
/// K6 — Data event saat checkpoint dalam animasi tercapai.
/// Dipakai untuk memunculkan popup kuis di form: animasi berhenti, pertanyaan tampil.
/// </summary>
public class CheckpointTercapaiEventArgs : EventArgs
{
    public CheckpointTercapaiEventArgs(int indeksCheckpoint, string judulPertanyaan)
    {
        IndeksCheckpoint = indeksCheckpoint;
        JudulPertanyaan = judulPertanyaan ?? string.Empty;
    }

    /// <summary>Indeks frame tempat animasi berhenti.</summary>
    public int IndeksCheckpoint { get; }

    /// <summary>Teks pertanyaan yang harus dijawab pengguna.</summary>
    public string JudulPertanyaan { get; }
}
