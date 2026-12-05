#!/usr/bin/env python3
"""Membuat berkas model organ (*.org) untuk ANATOMIA dari data anatomi berlisensi bebas.

Pemakaian:  python3 buat_model.py <folder_bodyparts3d> <VH_M_Lung.glb> <folder_keluaran>

<folder_bodyparts3d> berisi hasil ekstrak isa_BP3D_4.0_obj_99.zip dan partof_BP3D_4.0_obj_99.zip
beserta isa_element_parts.txt (disimpan sebagai isa_elem.txt) dan partof_element_parts.txt (elem.txt).
Hanya memakai pustaka bawaan Python. Lihat README.md di folder ini.
"""
import json
import math
import os
import struct
import sys

BP_DIR, PARU_GLB, KELUARAN = sys.argv[1:4]


# ------------------------------------------------------------------ pembacaan sumber

def baca_daftar(berkas):
    hasil = {}
    with open(os.path.join(BP_DIR, berkas), encoding="utf-8") as f:
        next(f)
        for baris in f:
            kolom = baris.rstrip("\r\n").split("\t")
            if len(kolom) == 3:
                hasil.setdefault(kolom[1], []).append(kolom[2])
    return hasil


ELEMEN = baca_daftar("elem.txt")
for nama_isa, daftar_id in baca_daftar("isa_elem.txt").items():
    ELEMEN.setdefault(nama_isa, daftar_id)


def baca_obj(kode):
    for folder in ("partof_BP3D_4.0_obj_99", "isa_BP3D_4.0_obj_99"):
        jalur = os.path.join(BP_DIR, folder, kode + ".obj")
        if os.path.exists(jalur):
            break
    else:
        return None
    v, f = [], []
    with open(jalur, encoding="utf-8", errors="ignore") as berkas:
        for baris in berkas:
            p = baris.split()
            if len(p) < 4:
                continue
            if p[0] == "v":
                # BodyParts3D: z ke atas, y negatif = depan. Model: y atas, z menuju pengamat.
                v.append((float(p[1]), float(p[3]), -float(p[2])))
            elif p[0] == "f":
                ix = [int(s.split("/")[0]) - 1 for s in p[1:]]
                f.extend((ix[0], ix[i], ix[i + 1]) for i in range(1, len(ix) - 1))
    return v, f


def gabung(daftar):
    v, f = [], []
    for m in daftar:
        awal = len(v)
        v.extend(m[0])
        f.extend((a + awal, b + awal, c + awal) for a, b, c in m[1])
    return v, f


def bp(*nama, dipakai=None):
    """Gabungan mesh BodyParts3D untuk satu atau beberapa nama bagian."""
    potongan = []
    dipakai = set() if dipakai is None else dipakai
    for n in nama:
        if n not in ELEMEN:
            raise SystemExit("Bagian tidak ditemukan: " + n)
        for kode in ELEMEN[n]:
            if kode in dipakai:
                continue
            dipakai.add(kode)
            m = baca_obj(kode)
            if m:
                potongan.append(m)
    return gabung(potongan)


def baca_glb(jalur):
    data = open(jalur, "rb").read()
    panjang = struct.unpack_from("<I", data, 12)[0]
    j = json.loads(data[20:20 + panjang])
    biner = data[20 + panjang + 8:]

    def akses(i):
        a = j["accessors"][i]
        bv = j["bufferViews"][a["bufferView"]]
        jumlah = {"SCALAR": 1, "VEC3": 3}[a["type"]]
        kode = {5121: "B", 5123: "H", 5125: "I", 5126: "f"}[a["componentType"]]
        ukuran = struct.calcsize("<" + kode) * jumlah
        langkah = bv.get("byteStride", ukuran)
        mulai = bv.get("byteOffset", 0) + a.get("byteOffset", 0)
        return [struct.unpack_from("<%d%s" % (jumlah, kode), biner, mulai + k * langkah) for k in range(a["count"])]

    hasil = {}
    for node in j["nodes"]:
        if "mesh" not in node:
            continue
        potongan = []
        for prim in j["meshes"][node["mesh"]]["primitives"]:
            v = [(x * 1000, y * 1000, z * 1000) for x, y, z in akses(prim["attributes"]["POSITION"])]
            ix = [t[0] for t in akses(prim["indices"])]
            potongan.append((v, [tuple(ix[k:k + 3]) for k in range(0, len(ix), 3)]))
        hasil[node["name"]] = gabung(potongan)
    return hasil


# ------------------------------------------------------------------ pengolahan mesh

def las(m, sel):
    """Menyatukan titik yang jatuh pada sel kisi yang sama (merapatkan sambungan / menyederhanakan)."""
    kunci, jumlah, peta = {}, [], []
    for p in m[0]:
        k = (round(p[0] / sel), round(p[1] / sel), round(p[2] / sel))
        i = kunci.get(k)
        if i is None:
            i = kunci[k] = len(jumlah)
            jumlah.append([0.0, 0.0, 0.0, 0])
        s = jumlah[i]
        s[0] += p[0]
        s[1] += p[1]
        s[2] += p[2]
        s[3] += 1
        peta.append(i)
    v = [(s[0] / s[3], s[1] / s[3], s[2] / s[3]) for s in jumlah]
    f, ada = [], set()
    for a, b, c in m[1]:
        t = (peta[a], peta[b], peta[c])
        if len(set(t)) < 3 or tuple(sorted(t)) in ada:
            continue
        ada.add(tuple(sorted(t)))
        f.append(t)
    return v, f


def sederhanakan(m, batas):
    m = las(m, 0.02)
    sel = 0.5
    while len(m[1]) > batas:
        m = las(m, sel)
        sel *= 1.3
    return m


def haluskan(m):
    """Membagi tiap segitiga menjadi empat agar batas antarwilayah warna tidak bergerigi."""
    v, f, sisi = list(m[0]), [], {}

    def titik_tengah(i, j):
        k = (min(i, j), max(i, j))
        if k not in sisi:
            sisi[k] = len(v)
            v.append(tengah([v[i], v[j]]))
        return sisi[k]

    for a, b, c in m[1]:
        ab, bc, ca = titik_tengah(a, b), titik_tengah(b, c), titik_tengah(c, a)
        f += [(a, ab, ca), (ab, b, bc), (ca, bc, c), (ab, bc, ca)]
    return v, f


def tebalkan(m, tebal):
    """Mendorong permukaan ke arah luar (mis. agar pembuluh halus tetap terlihat)."""
    m = las(m, 0.02)
    return [tuple(p[i] + n[i] * tebal for i in range(3)) for p, n in zip(m[0], normal_titik(m))], m[1]


def normal_titik(m):
    v, f = m
    n = [[0.0, 0.0, 0.0] for _ in v]
    for a, b, c in f:
        ux, uy, uz = (v[b][i] - v[a][i] for i in range(3))
        wx, wy, wz = (v[c][i] - v[a][i] for i in range(3))
        fn = (uy * wz - uz * wy, uz * wx - ux * wz, ux * wy - uy * wx)
        for t in (a, b, c):
            for i in range(3):
                n[t][i] += fn[i]
    hasil = []
    for x, y, z in n:
        p = math.sqrt(x * x + y * y + z * z) or 1.0
        hasil.append((x / p, y / p, z / p))
    return hasil


def rapikan(titik_normal, f):
    """Membuang titik yang tidak dipakai segitiga mana pun."""
    peta, v, baru = {}, [], []
    for t in f:
        ix = []
        for i in t:
            if i not in peta:
                peta[i] = len(v)
                v.append(titik_normal[i])
            ix.append(peta[i])
        baru.append(tuple(ix))
    return v, baru


def potong(m, sumbu, batas, simpan_atas):
    """Memotong mesh dengan bidang datar sehingga tepi potongannya lurus."""
    v, f = list(m[0]), []
    tanda = 1 if simpan_atas else -1
    sisi = {}

    def silang(i, j):
        k = (min(i, j), max(i, j))
        if k not in sisi:
            a, b = v[k[0]], v[k[1]]
            t = (batas - a[sumbu]) / (b[sumbu] - a[sumbu])
            sisi[k] = len(v)
            v.append(tuple(a[d] + (b[d] - a[d]) * t for d in range(3)))
        return sisi[k]

    for tri in m[1]:
        poli = []
        for k in range(3):
            i, j = tri[k], tri[(k + 1) % 3]
            di = (v[i][sumbu] - batas) * tanda
            dj = (v[j][sumbu] - batas) * tanda
            if di >= 0:
                poli.append(i)
            if (di >= 0) != (dj >= 0):
                poli.append(silang(i, j))
        f.extend((poli[0], poli[k], poli[k + 1]) for k in range(1, len(poli) - 1))
    return rapikan(v, f)


def kotak(m):
    return [(min(p[i] for p in m[0]), max(p[i] for p in m[0])) for i in range(3)]


def tengah(titik):
    n = len(titik)
    return tuple(sum(p[i] for p in titik) / n for i in range(3))


def jarak(a, b):
    return math.sqrt(sum((a[i] - b[i]) ** 2 for i in range(3)))


# ------------------------------------------------------------------ penulisan berkas

class Bagian:
    def __init__(self, nama, keterangan, warna, mesh, batas=30000, penanda=True, normal=None):
        self.nama, self.keterangan, self.warna, self.penanda = nama, keterangan, warna, penanda
        if normal is None:
            mesh = sederhanakan(mesh, batas)
            normal = normal_titik(mesh)
        self.v, self.f = mesh
        self.n = normal


def titik_penanda(b):
    """Titik permukaan yang menghadap depan dan dekat ke tengah bagian."""
    c = tengah(b.v)
    return max(b.v, key=lambda p: p[2] - 0.9 * math.hypot(p[0] - c[0], p[1] - c[1]))


def teks(s):
    d = s.encode("utf-8")
    return struct.pack("<i", len(d)) + d


def tulis(nama_berkas, daftar):
    semua = [p for b in daftar for p in b.v]
    k = kotak((semua, []))
    pusat = tuple((lo + hi) / 2 for lo, hi in k)
    skala = 1.0 / max(jarak(p, pusat) for p in semua)

    def geser(p):
        return tuple((p[i] - pusat[i]) * skala for i in range(3))

    isi = [b"ORG1", struct.pack("<i", len(daftar))]
    for b in daftar:
        isi += [teks(b.nama), teks(b.keterangan), struct.pack("<IB", b.warna, 1 if b.penanda else 0),
                struct.pack("<3f", *geser(titik_penanda(b))), struct.pack("<i", len(b.v))]
        isi += [struct.pack("<6f", *geser(p), *n) for p, n in zip(b.v, b.n)]
        isi.append(struct.pack("<i", len(b.f)))
        isi += [struct.pack("<3i", *t) for t in b.f]
    data = b"".join(isi)
    with open(os.path.join(KELUARAN, nama_berkas), "wb") as f:
        f.write(data)
    print("%-18s %7d segitiga %6.0f KB" % (nama_berkas, sum(len(b.f) for b in daftar), len(data) / 1024))


# ------------------------------------------------------------------ pencernaan

def lambung():
    lam = haluskan(haluskan(sederhanakan(bp("stomach"), 20000)))
    eso = sederhanakan(bp("esophagus"), 8000)
    duo = sederhanakan(bp("duodenum"), 8000)
    k = kotak(lam)
    tinggi = k[1][1] - k[1][0]
    eso = potong(eso, 1, k[1][1] + tinggi * 0.22, False)

    bawah_eso = min(p[1] for p in eso[0])
    sambung = tengah([p for p in eso[0] if p[1] < bawah_eso + 8])
    c = tengah(lam[0])
    keluar = tengah(sorted(duo[0], key=lambda p: min(jarak(p, q) for q in lam[0]))[:25])

    def wilayah(t):
        p = tengah([lam[0][i] for i in t])
        if jarak(p, keluar) < tinggi * 0.17:
            return 4
        if jarak(p, sambung) < tinggi * 0.15:
            return 0
        if jarak(p, keluar) < tinggi * 0.46:
            return 3
        if p[1] > sambung[1] - tinggi * 0.02 and p[0] > sambung[0]:
            return 1
        return 2

    normal = normal_titik(lam)
    info = [
        ("Kardia", "Pintu masuk makanan dari kerongkongan ke lambung.", 0xD97B5C),
        ("Fundus", "Bagian atas lambung yang melengkung seperti kubah; menampung gas.", 0xEBA77E),
        ("Badan lambung", "Bagian terbesar. Makanan diaduk bersama asam lambung dan enzim pepsin.", 0xE08E70),
        ("Antrum pilorus", "Bagian bawah yang mengaduk makanan menjadi bubur halus (kim).", 0xC9735F),
        ("Pilorus", "Katup otot yang mengatur makanan keluar menuju usus halus.", 0xA9524A),
    ]
    daftar = []
    for i, (nama, ket, warna) in enumerate(info):
        f = [t for t in lam[1] if wilayah(t) == i]
        peta = rapikan(list(zip(lam[0], normal)), f)
        daftar.append(Bagian(nama, ket, warna, ([a for a, _ in peta[0]], peta[1]),
                             normal=[b for _, b in peta[0]]))
    daftar.append(Bagian("Kerongkongan", "Saluran berotot yang mengantar makanan dari mulut ke lambung.", 0xC8625C, eso))
    daftar.append(Bagian("Usus dua belas jari", "Bagian pertama usus halus; menerima empedu dan getah pankreas.", 0xE3BC5E, duo))
    tulis("lambung.org", daftar)


def usus_halus():
    tulis("usus-halus.org", [
        Bagian("Usus dua belas jari", "Duodenum: tempat makanan bercampur empedu dan getah pankreas.", 0xE3BC5E, bp("duodenum")),
        Bagian("Usus kosong", "Jejunum: tempat sebagian besar sari makanan diserap.", 0xE8978A, bp("jejunum")),
        Bagian("Usus penyerapan", "Ileum: menyerap sisa sari makanan, vitamin B12, dan garam empedu.", 0xC96F7C, bp("ileum")),
    ])


def kerongkongan():
    eso = sederhanakan(bp("esophagus"), 8000)
    bawah = min(p[1] for p in eso[0])
    lam = potong(sederhanakan(bp("stomach"), 8000), 1, bawah - 55, True)
    tulis("kerongkongan.org", [
        Bagian("Kerongkongan", "Otot polosnya meremas bergantian (gerak peristaltik) sehingga makanan terdorong ke lambung.", 0xD4685F, eso),
        Bagian("Trakea", "Saluran napas yang berada tepat di depan kerongkongan.", 0xD9D3C3, bp("trachea")),
        Bagian("Lambung", "Tujuan makanan setelah melewati kerongkongan.", 0xE9AD8B, lam),
    ])


def mulut():
    gusi = bp("gingiva")
    atas, bawah = kotak(bp("gingiva of upper jaw"))[1], kotak(bp("gingiva of lower jaw"))[1]
    batas_atas = atas[0] + (atas[1] - atas[0]) * 0.6
    batas_bawah = bawah[0] + (bawah[1] - bawah[0]) * 0.3

    def gigi(*jenis):
        # Akar gigi tertanam di tulang rahang (tidak ditampilkan), jadi dipotong di balik gusi.
        return potong(potong(bp(*jenis), 1, batas_atas, False), 1, batas_bawah, True)

    tulis("mulut.org", [
        Bagian("Gigi seri", "Gigi depan yang memotong makanan.", 0xFAF7EE, gigi("incisor tooth")),
        Bagian("Gigi taring", "Gigi runcing yang mengoyak makanan.", 0xF2E3B6, gigi("canine tooth")),
        Bagian("Geraham", "Menggiling dan melumatkan makanan.", 0xDCE8EE, gigi("premolar tooth", "molar tooth")),
        Bagian("Gusi", "Jaringan lunak yang menyangga dan melindungi akar gigi.", 0xE58F8F, gusi),
        Bagian("Lidah", "Mengaduk makanan, mengecap rasa, dan membantu menelan.", 0xC9525F, bp("tongue")),
        Bagian("Kelenjar ludah", "Menghasilkan air liur yang berisi enzim ptialin pemecah zat tepung.", 0xE8B45A, bp("salivary gland")),
    ])


# ------------------------------------------------------------------ pernapasan

def hidung():
    luar = kotak(bp("external nose"))
    kulit = bp("skin")
    (x0, x1), (y0, y1), (z0, z1) = luar
    for sumbu, batas, atas in ((0, x0 - 9, True), (0, x1 + 9, False), (1, y0 - 9, True),
                               (1, y1 + 7, False), (2, z1 - 30, True)):
        kulit = potong(kulit, sumbu, batas, atas)
    # Data kulit berupa dua lapis; lapisan dalam dibuang, lalu lapisan luar sedikit dilebarkan
    # supaya tulang rawan di bawahnya tidak menembus kulit.
    sumbu_y, sumbu_z = (y0 + y1) / 2, z1 - 40
    normal = normal_titik(kulit)

    def menghadap_luar(t):
        p, n = tengah([kulit[0][i] for i in t]), tengah([normal[i] for i in t])
        return n[0] * p[0] + n[1] * (p[1] - sumbu_y) + n[2] * (p[2] - sumbu_z) > 0

    kulit = rapikan(kulit[0], [t for t in kulit[1] if menghadap_luar(t)])
    kulit = ([(p[0] * 1.07, p[1], p[2] + 2.2) for p in kulit[0]], kulit[1])
    def surut(m):
        # Tulang rawan disusutkan sedikit ke arah dalam agar berada di bawah kulit.
        return ([(p[0] * 0.93, p[1] + (sumbu_y - p[1]) * 0.04, sumbu_z + (p[2] - sumbu_z) * 0.93) for p in m[0]], m[1])

    tulis("hidung.org", [
        Bagian("Kulit & lubang hidung", "Udara masuk lewat lubang hidung. Rambut hidung di dalamnya menyaring debu.", 0xE7B093, kulit),
        Bagian("Tulang hidung", "Tulang keras yang membentuk pangkal hidung.", 0xE9E2CC, bp("nasal bone")),
        Bagian("Tulang rawan hidung", "Tulang lentur yang membentuk batang dan cuping hidung.", 0x9FC4CF, surut(bp("lateral nasal cartilage", "major alar cartilage"))),
        Bagian("Sekat hidung", "Dinding yang membagi rongga hidung menjadi kanan dan kiri.", 0xB9A6D6, surut(bp("septal nasal cartilage", "vomer"))),
        Bagian("Konka & selaput lendir", "Tonjolan berlapis selaput lendir yang menghangatkan dan melembapkan udara.", 0xD9707A, bp("inferior nasal concha")),
    ])


def pernapasan():
    g = baca_glb(PARU_GLB)

    def pilih(syarat):
        potongan = [m for n, m in sorted(g.items()) if syarat(n[len("VH_M_"):])]
        if not potongan:
            raise SystemExit("Node paru tidak ditemukan")
        return gabung(potongan)

    def segmen(sisi, nama):
        return pilih(lambda n: n in {"%s_%s_bronchopulmonary_segment" % (sisi, s) for s in nama})

    bronkus = pilih(lambda n: n.endswith(("_main_bronchus", "_lobar_bronchus", "intermediate_bronchus"))
                    or (n.endswith(("_bronchus", "_basal")) and n != "VH_M_bronchus"))
    trakea = pilih(lambda n: n == "trachea")
    alv = " Di dalamnya ada jutaan alveolus tempat oksigen ditukar dengan karbon dioksida."
    tulis("paru-paru.org", [
        Bagian("Lobus atas kanan", "Salah satu dari tiga lobus paru kanan." + alv, 0xE99CA0,
               segmen("right", ["apical", "posterior", "anterior"]), 9000),
        Bagian("Lobus tengah kanan", "Hanya paru kanan yang memiliki lobus tengah." + alv, 0xF0B7A4,
               segmen("right", ["lateral", "medial"]), 9000),
        Bagian("Lobus bawah kanan", "Bagian paru kanan yang berdekatan dengan diafragma." + alv, 0xD87F8E,
               segmen("right", ["superior", "anterior_basal", "lateral_basal", "medial_basal", "posterior_basal"]), 12000),
        Bagian("Lobus atas kiri", "Paru kiri hanya punya dua lobus karena berbagi ruang dengan jantung." + alv, 0xE99CA0,
               segmen("left", ["apical", "posterior", "anterior", "lingula_superior", "lingula_inferior"]), 12000),
        Bagian("Lobus bawah kiri", "Bagian bawah paru kiri." + alv, 0xD87F8E,
               segmen("left", ["superior", "anterior_basal", "lateral_basal", "medial_basal", "posetrior_basal"]), 12000),
        Bagian("Bronkus", "Cabang trakea yang membawa udara ke paru kanan dan kiri, lalu bercabang makin kecil.", 0x7FB2D9, bronkus, 40000),
        Bagian("Trakea", "Batang tenggorokan yang menyalurkan udara menuju bronkus.", 0xD9D3C3, trakea, 20000),
    ])

    tulis("trakea.org", [
        Bagian("Pangkal tenggorokan", "Laring: kotak suara tempat pita suara berada.", 0xC9B7DE,
               pilih(lambda n: n in ("thyroid_cartilage", "cricoid_cartilage", "arytenoid_cartilage_L",
                                     "arytenoid_cartilage_R", "corniculate_cartilage_L", "corniculate_cartilage_R")), 9000),
        Bagian("Epiglotis", "Katup yang menutup saluran napas saat kita menelan.", 0xE8A35A,
               pilih(lambda n: n == "epiglottic_cartilage"), 3000),
        Bagian("Trakea", "Saluran udara menuju paru-paru. Bagian dalamnya berlendir dan bersilia untuk menangkap debu.", 0xE59A92, trakea, 16000),
        Bagian("Cincin tulang rawan", "Cincin berbentuk huruf C yang menjaga trakea tetap terbuka.", 0xE6E0CE,
               pilih(lambda n: n == "tracheal_cartilage"), 24000),
        Bagian("Bronkus utama", "Dua cabang trakea menuju paru kanan dan paru kiri.", 0x7FB2D9,
               pilih(lambda n: n in ("left_main_bronchus", "right_main_bronchus", "carina")), 5000),
    ])


# ------------------------------------------------------------------ peredaran darah

def ruang_jantung():
    dipakai = set()
    aorta = bp("ascending aorta", "arch of aorta", dipakai=dipakai)
    pulmonal = bp("pulmonary trunk", dipakai=dipakai)
    cava = bp("superior vena cava", "inferior vena cava", dipakai=dipakai)
    ra = bp("right atrium", dipakai=dipakai)
    la = bp("left atrium", dipakai=dipakai)
    rv = bp("right ventricle", dipakai=dipakai)
    lv = bp("left ventricle", dipakai=dipakai)
    lain = bp("heart", dipakai=dipakai)
    return aorta, pulmonal, cava, ra, la, rv, lv, lain


def jantung():
    aorta, pulmonal, cava, ra, la, rv, lv, lain = ruang_jantung()
    dasar = min(kotak(rv)[1][0], kotak(lv)[1][0]) - 8
    cava = potong(sederhanakan(cava, 8000), 1, dasar, True)
    tulis("jantung.org", [
        Bagian("Serambi kanan", "Menerima darah miskin oksigen dari seluruh tubuh melalui vena cava.", 0x7FA6D9, ra, 16000),
        Bagian("Serambi kiri", "Menerima darah kaya oksigen dari paru-paru.", 0xEC8E84, la, 12000),
        Bagian("Bilik kanan", "Memompa darah menuju paru-paru.", 0x5A82C2, rv, 18000),
        Bagian("Bilik kiri", "Berdinding paling tebal; memompa darah ke seluruh tubuh.", 0xC4564E, lv, 14000),
        Bagian("Aorta", "Pembuluh nadi terbesar; membawa darah kaya oksigen keluar dari bilik kiri.", 0xD83F3C, aorta, 8000),
        Bagian("Arteri pulmonalis", "Membawa darah miskin oksigen dari bilik kanan menuju paru-paru.", 0x3F6FC4, pulmonal),
        Bagian("Vena cava", "Pembuluh balik terbesar yang membawa darah kembali ke serambi kanan.", 0x5A58AE, cava),
        Bagian("Pembuluh koroner", "Pembuluh yang memberi makan otot jantung itu sendiri.", 0xE8C07A, lain, 16000),
    ])


def jantung_utuh():
    return gabung([bp("heart", "right atrium", "left atrium", "right ventricle", "left ventricle")])


def sisi(*nama):
    return [s + " " + n for n in nama for s in ("right", "left")]


def pembuluh(tebal, *bagian):
    """Pembuluh seluruh tubuh dipotong di bawah lutut dan sedikit ditebalkan agar jelas di layar."""
    return potong(tebalkan(bp(*bagian), tebal), 1, 430, True)


def arteri():
    tulis("arteri.org", [
        Bagian("Aorta", "Pembuluh nadi terbesar. Semua arteri tubuh bercabang darinya.", 0xD83F3C,
               pembuluh(2.6, "ascending aorta", "arch of aorta", "descending thoracic aorta", "abdominal aorta"), 12000),
        Bagian("Arteri leher", "Arteri karotis membawa darah kaya oksigen ke kepala dan otak.", 0xE8703F,
               pembuluh(2.6, "brachiocephalic artery", *sisi("common carotid artery")), 6000),
        Bagian("Arteri lengan", "Denyut nadi di pergelangan tangan berasal dari arteri radialis.", 0xE0587A,
               pembuluh(2.6, *sisi("subclavian artery", "axillary artery", "brachial artery", "radial artery", "ulnar artery")), 14000),
        Bagian("Arteri perut & ginjal", "Mengantar darah ke lambung, usus, hati, dan ginjal.", 0xC23A5A,
               pembuluh(2.6, "celiac trunk", "superior mesenteric artery", *sisi("renal artery")), 8000),
        Bagian("Arteri tungkai", "Arteri iliaka dan femoralis membawa darah ke panggul dan kaki.", 0xB82E2E,
               pembuluh(2.6, *sisi("common iliac artery", "external iliac artery", "femoral artery", "popliteal artery", "anterior tibial artery")), 14000),
        Bagian("Jantung", "Pompa yang mendorong darah ke dalam arteri.", 0xD9A090, jantung_utuh(), 14000),
    ])


def vena():
    tulis("vena.org", [
        Bagian("Vena cava atas", "Membawa darah dari kepala dan lengan kembali ke jantung.", 0x4B4FB0,
               pembuluh(2.6, "superior vena cava", *sisi("brachiocephalic vein")), 6000),
        Bagian("Vena cava bawah", "Membawa darah dari perut dan kaki kembali ke jantung.", 0x3E5FC0, pembuluh(2.6, "inferior vena cava"), 6000),
        Bagian("Vena leher", "Vena jugularis membawa darah dari kepala.", 0x7A6FD0, pembuluh(2.6, *sisi("internal jugular vein")), 6000),
        Bagian("Vena lengan", "Pembuluh balik dari tangan dan lengan.", 0x5C8FD6,
               pembuluh(2.6, *sisi("subclavian vein", "axillary vein", "cephalic vein", "basilic vein", "medial brachial vein", "median cubital vein", "radial vein", "ulnar vein")), 14000),
        Bagian("Vena ginjal & hati", "Vena porta membawa sari makanan ke hati; vena renalis membawa darah dari ginjal.", 0x6A4A9E,
               pembuluh(2.6, "portal vein", "superior mesenteric vein", *sisi("renal vein")), 8000),
        Bagian("Vena tungkai", "Memiliki katup agar darah tetap mengalir naik melawan gravitasi.", 0x3A7FB8,
               pembuluh(2.6, *sisi("common iliac vein", "external iliac vein", "femoral vein", "great saphenous vein", "popliteal vein", "anterior tibial vein")), 14000),
        Bagian("Jantung", "Tujuan akhir darah yang dibawa vena.", 0xD9A090, jantung_utuh(), 14000),
    ])


if __name__ == "__main__":
    os.makedirs(KELUARAN, exist_ok=True)
    for pembuat in (lambung, usus_halus, kerongkongan, mulut, hidung, pernapasan, jantung, arteri, vena):
        pembuat()
