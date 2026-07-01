# Panduan Pengaturan Proyek: Sistem Tata Surya Interaktif (Grade 6)

Panduan ini ditujukan bagi solo developer untuk merakit MVP aplikasi edukasi **Sistem Tata Surya** menggunakan Unity 6, UGUI, dan DOTween berdasarkan file C# yang telah dibuat.

---

## 1. Langkah Awal Setup Proyek

### A. Impor DOTween
Aplikasi ini menggunakan **DOTween** untuk animasi transisi panel dan efek tombol.
1. Unduh dan impor **DOTween** dari Unity Asset Store (atau instal versi gratis via Package Manager).
2. Lakukan setup awal DOTween melalui menu Unity: `Tools > DOTween Utility Panel > Setup DOTween...`.

### B. Generate Aset Edukasi Otomatis
Telah dibuat sebuah editor script untuk mempermudah pembuatan aset data. Anda tidak perlu membuat data ScriptableObject satu per satu.
1. Buka proyek Unity Anda.
2. Di menu bar atas Unity, pilih: **`Solar System > Generate Educational Assets`**.
3. Dialog sukses akan muncul. Semua aset untuk **8 Planet** dan **10 Soal Quiz** (dalam Bahasa Indonesia) otomatis terbuat di folder:
   * `Assets/Resources/Planets/`
   * `Assets/Resources/Questions/`

---

## 2. Struktur Hierarki UI Canvas (`MainScene`)

Buatlah struktur objek di dalam Scene utama Anda seperti bagan berikut. 
*(Semua panel menggunakan komponen RectTransform dengan anchor **Stretch-Stretch** (0,0,1,1) agar kompatibel dengan ukuran Mobile/Desktop).*

```text
Canvas (Render Mode: Screen Space - Overlay)
├── EventSystem
│
├── AudioManager (GameObject)
│   └── [Attach: AudioManager.cs]
│
└── UIRoot (RectTransform)
    │
    ├── HomePanel (GameObject)
    │   ├── [Attach: CanvasGroup & PanelFadeEffect.cs]
    │   ├── TitleText (TMP_Text) -> "SISTEM TATA SURYA"
    │   ├── SubtitleText (TMP_Text) -> "Aplikasi Interaktif Kelas VI SD"
    │   ├── HeroIllustration (Image) -> Gambar Tata Surya / Astronot
    │   ├── MenuButtons (Vertical Layout Group)
    │   │   ├── TujuanButton (Button) -> [Attach: UIButtonEffects.cs]
    │   │   ├── KontenButton (Button) -> [Attach: UIButtonEffects.cs]
    │   │   └── EvaluasiButton (Button) -> [Attach: UIButtonEffects.cs]
    │   └── SettingsButton (Button) -> Icon Roda Gigi [Attach: UIButtonEffects.cs]
    │
    ├── LearningObjectivesPanel (GameObject)
    │   ├── [Attach: CanvasGroup & PanelFadeEffect.cs]
    │   ├── Header
    │   │   ├── PageTitleText (TMP_Text) -> "Tujuan Pembelajaran"
    │   │   └── BackButton (Button) -> Icon Kembali [Attach: UIButtonEffects.cs]
    │   └── ObjectivesScrollArea (ScrollRect)
    │       └── Content -> Berisi kartu teks tujuan pembelajaran (KD 3.7 & 4.7 Tata Surya Kelas 6)
    │
    ├── ContentPanel (GameObject)
    │   ├── [Attach: CanvasGroup, PanelFadeEffect.cs & ContentNavigationManager.cs]
    │   ├── Header
    │   │   ├── CategoryTitleText (TMP_Text) -> "Materi Belajar"
    │   │   └── BackButton (Button) -> [Attach: UIButtonEffects.cs]
    │   │
    │   ├── SubPanelsContainer (RectTransform)
    │   │   │
    │   │   ├── 01_DefinitionSubPanel (GameObject) -> [Attach: CanvasGroup & PanelFadeEffect.cs]
    │   │   │   └── Teks & Ilustrasi mengenai apa itu Tata Surya dan Matahari sebagai pusatnya.
    │   │   │
    │   │   ├── 02_MembersSubPanel (GameObject) -> [Attach: CanvasGroup & PanelFadeEffect.cs]
    │   │   │   └── Penjelasan Anggota Tata Surya lainnya (Asteroid, Komet, Meteoroid).
    │   │   │
    │   │   ├── 03_InnerPlanetsSubPanel (GameObject) -> [Attach: CanvasGroup & PanelFadeEffect.cs]
    │   │   │   └── Pengenalan Planet Dalam (Merkurius, Venus, Bumi, Mars) dengan gambar kelompok.
    │   │   │
    │   │   ├── 04_OuterPlanetsSubPanel (GameObject) -> [Attach: CanvasGroup & PanelFadeEffect.cs]
    │   │   │   └── Pengenalan Planet Luar (Jupiter, Saturnus, Uranus, Neptunus).
    │   │   │
    │   │   ├── 05_PlanetCharacteristicsSubPanel (GameObject) -> [Attach: CanvasGroup, PanelFadeEffect.cs & PlanetSelectionUI.cs]
    │   │   │   ├── PlanetSelectorGrid -> Grid berisi 8 tombol planet bulat kecil (Merkurius s.d. Neptunus)
    │   │   │   └── PlanetDetailDisplay (GameObject) -> [Attach: PlanetDetailDisplay.cs]
    │   │   │       ├── PlanetImage (Image) -> Tempat menampilkan visual planet terpilih
    │   │   │       ├── PlanetNameText (TMP_Text) -> Nama planet
    │   │   │       ├── PlanetDescriptionText (TMP_Text) -> Deskripsi umum
    │   │   │       ├── StatsCard -> Jarak Matahari, Diameter, Jumlah Bulan
    │   │   │       ├── FunFactsText (TMP_Text) -> Fakta unik planet
    │   │   │       └── PlayVoiceButton (Button) -> Tombol audio narasi suara
    │   │   │
    │   │   └── 06_FunFactsSubPanel (GameObject) -> [Attach: CanvasGroup & PanelFadeEffect.cs]
    │   │       └── Kartu-kartu fakta unik tambahan (misal: Mengapa Pluto bukan planet lagi?).
    │   │
    │   └── BottomNavigation (Horizontal Layout)
    │       ├── PrevButton (Button) -> "Sebelumnya" [Attach: UIButtonEffects.cs]
    │       ├── NarrationButton (Button) -> Icon Speaker [Attach: UIButtonEffects.cs]
    │       └── NextButton (Button) -> "Berikutnya" / "Mulai Evaluasi" [Attach: UIButtonEffects.cs]
    │
    ├── QuizPanel (GameObject)
    │   ├── [Attach: CanvasGroup, PanelFadeEffect.cs & QuizManager.cs]
    │   ├── Header
    │   │   ├── ProgressText (TMP_Text) -> "Soal 1 dari 10"
    │   │   ├── ProgressBar (Slider) -> Indikator kemajuan kuis
    │   │   └── BackButton (Button) -> [Attach: UIButtonEffects.cs]
    │   │
    │   ├── QuestionCard
    │   │   ├── QuestionText (TMP_Text) -> Pertanyaan kuis
    │   │   └── QuestionImage (Image) -> Ilustrasi pendukung soal (Opsional)
    │   │
    │   ├── OptionsContainer (Grid Layout Group)
    │   │   ├── OptionA (Button) -> [Attach: UIButtonEffects.cs]
    │   │   ├── OptionB (Button) -> [Attach: UIButtonEffects.cs]
    │   │   ├── OptionC (Button) -> [Attach: UIButtonEffects.cs]
    │   │   └── OptionD (Button) -> [Attach: UIButtonEffects.cs]
    │   │
    │   └── QuizFeedbackOverlay (GameObject, Set Nonaktif awal)
    │       ├── StatusText (TMP_Text) -> "BENAR!" atau "KURANG TEPAT!"
    │       └── StatusIcon (Image) -> Centang Hijau atau Silang Merah
    │
    ├── ResultPanel (GameObject)
    │   ├── [Attach: CanvasGroup, PanelFadeEffect.cs & ResultPanelController.cs]
    │   ├── ScoreCircle (Image/RectTransform)
    │   │   ├── ScoreNumberText (TMP_Text) -> Teks nilai akhir (misal: 90)
    │   │   └── ScoreLabelText (TMP_Text) -> "Nilai Kamu"
    │   ├── CategoryText (TMP_Text) -> Predikat (Sangat Baik / Baik / Cukup / Perlu Belajar Lagi)
    │   ├── FeedbackDescText (TMP_Text) -> Kalimat motivasi
    │   └── NavigationButtons
    │       ├── RetryButton (Button) -> "Coba Lagi" [Attach: UIButtonEffects.cs]
    │       └── MainMenuButton (Button) -> "Menu Utama" [Attach: UIButtonEffects.cs]
    │
    └── SettingsOverlayPanel (GameObject, Set Nonaktif awal)
        ├── [Attach: CanvasGroup & PanelFadeEffect.cs]
        └── SettingsCard (Panel Tengah)
            ├── TitleText -> "Pengaturan Audio"
            ├── MusicToggle (Toggle) -> "Musik Latar"
            ├── SFXToggle (Toggle) -> "Efek Suara & Narasi"
            └── CloseButton (Button) -> [Attach: UIButtonEffects.cs]
```

---

## 3. Konfigurasi Inspector (Drag & Drop)

### A. NavigationManager (Buat GameObject `NavigationManager` di root scene)
1. Pasang script `NavigationManager.cs`.
2. Drag panel-panel dari hierarki ke field bersangkutan di Inspector:
   * **Home Panel**: `HomePanel`
   * **Learning Objectives Panel**: `LearningObjectivesPanel`
   * **Content Panel**: `ContentPanel`
   * **Quiz Panel**: `QuizPanel`
   * **Result Panel**: `ResultPanel`
   * **Settings Overlay**: `SettingsOverlayPanel`

### B. AudioManager (Buat GameObject `AudioManager` di root scene)
1. Pasang script `AudioManager.cs`.
2. Pasang audio clip default Anda pada slot clip yang tersedia (BGM, Click, Hover, Correct, Wrong). *Audio clip ini bisa diisi file mp3/wav kosong (mock/placeholder) terlebih dahulu.*

### C. ContentPanel
1. Pasang script `ContentNavigationManager.cs` pada objek `ContentPanel`.
2. Konfigurasikan di Inspector:
   * **Sub Panels**: Tarik ke-6 SubPanel di bawah `SubPanelsContainer` sesuai urutan (Definition, Members, Inner, Outer, Characteristics, FunFacts).
   * **Title Text**: Hubungkan `CategoryTitleText` TMP_Text di bagian Header.
   * **Prev Button**, **Next Button**, dan **Narration Button**: Hubungkan tombol navigasi bawah.
   * **Narration Clips**: Isi dengan 6 buah file narasi suara pelajaran sesuai urutan sub-halaman.

### D. SubPanel Karakteristik Planet (`05_PlanetCharacteristicsSubPanel`)
1. Pasang script `PlanetSelectionUI.cs` pada objek subpanel ini.
2. Konfigurasikan:
   * **Planets**: Ubah ukuran array menjadi 8. Seret file aset `.asset` planet yang digenerate otomatis di folder `Assets/Resources/Planets/` secara berurutan (Merkurius, Venus, dst).
   * **Planet Buttons**: Hubungkan ke-8 tombol planet bulat dari grid Anda secara berurutan.
   * **Detail Display**: Hubungkan GameObject `PlanetDetailDisplay` yang ada di bawahnya.
3. Pasang script `PlanetDetailDisplay.cs` pada objek `PlanetDetailDisplay`.
4. Hubungkan seluruh teks (Name, Description, Distance, Diameter, Moons, Fun Facts), gambar (`PlanetImage`), dan tombol suara (`PlayVoiceButton`) ke field Inspector yang bersangkutan.

### E. QuizPanel
1. Pasang script `QuizManager.cs` pada objek `QuizPanel`.
2. Konfigurasikan:
   * **All Questions**: Ubah ukuran array menjadi 10. Drag ke-10 file aset soal kuis dari `Assets/Resources/Questions/` (Q01 sampai Q10).
   * **UI Text References**: Hubungkan teks pertanyaan, nomor soal/progress, dan skor.
   * **Progress Bar**: Hubungkan Slider UI progress kuis.
   * **Question Image**: Hubungkan komponen Image ilustrasi soal (opsional).
   * **Option Buttons**: Drag ke-4 tombol pilihan jawaban (A, B, C, D).
   * **Feedback Overlay**: Hubungkan objek `QuizFeedbackOverlay`.
   * **Feedback Status Text**: Hubungkan teks di dalam overlay feedback.
   * **Feedback Icon**: Hubungkan komponen Image icon di dalam overlay.
   * **Correct Sprite & Wrong Sprite**: Masukkan sprite tanda centang (hijau) dan silang (merah).

### F. ResultPanel
1. Pasang script `ResultPanelController.cs` pada objek `ResultPanel`.
2. Hubungkan text references (ScoreText, CategoryText, FeedbackDescText), tombol (Retry dan Home), serta objek `ScoreCircle` untuk efek animasi visual.

---

## 4. Daftar Kebutuhan Aset Gambar & Suara (Placeholder List)

Sebagai solo developer, Anda dapat mengunduh aset placeholder gratis dari internet (seperti Flaticon, Kenney.nl, atau OpenGameArt) sebelum diganti dengan aset final.

### A. Aset Gambar (Folder: `Assets/Art/`)
1. **Backgrounds/**:
   * `space_bg.png`: Gambar antariksa gelap beresolusi tinggi (min 1920x1080) dengan kabut nebula ungu-biru.
2. **Icons/**:
   * `icon_settings.png`: Ikon roda gigi untuk tombol pengaturan.
   * `icon_back.png`: Panah kembali untuk navigasi.
   * `icon_speaker.png`: Ikon pengeras suara untuk tombol audio narasi.
   * `icon_correct.png`: Tanda centang hijau untuk feedback kuis benar.
   * `icon_wrong.png`: Tanda silang merah untuk feedback kuis salah.
3. **Planets/**:
   * `01_mercury.png` s.d. `08_neptune.png`: Ilustrasi kartun/realistik berbentuk bulat transparan (.png) untuk masing-masing planet.
   * `solar_system_hero.png`: Ilustrasi utama tata surya lengkap untuk halaman utama (HomePanel).

### B. Aset Suara (Folder: `Assets/Audio/`)
1. **BGM/**:
   * `ambient_cosmic_bgm.mp3`: Musik instrumen tenang bertema luar angkasa berdurasi 1-2 menit yang diset looping.
2. **SFX/**:
   * `button_click.wav`: Suara 'pop' singkat saat tombol diklik.
   * `answer_correct.wav`: Suara lonceng 'ting' ceria untuk jawaban kuis benar.
   * `answer_wrong.wav`: Suara dengungan rendah/salah untuk jawaban kuis keliru.
3. **Resources/ (Narasi Suara)**:
   * Rekam suara membaca materi halaman 1 sampai 6 dalam bentuk file `.wav` atau `.mp3` singkat (10-30 detik per halaman), kemudian pasang pada field `Narration Clips` di `ContentPanel`.

---

## 5. Hubungkan Event Button di Inspector

Agar SPA berjalan tanpa script tambahan, hubungkan event klik tombol bawaan UGUI Button ke fungsi di `NavigationManager`:

1. **HomePanel > MenuButtons > TujuanButton**:
   * Add click event `+`, seret objek `NavigationManager` ke kolom object, pilih fungsi: `NavigationManager.GoToLearningObjectives`
2. **HomePanel > MenuButtons > KontenButton**:
   * Add click event `+`, seret objek `NavigationManager` ke kolom object, pilih fungsi: `NavigationManager.GoToContent`
3. **HomePanel > MenuButtons > EvaluasiButton**:
   * Add click event `+`, seret objek `NavigationManager` ke kolom object, pilih fungsi: `NavigationManager.GoToQuiz`
4. **HomePanel > SettingsButton**:
   * Add click event `+`, seret objek `NavigationManager` ke kolom object, pilih fungsi: `NavigationManager.OpenSettings`
5. **Setiap BackButton (Kembali) di panel manapun**:
   * Add click event `+`, seret objek `NavigationManager` ke kolom object, pilih fungsi: `NavigationManager.GoBack`
6. **SettingsOverlayPanel > SettingsCard > CloseButton**:
   * Add click event `+`, seret objek `NavigationManager` ke kolom object, pilih fungsi: `NavigationManager.CloseSettings`
7. **SettingsOverlayPanel > SettingsCard > MusicToggle**:
   * Add event `On Value Changed`, seret objek `AudioManager` ke kolom object, pilih fungsi dinamis: `AudioManager.ToggleBgmMusic`
8. **SettingsOverlayPanel > SettingsCard > SFXToggle**:
   * Add event `On Value Changed`, seret objek `AudioManager` ke kolom object, pilih fungsi dinamis: `AudioManager.ToggleSFX`
