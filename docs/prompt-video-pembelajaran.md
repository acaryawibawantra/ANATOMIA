# Prompt Produksi Video Pembelajaran ANATOMIA

Dokumen ini adalah panduan produksi **3 video motion animation** (1 video per level).
Semua isi (organ, tema, jawaban kuis mini, dan kuis final) diselaraskan dengan kode
`src/Aplikasi/Konten/DemoKonten.cs` dan `docs/bank-soal-anatomia.xlsx`.

Aturan emas saat produksi:

1. Video **diputar lebih dulu**, baru kuis final terbuka. Jadi video wajib membahas
   semua fakta yang dites di kuis final.
2. Di **akhir setiap babak organ**, video berhenti sebentar → muncul **kuis mini (pop-up)**.
   Narasi babak itu HARUS sudah menyebut jawaban kuis mini tersebut.
3. Bahasa ramah anak (SMP), kalimat pendek, tanpa kata menakutkan.

## Gaya umum (voice & visual)

- **Narasi (ElevenLabs):** suara Indonesia, ramah & hangat. Rekomendasi setting:
  *Stability* 50–60%, *Similarity* 75%, *Style* 15–25%, *Speed* 0.95. Boleh 1 suara
  perempuan atau laki-laki yang konsisten untuk ketiga video (biar serasa 1 "tutor").
- **Musik:** instrumental lembut, ceria, volume rendah (±15–20% di bawah narasi).
- **Visual:** motion graphic 2D/2.5D, latar terang, warna lembut per sistem
  (Pencernaan merah-oranye, Pernapasan biru, Peredaran Darah merah tua).
- **Caption:** teks besar muncul mengikuti narasi (untuk anak yang membaca).
- **Format:** 16:9 sebaiknya (untuk proyektor), boleh juga plus 9:16 untuk HP.
- **Label babak:** tampilkan "Babak 1 · Mulut" di pojok tiap segmen.

---

# VIDEO 1 — Sistem Pencernaan

- **Judul:** "Petualangan Makanan: Sistem Pencernaan"
- **Tema:** perjalanan makanan dari mulut hingga diserap usus halus; organ dan fungsinya.
- **Organ (urutan babak):** Mulut → Kerongkongan → Lambung → Usus Halus
- **Durasi target:** ±2 menit 10 detik
- **Warna tema:** merah–oranye hangat

## Storyboard & skrip

| Babak | Durasi | Visual (motion) | Kuis mini di akhir babak |
|---|---|---|---|
| Intro | 0:00–0:10 | judul muncul, ikon tubuh berkedip | — |
| 1 · Mulut | 0:10–0:45 | makanan masuk, gigi mengunyah, lidah, tetesan air liur | "Awal Pencernaan" |
| 2 · Kerongkongan | 0:45–1:10 | makanan ditelan, otot meremas (peristaltik) turun | "Nama Lain Kerongkongan" |
| 3 · Lambung | 1:10–1:40 | lambung berkontraksi, gelembung asam & enzim | *(belum ada — lihat catatan)* |
| 4 · Usus Halus | 1:40–2:00 | usus berkelok, sari makanan mengalir ke pembuluh darah | "Penyerapan Sari Makanan" |
| Penutup | 2:00–2:10 | rekap urutan organ + ajakan kuis final | — |

### Skrip narasi (tempel ke ElevenLabs)

> **[Intro]** Hai, teman-teman! Hari ini kita akan mengikuti perjalanan makanan di dalam tubuh. Mulai dari mulut, sampai jadi energi buat kamu. Yuk, kita ikuti!
>
> **[Babak 1 · Mulut]** Perjalanan makanan dimulai di mulut. Di sini, gigi mengunyah makanan sampai halus. Lidah membantu mengaduk supaya makanan mudah ditelan. Di dalam mulut juga ada air liur. Air liur bukan cuma membasahi makanan, tapi juga mengandung enzim yang mulai memecah zat tepung menjadi gula sederhana. Jadi, pencernaan sudah dimulai sejak makanan masuk ke mulut.
>
> **[Babak 2 · Kerongkongan]** Setelah di mulut, makanan ditelan dan masuk ke kerongkongan. Kerongkongan punya nama lain, yaitu esofagus. Ini saluran yang menghubungkan mulut dengan lambung. Makanan tidak jatuh begitu saja, tapi didorong oleh gerakan otot yang meremas, seperti memeras pasta gigi. Gerakan ini disebut peristaltik.
>
> **[Babak 3 · Lambung]** Sampai di lambung, makanan dicerna lebih lanjut. Lambung menghasilkan asam lambung dan enzim. Asam lambung membunuh kuman dan membantu memecah makanan, sedangkan enzim pepsin memecah protein menjadi bagian yang lebih kecil. Karena asam dan enzim inilah, lambung mencerna makanan dengan kuat.
>
> **[Babak 4 · Usus Halus]** Setelah lambung, makanan masuk ke usus halus. Bagian pertama usus halus disebut usus dua belas jari. Di usus halus inilah sari-sari makanan diserap oleh tubuh. Sari-sari makanan itu kemudian diedarkan ke seluruh tubuh oleh darah. Jadi, tugas usus halus adalah menyerap sari-sari makanan yang jadi bahan energi dan pertumbuhanmu.
>
> **[Penutup]** Nah, itulah urutan pencernaan kita: mulut, kerongkongan, lambung, lalu usus halus. Sekarang, saatnya uji pemahamanmu di kuis final. Semangat!

### Kuis mini (pop-up) yang muncul

| Setelah babak | Pertanyaan pop-up | Jawaban |
|---|---|---|
| Mulut | "Organ yang memulai proses pencernaan makanan adalah ..." | **Mulut** |
| Kerongkongan | "Nama lain dari kerongkongan adalah ..." | **Esofagus** |
| Lambung | "Enzim di lambung yang memecah protein disebut ..." | **Pepsin** |
| Usus Halus | "Zat yang diserap usus halus untuk diedarkan ke seluruh tubuh adalah ..." | **Sari-sari makanan** |

### Checklist: apakah video sudah menutup kuis final?

- [x] Saluran penghubung mulut–lambung → dijelaskan di Babak 2 (Kerongkongan)
- [x] Zat di mulut pemecah zat tepung → Babak 1 (Air liur)
- [x] Lambung mencerna dengan asam lambung & enzim → Babak 3
- [x] Penyerapan sari makanan terjadi di usus halus → Babak 4
- [x] Gigi & lidah membantu pencernaan di mulut (B/S) → Babak 1
- [x] Kerongkongan mendorong makanan dengan gerakan otot (B/S) → Babak 2
- [x] Enzim pemecah protein → Babak 3 (Pepsin)
- [x] Urutan organ pencernaan → Penutup
- [x] Sari makanan diedarkan oleh darah → Babak 4
- [x] Bagian pertama usus halus → Babak 4 (Usus dua belas jari)

---

# VIDEO 2 — Sistem Pernapasan

- **Judul:** "Perjalanan Udara: Sistem Pernapasan"
- **Tema:** udara masuk, disaring & dihangatkan, lalu bertukar gas di paru-paru.
- **Organ (urutan babak):** Hidung → Trakea → Paru-paru
- **Durasi target:** ±1 menit 50 detik
- **Warna tema:** biru–putih sejuk

## Storyboard & skrip

| Babak | Durasi | Visual (motion) | Kuis mini di akhir babak |
|---|---|---|---|
| Intro | 0:00–0:10 | udara mengalir masuk, ikon hidung | — |
| 1 · Hidung | 0:10–0:45 | rambut hidung menyaring debu, udara dihangatkan | "Penyaring Udara Alami" |
| 2 · Trakea | 0:45–1:15 | saluran dengan cincin tulang rawan, percabangan ke 2 bronkus | "Jembatan Hidung–Paru-paru" |
| 3 · Paru-paru | 1:15–1:50 | alveolus, tukar O₂ ↔ CO₂, diafragma naik-turun | "Pertukaran Gas" |
| Penutup | (menyambung) | rekap + ajakan kuis final | — |

### Skrip narasi (tempel ke ElevenLabs)

> **[Intro]** Hai! Sekarang kita akan mengikuti perjalanan udara saat kamu bernapas. Udara masuk, lalu keluar lagi. Yuk, kita lihat ke mana saja ia pergi!
>
> **[Babak 1 · Hidung]** Setiap bernapas dimulai dari hidung. Di dalam hidung ada rambut hidung dan selaput lendir. Rambut hidung berfungsi menyaring kotoran dan debu dari udara yang masuk. Selaput lendir bertugas menghangatkan dan melembapkan udara, supaya udara yang masuk ke paru-paru terasa nyaman dan bersih.
>
> **[Babak 2 · Trakea]** Dari hidung, udara turun melewati trakea, atau batang tenggorokan. Trakea adalah saluran yang menghubungkan hidung dengan paru-paru. Dinding trakea diperkuat oleh cincin tulang rawan, supaya trakea selalu terbuka dan udara bisa mengalir lancar. Di ujung bawah, trakea bercabang menjadi dua, namanya bronkus, yang menuju ke paru-paru kiri dan kanan.
>
> **[Babak 3 · Paru-paru]** Sampailah udara di paru-paru. Paru-paru terletak di dalam rongga dada dan dilindungi tulang rusuk. Di dalam paru-paru, bronkus bercabang menjadi saluran yang makin kecil, sampai akhirnya berujung di alveolus. Di alveolus inilah terjadi pertukaran gas: oksigen masuk ke darah, dan karbon dioksida keluar untuk dibuang. Dinding alveolus sangat tipis supaya pertukaran gas berjalan mudah. Proses bernapas juga dibantu diafragma, otot yang bergerak naik dan turun untuk mengubah isi rongga dada.
>
> **[Penutup]** Nah, begitulah perjalanan udara: hidung, trakea, lalu paru-paru. Sistem pernapasan bertugas mengambil oksigen dan membuang karbon dioksida. Sekarang, ayo uji pemahamanmu di kuis final!

### Kuis mini (pop-up) yang muncul

| Setelah babak | Pertanyaan pop-up | Jawaban |
|---|---|---|
| Hidung | "Rambut hidung berfungsi menyaring kotoran dari udara yang masuk." | **Benar** |
| Trakea | "Saluran yang menghubungkan hidung dengan paru-paru adalah ..." | **Trakea** |
| Paru-paru | "Tempat pertukaran oksigen dan karbon dioksida di paru-paru adalah ..." | **Alveolus** |

### Checklist: apakah video sudah menutup kuis final?

- [x] Organ pertama dilalui udara → Babak 1 (Hidung)
- [x] Fungsi selaput lendir → Babak 1
- [x] Trakea diperkuat cincin tulang rawan → Babak 2
- [x] Paru-paru di rongga dada dilindungi tulang rusuk (B/S) → Babak 3
- [x] Bronkus cabang trakea (B/S) → Babak 2
- [x] Gas yang dibutuhkan tubuh → Babak 3 (Oksigen)
- [x] Gas yang dikeluarkan tubuh → Babak 3 (Karbon dioksida)
- [x] Diafragma bergerak naik & turun (B/S) → Babak 3
- [x] Fungsi utama sistem pernapasan → Penutup
- [x] Dinding alveolus tipis untuk pertukaran gas → Babak 3

---

# VIDEO 3 — Sistem Peredaran Darah

- **Judul:** "Jantung Sang Pemompa: Sistem Peredaran Darah"
- **Tema:** jantung memompa darah keluar lewat arteri, dan darah kembali lewat vena.
- **Organ (urutan babak):** Jantung → Arteri → Vena
- **Durasi target:** ±1 menit 55 detik
- **Warna tema:** merah tua & merah muda

## Storyboard & skrip

| Babak | Durasi | Visual (motion) | Kuis mini di akhir babak |
|---|---|---|---|
| Intro | 0:00–0:10 | jantung berdenyut, darah mengalir | — |
| 1 · Jantung | 0:10–0:50 | 4 ruang jantung menyala satu-satu (serambi & bilik) | "Empat Ruang Jantung" |
| 2 · Arteri | 0:50–1:20 | darah keluar via aorta, bercabang ke seluruh tubuh, kapiler | "Pembuluh Keluar Jantung" |
| 3 · Vena | 1:20–1:55 | darah kembali via vena cava ke serambi kanan | "Jalan Pulang Darah" |
| Penutup | (menyambung) | rekap + ajakan kuis final | — |

### Skrip narasi (tempel ke ElevenLabs)

> **[Intro]** Hai! Kali ini kita akan mengikuti perjalanan darah di dalam tubuhmu. Semuanya dimulai dari jantung. Yuk, kita ikuti!
>
> **[Babak 1 · Jantung]** Jantung adalah pemompa utama tubuh kita. Tahukah kamu, jantung manusia punya empat ruang? Ada dua serambi di atas, dan dua bilik di bawah. Serambi kanan dan serambi kiri bertugas menerima darah yang masuk ke jantung. Sedangkan bilik kanan dan bilik kiri bertugas memompa darah keluar dari jantung. Nah, bilik kiri paling kuat, karena ia memompa darah kaya oksigen ke seluruh tubuh. Bilik kanan memompa darah menuju paru-paru. Jantung bekerja sepanjang hari tanpa henti.
>
> **[Babak 2 · Arteri]** Darah yang dipompa keluar dari jantung mengalir lewat arteri. Arteri adalah pembuluh darah yang membawa darah keluar dari jantung. Pembuluh arteri terbesar disebut aorta, dan aorta membawa darah dari bilik kiri ke seluruh tubuh. Arteri juga bercabang-cabang, salah satunya arteri pulmonalis, yang membawa darah menuju paru-paru. Semakin jauh, arteri makin kecil, dan ujung terkecilnya disebut kapiler. Di kapiler inilah arteri bertemu vena, dan terjadi pertukaran zat dengan jaringan tubuh.
>
> **[Babak 3 · Vena]** Setelah berkeliling, darah harus kembali ke jantung. Pembuluh yang membawa darah kembali ke jantung disebut vena. Vena yang terbesar adalah vena cava. Darah dari seluruh tubuh, yang sudah miskin oksigen, masuk kembali ke jantung melalui vena cava menuju serambi kanan. Jadi, darah mengalir keluar lewat arteri, dan kembali lewat vena, terus begitu tanpa berhenti.
>
> **[Penutup]** Nah, itulah perjalanan darah: keluar dari jantung lewat arteri, kembali lewat vena. Fungsi utama darah adalah mengangkut oksigen dan nutrisi ke seluruh tubuh. Sekarang, ayo uji pemahamanmu di kuis final!

### Kuis mini (pop-up) yang muncul

| Setelah babak | Pertanyaan pop-up | Jawaban |
|---|---|---|
| Jantung | "Jantung manusia memiliki berapa ruang?" | **Empat** |
| Arteri | "Pembuluh yang membawa darah keluar dari jantung disebut ..." | **Arteri** |
| Vena | "Vena adalah pembuluh darah yang membawa darah menuju jantung." | **Benar** |

### Checklist: apakah video sudah menutup kuis final?

- [x] Ruang jantung pemompa ke seluruh tubuh → Babak 1 (Bilik kiri)
- [x] Pembuluh terbesar keluar dari jantung → Babak 2 (Aorta)
- [x] Ruang penerima darah dari seluruh tubuh → Babak 1 (Serambi kanan)
- [x] Pembuluh menuju paru-paru → Babak 2 (Arteri pulmonalis)
- [x] Ruang pemompa menuju paru-paru → Babak 1 (Bilik kanan)
- [x] Pembuluh terkecil penghubung arteri & vena → Babak 2 (Kapiler)
- [x] Darah miskin oksigen masuk via → Babak 3 (Vena cava)
- [x] Fungsi utama darah → Penutup (mengangkut oksigen & nutrisi)
- [x] Bilik memompa keluar dari jantung (B/S) → Babak 1
- [x] Serambi menerima darah masuk (B/S) → Babak 1

---

## Catatan & tindak lanjut

1. **Kuis mini Babak Lambung (Video 1) sudah ditambahkan.** Checkpoint keempat
   (*"Enzim di lambung yang memecah protein disebut ... (Pepsin)"*) dipasang pada
   detik 98 di `DemoKonten.cs`, jadi sekarang setiap babak organ punya kuis mini.
   Narasi Babak 3 sudah menyebutkan pepsin, jadi video tidak perlu diubah.
2. **Sinkronisasi titik henti.** Saat video dipasang ke aplikasi, kuis mini muncul di
   akhir tiap babak organ. Catat timestamp akhir tiap babak (kolom "Detik muncul" di
   file `bank-soal-anatomia.xlsx`) agar pop-up tepat waktu.
3. **Nomor babak ≠ nomor soal.** Judul babak di video memakai nama organ, sedangkan
   ID soal di xlsx memakai kode (mis. `PC-MINI-01`). Peta lengkap: see sheet **Bank Soal**.
4. **Organ tambahan di halaman materi.** Halaman materi kini juga menampilkan organ
   pelengkap yang tidak dibahas sebagai babak video: usus besar, hati, dan pankreas
   (Pencernaan); bronkus dan diafragma (Pernapasan); kapiler dan darah (Peredaran).
   Organ ini memakai ilustrasi sistem sebagai tampilan 2D karena belum punya model 3D.
   Video tidak perlu diubah; tambahan ini memperkaya eksplorasi organ, bukan kuis.
