using System.Windows.Controls;
using System.Windows.Forms.Integration;
using System.Windows.Media;

namespace Aplikasi.Tampilan;

/// <summary>
/// Pemutar video MP4 yang ditanam di WinForms memakai WPF <see cref="MediaElement"/>
/// (lewat <see cref="ElementHost"/>), karena WinForms tidak punya pemutar media bawaan.
/// Kontrol ini memberi kendali putar/jeda, posisi waktu, serta event posisi &amp; selesai
/// yang dipakai <c>FormAnimasi</c> untuk menjeda video di titik kuis mini.
/// </summary>
public sealed class PemutarVideo : System.Windows.Forms.UserControl
{
    private readonly MediaElement _media = new()
    {
        LoadedBehavior = MediaState.Manual,
        UnloadedBehavior = MediaState.Manual,
        Stretch = Stretch.Uniform,
        ScrubbingEnabled = true,
    };

    private readonly ElementHost _host = new();
    private readonly System.Windows.Forms.Timer _poll = new() { Interval = 120 };

    private readonly System.Windows.Forms.Timer _batasBuka = new() { Interval = 8000 };

    private bool _adaIsi;
    private bool _sedangMemutar;

    public PemutarVideo()
    {
        BackColor = System.Drawing.Color.Black;

        var akar = new Border
        {
            Background = System.Windows.Media.Brushes.Black,
            Child = _media,
        };

        _host.Dock = DockStyle.Fill;
        _host.BackColor = System.Drawing.Color.Black;
        _host.Child = akar;
        Controls.Add(_host);

        _media.MediaOpened += (_, _) => SaatTerbuka();
        _media.MediaEnded += (_, _) => SaatSelesai();
        _media.MediaFailed += (_, e) => Gagal?.Invoke(this, e.ErrorException?.Message ?? "Tidak bisa memutar video.");

        _poll.Tick += (_, _) => PosisiBerubah?.Invoke(this, Posisi);

        _batasBuka.Tick += (_, _) =>
        {
            _batasBuka.Stop();
            if (!_adaIsi)
                Gagal?.Invoke(this, "Video tidak terbuka (periksa codec H.264/AAC di Windows).");
        };
    }

    /// <summary>Dipicu saat video berhasil dibuka (durasi sudah diketahui).</summary>
    public event EventHandler? VideoSiap;

    /// <summary>Dipicu berkala saat pemutaran berjalan, berisi posisi waktu (detik).</summary>
    public event EventHandler<double>? PosisiBerubah;

    /// <summary>Dipicu saat video diputar sampai habis.</summary>
    public event EventHandler? VideoSelesai;

    /// <summary>Dipicu saat video gagal dibuka/diputar.</summary>
    public event EventHandler<string>? Gagal;

    /// <summary>Apakah file video sudah dibuka dan siap diputar.</summary>
    public bool Siap => _adaIsi;

    /// <summary>Durasi total video (detik). 0 bila belum diketahui.</summary>
    public double Durasi { get; private set; }

    /// <summary>Posisi waktu pemutaran saat ini (detik).</summary>
    public double Posisi => _media.Position.TotalSeconds;

    /// <summary>Apakah video sedang berjalan.</summary>
    public bool SedangMemutar => _sedangMemutar;

    /// <summary>Memuat berkas video dari jalur absolut. Mengembalikan false bila berkas tidak ada.</summary>
    public bool Muat(string jalur)
    {
        if (string.IsNullOrWhiteSpace(jalur) || !File.Exists(jalur))
            return false;

        _media.Source = new Uri(Path.GetFullPath(jalur));

        // Pada LoadedBehavior=Manual, MediaElement baru membuka berkas setelah Play/Pause dipanggil;
        // tanpa ini MediaOpened tidak pernah terpicu dan area video tetap kosong.
        _media.Pause();
        _batasBuka.Start();
        _poll.Start();
        return true;
    }

    public void Putar()
    {
        if (!_adaIsi)
            return;

        _media.Play();
        _sedangMemutar = true;
        _poll.Start();
    }

    public void Jeda()
    {
        _media.Pause();
        _sedangMemutar = false;
        _poll.Stop();
    }

    public void Alihkan()
    {
        if (_sedangMemutar)
            Jeda();
        else
            Putar();
    }

    /// <summary>Melompat ke posisi waktu tertentu (detik).</summary>
    public void AturPosisi(double detik)
    {
        var t = TimeSpan.FromSeconds(Math.Max(0, detik));
        _media.Position = t;
        PosisiBerubah?.Invoke(this, Posisi);
    }

    /// <summary>Meminta WPF dan ElementHost menggambar ulang setelah jendela tampil.</summary>
    public void RefreshTampilan()
    {
        if (!_host.IsHandleCreated)
            return;

        _media.InvalidateMeasure();
        _media.InvalidateArrange();
        _media.InvalidateVisual();
        _host.Invalidate();
        _host.Update();

        var ukuran = _host.Size;
        _host.Size = new System.Drawing.Size(Math.Max(1, ukuran.Width - 2), Math.Max(1, ukuran.Height - 2));
        _host.Size = ukuran;
        _host.Invalidate();
        _host.Update();
    }

    private void SaatTerbuka()
    {
        Durasi = _media.NaturalDuration.HasTimeSpan ? _media.NaturalDuration.TimeSpan.TotalSeconds : 0;
        _adaIsi = true;
        _batasBuka.Stop();
        VideoSiap?.Invoke(this, EventArgs.Empty);
        PosisiBerubah?.Invoke(this, Posisi);
    }

    private void SaatSelesai()
    {
        _sedangMemutar = false;
        _poll.Stop();
        VideoSelesai?.Invoke(this, EventArgs.Empty);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _poll.Stop();
            _poll.Dispose();
            _batasBuka.Stop();
            _batasBuka.Dispose();

            _media.Stop();
            _media.Close();
            _media.Source = null;

            _host.Child = null;
            _host.Dispose();
        }

        base.Dispose(disposing);
    }
}
