using Logika.Kuis;

namespace Aplikasi;

/// <summary>
/// #19 — Form pertanyaan &amp; feedback edukatif.
/// Menampilkan satu <see cref="Pertanyaan"/> (pilihan ganda, benar/salah, atau isian singkat),
/// memeriksa jawaban, lalu memberi umpan balik edukatif berupa kunci jawaban.
/// Dipakai sebagai dialog oleh <see cref="FormAnimasi"/> saat checkpoint tercapai.
/// </summary>
public class FormPertanyaan : Form
{
    private readonly Pertanyaan _pertanyaan;
    private readonly List<RadioButton> _pilihanRadio = new();
    private TextBox? _kotakIsian;

    private readonly Label _lblTeks = new();
    private readonly Panel _panelInput = new();
    private readonly Label _lblUmpanBalik = new();
    private readonly Button _btnJawab = new();
    private readonly Button _btnLanjut = new();

    public FormPertanyaan(Pertanyaan pertanyaan)
    {
        _pertanyaan = pertanyaan ?? throw new ArgumentNullException(nameof(pertanyaan));

        Text = "Checkpoint — Pertanyaan";
        ClientSize = new Size(560, 460);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Font = new Font("Segoe UI", 11F);

        BangunTataLetak();
        BangunInput();
    }

    /// <summary>Apakah jawaban yang dijawab benar.</summary>
    public bool Benar { get; private set; }

    /// <summary>Jawaban yang dipilih pengguna.</summary>
    public string Jawaban { get; private set; } = string.Empty;

    private void BangunTataLetak()
    {
        _lblTeks.Text = _pertanyaan.Teks;
        _lblTeks.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        _lblTeks.Location = new Point(20, 20);
        _lblTeks.Size = new Size(520, 70);

        _panelInput.Location = new Point(20, 100);
        _panelInput.Size = new Size(520, 220);
        _panelInput.AutoScroll = true;

        _lblUmpanBalik.Location = new Point(20, 330);
        _lblUmpanBalik.Size = new Size(520, 70);
        _lblUmpanBalik.Visible = false;

        _btnJawab.Text = "Jawab";
        _btnJawab.Location = new Point(330, 405);
        _btnJawab.Size = new Size(100, 36);
        _btnJawab.Click += (_, _) => PeriksaJawaban();

        _btnLanjut.Text = "Lanjut";
        _btnLanjut.Location = new Point(440, 405);
        _btnLanjut.Size = new Size(100, 36);
        _btnLanjut.Visible = false;
        _btnLanjut.Click += (_, _) =>
        {
            DialogResult = DialogResult.OK;
            Close();
        };

        Controls.AddRange(new Control[] { _lblTeks, _panelInput, _lblUmpanBalik, _btnJawab, _btnLanjut });
        AcceptButton = _btnJawab;
    }

    private void BangunInput()
    {
        switch (_pertanyaan)
        {
            case PilihanGanda pg:
                BuatRadio(pg.Pilihan.Select(p => new PilihanRadio(p, p)));
                break;

            case BenarSalah:
                BuatRadio(new[]
                {
                    new PilihanRadio("Benar", "true"),
                    new PilihanRadio("Salah", "false"),
                });
                break;

            case IsianSingkat:
                _kotakIsian = new TextBox
                {
                    Location = new Point(4, 4),
                    Size = new Size(500, 32),
                    Font = new Font("Segoe UI", 12F),
                };
                _panelInput.Controls.Add(_kotakIsian);
                _kotakIsian.Select();
                break;
        }
    }

    private void BuatRadio(IEnumerable<PilihanRadio> pilihan)
    {
        int y = 4;
        foreach (var pilihanRadio in pilihan)
        {
            var radio = new RadioButton
            {
                Text = pilihanRadio.Teks,
                Tag = pilihanRadio.Nilai,
                Location = new Point(4, y),
                Size = new Size(500, 30),
            };

            _pilihanRadio.Add(radio);
            _panelInput.Controls.Add(radio);
            y += 34;
        }
    }

    private void PeriksaJawaban()
    {
        string jawaban = AmbilJawaban();

        if (string.IsNullOrWhiteSpace(jawaban))
        {
            MessageBox.Show(
                this,
                "Silakan pilih atau isi jawaban terlebih dahulu.",
                "Jawaban belum diisi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        Jawaban = jawaban;
        Benar = _pertanyaan.PeriksaJawaban(jawaban);

        TampilkanUmpanBalik();
        KunciInput();
    }

    private string AmbilJawaban()
    {
        if (_kotakIsian is not null)
            return _kotakIsian.Text.Trim();

        var terpilih = _pilihanRadio.FirstOrDefault(r => r.Checked);
        return terpilih?.Tag?.ToString() ?? string.Empty;
    }

    private void TampilkanUmpanBalik()
    {
        string kunci = _pertanyaan.DapatkanJawabanBenar();

        if (Benar)
        {
            _lblUmpanBalik.ForeColor = Color.FromArgb(21, 128, 61);
            _lblUmpanBalik.Text = $"Tepat sekali! Jawaban: {kunci}.";
        }
        else
        {
            _lblUmpanBalik.ForeColor = Color.FromArgb(185, 28, 28);
            _lblUmpanBalik.Text = $"Belum tepat. Jawaban yang benar: {kunci}.\nPelajari lagi bagian ini, ya!";
        }

        _lblUmpanBalik.Visible = true;
    }

    private void KunciInput()
    {
        _btnJawab.Visible = false;

        foreach (var radio in _pilihanRadio)
            radio.Enabled = false;

        if (_kotakIsian is not null)
            _kotakIsian.Enabled = false;

        _btnLanjut.Visible = true;
        _btnLanjut.Focus();
        AcceptButton = _btnLanjut;
    }

    private sealed record PilihanRadio(string Teks, string Nilai);
}
