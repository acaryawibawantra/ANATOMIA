# TULIS_DI_SINI: nama aplikasi

> Baca `SOAL.md` dulu. Proposal dan Laporan Akhir dikumpulkan di Classroom (bukan di repo). Ganti semua `TULIS_DI_SINI` di berkas ini dan berkas catatan lain. Berkas yang masih memuat
> `TULIS_DI_SINI` dianggap belum diisi.

## Tautan

- Paket rilis (GitHub Releases, zip yang dapat langsung dijalankan): TULIS_DI_SINI

## Kelompok

| Nama | NRP | Akun GitHub |
|---|---|---|
| TULIS_DI_SINI | | |
| | | |
| | | |

## Ide dan pembeda

- Ide dalam satu kalimat: TULIS_DI_SINI
- Apa yang membuatnya berbeda dari aplikasi serupa lain: TULIS_DI_SINI

## Untuk guru

- Mata pelajaran dan jenjang: TULIS_DI_SINI
- Tujuan belajar: TULIS_DI_SINI
- Cakupan materi (dan sumber rujukannya): TULIS_DI_SINI
- Cara menjalankan dan memakai: TULIS_DI_SINI

## Rancangan

ANATOMIA memisahkan logika (proyek `Logika`) dari tampilan (proyek `Aplikasi`). Logika tidak tahu apa pun tentang WinForms. Pola desain yang dipakai: **Strategy** (IStrategiPenilaian) dan **Observer/Event** (event di Logika).

### Struktur folder `src/Logika/`

```
src/Logika/
├── Models/              Kelas domain anatomi (K1, K2)
│   ├── Organ.cs         (induk)
│   ├── OrganPencernaan.cs
│   ├── OrganPernapasan.cs
│   ├── OrganPeredaranDarah.cs
│   └── SistemOrgan.cs  (komposisi: has-a List<Organ>)
├── Anatomia3D/         Model organ 3D: pembaca berkas, perender z-buffer, sudut pandang
├── Kuis/               Jenis-jenis pertanyaan (K3)
│   ├── Pertanyaan.cs  (abstract)
│   ├── PilihanGanda.cs
│   ├── BenarSalah.cs
│   └── IsianSingkat.cs
├── Pemutaran/          Sistem animasi & checkpoint (inti keunikan)
│   ├── Animasi.cs      (event CheckpointTercapai, AnimasiSelesai)
│   ├── Checkpoint.cs
│   └── Frame.cs
├── Penilaian/          Strategi penilaian (K4)
│   ├── IStrategiPenilaian.cs
│   ├── PenilaianBiasa.cs
│   └── PenilaianBerbobot.cs
├── Services/           Manager skor & progres (K4, K6)
│   ├── ManagerSkor.cs
│   ├── SesiBelajar.cs  (orkestrasi sesi, K5 lifecycle)
│   └── ManagerProgres.cs
├── Events/             EventArgs custom (K6)
│   ├── SkorBerubahEventArgs.cs
│   ├── LevelSelesaiEventArgs.cs
│   └── CheckpointTercapaiEventArgs.cs
├── Exceptions/         Exception kustom (K5)
│   ├── JawabanTidakValidException.cs
│   └── BerkasRusakException.cs
├── IPenyimpanan.cs     (kerangka, interface penyimpanan)
└── PenyimpananMemori.cs
```

### Konvensi penamaan

| Elemen | Aturan | Contoh |
|---|---|---|
| Kelas & file | `PascalCase` (1 kelas per file) | `OrganPencernaan.cs` |
| Namespace | sesuai folder | `Logika.Models`, `Logika.Kuis` |
| Field | `_camelCase` (private) | `_organ`, `_frame` |
| Properti | `PascalCase` | `Nama`, `Skor` |
| Method | `PascalCase` | `PeriksaJawaban`, `TambahSkor` |
| Interface | awalan `I` | `IPenyimpanan`, `IStrategiPenilaian` |
| Exception | akhiran `Exception` | `JawabanTidakValidException` |
| EventArgs | akhiran `EventArgs` | `SkorBerubahEventArgs` |

### Diagram kelas (awal)

```mermaid
classDiagram
    class Organ {
        <<base>>
        +string Nama
        +string Letak
        +string Fungsi
        +ToString()
    }
    Organ <|-- OrganPencernaan
    Organ <|-- OrganPernapasan
    Organ <|-- OrganPeredaranDarah
    SistemOrgan "1" *-- "n" Organ

    class Pertanyaan {
        <<abstract>>
        +string Teks
        +bool PeriksaJawaban(string)
        +string DapatkanFeedback(bool)
    }
    Pertanyaan <|-- PilihanGanda
    Pertanyaan <|-- BenarSalah
    Pertanyaan <|-- IsianSingkat

    class IStrategiPenilaian {
        <<interface>>
        +int HitungSkor(int,int,int)
    }
    IStrategiPenilaian <|.. PenilaianBiasa
    IStrategiPenilaian <|.. PenilaianBerbobot

    class Animasi {
        +event CheckpointTercapai
        +event AnimasiSelesai
        +Checkpoint Lanjut()
    }
    Animasi "1" *-- "n" Frame
    Animasi "1" *-- "n" Checkpoint
    Checkpoint --> Pertanyaan
```

## Model 3D organ

Setiap organ punya model 3D yang dapat diseret untuk memutar, diperbesar (tombol +/− atau roda mouse), dan diklik per bagian untuk menyorot serta membaca keterangannya. Berkas model ada di `src/Aplikasi/Assets/Models/`; cara membuatnya ulang ada di `tools/model3d/README.md`.

Sumber data bentuk organ (diubah: disederhanakan, dipotong, diwarnai, dan sebagian ditebalkan):

- **BodyParts3D**, © The Database Center for Life Science, lisensi [CC Attribution 4.0 International](https://dbarchive.biosciencedbc.jp/en/bodyparts3d/lic.html): mulut, kerongkongan, lambung, usus halus, hidung, jantung, arteri, vena.
- **HuBMAP CCF 3D Reference Object Library** (`VH_M_Lung`, v1.2), lisensi [CC BY 4.0](https://hubmapconsortium.github.io/ccf/pages/ccf-3d-reference-library.html): paru-paru dan trakea.

Tampilan dan cara interaksi terinspirasi [Anatomy Atelier](https://anatomyatelier.org/); tidak ada berkas dari situs tersebut yang dipakai.

## Cara menjalankan (untuk pengembang)

```bash
dotnet run --project src/Aplikasi     # menjalankan aplikasi
```

## Membuat paket rilis

```bash
dotnet publish src/Aplikasi -c Release -r win-x64 --self-contained true -o terbit
```

Kompres folder `terbit` menjadi zip, lalu unggah ke GitHub Releases di repo ini (tab Releases > Draft a new release).
Salin tautannya ke bagian **Tautan** di atas. Uji paket itu di komputer lain sebelum pos berikutnya.

## Status persyaratan

Isi dengan `selesai`, `sebagian`, atau `belum`.

| ID | Persyaratan | Status | Catatan |
|---|---|---|---|
| P1-P7 | Produk (ide, pedagogi, dapat dijalankan, progres, etika, uji coba, panduan) | TULIS_DI_SINI | |
| K1-K5 | Enkapsulasi, komposisi/pewarisan, polimorfisme, abstract/interface/DI, exception/life cycle | TULIS_DI_SINI | |
| K6 | Event | TULIS_DI_SINI | |
| K7 | Logika murni | TULIS_DI_SINI | |

## Yang belum selesai

TULIS_DI_SINI (tulis "tidak ada" bila semuanya selesai)
