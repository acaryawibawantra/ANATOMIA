namespace Aplikasi;

/// <summary>
/// Form utama aplikasi ANATOMIA. Ini adalah titik awal tampilan aplikasi.
/// Seluruh logika aplikasi berada di proyek Logika; form ini hanya
/// bertanggung jawab menampilkan antarmuka dan memanggil kelas dari Logika.
/// </summary>
public class FormUtama : Form
{
    public FormUtama()
    {
        Text = "ANATOMIA — Belajar Anatomi Tubuh Manusia";
        ClientSize = new Size(800, 500);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);

        var judul = new Label
        {
            Text = "ANATOMIA",
            Font = new Font("Segoe UI", 32F, FontStyle.Bold),
            AutoSize = true,
            Location = new Point(40, 40),
        };

        var subjudul = new Label
        {
            Text = "Aplikasi Pembelajaran Anatomi Tubuh Manusia untuk Siswa SMP",
            Font = new Font("Segoe UI", 16F),
            AutoSize = true,
            Location = new Point(42, 100),
        };

        Controls.Add(judul);
        Controls.Add(subjudul);
    }
}
