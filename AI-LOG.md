# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt
(ringkas), bagian yang dipakai, dan apa yang diubah dari hasil AI. Tulis "tidak memakai AI"
bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 — I Dewa Nyoman Acarya Wibawantra (akun GitHub: acaryawibawantra)

- **Alat:** Claude Sonnet 5.5. Jejaknya terlihat sebagai trailer
  `Co-Authored-By: Claude Sonnet 5.5` pada commit `2df30fc` (model 3D anatomi).
- **Prompt ringkas (rekonstruksi dari pesan commit, bukan kutipan persis):** membuat model
  3D organ dengan perender z-buffer, menerapkan desain Figma ke layar WinForms, dan
  merapikan bank soal agar kuis mini dan kuis final tidak mengulang butir yang sama.
- **Bagian yang dipakai:** `src/Logika/Anatomia3D/*` (pembaca model, perender z-buffer),
  `src/Aplikasi/Tampilan/*` (tema, kartu, kontrol, pemutar video), dan
  `docs/bank-soal-anatomia.xlsx`.
- **Yang diubah dari hasil AI:** memperbaiki bentuk model lambung setelah dicoba
  (`aa847b4`), menghapus `FormPertanyaan` yang tidak terpakai (`0784a8f`), menyesuaikan
  ukuran/warna dengan layar 1366 × 768, memvalidasi ulang jawaban dan penjelasan soal,
  serta menguji build dan alur aplikasi.
- **Catatan aset:** contoh gambar organ `lambung.png` dibuat dengan bantuan AI, lalu
  diperiksa dan dipakai hanya untuk uji tampilan (lihat commit `67098e1`).

## Anggota 2 — M Adhwa Athallah Tsani Anargya (akun GitHub: adhwaanargya-ui)

- **Alat:** DeepSeek V4.1 Flash Free melalui OpenCode, dipakai pada sesi 8 Desember 2026.
- **Prompt ringkas:** "Pahami repo ANATOMIA lalu selesaikan issue #5, #15, #24, dan #25
  yang ditugaskan ke adhwaanargya-ui", "Lengkapi daftar organ tiap level sesuai issue #15
  dan tambahkan checkpoint lambung", "Susun diagram kelas akhir dan pemetaan K1–K7 yang
  cocok dengan kode", "Isi README bagian kelompok, ide, untuk guru, dan status persyaratan".
- **Bagian yang dipakai:** `src/Aplikasi/Konten/DemoKonten.cs` (7 organ tambahan +
  checkpoint pepsin), `README.md` (diagram Mermaid, pemetaan K1–K7, sumber isi),
  `docs/bank-soal-anatomia.xlsx`, `docs/prompt-video-pembelajaran.md`, `AI-LOG.md`, dan
  draf `LaporanAkhir_K13.docx` (berkas terpisah, tidak masuk repo).
- **Yang diubah dari hasil AI:** memeriksa ulang istilah biologi dan kesesuaian jenjang,
  menyamakan sumber isi dengan Proposal K13, menyesuaikan diagram dengan nama kelas/berkas
  yang benar, menghapus klaim yang belum terbukti, serta menjalankan `dotnet build` dan
  smoke test K3/K4/alur belajar.
- **Catatan:** ide, wawancara, dan persona tetap berasal dari kelompok, bukan dari AI.

## Anggota 3 — Kevinansyah Salviano Rachmadewa (akun GitHub: kevinvianosr77)

- **Alat:** tidak ada penggunaan AI generatif yang tercatat untuk bagian K3/K4.
- **Bagian yang dikerjakan:** `src/Logika/Kuis/*` (jenis pertanyaan), `src/Logika/Penilaian/*`
  (strategi penilaian), `src/Logika/Services/ManagerProgres.cs`, dan proyek uji
  `tests/K3SmokeTest`, `tests/K4SmokeTest`.
- **Pembuktian:** kode diuji lewat smoke test K3 dan K4; hasilnya dicatat di Laporan Akhir.
- **Catatan:** bila ada penggunaan AI lain di luar bagian ini, anggota yang bersangkutan
  menambahkannya di sini.
