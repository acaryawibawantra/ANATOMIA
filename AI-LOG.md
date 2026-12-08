# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt
(ringkas), bagian yang dipakai, dan apa yang diubah dari hasil AI. Tulis "tidak memakai AI"
bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 — I Dewa Nyoman Acarya Wibawantra (akun GitHub: acaryawibawantra)

- **Alat:** Claude (tercatat sebagai co-author pada commit `606c90a`).
- **Prompt ringkas:** "Rancang ulang tampilan WinForms dengan tema atlas medis yang bersih",
  "Buat model 3D organ prosedural yang bisa diputar dan diklik per bagian", "Rapikan bank
  soal agar kuis mini dan kuis final tidak mengulang butir yang sama".
- **Bagian yang dipakai:** `src/Aplikasi/Tampilan/*` (tema, kartu, kontrol, pemutar video),
  `src/Logika/Anatomia3D/*` (pembaca model, perender z-buffer), dan
  `docs/bank-soal-anatomia.xlsx`.
- **Yang diubah dari hasil AI:** menyesuaikan ukuran/warna dengan layar 1366 × 768,
  memperbaiki bentuk model lambung setelah dicoba, menghapus kode yang tidak terpakai,
  memvalidasi ulang jawaban dan penjelasan soal, serta menguji build dan alur aplikasi.
- **Catatan aset:** contoh gambar organ `lambung.png` dibuat dengan bantuan AI, lalu
  diperiksa dan dipakai hanya untuk uji tampilan (lihat commit `67098e1`).

## Anggota 2 — M Adhwa Athallah Tsani Anargya (akun GitHub: adhwaanargya-ui)

- **Alat:** DeepSeek (OpenCode) untuk membantu merapikan konten dan dokumentasi.
- **Prompt ringkas:** "Lengkapi daftar organ tiap level sesuai issue #15 dan tambahkan
  checkpoint lambung", "Susun diagram kelas akhir dan pemetaan K1–K7 yang cocok dengan
  kode", "Isi README bagian kelompok, ide, untuk guru, dan status persyaratan".
- **Bagian yang dipakai:** `src/Aplikasi/Konten/DemoKonten.cs` (7 organ tambahan +
  checkpoint pepsin), `README.md` (diagram Mermaid, pemetaan K1–K7, sumber isi),
  `docs/prompt-video-pembelajaran.md`, dan `AI-LOG.md`.
- **Yang diubah dari hasil AI:** memeriksa ulang istilah biologi dan kesesuaian jenjang,
  menyesuaikan diagram dengan nama kelas/berkas yang benar, menghapus klaim yang belum
  terbukti, serta menjalankan `dotnet build` dan smoke test K3/K4/alur belajar.
- **Catatan:** ide, wawancara, dan persona tetap berasal dari kelompok, bukan dari AI.

## Anggota 3 — Kevinansyah Salviano Rachmadewa (akun GitHub: kevinvianosr77)

- **Alat:** tidak memakai AI generatif untuk bagian K3/K4.
- **Bagian yang dikerjakan:** `src/Logika/Kuis/*` (jenis pertanyaan), `src/Logika/Penilaian/*`
  (strategi penilaian), `src/Logika/Services/ManagerProgres.cs`, dan proyek uji
  `tests/K3SmokeTest`, `tests/K4SmokeTest`.
- **Pembuktian:** kode diuji lewat smoke test K3 dan K4; hasilnya dicatat di Laporan Akhir.
- **Catatan:** bila ada penggunaan AI lain di luar bagian ini, anggota yang bersangkutan
  menambahkannya di sini.
