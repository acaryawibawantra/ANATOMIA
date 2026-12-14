# AI-LOG

Satu bagian per anggota. Catat setiap penggunaan AI, termasuk untuk memikirkan ide: prompt
(ringkas), bagian yang dipakai, dan apa yang diubah dari hasil AI. Tulis "tidak memakai AI"
bila memang tidak. Log yang jujur tidak mengurangi nilai.

## Anggota 1 — I Dewa Nyoman Acarya Wibawantra (akun GitHub: acaryawibawantra)

- **Alat:** Claude Sonnet 5.5. Jejaknya terlihat sebagai trailer
  `Co-Authored-By: Claude Sonnet 5.5` pada commit `2df30fc` (model 3D anatomi).
- **Prompt ringkas:** bagian (a) dikutip dari percakapan asli dengan Claude Code.
  Bagian (b) dan (c) direkonstruksi dari pesan commit, bukan kutipan persis.

  **(a) Model 3D anatomi** (Claude Code, 5 Desember 2026, hasil di commit `2df30fc`).

  Prompt awal saya:

  > "okey, jadi ini kan app untuk windows yaitu app untuk belajar anak smp anatomi yang
  > menggunakan 3d model organ, sekarang /plan bisakah kamu membuatkan 3d model untuk
  > organ itu? refrensi nya https://anatomyatelier.org/"

  Jalannya diskusi:

  1. AI menawarkan gaya tampilan: **A** (ilustrasi 3D yang jelas, warna per bagian) atau
     **B** (realistis bertekstur). Saya memilih **A**.
  2. AI lalu menyarankan bentuk organ dibuat lewat kode C#. Saya menolak hasil yang
     sudah ada: *"3d model yang ada sekarang itu (lambung hasilnya jauh dari kata bagus)
     belum ada bentuk nya"*.
  3. AI merender model lama, mengakui bentuknya kurang, lalu mengganti sarannya: memakai
     data anatomi asli **BodyParts3D** (CC BY 4.0) dengan perender z-buffer C# murni,
     diuji coba dulu pada lambung. Saya setujui: *"oke gas"*.
  4. Uji coba menunjukkan paru-paru, hidung, dan mulut belum layak. Saya minta
     *"kerjakan lebih bagus"*, lalu AI mengerjakan kesepuluh organ di proyek.
  5. Saya menerima hasilnya (*"oke bagus"*) dan meminta AI membawanya ke branch `uiux`
     untuk saya uji di Windows.

  **Hasil dari AI:** 3D untuk 10 organ (sebelumnya hanya lambung), putar, zoom, klik
  bagian untuk menyorot (bagian lain tembus pandang), pembaca berkas model, perender
  z-buffer, dan skrip `tools/model3d/buat_model.py`. Sumber data dicatat di README.

  **Yang saya putuskan sendiri:** gaya tampilan A, menolak model lambung yang lama,
  meminta kualitas dinaikkan, dan memilih menguji di Windows, bukan di mesin virtual Mac.
  Kode 3D tidak diubah lagi setelah commit `2df30fc`.

  **Keterbatasan yang disampaikan AI:** hidung masih paling lemah, mulut tanpa bibir,
  alveolus hanya berupa keterangan teks, arteri dan vena sengaja ditebalkan, dan batas
  wilayah lambung hanya perkiraan sehingga perlu diperiksa guru.

  **(b) Video animasi pembelajaran + dokumen prompt-nya.** Menyusun naskah narasi,
  storyboard, kuis mini, dan checklist tiap level, lalu menyimpannya sebagai dokumen
  `docs/prompt-video-pembelajaran.md` (commit `4856925`). Dokumen itu dipakai sebagai
  bahan produksi 3 video motion animation (1 video per level).

  Video animasi pembelajarannya dibuat bersama **Claude (chat)**. Percakapan selama
  pembuatan video: <https://claude.ai/share/92df4e0d-f82c-433c-b208-b6e003516759>

  Contoh dari percakapan itu: video pernapasan diubah ke format 16:9, lalu saya minta
  *"sekarang vidio 3, kirim sckrip nya"* dan AI menyusun skrip narasi video peredaran
  darah untuk ElevenLabs.

  ![Tangkapan layar percakapan pembuatan video](<Screenshot 2026-12-14 at 01.51.44.png>)

  **(c) Menerapkan desain Figma ke layar WinForms** dan merapikan bank soal agar kuis
  mini dan kuis final tidak mengulang butir yang sama.
- **Bagian yang dipakai:** `src/Logika/Anatomia3D/*` (pembaca model, perender z-buffer),
  `src/Aplikasi/Tampilan/*` (tema, kartu, kontrol, pemutar video),
  `docs/prompt-video-pembelajaran.md`, dan `docs/bank-soal-anatomia.xlsx`.
- **Yang diubah dari hasil AI:** untuk model 3D lihat bagian (a). Selain itu:
  menghapus `FormPertanyaan` yang tidak terpakai (`0784a8f`), menyesuaikan
  ukuran/warna dengan layar 1366 × 768, memvalidasi ulang jawaban dan penjelasan soal,
  serta menguji build dan alur aplikasi.
- **Perbaikan bug video tampil hitam** (Claude Code, 8 Desember 2026).

  **Prompt 1 saya:**

  > "coba kamu cek, kenaoa vidio nya tidak muncul / blank space , saya sudah masukin
  > vidio motion yang isi pop up kuis sebelum kuis final"

  **Solusi AI:** file MP4 dinyatakan aman (H.264/AAC 720p), dugaan masalah ada di
  `PemutarVideo.cs`: `MediaElement` WPF tidak pernah membuka file sehingga `Play()`
  tidak terpanggil. AI menambahkan `Pause()` setelah `Source` diset agar file dibuka,
  serta batas waktu dengan pesan "Video bermasalah" lalu pindah ke animasi bawaan.

  **Prompt 2 saya** (setelah dites di Windows):

  > "vidio di test di windows masih item, vidio belum bisa di jalanin dan kuis nya juga
  > belum bisa di jakanin, coba cek dan perbaiki, nanti aku yang commit dann push"

  **Solusi AI:** pemutar `MediaElement` WPF diganti ke **LibVLCSharp**, yang membawa
  decoder sendiri sehingga tidak bergantung pada codec Windows dan rendering GPU. Paket
  `LibVLCSharp.WinForms` dan `VideoLAN.LibVLC.Windows` ditambahkan, `PemutarVideo.cs`
  ditulis ulang dengan API yang sama (logika kuis mini tidak berubah), dan workaround
  WPF di `FormAnimasi.cs` dibuang. Kuis mini ikut tidak muncul karena dipicu oleh
  posisi video. AI hanya bisa memastikan build lolos, tidak bisa menguji di Windows.

  Hasilnya saya commit sendiri (`8da724b`). Setelah itu ada **fallback** animasi bawaan
  6 detik (`9aaff38`) dan video dikunci agar tidak bisa di-skip atau dipercepat
  (`9a2bf25`).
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
