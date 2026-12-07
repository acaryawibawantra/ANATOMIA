# Membuat ulang model 3D

Tidak diperlukan untuk menjalankan aplikasi; berkas `*.org` sudah ada di `src/Aplikasi/Assets/Models/`.

1. Unduh dari <https://dbarchive.biosciencedbc.jp/data/bodyparts3d/LATEST/>:
   `isa_BP3D_4.0_obj_99.zip`, `partof_BP3D_4.0_obj_99.zip` (ekstrak ke satu folder),
   `isa_element_parts.txt` (simpan sebagai `isa_elem.txt`) dan `partof_element_parts.txt` (simpan sebagai `elem.txt`).
2. Unduh `VH_M_Lung.glb` dari
   <https://raw.githubusercontent.com/hubmapconsortium/ccf-releases/main/v1.2/models/VH_M_Lung.glb>.
3. Jalankan:

```bash
python3 tools/model3d/buat_model.py <folder_bodyparts3d> <VH_M_Lung.glb> src/Aplikasi/Assets/Models
```

Susunan berkas `*.org` dijelaskan oleh `src/Logika/Anatomia3D/PembacaModel.cs`.
Sumber dan lisensi data tercantum di `README.md` utama.
