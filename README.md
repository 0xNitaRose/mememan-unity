# MEMEMAN Surfer — Proyek Unity

Endless runner 3 jalur ala Subway Surfers, tema **mememan.meme**: *Hold $MEMEMAN, Earn $STONK*.
Dibuat oleh [@0xNitaRose](https://x.com/0xNitaRose). Semua aset original (primitif + kode), tanpa aset game lain.

## Cara membuka (Unity Hub)

1. Install **Unity Hub** dari https://unity.com/download, lalu install editor **2022.3 LTS** (versi proyek: 2022.3.40f1; versi 2022.3.x lain juga bisa, klik *Continue* jika diminta upgrade).
2. Di Unity Hub: **Open** → pilih folder proyek ini (`mememan-unity`).
3. Tunggu import selesai. Di menu atas Unity klik **Tools → MEMEMAN → Bangun Scene**.
   Scene lengkap dibuat otomatis: trek 3 jalur, gedung, pohon, gerbang tanda, karakter Meme Man (kostum navy, jubah biru langit beremblem, sepatu putih), cahaya matahari + kabut.
4. Simpan scene: **Ctrl+S** → buat folder `Assets/Scenes` → simpan sebagai `Main.unity`.
5. Tekan tombol **▶ Play**. Menu tampil dengan karakter 3D, klik **MAIN!** untuk berlari.

## Kontrol

- **Swipe** (layar sentuh) atau **tombol panah / WASD**: kiri-kanan pindah jalur, atas lompat, bawah berguling.
- Hindari kereta (atau lompat ke atapnya), palang merah dilompati, palang teal di-roll.
- Kumpulkan koin emas $STONK. Kecepatan naik terus; skor terbaik tersimpan.

## Build ke HP / Web

- **Android (APK)**: File → Build Settings → Android → *Switch Platform* → tambahkan scene `Main` → **Build**. Perlu modul Android Support saat install editor (centang di Unity Hub). Atur orientasi Portrait di Project Settings → Player → Resolution and Presentation.
- **WebGL**: File → Build Settings → WebGL → *Switch Platform* → **Build** (perlu modul WebGL Build Support). Hasilnya bisa di-host di GitHub Pages.

## Struktur proyek

- `Assets/Scripts/Game.cs` — semua gameplay dalam satu file: player 3 jalur, swipe/lompat/roll, spawner kereta & koin, kamera, HUD/menu.
- `Assets/Editor/SceneBuilder.cs` — menu **Tools → MEMEMAN → Bangun Scene** membangun seluruh scene secara prosedural.
- `ProjectSettings/ProjectVersion.txt` — versi editor 2022.3.40f1.
- `Packages/manifest.json` — paket minimal bawaan Unity saja, tanpa unduhan tambahan.

## Catatan jujur

Proyek ini disiapkan sebagai kode sumber lengkap dan siap dibuka, tetapi belum pernah di-build di Unity Editor oleh pembuatnya — jika ada error kecil saat import pertama, biasanya cukup klik *Clear* di Console dan ulangi **Tools → MEMEMAN → Bangun Scene**. Karakter masih model primitif; ganti dengan model Blender/GLB sendiri untuk wajah Meme Man yang persis.
