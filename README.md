# ANATOMIA — Belajar Anatomi Tubuh Manusia lewat Animasi Interaktif

Aplikasi desktop Windows Forms untuk siswa SMP. Siswa menjelajahi organ tubuh dalam
tampilan 3D/2D, menonton video pembelajaran, lalu menjawab **kuis mini yang muncul di
tengah video** sebelum video berlanjut. Setelah video selesai, siswa mengerjakan kuis
final dan melihat rekap jawaban beserta penjelasannya.

## Tautan

- Repo GitHub: <https://github.com/acaryawibawantra/ANATOMIA>
- Paket rilis (zip siap jalan): _belum tersedia — diunggah ke tab **Releases** pada pos M3.
  Setelah zip diunggah, tautannya ditulis di sini._

## Kelompok

Kode kelompok: **K13** · Mata kuliah Pemrograman Berorientasi Objek · Dosen: Muhammad Alfian

| Nama | NRP | Akun GitHub | Peran utama |
|---|---|---|---|
| I Dewa Nyoman Acarya Wibawantra | 5025251222 | [acaryawibawantra](https://github.com/acaryawibawantra) | Ketua; logika animasi, checkpoint, dan integrasi |
| M Adhwa Athallah Tsani Anargya | 5025251215 | [adhwaanargya-ui](https://github.com/adhwaanargya-ui) | UI/UX Windows Forms, konten anatomi, dan event handling |
| Kevinansyah Salviano Rachmadewa | 5025251176 | [kevinvianosr77](https://github.com/kevinvianosr77) | Manajemen data, skor, dan penyimpanan (`IPenyimpanan`) |

## Ide dan pembeda

- **Ide dalam satu kalimat:** aplikasi anatomi interaktif yang memakai animasi berhenti
  (**Interactive Animation Checkpoint**) untuk menguji pemahaman siswa tepat di tengah
  proses belajar, bukan memisahkan materi dan kuis.
- **Masalah belajar yang dibantu:** siswa hanya menghafal nama organ tanpa memahami
  fungsinya, cepat bosan membaca teks panjang, dan merasa sudah paham sampai dites.
  Temuan ini berasal dari wawancara tiga narasumber (dua siswa kelas 8 dan satu guru IPA).
- **Pembeda dari aplikasi serupa:** BioDigital atau Kahoot umumnya memisahkan materi dan
  kuis. ANATOMIA menyatukannya: video berhenti di checkpoint, siswa menjawab, mendapat
  umpan balik edukatif, lalu video melanjut. Dengan begitu siswa memproses informasi secara
  aktif, bukan sekadar menonton.
- **Pembeda dari ide kelompok lain:** mekanik utama berupa *state machine* animasi yang
  bisa berhenti, mengevaluasi jawaban, dan melanjut setelah checkpoint terlewati.

## Untuk guru

- **Mata pelajaran dan jenjang:** IPA (Biologi), SMP kelas 8.
- **Topik:** sistem organ tubuh manusia — pencernaan, pernapasan, dan peredaran darah.
- **Tujuan belajar:** setelah memakai aplikasi, siswa dapat
  1. menjelaskan urutan alur proses (mis. peredaran darah) dengan benar;
  2. mengidentifikasi letak dan fungsi organ melalui visualisasi interaktif;
  3. menjawab pertanyaan checkpoint dengan akurasi minimal 80%.
- **Cakupan materi:** 3 level, 17 organ, 10 kuis mini, dan 30 soal kuis final
  (total 57 butir). Setiap level berisi halaman materi, video + kuis mini, kuis final,
  dan layar hasil dengan penjelasan jawaban.
  - **Level 1 — Sistem Pencernaan:** mulut, kerongkongan, lambung, usus halus,
    usus besar, hati, pankreas.
  - **Level 2 — Sistem Pernapasan:** hidung, trakea, bronkus, paru-paru, diafragma.
  - **Level 3 — Sistem Peredaran Darah:** jantung, arteri, vena, kapiler, darah.
- **Cara menjalankan dan memakai:**
  1. Unduh zip dari tautan **Releases** di atas, lalu ekstrak ke folder mana pun.
  2. Jalankan `Aplikasi.exe` (tidak perlu Visual Studio atau instalasi .NET).
  3. Pilih satu kartu sistem organ di menu utama.
  4. Di halaman materi, klik daftar organ bernomor atau seret model 3D untuk memutar.
  5. Tekan **Tonton video & kuis mini**. Video akan berhenti di beberapa titik; jawab
     pertanyaannya, baca umpan balik, lalu lanjutkan video.
  6. Setelah video selesai, kerjakan **kuis final** dan lihat hasil serta penjelasan.
  7. Progres tersimpan otomatis di komputer ini; tidak perlu akun dan tidak perlu internet.
- **Sumber isi pembelajaran:**
  - Kementerian Pendidikan, Kebudayaan, Riset, dan Teknologi. 2021.
    *Ilmu Pengetahuan Alam untuk SMP Kelas VIII* (Kurikulum Merdeka). Jakarta: Pusat
    Kurikulum dan Perbukuan. Bab sistem pencernaan, pernapasan, dan peredaran darah.
  - Campbell, N. A., Urry, L. A., Cain, M. L., Wasserman, S. A., Minorsky, P. V., &
    Reece, J. B. *Biology: A Global Approach*. Pearson. Bagian sistem organ manusia
    (rujukan konsep, bukan teks untuk siswa).
  - Encyclopaedia Britannica. *Human digestive system*, *Human respiratory system*,
    dan *Human cardiovascular system*. <https://www.britannica.com/science/human-body>
  - Validasi istilah dan kesesuaian jenjang oleh guru IPA narasumber N3.

## Rancangan

ANATOMIA memisahkan **logika** (proyek `Logika`, library C# biasa) dari **tampilan**
(proyek `Aplikasi`, Windows Forms). Proyek `Logika` tidak tahu apa pun tentang WinForms,
berkas, gambar, atau jam; semua yang berurusan dengan tampilan/berkas masuk lewat
interface. Proyek `Aplikasi` menjadi *composition root*: membuat `PenyimpananBerkas`,
`ManagerSkor`, `ManagerProgres`, dan `KonteksAplikasi`, lalu meneruskannya ke setiap form.

### Pola desain yang dipakai

| Pola | Wujud di kode | Manfaat |
|---|---|---|
| **Strategy** | `IStrategiPenilaian` dengan `PenilaianBiasa` dan `PenilaianBerbobot`; disuntik ke `SesiBelajar`. | Cara menilai bisa diganti tanpa mengubah alur animasi. |
| **Observer / Event** | `ManagerSkor.SkorBerubah`, `Animasi.CheckpointTercapai`, `Animasi.AnimasiSelesai`, `SesiBelajar.LevelSelesai`. | Form memperbarui tampilan saat logika berubah, tanpa logika tahu tentang form. |
| **Composition** | `SistemOrgan` memiliki `Organ`; `Animasi` memiliki `Frame` dan `Checkpoint`; `HasilEvaluasi` memiliki `JawabanKuis`. | Hubungan has-a yang jelas dan mudah diuji. |
| **Dependency Injection** | `ManagerSkor(IPenyimpanan)`, `ManagerProgres(IPenyimpanan)`, `SesiBelajar(..., IStrategiPenilaian)`. | Penyimpanan dan penilaian mudah diganti (berkas, memori, strategi lain). |
| **Polymorphism** | `Organ.JelaskanProsesUtama()` dan `Pertanyaan.PeriksaJawaban()` di-override tiap turunan dan dipakai lewat tipe induk. | Menambah jenis organ/soal baru tanpa mengubah pemanggil. |

### Diagram kelas akhir

```mermaid
classDiagram
    direction LR

    class Organ {
        <<abstract>>
        -string _nama
        -string _letak
        -string _fungsi
        -string _gambarPath
        -List~string~ _daftarBagian
        +string Nama
        +string Letak
        +string Fungsi
        +string GambarPath
        +IReadOnlyList~string~ DaftarBagian
        +TambahBagian(string) void
        +JelaskanProsesUtama() string
        +ToString() string
    }
    class OrganPencernaan
    class OrganPernapasan
    class OrganPeredaranDarah
    Organ <|-- OrganPencernaan
    Organ <|-- OrganPernapasan
    Organ <|-- OrganPeredaranDarah

    class SistemOrgan {
        -List~Organ~ _daftarOrgan
        +string Nama
        +string Deskripsi
        +IReadOnlyList~Organ~ DaftarOrgan
        +TambahOrgan(Organ) void
        +ToString() string
    }
    SistemOrgan "1" *-- "0..*" Organ : memiliki

    class Pertanyaan {
        <<abstract>>
        +string Teks
        +string Penjelasan
        +PeriksaJawaban(string) bool
        +DapatkanJawabanBenar() string
        +ToString() string
    }
    class PilihanGanda {
        +IReadOnlyList~string~ Pilihan
    }
    class BenarSalah
    class IsianSingkat
    Pertanyaan <|-- PilihanGanda
    Pertanyaan <|-- BenarSalah
    Pertanyaan <|-- IsianSingkat

    class KumpulanPertanyaan {
        -List~Pertanyaan~ _daftar
        +IReadOnlyList~Pertanyaan~ Daftar
        +Tambah(Pertanyaan) void
        +PeriksaJawaban(int, string) bool
    }
    KumpulanPertanyaan "1" *-- "0..*" Pertanyaan

    class Frame {
        +string Judul
        +string Narasi
        +double DurasiDetik
    }
    class Checkpoint {
        +int IndeksFrame
        +double? DetikMuncul
        +Pertanyaan Pertanyaan
        +bool SudahDijawab
        +TandaiDijawab() void
        +Reset() void
    }
    Checkpoint --> Pertanyaan

    class Animasi {
        -List~Frame~ _daftarFrame
        -List~Checkpoint~ _daftarCheckpoint
        +event CheckpointTercapai
        +event AnimasiSelesai
        +IReadOnlyList~Frame~ DaftarFrame
        +IReadOnlyList~Checkpoint~ DaftarCheckpoint
        +TambahFrame(Frame) void
        +TambahCheckpoint(int, Pertanyaan, double?) void
        +Lanjut() void
        +JawabCheckpoint(string) bool
    }
    Animasi "1" *-- "0..*" Frame
    Animasi "1" *-- "0..*" Checkpoint

    class IStrategiPenilaian {
        <<interface>>
        +HitungSkor(bool, int) int
    }
    class PenilaianBiasa
    class PenilaianBerbobot
    IStrategiPenilaian <|.. PenilaianBiasa
    IStrategiPenilaian <|.. PenilaianBerbobot

    class IPenyimpanan {
        <<interface>>
        +Muat(string) string?
        +Simpan(string, string) void
    }
    class PenyimpananMemori
    class PenyimpananBerkas
    IPenyimpanan <|.. PenyimpananMemori
    IPenyimpanan <|.. PenyimpananBerkas

    class ManagerSkor {
        -int _skor
        +event SkorBerubah
        +int Skor
        +TambahSkor(int) void
        +Reset() void
    }
    class ManagerProgres {
        +SimpanSkor(int) void
        +MuatSkor() int
        +SimpanVideoSelesai(int) void
        +VideoSelesai(int) bool
        +SimpanSkorKuisFinal(int, int) void
        +MuatSkorKuisFinal(int) int
    }
    ManagerSkor --> IPenyimpanan
    ManagerProgres --> IPenyimpanan

    class SesiBelajar {
        +event LevelSelesai
        +int NomorLevel
        +bool Selesai
        +Lanjut() void
        +JawabCheckpoint(string, int) bool
        +Dispose() void
    }
    SesiBelajar --> Animasi
    SesiBelajar --> ManagerSkor
    SesiBelajar --> IStrategiPenilaian

    class JawabanKuis {
        +int Nomor
        +string Pertanyaan
        +string JawabanPengguna
        +string JawabanBenar
        +bool Benar
        +string Penjelasan
    }
    class HasilEvaluasi {
        +IReadOnlyList~JawabanKuis~ Jawaban
        +int JumlahBenar
        +int Skor
        +int Bintang
        +string PesanSemangat
    }
    HasilEvaluasi "1" *-- "0..*" JawabanKuis

    class ModelOrgan3D {
        +IReadOnlyList~BagianOrgan~ Bagian
        +float Yaw
        +float Pitch
        +Putar(float, float) void
        +ResetRotasi() void
    }
    class BagianOrgan {
        +string Nama
        +string Keterangan
        +int Warna
        +IReadOnlyList~Titik3~ Titik
    }
    class PerenderOrgan {
        +Render(ModelOrgan3D, PengaturanRender) HasilRender
    }
    class PembacaModel {
        +Muat(Stream) ModelOrgan3D
    }
    class KatalogModel {
        +NamaBerkas(string) string?
    }
    ModelOrgan3D "1" *-- "1..*" BagianOrgan
    PerenderOrgan --> ModelOrgan3D
    PembacaModel ..> ModelOrgan3D
    KatalogModel ..> ModelOrgan3D

    class LevelKonten {
        +int NomorLevel
        +string Judul
        +SistemOrgan Sistem
        +Animasi Animasi
        +IReadOnlyList~Pertanyaan~ KuisFinal
        +string? BerkasVideo
    }
    LevelKonten --> SistemOrgan
    LevelKonten --> Animasi
    LevelKonten "1" *-- "0..*" Pertanyaan

    class KonteksAplikasi {
        +IReadOnlyList~LevelKonten~ Katalog
        +ManagerSkor Skor
        +ManagerProgres Progres
        +IStrategiPenilaian Strategi
    }
    KonteksAplikasi --> LevelKonten
    KonteksAplikasi --> ManagerSkor
    KonteksAplikasi --> ManagerProgres
    KonteksAplikasi --> IStrategiPenilaian

    class FormLayar
    class FormUtama
    class FormVisualisasiAnatomi
    class FormAnimasi
    class FormKuisFinal
    class FormHasil
    FormLayar <|-- FormUtama
    FormLayar <|-- FormVisualisasiAnatomi
    FormLayar <|-- FormAnimasi
    FormLayar <|-- FormKuisFinal
    FormLayar <|-- FormHasil
    FormUtama --> KonteksAplikasi
    FormVisualisasiAnatomi --> KonteksAplikasi
    FormAnimasi --> KonteksAplikasi
    FormKuisFinal --> KonteksAplikasi
    FormHasil --> LevelKonten
```

### Pemetaan K1–K7

| ID | Persyaratan | Kelas dan berkas yang memenuhi | Bukti singkat |
|---|---|---|---|
| **K1** | Enkapsulasi | `src/Logika/Models/Organ.cs`, `src/Logika/Models/SistemOrgan.cs`, `src/Logika/Pemutaran/Frame.cs`, `src/Logika/Pemutaran/Animasi.cs`, `src/Logika/Services/ManagerSkor.cs`, `src/Logika/Kuis/Pertanyaan.cs`, `src/Aplikasi/Konten/LevelKonten.cs` | Tidak ada field `public`; field `private` dibuka lewat properti dengan `private set` atau `init`. `Organ.ValidasiWajib` dan `Frame.DurasiDetik` melempar `ArgumentException`/`ArgumentOutOfRangeException`. Koleksi dibuka sebagai `IReadOnlyList<T>` (mis. `DaftarOrgan`, `DaftarFrame`, `DaftarCheckpoint`, `DaftarBagian`). `ManagerSkor.Skor` hanya punya getter. |
| **K2** | Komposisi dan pewarisan | `src/Logika/Models/Organ.cs` + `OrganPencernaan.cs` + `OrganPernapasan.cs` + `OrganPeredaranDarah.cs`; `src/Logika/Models/SistemOrgan.cs`; `src/Logika/Pemutaran/Animasi.cs`; `src/Logika/Kuis/BankPertanyaan.cs`; `src/Logika/Evaluasi/HasilEvaluasi.cs`; `src/Aplikasi/Konten/LevelKonten.cs` | `Organ` adalah induk abstrak; tiga turunan memakai `: base(nama, letak, fungsi, gambarPath)`. Komposisi: `SistemOrgan` memiliki `List<Organ>`; `Animasi` memiliki `List<Frame>` dan `List<Checkpoint>`; `KumpulanPertanyaan` memiliki `List<Pertanyaan>`; `HasilEvaluasi` memiliki `List<JawabanKuis>`; `LevelKonten` memiliki `SistemOrgan`, `Animasi`, dan daftar soal. |
| **K3** | Polimorfisme | `src/Logika/Models/Organ.cs` + turunannya; `src/Logika/Kuis/Pertanyaan.cs` + `PilihanGanda.cs` + `BenarSalah.cs` + `IsianSingkat.cs` | Dua anggota abstrak di `Pertanyaan` (`PeriksaJawaban`, `DapatkanJawabanBenar`) di-override tiap turunan dan dipakai lewat `IReadOnlyList<Pertanyaan>` di `DemoKonten` dan `FormKuisFinal`. `Organ.JelaskanProsesUtama()` juga abstrak dan dipakai lewat `IReadOnlyList<Organ>`. `ToString()` di-override di `Organ`, `SistemOrgan`, `Pertanyaan` dan turunannya, `Frame`, `Checkpoint`, `LevelKonten`, dan `HasilEvaluasi`. Pemilihan widget di form memakai `switch` tipe hanya untuk tampilan, bukan untuk menentukan benar/salah; penilaian tetap polimorfik. |
| **K4** | Abstract class, interface, dan DI | `src/Logika/Models/Organ.cs`; `src/Logika/Kuis/Pertanyaan.cs`; `src/Logika/Penilaian/IStrategiPenilaian.cs` + `PenilaianBiasa.cs` + `PenilaianBerbobot.cs`; `src/Logika/IPenyimpanan.cs` + `PenyimpananMemori.cs` + `src/Aplikasi/Services/PenyimpananBerkas.cs`; `src/Logika/Services/ManagerSkor.cs`, `ManagerProgres.cs`, `SesiBelajar.cs`; `src/Aplikasi/Program.cs` | `Organ` dan `Pertanyaan` adalah abstract class dengan anggota abstrak sekaligus konkret (`TambahBagian`/`ToString`). `IStrategiPenilaian` punya dua implementasi dan disuntik ke `SesiBelajar` lewat konstruktor. `IPenyimpanan` punya dua implementasi (`PenyimpananMemori`, `PenyimpananBerkas`) dan disuntik ke `ManagerSkor`/`ManagerProgres`. `Program` merakit semuanya (composition root). |
| **K5** | Exception dan life cycle | `src/Logika/Exceptions/JawabanTidakValidException.cs`, `BerkasRusakException.cs`; `src/Logika/Pemutaran/Animasi.cs`; `src/Logika/Pemutaran/Checkpoint.cs`; `src/Logika/Services/SesiBelajar.cs`; `src/Logika/Anatomia3D/PembacaModel.cs`; `src/Aplikasi/Services/PenyimpananBerkas.cs` | Dua exception kustom: `JawabanTidakValidException` dan `BerkasRusakException`. `Animasi.JawabCheckpoint` memakai `try/catch/finally`: jawaban tidak valid dibungkus exception kustom, dan checkpoint aktif selalu dilepas di `finally`. `SesiBelajar : IDisposable` dipakai dengan `using` di `tests/AlurBelajarSmokeTest/Program.cs` dan dibersihkan di `FormAnimasi.Dispose`. `Checkpoint` punya konstruktor berantai `: this(indeksFrame, pertanyaan, null)`. `PembacaModel` membungkus `EndOfStreamException`/`ArgumentException` menjadi `BerkasRusakException`. Catch di `PenyimpananBerkas` tidak kosong (menulis `Debug.WriteLine`). |
| **K6** | Event | `src/Logika/Services/ManagerSkor.cs`; `src/Logika/Pemutaran/Animasi.cs`; `src/Logika/Services/SesiBelajar.cs`; `src/Logika/Events/*.cs`; `src/Aplikasi/FormUtama.cs`; `src/Aplikasi/FormAnimasi.cs` | `ManagerSkor.SkorBerubah` (`SkorBerubahEventArgs`) di-`+=` di `FormUtama` untuk memperbarui kartu. `Animasi.CheckpointTercapai` (`CheckpointTercapaiEventArgs`) dan `AnimasiSelesai` di-`+=` di `SesiBelajar` dan `FormAnimasi`; `SesiBelajar.LevelSelesai` (`LevelSelesaiEventArgs`) dipicu saat level selesai. |
| **K7** | Logika murni | `src/Logika/Logika.csproj` dan seluruh `src/Logika/` | Proyek `Logika` menargetkan `net8.0`, tidak merujuk `System.Windows.Forms`, `System.Drawing`, `Bitmap`, `Graphics`, atau `Image`, dan tidak merujuk proyek `Aplikasi`. Model 3D memakai tipe sendiri (`Titik3`, `HasilRender`) dan mengembalikan array piksel; `PerenderOrgan` tidak menyentuh `Graphics`. Penyimpanan dan tampilan berkomunikasi lewat `IPenyimpanan`/data biasa. |

### Struktur folder `src/Logika/`

```
src/Logika/
├── Models/              Kelas domain anatomi (K1, K2)
│   ├── Organ.cs         (induk abstrak)
│   ├── OrganPencernaan.cs
│   ├── OrganPernapasan.cs
│   ├── OrganPeredaranDarah.cs
│   └── SistemOrgan.cs   (komposisi: has-a List<Organ>)
├── Anatomia3D/          Model organ 3D: pembaca berkas, perender z-buffer, sudut pandang
├── Kuis/                Jenis pertanyaan (K3)
│   ├── Pertanyaan.cs    (abstract)
│   ├── PilihanGanda.cs
│   ├── BenarSalah.cs
│   ├── IsianSingkat.cs
│   └── BankPertanyaan.cs
├── Pemutaran/           Animasi & checkpoint (inti keunikan, K6)
│   ├── Animasi.cs
│   ├── Checkpoint.cs
│   └── Frame.cs
├── Penilaian/           Strategi penilaian (K4)
│   ├── IStrategiPenilaian.cs
│   ├── PenilaianBiasa.cs
│   └── PenilaianBerbobot.cs
├── Services/            Manager skor & progres, sesi belajar (K4, K5, K6)
│   ├── ManagerSkor.cs
│   ├── ManagerProgres.cs
│   └── SesiBelajar.cs
├── Events/              EventArgs kustom (K6)
├── Exceptions/          Exception kustom (K5)
├── Evaluasi/            Rekap hasil kuis final
├── IPenyimpanan.cs      Interface penyimpanan
└── PenyimpananMemori.cs
```

### Konvensi penamaan

| Elemen | Aturan | Contoh |
|---|---|---|
| Kelas & file | `PascalCase` (1 kelas per file) | `OrganPencernaan.cs` |
| Namespace | sesuai folder | `Logika.Models`, `Logika.Kuis` |
| Field | `_camelCase` (private) | `_daftarOrgan`, `_frame` |
| Properti | `PascalCase` | `Nama`, `Skor` |
| Method | `PascalCase` | `PeriksaJawaban`, `TambahSkor` |
| Interface | awalan `I` | `IPenyimpanan`, `IStrategiPenilaian` |
| Exception | akhiran `Exception` | `JawabanTidakValidException` |
| EventArgs | akhiran `EventArgs` | `SkorBerubahEventArgs` |

## Model 3D organ

Setiap organ yang punya model 3D dapat diseret untuk memutar, diperbesar (tombol +/− atau
roda mouse), dan diklik per bagian untuk menyorot serta membaca keterangannya. Berkas model
ada di `src/Aplikasi/Assets/Models/`; cara membuatnya ulang ada di `tools/model3d/README.md`.
Organ yang belum punya model 3D tetap tampil di halaman materi memakai ilustrasi sistem.

Sumber data bentuk organ (diubah: disederhanakan, dipotong, diwarnai, dan sebagian ditebalkan):

- **BodyParts3D**, © The Database Center for Life Science, lisensi
  [CC Attribution 4.0 International](https://dbarchive.biosciencedbc.jp/en/bodyparts3d/lic.html):
  mulut, kerongkongan, lambung, usus halus, hidung, jantung, arteri, vena.
- **HuBMAP CCF 3D Reference Object Library** (`VH_M_Lung`, v1.2), lisensi
  [CC BY 4.0](https://hubmapconsortium.github.io/ccf/pages/ccf-3d-reference-library.html):
  paru-paru dan trakea.

Tampilan dan cara interaksi terinspirasi [Anatomy Atelier](https://anatomyatelier.org/);
tidak ada berkas dari situs tersebut yang dipakai.

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi (Windows)
```

Prasyarat: Windows, .NET SDK 8 atau lebih baru, dan Git. Untuk memeriksa proyek Logika di
sistem operasi lain, jalankan `dotnet build src/Logika/Logika.csproj` dan proyek uji di
folder `tests/`.

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini
(tab **Releases** > **Draft a new release**). Salin tautannya ke bagian **Tautan** di atas.
Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1 | Ide, sasaran, dan isi | selesai | Ide disetujui dosen; 3 level, 17 organ, 10 kuis mini, 30 soal kuis final (57 butir). |
| P2 | Pedagogi | selesai | Umpan balik edukatif di kuis mini dan rekap kuis final; skor, bintang, dan progres level terlihat; bahasa ramah anak. |
| P3 | Dapat dijalankan dan mudah dipakai | sebagian | Aplikasi berjalan dari source; paket rilis zip belum diunggah ke Releases. Tampilan dirancang untuk 1366 × 768, teks isi ≥ 14 pt, dan ada petunjuk di dalam aplikasi. |
| P4 | Progres tersimpan | selesai | `ManagerProgres` + `PenyimpananBerkas` menulis JSON di `%AppData%\ANATOMIA`; tetap ada setelah aplikasi ditutup. |
| P5 | Privasi dan etika | selesai | Tanpa akun, server, jaringan, pelacak, atau iklan; hanya progres anonim yang disimpan. Aset dan sumber dicatat di README. |
| P6 | Pengujian dan uji coba pengguna nyata | belum | Perlu uji coba minimal 3 pengguna dan minimal 3 perbaikan; hasilnya masuk Laporan Akhir. |
| P7 | Panduan singkat | selesai | Bagian **Untuk guru** di README menjelaskan ide, tujuan, cakupan, cara menjalankan, dan cara memakai. |
| K1–K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | selesai | Lihat tabel pemetaan K1–K7 di atas. |
| K6 | Event | selesai | `SkorBerubah`, `CheckpointTercapai`, `AnimasiSelesai`, `LevelSelesai`. |
| K7 | Logika murni | selesai | Proyek `Logika` tidak merujuk WinForms, gambar, berkas, atau proyek `Aplikasi`. |

## Yang belum selesai

- Paket rilis zip di GitHub Releases dan tautannya di README (P3).
- Uji coba pada minimal 3 pengguna nyata beserta minimal 3 perbaikan dari temuan (P6).
- Laporan Akhir lengkap (dokumen terpisah, dikumpulkan di Classroom).
- Pemeriksaan akhir tampilan pada layar 1366 × 768 dan uji paket rilis di komputer lain.
