using Logika.Models;

namespace Aplikasi;

/// <summary>
/// #17 — Form visualisasi anatomi 2D memakai GDI+.
/// Siluet tubuh digambar sederhana, lalu tiap organ ditampilkan sebagai kotak yang
/// dapat diklik. Memilih organ menampilkan letak, fungsi, bagian, dan penjelasan
/// dari metode polimorfik <see cref="Organ.JelaskanProsesUtama"/>.
/// </summary>
public class FormVisualisasiAnatomi : Form
{
    private readonly KanvasAnatomi _kanvas;
    private readonly ListBox _daftarOrgan = new();
    private readonly Label _detail = new();
    private bool _menyinkron;

    public FormVisualisasiAnatomi(SistemOrgan sistem)
    {
        if (sistem is null)
            throw new ArgumentNullException(nameof(sistem));

        Text = $"ANATOMIA — Visualisasi {sistem.Nama}";
        ClientSize = new Size(880, 580);
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Segoe UI", 11F);

        var lblDeskripsi = new Label
        {
            Text = sistem.Deskripsi,
            Location = new Point(20, 15),
            Size = new Size(840, 32),
            Font = new Font("Segoe UI", 12F),
        };

        _kanvas = new KanvasAnatomi(sistem)
        {
            Location = new Point(20, 60),
            Size = new Size(480, 470),
        };
        _kanvas.PilihanBerubah += (_, _) => SinkronDariKanvas();

        var lblPilih = new Label
        {
            Text = "Daftar organ (klik untuk melihat detail):",
            Location = new Point(520, 60),
            Size = new Size(340, 22),
        };

        _daftarOrgan.Location = new Point(520, 86);
        _daftarOrgan.Size = new Size(340, 190);
        foreach (var organ in sistem.DaftarOrgan)
            _daftarOrgan.Items.Add(organ.Nama);
        _daftarOrgan.SelectedIndexChanged += (_, _) => SinkronDariDaftar();

        _detail.Location = new Point(520, 290);
        _detail.Size = new Size(340, 240);
        _detail.BorderStyle = BorderStyle.FixedSingle;
        _detail.BackColor = Color.White;
        _detail.Padding = new Padding(10);

        var btnTutup = new Button
        {
            Text = "Tutup",
            Location = new Point(740, 60),
            Size = new Size(120, 34),
        };
        btnTutup.Click += (_, _) => Close();

        Controls.AddRange(new Control[] { lblDeskripsi, _kanvas, lblPilih, _daftarOrgan, _detail, btnTutup });

        if (sistem.DaftarOrgan.Count > 0)
            _daftarOrgan.SelectedIndex = 0;
    }

    private void SinkronDariKanvas()
    {
        if (_menyinkron)
            return;

        _menyinkron = true;
        var terpilih = _kanvas.Terpilih;
        _daftarOrgan.SelectedIndex = terpilih is null ? -1 : IndexOrgan(terpilih);
        TampilkanDetail(terpilih);
        _menyinkron = false;
    }

    private void SinkronDariDaftar()
    {
        if (_menyinkron)
            return;

        _menyinkron = true;
        var terpilih = _daftarOrgan.SelectedIndex >= 0
            ? _kanvas.DaftarOrgan[_daftarOrgan.SelectedIndex]
            : null;

        _kanvas.PilihOrgan(terpilih);
        TampilkanDetail(terpilih);
        _menyinkron = false;
    }

    private int IndexOrgan(Organ organ)
    {
        for (int i = 0; i < _kanvas.DaftarOrgan.Count; i++)
        {
            if (ReferenceEquals(_kanvas.DaftarOrgan[i], organ))
                return i;
        }

        return -1;
    }

    private void TampilkanDetail(Organ? organ)
    {
        if (organ is null)
        {
            _detail.Text = "Pilih sebuah organ untuk melihat penjelasannya.";
            return;
        }

        var bagian = organ.DaftarBagian.Count > 0
            ? string.Join(", ", organ.DaftarBagian)
            : "-";

        _detail.Text =
            $"{organ.Nama}\n\n" +
            $"Letak: {organ.Letak}\n\n" +
            $"Fungsi: {organ.Fungsi}\n\n" +
            $"Bagian: {bagian}\n\n" +
            $"{organ.JelaskanProsesUtama()}";
    }

    /// <summary>Kanvas GDI+ untuk menggambar siluet tubuh dan organ.</summary>
    private sealed class KanvasAnatomi : Panel
    {
        private readonly List<(Organ Organ, Rectangle Kotak)> _tataLetak = new();

        public KanvasAnatomi(SistemOrgan sistem)
        {
            DaftarOrgan = sistem.DaftarOrgan;
            DoubleBuffered = true;
            BackColor = Color.White;
            BorderStyle = BorderStyle.FixedSingle;
            ResizeRedraw = true;

            MouseClick += (_, e) =>
            {
                foreach (var (organ, kotak) in _tataLetak)
                {
                    if (kotak.Contains(e.Location))
                    {
                        Terpilih = organ;
                        Invalidate();
                        PilihanBerubah?.Invoke(this, EventArgs.Empty);
                        return;
                    }
                }
            };
        }

        public IReadOnlyList<Organ> DaftarOrgan { get; }

        public Organ? Terpilih { get; private set; }

        public event EventHandler? PilihanBerubah;

        public void PilihOrgan(Organ? organ)
        {
            Terpilih = organ;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            _tataLetak.Clear();

            int tengah = Width / 2;

            // Siluet tubuh sederhana sebagai latar.
            using (var pena = new Pen(Color.FromArgb(203, 213, 225), 3))
            {
                g.DrawEllipse(pena, tengah - 40, 20, 80, 80);
                g.DrawRectangle(pena, tengah - 60, 110, 120, 250);
                g.DrawLine(pena, tengah - 60, 130, tengah - 130, 280);
                g.DrawLine(pena, tengah + 60, 130, tengah + 130, 280);
                g.DrawLine(pena, tengah - 30, 360, tengah - 50, 460);
                g.DrawLine(pena, tengah + 30, 360, tengah + 50, 460);
            }

            // Organ sebagai kotak yang bisa diklik.
            int jumlah = DaftarOrgan.Count;
            for (int i = 0; i < jumlah; i++)
            {
                var organ = DaftarOrgan[i];
                int y = 120 + i * (320 / Math.Max(1, jumlah));
                var kotak = new Rectangle(tengah - 80, y, 160, 44);
                _tataLetak.Add((organ, kotak));

                bool aktif = ReferenceEquals(organ, Terpilih);

                using (var kuas = new SolidBrush(aktif ? Color.FromArgb(59, 130, 246) : Color.FromArgb(226, 232, 240)))
                    g.FillRectangle(kuas, kotak);

                using (var pena = new Pen(aktif ? Color.FromArgb(29, 78, 216) : Color.FromArgb(148, 163, 184), 2))
                    g.DrawRectangle(pena, kotak);

                using var kuasTeks = new SolidBrush(aktif ? Color.White : Color.FromArgb(30, 41, 59));
                using var format = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center,
                };

                g.DrawString(organ.Nama, Font, kuasTeks, kotak, format);
            }
        }
    }
}
