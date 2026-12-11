using Logika.Events;
using Logika.Exceptions;
using Logika.Kuis;

namespace Logika.Pemutaran;

/// <summary>
/// K6 — Animasi pembelajaran dengan checkpoint interaktif.
/// Animasi diputar frame demi frame. Bila mencapai checkpoint, animasi berhenti
/// (event <see cref="CheckpointTercapai"/>) sampai pengguna menjawab pertanyaan,
/// lalu boleh lanjut. Setelah frame terakhir, event <see cref="AnimasiSelesai"/> dipicu.
/// </summary>
public class Animasi
{
    private readonly List<Frame> _daftarFrame = new();
    private readonly List<Checkpoint> _daftarCheckpoint = new();
    private int _indeks;
    private Checkpoint? _aktif;

    public Animasi(string judul)
    {
        if (string.IsNullOrWhiteSpace(judul))
            throw new ArgumentException("Judul animasi tidak boleh kosong.", nameof(judul));

        Judul = judul.Trim();
    }

    /// <summary>Dipicu saat animasi mencapai checkpoint dan berhenti menunggu jawaban.</summary>
    public event EventHandler<CheckpointTercapaiEventArgs>? CheckpointTercapai;

    /// <summary>Dipicu saat seluruh frame animasi selesai diputar.</summary>
    public event EventHandler? AnimasiSelesai;

    /// <summary>Judul animasi/level.</summary>
    public string Judul { get; }

    public IReadOnlyList<Frame> DaftarFrame => _daftarFrame.AsReadOnly();

    public IReadOnlyList<Checkpoint> DaftarCheckpoint => _daftarCheckpoint.AsReadOnly();

    /// <summary>Indeks frame yang sedang ditampilkan.</summary>
    public int IndeksSekarang => _indeks;

    /// <summary>Apakah semua frame sudah diputar.</summary>
    public bool Selesai => _indeks >= _daftarFrame.Count;

    /// <summary>Checkpoint yang sedang menunggu jawaban, atau null bila tidak ada.</summary>
    public Checkpoint? CheckpointAktif => _aktif;

    /// <summary>Menambahkan satu frame di akhir animasi.</summary>
    public void TambahFrame(Frame frame)
    {
        ArgumentNullException.ThrowIfNull(frame);
        _daftarFrame.Add(frame);
    }

    /// <summary>
    /// Menambahkan checkpoint pada frame tertentu (harus menunjuk frame yang sudah ada).
    /// <paramref name="detikMuncul"/> opsional: penanda waktu (detik) untuk pemutaran video eksternal.
    /// </summary>
    public void TambahCheckpoint(int indeksFrame, Pertanyaan pertanyaan, double? detikMuncul = null)
    {
        if (indeksFrame < 0 || indeksFrame >= _daftarFrame.Count)
            throw new ArgumentOutOfRangeException(nameof(indeksFrame), "Indeks checkpoint harus menunjuk frame yang sudah ditambahkan.");

        _daftarCheckpoint.Add(new Checkpoint(indeksFrame, pertanyaan, detikMuncul));
    }

    /// <summary>
    /// Mengaktifkan checkpoint tertentu secara manual. Dipakai ketika pemutaran dikendalikan video
    /// eksternal (bukan frame animasi bawaan). Memicu <see cref="CheckpointTercapai"/> seperti biasa
    /// sehingga alur penilaian tetap sama.
    /// </summary>
    public void AktifkanCheckpoint(Checkpoint checkpoint)
    {
        ArgumentNullException.ThrowIfNull(checkpoint);

        if (!_daftarCheckpoint.Contains(checkpoint))
            throw new ArgumentException("Checkpoint tidak dikenal pada animasi ini.", nameof(checkpoint));

        if (checkpoint.SudahDijawab)
            return;

        _aktif = checkpoint;
        CheckpointTercapai?.Invoke(this, new CheckpointTercapaiEventArgs(checkpoint.IndeksFrame, checkpoint.Pertanyaan.Teks));
    }

    /// <summary>Mengembalikan animasi ke frame awal (untuk mengulang level).</summary>
    public void Mulai()
    {
        _indeks = 0;
        _aktif = null;

        foreach (var checkpoint in _daftarCheckpoint)
            checkpoint.Reset();
    }

    /// <summary>
    /// Mengembalikan posisi ke frame awal tanpa mengulang checkpoint yang sudah dijawab.
    /// Dipakai saat pemutaran ulang: pertanyaan yang sudah dijawab dilewati agar tidak dihitung dobel.
    /// </summary>
    public void PutarUlang()
    {
        _indeks = 0;
        _aktif = null;
    }

    /// <summary>
    /// Memajukan animasi satu langkah. Bila frame ini punya checkpoint yang belum dijawab,
    /// animasi berhenti dan memicu <see cref="CheckpointTercapai"/>; selain itu maju ke frame berikutnya.
    /// </summary>
    public void Lanjut()
    {
        if (_aktif is not null)
            throw new InvalidOperationException("Selesaikan checkpoint yang sedang aktif sebelum melanjutkan.");

        if (Selesai)
            return;

        var checkpoint = CariCheckpointBelumDijawab(_indeks);
        if (checkpoint is not null)
        {
            _aktif = checkpoint;
            CheckpointTercapai?.Invoke(this, new CheckpointTercapaiEventArgs(_indeks, checkpoint.Pertanyaan.Teks));
            return;
        }

        _indeks++;

        if (Selesai)
            AnimasiSelesai?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>
    /// Memproses jawaban untuk checkpoint yang sedang aktif.
    /// Mengembalikan true bila jawaban benar.
    /// </summary>
    /// <exception cref="InvalidOperationException">Bila tidak ada checkpoint aktif.</exception>
    /// <exception cref="JawabanTidakValidException">Bila jawaban kosong.</exception>
    public bool JawabCheckpoint(string jawaban)
    {
        if (_aktif is null)
            throw new InvalidOperationException("Tidak ada checkpoint yang sedang aktif.");

        if (string.IsNullOrWhiteSpace(jawaban))
            throw new JawabanTidakValidException("Jawaban tidak boleh kosong.", jawaban);

        try
        {
            bool benar = _aktif.Pertanyaan.PeriksaJawaban(jawaban);
            _aktif.TandaiDijawab();
            return benar;
        }
        catch (ArgumentException ex)
        {
            // Subkelas Pertanyaan boleh melempar ArgumentException untuk format jawaban yang
            // tidak dikenal; di lapisan animasi kesalahan itu dibungkus menjadi exception domain.
            throw new JawabanTidakValidException("Jawaban tidak dapat diperiksa.", jawaban, ex);
        }
        finally
        {
            // Checkpoint aktif selalu dilepas agar animasi tidak macet, termasuk saat terjadi kesalahan.
            _aktif = null;
        }
    }

    private Checkpoint? CariCheckpointBelumDijawab(int indeksFrame)
    {
        foreach (var checkpoint in _daftarCheckpoint)
        {
            if (checkpoint.IndeksFrame == indeksFrame && !checkpoint.SudahDijawab)
                return checkpoint;
        }

        return null;
    }
}
