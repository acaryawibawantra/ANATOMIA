using Aplikasi.Konten;
using Logika.Events;
using Logika.Penilaian;
using Logika.Services;

namespace Aplikasi;

/// <summary>
/// #16 — Form utama &amp; navigasi antar level.
/// Menampilkan daftar level, skor total, dan progres. Dari sini pengguna dapat
/// membuka form animasi/checkpoint maupun form visualisasi anatomi.
/// </summary>
public class FormUtama : Form
{
    private readonly IReadOnlyList<LevelKonten> _katalog;
    private readonly ManagerSkor _managerSkor;
    private readonly ManagerProgres _managerProgres;
    private readonly IStrategiPenilaian _strategi = new PenilaianBerbobot();

    private readonly ListBox _daftarLevel = new();
    private readonly Label _lblSkor = new();
    private readonly Label _lblProgres = new();

    public FormUtama(IReadOnlyList<LevelKonten> katalog, ManagerSkor managerSkor, ManagerProgres managerProgres)
    {
        _katalog = katalog ?? throw new ArgumentNullException(nameof(katalog));
        _managerSkor = managerSkor ?? throw new ArgumentNullException(nameof(managerSkor));
        _managerProgres = managerProgres ?? throw new ArgumentNullException(nameof(managerProgres));

        Text = "ANATOMIA — Belajar Anatomi Tubuh Manusia";
        ClientSize = new Size(860, 560);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 12F);

        BangunTataLetak();
        PerbaruiRingkasan();

        _managerSkor.SkorBerubah += SaatSkorBerubah;
    }

    private void BangunTataLetak()
    {
        var lblJudul = new Label
        {
            Text = "ANATOMIA",
            Font = new Font("Segoe UI", 30F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(30, 24),
        };

        var lblSubjudul = new Label
        {
            Text = "Aplikasi Pembelajaran Anatomi Tubuh Manusia untuk Siswa SMP",
            Font = new Font("Segoe UI", 13F),
            AutoSize = true,
            Location = new Point(34, 80),
        };

        var lblPilih = new Label
        {
            Text = "Pilih level, lalu mulai belajar:",
            Location = new Point(34, 130),
            Size = new Size(400, 26),
        };

        _daftarLevel.Location = new Point(34, 160);
        _daftarLevel.Size = new Size(420, 300);
        foreach (var level in _katalog)
            _daftarLevel.Items.Add(level.ToString());
        if (_daftarLevel.Items.Count > 0)
            _daftarLevel.SelectedIndex = 0;

        _lblSkor.Location = new Point(500, 160);
        _lblSkor.Size = new Size(330, 60);
        _lblSkor.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        _lblSkor.ForeColor = Color.FromArgb(29, 78, 216);

        _lblProgres.Location = new Point(500, 230);
        _lblProgres.Size = new Size(330, 60);

        var btnMulai = new Button
        {
            Text = "Mulai Belajar ▶",
            Location = new Point(500, 320),
            Size = new Size(320, 46),
        };
        btnMulai.Click += (_, _) => MulaiBelajar();

        var btnVisualisasi = new Button
        {
            Text = "Visualisasi Anatomi 2D",
            Location = new Point(500, 374),
            Size = new Size(320, 46),
        };
        btnVisualisasi.Click += (_, _) => BukaVisualisasi();

        var btnKeluar = new Button
        {
            Text = "Keluar",
            Location = new Point(660, 470),
            Size = new Size(160, 42),
        };
        btnKeluar.Click += (_, _) => Close();

        Controls.AddRange(new Control[]
        {
            lblJudul, lblSubjudul, lblPilih, _daftarLevel,
            _lblSkor, _lblProgres, btnMulai, btnVisualisasi, btnKeluar,
        });
        AcceptButton = btnMulai;
    }

    private LevelKonten? LevelTerpilih()
        => _daftarLevel.SelectedIndex >= 0 && _daftarLevel.SelectedIndex < _katalog.Count
            ? _katalog[_daftarLevel.SelectedIndex]
            : null;

    private void MulaiBelajar()
    {
        var level = LevelTerpilih();
        if (level is null)
        {
            MessageBox.Show(this, "Silakan pilih level terlebih dahulu.", "Belum ada level",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new FormAnimasi(level, _managerSkor, _managerProgres, _strategi);
        form.ShowDialog(this);
        PerbaruiRingkasan();
    }

    private void BukaVisualisasi()
    {
        var level = LevelTerpilih();
        if (level is null)
        {
            MessageBox.Show(this, "Silakan pilih level terlebih dahulu.", "Belum ada level",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        using var form = new FormVisualisasiAnatomi(level.Sistem);
        form.ShowDialog(this);
    }

    private void PerbaruiRingkasan()
    {
        _lblSkor.Text = $"Skor total: {_managerSkor.Skor}";
        _lblProgres.Text = $"Level terakhir dikerjakan: {_managerProgres.MuatLevel()}\n" +
                           $"Jumlah level tersedia: {_katalog.Count}";
    }

    private void SaatSkorBerubah(object? pengirim, SkorBerubahEventArgs e)
    {
        _lblSkor.Text = $"Skor total: {e.SkorBaru}";
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _managerSkor.SkorBerubah -= SaatSkorBerubah;

        base.Dispose(disposing);
    }
}
