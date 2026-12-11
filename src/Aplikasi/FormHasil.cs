using Aplikasi.Konten;
using Aplikasi.Tampilan;
using Logika.Evaluasi;

namespace Aplikasi;

/// <summary>
/// Layar 5 — Hasil Kuis Final (Figma 6:259).
/// Menampilkan ringkasan skor (bintang, skor 0–100, rincian kuis mini) dan rekap tiap
/// jawaban di panel yang dapat di-scroll, lengkap dengan penjelasan jawaban yang salah.
/// </summary>
public class FormHasil : FormLayar
{
    private const int HeaderTinggi = 80;
    private const int KontenX = 56;
    private const int KontenLebar = 1254;

    private readonly LevelKonten _level;
    private readonly HasilEvaluasi _hasil;

    public FormHasil(KonteksAplikasi konteks, LevelKonten level, HasilEvaluasi hasil)
    {
        ArgumentNullException.ThrowIfNull(konteks);
        _level = level ?? throw new ArgumentNullException(nameof(level));
        _hasil = hasil ?? throw new ArgumentNullException(nameof(hasil));

        Text = $"ANATOMIA — Hasil {_level.JudulSingkat}";

        BangunHeader();
        BangunRingkasan();
        BangunRekap();
    }

    // ---------------------------------------------------------------- Header

    private void BangunHeader()
    {
        var header = BuatHeader(HeaderTinggi);

        var btnMenu = TombolBaru("Menu", GayaTombol.Terang, JenisIkon.Beranda, 32, 16, 118, 48, Tema.Header);
        btnMenu.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };

        var judul = new Label
        {
            Text = $"Hasil Kuis Final — {_level.JudulSingkat}",
            Font = Tema.Judul(24),
            ForeColor = Color.White,
            BackColor = Color.Transparent,
            Location = new Point(194, 0),
            Size = new Size(740, HeaderTinggi),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        var btnUlangi = TombolBaru("Ulangi kuis", GayaTombol.Terang, JenisIkon.Ulang, 962, 16, 160, 48, Tema.Header);
        btnUlangi.Click += (_, _) => { DialogResult = DialogResult.Retry; Close(); };

        var btnKembali = TombolBaru("Kembali ke materi", GayaTombol.Primer, JenisIkon.PanahKanan, 1134, 16, 200, 48, Tema.Header);
        btnKembali.Click += (_, _) => { DialogResult = DialogResult.OK; Close(); };

        header.Controls.Add(btnMenu);
        header.Controls.Add(judul);
        header.Controls.Add(btnUlangi);
        header.Controls.Add(btnKembali);
        Controls.Add(header);
    }

    // ---------------------------------------------------------------- Ringkasan skor

    private void BangunRingkasan()
    {
        var kartu = new Kartu
        {
            Location = new Point(KontenX, 104),
            Size = new Size(KontenLebar, 137),
            WarnaIsi = Color.White,
            WarnaGaris = null,
            PakaiBayangan = true,
            WarnaSekitar = Tema.LatarHalaman,
        };

        var bintang = new BarisBintang
        {
            Location = new Point(36, 41),
            Size = new Size(160, 56),
            Ukuran = 48,
            Jarak = 8,
            Jumlah = 3,
            Terisi = _hasil.Bintang,
            WarnaSekitar = Color.White,
        };

        var lblSkor = new Label
        {
            Text = $"Skor level {_hasil.SkorLevel} dari 100",
            Font = Tema.JudulTebal(34),
            ForeColor = Tema.TeksUtama,
            BackColor = Color.White,
            Location = new Point(220, 22),
            Size = new Size(480, 52),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        var lblRinci = new Label
        {
            Text = $"Kuis final {_hasil.JumlahBenar}/{_hasil.JumlahSoal} benar · kuis mini {_hasil.JumlahBenarKuisMini}/{_hasil.JumlahKuisMini} benar",
            Font = Tema.Isi(19),
            ForeColor = Tema.TeksSekunder,
            BackColor = Color.White,
            Location = new Point(220, 78),
            Size = new Size(470, 30),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        var kotakPesan = new Kartu
        {
            Location = new Point(706, 28),
            Size = new Size(516, 80),
            WarnaIsi = Tema.TealLembut,
            WarnaGaris = null,
            Radius = Tema.RadiusKecil,
            WarnaSekitar = Color.White,
        };

        var ikon = new KotakIkon
        {
            Location = new Point(18, 29),
            Size = new Size(22, 22),
            WarnaIsi = Tema.TealLembut,
            WarnaGaris = null,
            IkonJenis = JenisIkon.Lampu,
            WarnaKonten = Tema.Bintang,
            Radius = 0,
            WarnaSekitar = Tema.TealLembut,
        };

        var lblPesan = new Label
        {
            Text = _hasil.PesanSemangat,
            Font = Tema.IsiSemi(18),
            ForeColor = Tema.TeksUtama,
            BackColor = Tema.TealLembut,
            Location = new Point(52, 10),
            Size = new Size(448, 60),
            TextAlign = ContentAlignment.MiddleLeft,
        };

        kotakPesan.Controls.Add(ikon);
        kotakPesan.Controls.Add(lblPesan);

        kartu.Controls.Add(bintang);
        kartu.Controls.Add(lblSkor);
        kartu.Controls.Add(lblRinci);
        kartu.Controls.Add(kotakPesan);
        Controls.Add(kartu);
    }

    // ---------------------------------------------------------------- Rekap jawaban

    private void BangunRekap()
    {
        Controls.Add(Teks("Rekap jawaban", Tema.Judul(24), Tema.TeksUtama, KontenX, 253, 500, 32));

        var daftar = new Panel
        {
            Location = new Point(KontenX, 291),
            Size = new Size(KontenLebar, Tinggi - 291 - 20),
            AutoScroll = true,
            BackColor = Tema.LatarHalaman,
        };

        int y = 0;
        foreach (var jawaban in _hasil.Jawaban)
        {
            var baris = new BarisRekap
            {
                Location = new Point(0, y),
                Size = new Size(1230, 75),
                WarnaSekitar = Tema.LatarHalaman,
                Chip = $"SOAL {jawaban.Nomor}",
                Judul = jawaban.Pertanyaan,
                Penjelasan = jawaban.Benar ? string.Empty : PenjelasanRekap(jawaban),
                Benar = jawaban.Benar,
            };

            daftar.Controls.Add(baris);
            y += baris.Height + 12;
        }

        Controls.Add(daftar);
    }

    private static string PenjelasanRekap(JawabanKuis jawaban)
    {
        string inti = $"Jawaban benar: {jawaban.JawabanBenar}.";
        return string.IsNullOrWhiteSpace(jawaban.Penjelasan) ? inti : $"{inti} {jawaban.Penjelasan}";
    }
}
