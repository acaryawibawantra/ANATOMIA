using LibVLCSharp.Shared;
using LibVLCSharp.WinForms;

namespace Aplikasi.Tampilan;

/// <summary>
/// Pemutar video MP4 yang ditanam di WinForms memakai LibVLC (<see cref="VideoView"/>).
/// LibVLC membawa decoder sendiri sehingga tidak bergantung pada codec Windows, GPU, atau
/// rendering WPF. Kontrol ini memberi kendali putar/jeda, posisi waktu, serta event posisi
/// &amp; selesai yang dipakai <c>FormAnimasi</c> untuk menjeda video di titik kuis mini.
/// </summary>
public sealed class PemutarVideo : UserControl
{
    private static LibVLC? _libVlc;

    private readonly VideoView _tampilan = new() { Dock = DockStyle.Fill, BackColor = Color.Black };
    private readonly System.Windows.Forms.Timer _poll = new() { Interval = 120 };
    private readonly System.Windows.Forms.Timer _batasBuka = new() { Interval = 10000 };

    private MediaPlayer? _pemain;
    private Media? _media;
    private bool _adaIsi;
    private bool _sedangMemutar;
    private bool _dibuang;
    private int _volume = 100;
    private bool _bisu;

    public PemutarVideo()
    {
        BackColor = Color.Black;
        Controls.Add(_tampilan);

        _poll.Tick += (_, _) => PosisiBerubah?.Invoke(this, Posisi);

        _batasBuka.Tick += (_, _) =>
        {
            _batasBuka.Stop();
            if (!_adaIsi)
                Gagal?.Invoke(this, "Video tidak terbuka dalam 10 detik.");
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

    /// <summary>Alasan kegagalan terakhir saat <see cref="Muat"/> mengembalikan false (null bila hanya berkas yang tak ada).</summary>
    public string? Galat { get; private set; }

    /// <summary>Apakah file video sudah dibuka dan siap diputar.</summary>
    public bool Siap => _adaIsi;

    /// <summary>Durasi total video (detik). 0 bila belum diketahui.</summary>
    public double Durasi { get; private set; }

    /// <summary>Posisi waktu pemutaran saat ini (detik).</summary>
    public double Posisi => _pemain is null ? 0 : Math.Max(0, _pemain.Time) / 1000.0;

    /// <summary>Apakah video sedang berjalan.</summary>
    public bool SedangMemutar => _sedangMemutar;

    /// <summary>Volume audio 0–100.</summary>
    public int Volume
    {
        get => _volume;
        set => AturVolume(value);
    }

    /// <summary>Apakah audio sedang dalam keadaan bisu.</summary>
    public bool Bisu => _bisu;

    /// <summary>Mengubah volume audio (0–100). Nilai 0 otomatis dianggap bisu.</summary>
    public void AturVolume(int nilai)
    {
        _volume = Math.Clamp(nilai, 0, 100);
        _bisu = _volume == 0;

        if (_pemain is not null)
            _pemain.Volume = _volume;
    }

    /// <summary>Menyalakan/mematikan bisu. Mengembalikan true bila kini dalam keadaan bisu.</summary>
    public bool AlihkanBisu()
    {
        _bisu = !_bisu;

        if (_pemain is not null)
        {
            _pemain.Mute = _bisu;
            if (!_bisu && _volume == 0)
            {
                _volume = 100;
                _pemain.Volume = _volume;
            }
        }

        return _bisu;
    }

    /// <summary>Memuat berkas video dari jalur absolut dan mulai memutarnya. Mengembalikan false bila gagal.</summary>
    public bool Muat(string jalur)
    {
        if (string.IsNullOrWhiteSpace(jalur) || !File.Exists(jalur))
            return false;

        try
        {
            if (_libVlc is null)
            {
                Core.Initialize();
                _libVlc = new LibVLC("--no-osd", "--no-video-title-show");
            }

            _pemain = new MediaPlayer(_libVlc);
            _pemain.EnableMouseInput = false;
            _pemain.EnableKeyInput = false;
            _pemain.Volume = _volume;
            _pemain.Mute = _bisu;
            _pemain.LengthChanged += (_, e) => UiAman(() => SaatPanjangDiketahui(e.Length));
            _pemain.EndReached += (_, _) => UiAman(SaatSelesai);
            _pemain.EncounteredError += (_, _) => UiAman(() =>
                Gagal?.Invoke(this, "LibVLC tidak bisa memutar video ini."));

            _tampilan.MediaPlayer = _pemain;

            _media = new Media(_libVlc, jalur, FromType.FromPath);
            _pemain.Play(_media);
        }
        catch (Exception ex)
        {
            Galat = ex.Message;
            return false;
        }

        _sedangMemutar = true;
        _batasBuka.Start();
        _poll.Start();
        return true;
    }

    public void Putar()
    {
        if (_pemain is null)
            return;

        _pemain.Play();
        _sedangMemutar = true;
        _poll.Start();
    }

    public void Jeda()
    {
        _pemain?.SetPause(true);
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
        if (_pemain is not null)
            _pemain.Time = (long)(Math.Max(0, detik) * 1000);

        PosisiBerubah?.Invoke(this, Posisi);
    }

    private void SaatPanjangDiketahui(long milidetik)
    {
        if (milidetik <= 0)
            return;

        Durasi = milidetik / 1000.0;
        if (_adaIsi)
            return;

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

    /// <summary>Event LibVLC datang dari thread lain; pindahkan ke thread UI (jangan panggil pemain langsung dari event).</summary>
    private void UiAman(Action aksi)
    {
        if (_dibuang || !IsHandleCreated || IsDisposed)
            return;

        try { BeginInvoke(aksi); }
        catch (InvalidOperationException) { }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _dibuang = true;
            _poll.Stop();
            _poll.Dispose();
            _batasBuka.Stop();
            _batasBuka.Dispose();

            var pemain = _pemain;
            var media = _media;
            _pemain = null;
            _media = null;
            _tampilan.MediaPlayer = null;

            // Menghentikan LibVLC di thread UI dapat menahan jendela; lakukan di latar belakang.
            if (pemain is not null)
            {
                Task.Run(() =>
                {
                    pemain.Stop();
                    pemain.Dispose();
                    media?.Dispose();
                });
            }
        }

        base.Dispose(disposing);
    }
}
