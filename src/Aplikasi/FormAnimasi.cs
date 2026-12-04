using Aplikasi.Konten;
using Logika.Events;
using Logika.Penilaian;
using Logika.Services;

namespace Aplikasi;

/// <summary>
/// #18 — Form animasi &amp; checkpoint (Interactive Animation Checkpoint).
/// Memutar frame animasi satu per satu; ketika mencapai checkpoint, animasi berhenti
/// dan muncul <see cref="FormPertanyaan"/> (event <c>CheckpointTercapai</c>). Jawaban dinilai
/// lewat <see cref="SesiBelajar"/> lalu skor ditambahkan ke <see cref="ManagerSkor"/>.
/// </summary>
public class FormAnimasi : Form
{
    private const int BobotCheckpoint = 2;

    private readonly LevelKonten _level;
    private readonly ManagerSkor _managerSkor;
    private readonly ManagerProgres _managerProgres;
    private readonly SesiBelajar _sesi;
    private readonly System.Windows.Forms.Timer _timer = new();

    private readonly Label _lblJudulLevel = new();
    private readonly Label _lblFrameJudul = new();
    private readonly Label _lblNarasi = new();
    private readonly ProgressBar _progress = new();
    private readonly Label _lblSkor = new();
    private readonly Button _btnPutar = new();
    private readonly Button _btnLanjut = new();
    private readonly Button _btnTutup = new();

    private bool _autoPutar;

    public FormAnimasi(LevelKonten level, ManagerSkor managerSkor, ManagerProgres managerProgres, IStrategiPenilaian strategi)
    {
        _level = level ?? throw new ArgumentNullException(nameof(level));
        _managerSkor = managerSkor ?? throw new ArgumentNullException(nameof(managerSkor));
        _managerProgres = managerProgres ?? throw new ArgumentNullException(nameof(managerProgres));

        _sesi = new SesiBelajar(level.NomorLevel, level.Animasi, managerSkor, strategi);

        Text = $"ANATOMIA — {level}";
        ClientSize = new Size(780, 540);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 11F);

        BangunTataLetak();
        DaftarkanEvent();

        _sesi.Animasi.Mulai();
        TampilkanFrameSekarang();
    }

    private void BangunTataLetak()
    {
        _lblJudulLevel.Text = _level.ToString();
        _lblJudulLevel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        _lblJudulLevel.Location = new Point(20, 15);
        _lblJudulLevel.Size = new Size(560, 34);

        _lblSkor.Text = $"Skor: {_managerSkor.Skor}";
        _lblSkor.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _lblSkor.TextAlign = ContentAlignment.MiddleRight;
        _lblSkor.Location = new Point(600, 18);
        _lblSkor.Size = new Size(160, 30);

        var panelFrame = new Panel
        {
            Location = new Point(20, 60),
            Size = new Size(740, 340),
            BackColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle,
        };

        _lblFrameJudul.Text = string.Empty;
        _lblFrameJudul.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblFrameJudul.Location = new Point(20, 20);
        _lblFrameJudul.Size = new Size(700, 36);

        _lblNarasi.Font = new Font("Segoe UI", 12F);
        _lblNarasi.Location = new Point(20, 70);
        _lblNarasi.Size = new Size(700, 240);

        panelFrame.Controls.Add(_lblFrameJudul);
        panelFrame.Controls.Add(_lblNarasi);

        _progress.Location = new Point(20, 410);
        _progress.Size = new Size(740, 22);
        _progress.Maximum = 100;

        _btnPutar.Text = "Putar Otomatis";
        _btnPutar.Location = new Point(20, 450);
        _btnPutar.Size = new Size(160, 40);
        _btnPutar.Click += (_, _) => AlihkanAutoPutar();

        _btnLanjut.Text = "Lanjut ▶";
        _btnLanjut.Location = new Point(190, 450);
        _btnLanjut.Size = new Size(140, 40);
        _btnLanjut.Click += (_, _) => Maju();

        _btnTutup.Text = "Tutup";
        _btnTutup.Location = new Point(620, 450);
        _btnTutup.Size = new Size(140, 40);
        _btnTutup.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
        {
            _lblJudulLevel, _lblSkor, panelFrame, _progress, _btnPutar, _btnLanjut, _btnTutup,
        });
    }

    private void DaftarkanEvent()
    {
        _timer.Interval = 1000;
        _timer.Tick += (_, _) =>
        {
            _timer.Stop();
            Maju();
        };

        _sesi.Animasi.CheckpointTercapai += SaatCheckpointTercapai;
        _sesi.LevelSelesai += SaatLevelSelesai;
        _managerSkor.SkorBerubah += SaatSkorBerubah;
    }

    private void AlihkanAutoPutar()
    {
        _autoPutar = !_autoPutar;
        _btnPutar.Text = _autoPutar ? "Jeda ⏸" : "Putar Otomatis";

        if (_autoPutar)
            Jadwalkan();
        else
            _timer.Stop();
    }

    private void Maju()
    {
        if (_sesi.Selesai)
            return;

        // Lanjut() dapat memicu CheckpointTercapai; dialog ditangani di SaatCheckpointTercapai.
        _sesi.Lanjut();

        TampilkanFrameSekarang();

        if (_autoPutar)
            Jadwalkan();
    }

    private void Jadwalkan()
    {
        if (_sesi.Selesai)
            return;

        var frame = _sesi.Animasi.DaftarFrame;
        int indeks = _sesi.Animasi.IndeksSekarang;

        if (indeks >= frame.Count)
            return;

        _timer.Interval = Math.Max(800, (int)(frame[indeks].DurasiDetik * 1000));
        _timer.Start();
    }

    private void TampilkanFrameSekarang()
    {
        var frames = _sesi.Animasi.DaftarFrame;
        int indeks = _sesi.Animasi.IndeksSekarang;

        if (indeks < frames.Count)
        {
            _lblFrameJudul.Text = frames[indeks].Judul;
            _lblNarasi.Text = frames[indeks].Narasi;
        }
        else
        {
            _lblFrameJudul.Text = "Selesai";
            _lblNarasi.Text = "Seluruh materi level ini sudah diputar.";
        }

        _progress.Value = frames.Count == 0
            ? 0
            : Math.Min(100, (int)(100.0 * indeks / frames.Count));
    }

    private void SaatCheckpointTercapai(object? pengirim, CheckpointTercapaiEventArgs e)
    {
        _timer.Stop();

        var checkpoint = _sesi.Animasi.CheckpointAktif;
        if (checkpoint is null)
            return;

        // Checkpoint wajib dijawab sebelum animasi boleh lanjut.
        while (true)
        {
            using var dialog = new FormPertanyaan(checkpoint.Pertanyaan);
            if (dialog.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.Jawaban))
            {
                _sesi.JawabCheckpoint(dialog.Jawaban, BobotCheckpoint);
                break;
            }
        }

        TampilkanFrameSekarang();
    }

    private void SaatSkorBerubah(object? pengirim, SkorBerubahEventArgs e)
    {
        _lblSkor.Text = $"Skor: {e.SkorBaru}";
    }

    private void SaatLevelSelesai(object? pengirim, LevelSelesaiEventArgs e)
    {
        _timer.Stop();
        _managerProgres.SimpanSkor(e.SkorAkhir);
        _managerProgres.SimpanLevel(_level.NomorLevel);
        _progress.Value = 100;

        MessageBox.Show(
            this,
            $"Selamat! Level {e.Level} selesai.\nSkor akhir sesi ini: {e.SkorAkhir}.",
            "Level Selesai",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Stop();
            _timer.Dispose();

            _sesi.Animasi.CheckpointTercapai -= SaatCheckpointTercapai;
            _sesi.LevelSelesai -= SaatLevelSelesai;
            _managerSkor.SkorBerubah -= SaatSkorBerubah;
            _sesi.Dispose();
        }

        base.Dispose(disposing);
    }
}
