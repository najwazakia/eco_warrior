# Eco Warrior

Game edukasi 3D orang-ketiga tentang memilah sampah. Pemain menjelajahi hutan yang kotor, mengumpulkan kantong sampah, lalu memilahnya ke tempat sampah **Organik**, **Anorganik**, atau **B3** sebelum waktu habis. Setiap pemilahan yang benar menampilkan fakta singkat seputar **SDG 12 – Konsumsi dan Produksi yang Bertanggung Jawab**.

- **Engine:** Unity 6 (`6000.3.27f1`)
- **Render pipeline:** Universal Render Pipeline (URP 17.3)
- **Input:** Unity Input System 1.20
- **UI:** uGUI + TextMesh Pro

---

## Daftar Isi

- [Cara Menjalankan](#cara-menjalankan)
- [Kontrol](#kontrol)
- [Alur Permainan](#alur-permainan)
- [Misi & Penilaian](#misi--penilaian)
- [Scene](#scene)
- [Arsitektur Script](#arsitektur-script)
- [Audio](#audio)
- [Tool Editor](#tool-editor)
- [Struktur Folder](#struktur-folder)
- [Catatan Pengembangan](#catatan-pengembangan)

---

## Cara Menjalankan

1. Buka folder proyek ini lewat **Unity Hub** dengan Unity **6000.3.27f1**.
2. Buka scene `Assets/Environment/Scenes/MainMenu.unity`.
3. Tekan **Play**, lalu pilih **Play** di menu utama untuk masuk ke Level01.

Untuk langsung menguji gameplay, buka `Assets/Environment/Scenes/Level01.unity` dan tekan **Play**. Tutorial akan muncul terlebih dahulu.

> Saat menguji di Editor, klik jendela **Game** agar kursor terkunci. Gameplay (gerak, kamera, interaksi) hanya aktif ketika kursor terkunci.

### Build

Urutan scene di **File → Build Profiles / Build Settings**:

| Index | Scene |
|---|---|
| 0 | `Assets/Environment/Scenes/MainMenu.unity` |
| 1 | `Assets/Environment/Scenes/Level01.unity` |

Tombol **Main Menu** memuat scene berdasarkan nama (`"MainMenu"`) dan tombol **Play** memuat `"Level01"`, jadi kedua scene harus terdaftar di Build Settings.

---

## Kontrol

| Tombol | Aksi |
|---|---|
| `W` `A` `S` `D` | Bergerak (relatif terhadap arah kamera) |
| `Shift` | Berlari |
| Mouse | Memutar kamera |
| **Tahan** `E` | Mengambil kantong sampah (ring progres muncul di HUD) |
| `E` | Membuka tempat sampah untuk memilah |
| Klik mouse | Memilih slot sampah dan kategori di panel pemilahan |
| `Esc` | Pause / Resume. Saat panel pemilahan terbuka: menutup panel. Saat Settings terbuka: kembali ke menu pause. |

---

## Alur Permainan

```mermaid
flowchart LR
    A[Main Menu] -->|Play| B[Tutorial]
    B -->|Mulai| C[Jelajahi hutan]
    C -->|Tahan E| D[Sampah masuk tas<br/>maks. 5]
    D --> C
    D -->|E di tempat sampah| E[Panel pemilahan]
    E -->|Pilih kategori| F{Benar?}
    F -->|Ya: +10 koin + fakta SDG 12| G{Semua sampah<br/>sudah dipilah?}
    F -->|Tidak: -5 koin| G
    G -->|Belum| C
    G -->|Sudah| H{Koin >= 100?}
    T[Waktu habis] --> H
    H -->|Ya| W[Mission Accomplished]
    H -->|Tidak| L[Mission Failed]
```

1. **Tutorial**: dua halaman (pengenalan misi dan kontrol). Tombol **Mulai** memulai misi, timer, dan mengunci kursor.
2. **Kumpulkan**: cari 15 kantong sampah yang tersebar di peta. Kompas di HUD menunjuk ke sampah terdekat. Tas hanya muat **5** item.
3. **Pilah**: dekati salah satu dari tiga kelompok tempat sampah, tekan `E`, pilih item di slot, lalu klik kartu kategori yang sesuai. Ketika tas penuh atau sampah di peta sudah habis, kompas berganti menunjuk ke tempat sampah terdekat.
4. **Selesai**: game berakhir ketika semua sampah sudah dipilah atau waktu (**05:00**) habis. Layar hasil menampilkan koin, sisa waktu, dan satu fakta edukasi.

---

## Misi & Penilaian

| Misi (HUD) | Sumber data |
|---|---|
| Kumpulkan 15 Sampah | `MissionManager.TotalCollected` |
| Pilah 15 Sampah | `GameManager.sortedTrashCount` |
| Peroleh 100 Koin | `ScoreManager.currentScore` vs `GameManager.minScoreToWin` |

| Kejadian | Koin |
|---|---|
| Pemilahan benar | +10 |
| Pemilahan salah | −5 (tidak bisa di bawah 0) |

**Menang** jika skor akhir ≥ `minScoreToWin` (default 100). Jumlah sampah dan target per kategori dihitung otomatis dari `TrashItem` yang ada di scene (saat ini 5 Organik, 5 Anorganik, 5 B3).

---

## Scene

### MainMenu

| Objek | Komponen utama |
|---|---|
| `Canvas` | Menu (Play, Settings, Exit) dan panel Settings |
| `GameManager` | `MenuNavigation`, `SettingsManager`, `ExitGame` |
| `UIAudio` | `UIClickSound` |
| `BGM` | `BgmPlayer` (Main Menu.mp3) |

### Level01

| Objek | Komponen utama |
|---|---|
| `GameManager` | `GameManager`, `TimerManager`, `ScoreManager`, `EducationManager`, `PauseManager`, `SettingsManager` |
| `Managers` | `MissionManager`, `InventoryManager`, `GameSfx` |
| `Character` | `CharacterController`, `PlayerMovement`, `InteractionController`, `Animator` |
| `Main Camera` | `CameraFollow` |
| `TrashBag` ×15 | `TrashItem`, `TrashBagInteractable` (layer **Interactable**) |
| `TrashBins_01..03` | `TrashBinInteractable` (masing-masing berisi bin Organik, Anorganik, B3) |
| `Canvas` | HUD, tutorial, pause, panel pemilahan, layar hasil, dan `MissionTrackerUI` |
| `Canvas/GameplayHUD/Compass` | `TrashCompass` |
| `UIAudio` | `UIClickSound` |
| `BGM` | `BgmPlayer` (Gameplay.mp3) |

> Skala dunia Level01 besar: karakter setinggi ±50 unit. Karena itu `InteractionController.interactionRange` diset ke **35**. Sesuaikan nilai ini bila skala karakter atau objek diubah.

---

## Arsitektur Script

Semua script gameplay ada di `Assets/Scripts/`. Manager memakai pola singleton sederhana (`Instance`).

### Manager

| Script | Tanggung jawab |
|---|---|
| `Managers/GameManager.cs` | State game (Playing / Won / Lost), memulai misi, mencatat hasil pemilahan, menentukan menang/kalah, restart. `IsGameplayActive` menjadi gerbang untuk gerak, kamera, dan interaksi. |
| `Managers/TimerManager.cs` | Hitung mundur 05:00, berhenti saat pause, memicu `EndGame` saat habis. |
| `Managers/ScoreManager.cs` | Skor/koin dan teks HUD-nya. |
| `Managers/EducationManager.cs` | Daftar fakta SDG 12. Satu fakta acak ditampilkan di layar hasil. |
| `Mission/MissionManager.cs` | Progres pengambilan sampah per kategori. Target dihitung otomatis dari scene. |
| `PauseManager.cs` | Pause/resume (`Time.timeScale`), panel Settings, restart, kembali ke Main Menu. |
| `SettingsManager.cs` | Volume (`AudioListener.volume`) dan fullscreen, disimpan di `PlayerPrefs`. |
| `TutorialManager.cs` | Halaman tutorial dan tombol Mulai. |
| `InventoryManager.cs` | Salinan data isi tas (disinkronkan oleh `InteractionController`). |

### Pemain & Interaksi

| Script | Tanggung jawab |
|---|---|
| `Player/PlayerMovement.cs` | Gerak WASD + lari relatif kamera, gravitasi, parameter animasi `Speed`. |
| `CameraFollow.cs` | Kamera orbit orang-ketiga dengan mouse. |
| `Interaction/InteractionController.cs` | Mendeteksi `IInteractable` terdekat (`OverlapSphere`), tahan/tekan `E`, isi tas (maks. 5), prompt dan ring progres, teks kapasitas tas. |
| `Interaction/IInteractable.cs` | Antarmuka objek yang bisa diinteraksi. |
| `Interaction/TrashBagInteractable.cs` + `TrashItem.cs` | Data sampah (nama, kategori, ikon) dan aksi ambil. |
| `Interaction/TrashBinInteractable.cs` | Panel pemilahan bersama untuk semua bin, slot, kartu kategori, feedback benar/salah. |

### UI

| Script | Tanggung jawab |
|---|---|
| `Mission/MissionTrackerUI.cs` | Memperbarui angka progres tiga misi di HUD. Nama misi dan gaya teks tidak diubah. |
| `Mission/TrashCompass.cs` | Jarum kompas ke sampah terdekat, atau ke tempat sampah bila tas penuh atau sampah habis. |
| `CircularLoading.cs` | Ring progres (dipakai untuk "tahan E"). |
| `CustomToggleVisual.cs` | Sprite on/off untuk toggle fullscreen. |
| `MenuNavigation.cs`, `ExitGame.cs` | Navigasi menu utama dan keluar game. |

### Audio

| Script | Tanggung jawab |
|---|---|
| `UIClickSound.cs` | Memasang bunyi klik ke **semua** Button/Toggle secara otomatis (termasuk panel nonaktif) dan bertahan antar scene. |
| `Audio/GameSfx.cs` | SFX gameplay: ambil sampah, buka tempat sampah, benar/salah, jingle menang/kalah. |
| `Audio/BgmPlayer.cs` | BGM per scene: loop, fade-in, diredam saat pause, fade-out saat game selesai. |

---

## Audio

| File | Dipakai untuk |
|---|---|
| `Assets/Audio/BGM/Main Menu.mp3` | BGM MainMenu |
| `Assets/Audio/BGM/Gameplay.mp3` | BGM Level01 |
| `Assets/Audio/UI/ButtonClick_Bubble.wav` | Klik tombol |
| `Assets/Audio/SFX/Pickup_Trash.wav` | Mengambil sampah |
| `Assets/Audio/SFX/TrashBin_Open.wav` | Membuka tempat sampah |
| `Assets/Audio/SFX/Sort_Correct.wav` | Pemilahan benar |
| `Assets/Audio/SFX/Sort_Wrong.wav` | Pemilahan salah |
| `Assets/Audio/SFX/Game_Win.wav` | Menang |
| `Assets/Audio/SFX/Game_Lose.wav` | Kalah |

- Semua SFX dan klik tombol disintesis secara prosedural untuk proyek ini.
- BGM diimpor dengan **Load Type: Streaming** agar hemat memori.
- Semua suara mengikuti slider volume di Settings.
- Volume per suara diatur di Inspector komponen `GameSfx`, `UIClickSound`, dan `BgmPlayer`.

---

## Tool Editor

| Menu | Fungsi |
|---|---|
| **Tools → Random TrashBag Spawner** | Menyebar salinan objek `TrashBag` secara acak di atas permukaan yang namanya mengandung kata kunci tertentu (default `Meadow`). |
| **Tools → Eco Warrior → Add Colliders To Objects** | Menambahkan MeshCollider massal ke objek lingkungan (Meadow, Ground, Rock, Tree, …) di bawah `Environment`. |

Proyek ini juga memasang paket **MCP for Unity** (`com.coplaydev.unity-mcp`) untuk mengontrol Editor dari asisten AI. Paket ini hanya dibutuhkan saat pengembangan.

---

## Struktur Folder

```
Assets/
├── Audio/
│   ├── BGM/            Musik latar per scene
│   ├── SFX/            Efek suara gameplay
│   └── UI/             Bunyi klik tombol
├── Editor/             Tool editor (spawner, bulk collider)
├── Environment/
│   ├── Models/         Model & prefab lingkungan
│   ├── Prefabs/        Prefab level (sampah, tempat sampah, dll)
│   └── Scenes/         MainMenu.unity, Level01.unity
├── Farland Skies/      Skybox low-poly & siklus siang/malam
├── Scripts/
│   ├── Audio/          GameSfx, BgmPlayer
│   ├── Interaction/    Interaksi sampah & tempat sampah
│   ├── Managers/       Game, Timer, Score, Education
│   ├── Mission/        Misi, tracker HUD, kompas
│   └── Player/         Gerak pemain
└── UI/                 Sprite HUD & menu
```

Aset pihak ketiga: **Farland Skies – Low Poly** (skybox & siklus siang/malam), karakter **Mini Chibi Kid**, paket lingkungan low-poly (objek berawalan `PP_`), dan **TextMesh Pro**. Scene demo, dokumentasi, dan tekstur alternatif dari paket-paket tersebut sudah dihapus karena tidak dipakai game.

---