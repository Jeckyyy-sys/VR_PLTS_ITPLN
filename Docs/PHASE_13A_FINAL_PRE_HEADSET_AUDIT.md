# Fase 13A — Audit akhir sebelum pengujian headset

21 Desember 2026 · VR_PLTS_ITPLN · Unity 6000.3.27f2 · satu aplikasi standalone untuk dua penelitian

## 1. Keputusan

**PARTIAL untuk memulai uji perangkat. Belum layak untuk pengambilan data.** APK cocok dengan artefak fase 12. Kedua jalur belajar ditemukan pada scene dan kode runtime serta didukung jejak metadata APK. Tidak ada bukti baru bahwa aplikasi sudah berjalan di Quest 2. Hambatan pertama adalah koneksi USB terakhir di fase 13. Hambatan penelitian berikutnya adalah bukti jawaban individual, validasi dan pengujian fisik.

PASS berarti memenuhi pemeriksaan yang disebut pada baris itu saja. FAIL berarti pemeriksaan tersebut gagal. PARTIAL berarti hanya sebagian syarat terbukti. NOT TESTED berarti belum diuji. NOT APPLICABLE berarti di luar lingkup saat ini. Tidak ada nilai PASS statis yang menggantikan hasil headset.

### Dasar audit dan batas bukti

Semua rujukan Fnn menunjuk Docs/PHASE_nn_*.md. F01 adalah Docs/FULL_PROJECT_AUDIT.md. Seluruh teks dibaca secara programatis dan bagian relevan ditelusuri berdasarkan kebutuhan, pengujian, keterbatasan dan nama komponen. Tidak dilakukan penilaian visual ulang seluruh aset.

| Dokumen | Pemakaian dalam keputusan |
|---|---|
| F01, F02 | Inventaris awal, scene referensi, rig dan stabilitas. Temuan lama tentang SampleScene diperiksa terhadap konfigurasi terkini. |
| F03, F04 | ID kebutuhan J/D/B, batas kontribusi, model, satuan dan skenario acuan. F04 melaporkan 73/73 pemeriksaan Editor. Tidak diulang di sini. |
| F05, F06 | Struktur sel dan konversi, kontrol, batas model serta bukti uji sebelumnya. |
| F07, F08 | Perjalanan terpadu, tombol, pemulihan, kenyamanan dan batas navigasi. |
| F09, F10 | Beban grafis historis, regresi, pertanyaan belajar dan kesenjangan evaluasi. |
| F11, F12, F13 | Protokol fisik, artefak aktual dan status USB. F12 menggantikan ketidakpastian platform sebelumnya. F13 masih PARTIAL. |

**Notasi bukti.** S = Assets/Scenes/ITPLNCampusPLTS.unity. SL = Assets/PLTS/SolarLearning/. Nama kelas dalam tabel menunjuk file .cs senama di SL kecuali INV = Assets/PLTS/OffGridCabinet/InverterSimulation.cs, NET = SL/Protection/ElectricalNetworkSimulation.cs dan HT = Assets/PLTS/HybridTrainer/HybridTrainerSimulation.cs. A–E pada kolom uji menunjuk ID checklist F13, bukan nomor kebutuhan F03. W = C:\Users\Acer\PLTS12. Semua skenario uji di bawah adalah metode verifikasi aplikasi, bukan metode penelitian yang diasumsikan.

## 2. Kelengkapan dan keterhubungan

| Kebutuhan F03 | Bukti aktual dan selisih | Status |
|---|---|---|
| B01 satu aplikasi | ProjectSettings/EditorBuildSettings.asset mengaktifkan S dan menonaktifkan SampleScene. W\Project\Assets\Editor\Phase12Build.cs memilih S saja. W\build.log mengonfirmasi pemrosesan S. Startup fisik belum diuji. | PARTIAL |
| B02 navigasi | CampusLearningJourney, VrComfort, F07–08. Menu, eksplorasi dan praktikum 13 langkah, kembali, ulang dan keluar. Alur Touch belum dibuktikan. | PARTIAL |
| B03 model bersama | S menghubungkan SolarSimulationSystem ke panel 180668631, inverter 815173570 dan jaringan 908890184. OnGridSimulation.environment menunjuk 180668632. Pergantian mode dan reset pernah diuji di Editor menurut F07 dan F10. | PASS statis |
| B04 peralatan | S berisi EquipmentInfoTarget, LaboratorySlidingDoor, ArchitecturalSwingDoor, BatteryCabinetInteraction, FuelSaveCabinetDoor dan HT. F10 mendukung interaksi Editor. Cakupan target fisik B01–B05 belum diuji. | PARTIAL |
| B05 bukti individual | CampusLearningJourney.cs:190–208 membuat ID sesi. F10 menyebut jawaban, alasan dan dua skor tidak otomatis tersimpan. Formulir eksternal diperbolehkan F03, belum ada bukti rekonstruksi jawaban dua penilai. | PARTIAL |
| B06 kesiapan | F12 APK tersedia. F13 koneksi FAIL. Durasi satu sesi, performa dan validasi belum terbukti. | PARTIAL |
| B07 teleport opsional | VrComfort dan F08 menyimpan satu titik dan kembali. Tujuan bebas pada seluruh lantai tidak tersedia. | PARTIAL |
| J01–J07 dan D01–D08 | Rincian per kebutuhan pada bagian 3 dan 4. Tidak ditemukan penanda TODO, FIXME, placeholder atau NotImplementedException dalam pencarian teks C# Assets/PLTS. Hal ini tidak membuktikan seluruh fitur lengkap. | PARTIAL |

### Integrasi scene dan APK

- Assets/Scenes juga memuat BasicScene, OffGridCabinetReference, PLTSDesktopTest, SampleScene dan VentilatedCabinetReference. Jangan memakai keberadaan alat di scene referensi sebagai bukti fungsi di S.
- S memuat OnGridUI dengan model 168231203, navigation 1748393966, selectionPage 371525023 dan systemHeading 1276423488. OnGridUI.cs:17–23 membentuk EnergyConversionLab saat Awake. EquipmentInfoPopup.cs:10–19 menunggu satu frame sebelum mengikat perjalanan ke lab. CampusLearningJourney.cs:55 menambahkan VrComfort. EquipmentInfoPopup.cs:34–37 membentuk PhotovoltaicLab saat panel dipilih. Karena itu kedua lab tidak harus muncul sebagai komponen tetap di YAML.
- Pencarian string pada assets/bin/Data/Managed/Metadata/global-metadata.dat dalam PLTS.apk menemukan ITPLNCampusPLTS, PhotovoltaicLab, EnergyConversionLab, CampusLearningJourney, SolarPanelSimulation, HybridTrainerSimulation, ElectricalNetworkSimulation, VrComfort, OnGridSimulation dan InverterSimulation. PASS untuk keberadaan nama. Eksekusi binding, pemanggilan event dan hasil render tetap NOT TESTED.
- Pemindaian teks pada 665 YAML di Assets dengan ekstensi unity, prefab, mat, asset, controller dan anim dibandingkan dengan GUID .meta Assets, Packages dan Library/PackageCache. Tidak ditemukan GUID meta ganda di Assets, m_Script nol/tidak terpetakan atau m_SourcePrefab nol dalam pola yang dibaca. S memiliki 30.612 ID dokumen, tanpa fileID lokal nonnol yang tidak ditemukan pada pola field bernama. Ini tidak memeriksa semua elemen daftar, subasset biner, tipe kelas, override, UnityEvent atau aset yang dimuat lewat nama.
- Penelusuran GUID dari S menyentuh 346 path termasuk S, tanpa GUID tak terpetakan pada rantai teks yang dibaca. Penelusuran berhenti pada paket dan format di luar cakupan. Di seluruh inventaris ada 18 GUID nonbawaan unik tidak terpetakan. Proteksi dari kesimpulan keliru khususnya diperlukan untuk preset, Resources dan aset contoh. Lihat bagian 7.

## 3. Matriks Jaki

**Judul J** — Pengembangan Media Pembelajaran Virtual Reality untuk Visualisasi Proses Pembangkitan Energi Listrik pada Panel Surya.

**RJ** — Rumusan masalah resmi belum teridentifikasi. Pertanyaan belajar F10 bagian 2 menghubungkan cahaya, struktur sel dan suhu dengan V, I dan daya DC tersedia. **TJ** — Tujuan operasional F03/F05 adalah menjelaskan mekanisme PV dan menafsirkan keluaran DC. Lingkup berakhir sebelum neraca inverter. Kode J/RJ/TJ berlaku untuk setiap baris, tanpa menganggapnya kutipan proposal.

| Judul / masalah / tujuan | Kebutuhan dan fitur | Script, scene dan bukti | Verifikasi yang direncanakan | Status implementasi |
|---|---|---|---|---|
| J/RJ/TJ | J01 ubah G dan suhu | S, SolarIrradianceController, PanelTemperatureController, F05 manual/otomatis | C04–05 enam kombinasi G/T | PASS statis |
| J/RJ/TJ | J02 lapisan, foton, pasangan elektron–hole, arus | S, EquipmentInfoPopup:34–37, PhotovoltaicLab, F05 | C01–04 pisah/satukan, telusuri arah dan label konseptual | PASS statis, ahli NOT TESTED |
| J/RJ/TJ | J03 V, I, P DC | S, SolarPanelSimulation:24–26, SolarMonitoringUI | C05 cek V × I dan kondisi gelap | PASS statis |
| J/RJ/TJ | J04 sel, modul dan string | S:57764–68 dan 61276–80, dua konfigurasi SolarPanelSimulation | C03/C05 bandingkan tegangan, arus dan daya pada G/T sama | PASS statis |
| J/RJ/TJ | J05 grafik eksperimen | S, SolarHistoryGraph dan SolarMonitoringUI. F10 belum menemukan riwayat lengkap semua besaran DC | C05 cek rekonstruksi tiap percobaan | PARTIAL |
| J/RJ/TJ | J06 praktikum | S, CampusLearningJourney dan PhotovoltaicLab. F03 butuh dua prediksi, alasan dan umpan balik. F10 mencatat kesenjangan | E01–03 cocokkan dua jawaban per ID | PARTIAL |
| J/RJ/TJ | J07 kurva I–V/P–V opsional | S, SolarPanelSimulation:25–26 mengunci Vmp, F10 tidak menyediakan kurva | Tunda sampai ada data dan kebutuhan disetujui | NOT APPLICABLE |

## 4. Matriks Nyimas Adinda Paradiza

**Judul D** — Pengembangan Visualisasi Konversi Energi pada Pembangkit Listrik Tenaga Surya Berbasis Virtual Reality.

**RD** — Rumusan masalah resmi belum teridentifikasi. Pertanyaan belajar F10 bagian 2 membedakan daya tersedia, diserap, dikonversi, hilang dan digunakan. **TD** — Tujuan operasional F03/F06 adalah menelusuri neraca dan arah daya ketika mode, beban dan jaringan berubah. Gunakan keluaran DC Jaki. Jangan menilai ulang mekanisme sel untuk skor Dinda.

| Judul / masalah / tujuan | Kebutuhan dan fitur | Script, scene dan bukti | Verifikasi yang direncanakan | Status implementasi |
|---|---|---|---|---|
| D/RD/TD | D01 DC ke AC | S, OnGridUI:17–23, EnergyConversionLab dan InverterWaveformGraphic, blok bus/PWM/filter | D01–02 telusuri rute dan gelombang | PASS statis |
| D/RD/TD | D02 efisiensi dan pembatasan | S, INV, EnergyConversionLab, OnGridSimulation:40 | D03–04 neraca penuh dan beban ringan | PASS statis |
| D/RD/TD | D03 off-grid | S, INV:44–55, NET dan ElectricalLoadVisual di SL/Protection | B03–04, D03–04 interlock dan tiga cabang | PASS statis |
| D/RD/TD | D04 on-grid | S, OnGridSimulation:19,31–46 dan OnGridUI | D06–09 tunggu sinkronisasi, ekspor/impor dan PLN padam | PASS statis |
| D/RD/TD | D05 distribusi dan energi | S, NET, EnergyFlowAnimation, OnGridSimulation:45, F04 | D04/D07 cek arah, waktu, selisih meter dan reset | PASS statis |
| D/RD/TD | D06 praktikum | S, CampusLearningJourney dan EnergyConversionLab. Prediksi, alasan dan umpan balik belum lengkap sesuai F10 | E01–03 rekonstruksi hasil dua mode per ID | PARTIAL |
| D/RD/TD | D07 proteksi | S, NET dan SL/Protection/ElectricalNetworkUI, F06 | D05 gangguan virtual dan pemulihan | PASS statis |
| D/RD/TD | D08 penyimpanan dinamis opsional | S, INV:44–55 dan HT terpisah. SOC trainer tidak menyuplai sistem utama | Jangan menguji durasi baterai sebagai hasil sistem utama | NOT APPLICABLE |

## 5. Materi PLTS dan konsistensi angka

**PARTIAL.** Pemeriksaan internal atas hubungan kode, dokumentasi dan aritmetika. Tidak ada validasi resmi ahli atau kalibrasi terhadap instalasi ITPLN. Angka berikut adalah hasil hitung acuan independen, bukan pembacaan APK.

| Pokok | Pemeriksaan, bukti dan risiko interpretasi |
|---|---|
| Prinsip kerja dan komponen | F05, PhotovoltaicLab, CampusEquipment dan EquipmentInfoPopup membedakan panel, kabinet, trainer dan peralatan. Pada F13 B01 dan C02 cocokkan nama alat dengan objek aktual, urutan kaca, enkapsulan, sel, bagian belakang dan fungsi setiap lapisan. Desain visual bukan bukti topologi kabel lokasi. |
| Efek fotovoltaik | F05 dan PhotovoltaicLab menghubungkan penyerapan cahaya, pasangan elektron–hole, pemisahan dan arus rangkaian. Ahli perlu memeriksa arah elektron berlawanan dengan arus konvensional, label polaritas, lintasan tertutup dan keterangan skala konseptual. Jangan menafsirkan penanda sebagai laju elektron aktual. |
| Suhu, G dan DC | SolarPanelSimulation:13,19–26 dan S:57764–68,61276–80. P tersedia = Pnom × G/1000 × max(0, 1 + γ(Tsel−25)) × derating pada rentang masukan. G dalam W/m², suhu sel dalam °C, γ = −0,004/°C asumsi, derating 1. Vmp 40,8 V per modul saat P positif, I = P/V. Saat gelap keluaran dibuat nol. Model ini tidak membuktikan Vmp konstan di lapangan. Nama model pada header bukan verifikasi datasheet. |
| Acuan Jaki | Pada 1.000 W/m² dan 25 °C, 1S1P menghasilkan 545 W, 40,8 V, sekitar 13,36 A. Untuk 7S1P hasilnya 3.815 W, 285,6 V dan arus sama. Pada 50 °C hasilnya 490,5 W dan 3.433,5 W. Jangan menjumlahkan dua konfigurasi sebagai satu pembangkit. |
| Konversi dan aliran | EnergyConversionLab, InverterWaveformGraphic, EnergyFlowAnimation dan F06 membedakan DC kuning dan AC toska, bus DC, PWM dan filter. Periksa teks, arah dan status berhenti sekaligus. Gelombang adalah ilustrasi, tidak dapat dipakai mengukur THD atau transien. |
| Off-grid | INV:9,44–55,152–156 dan NET. Pada η asumsi 94% dan 600 W permintaan, input 545 W memberi 512,3 W AC, rugi 32,7 W dan defisit 87,7 W. Untuk 100 W, input 106,38 W, rugi 6,38 W dan 438,62 W tidak diserap. Potensi tak diserap berbeda dari rugi konversi. Baterai adalah syarat operasi. Jangan mengartikan SOC HT sebagai energi yang memasok cabang ini. |
| On-grid | OnGridSimulation:19,31–46 dan S:57793–94. Setelah sinkronisasi dengan jaringan sehat, 3.815 W × 96% = 3.662,4 W AC. Untuk permintaan 1.500 W ekspor 2.162,4 W. Pada 4.000 W impor 337,6 W. Ketika PLN putus saat Running, hubungan inverter putus, impor dan ekspor nol, UnservedWatts tetap memakai permintaan. Bedakan kondisi ini dari STOP. |
| Waktu dan satuan | NET:61, INV:169 dan OnGridSimulation:32–45. W × detik / 3.600.000 = kWh. Pada 100 W selama 60 detik simulasi, 1,667 Wh ≈ 0,001667 kWh. Cek selisih sebelum/sesudah, termasuk waktu tunggu sinkronisasi, suspend dan reset. Time.deltaTime tidak menjamin durasi sama dengan jam dinding. |
| Informasi dan evaluasi | F07, F10 dan CampusLearningJourney. Selesai 13 langkah tidak membuktikan pemahaman. Bedakan label alat, respons tombol, nilai model, jawaban dan penilaian ahli. |

Tidak ditemukan kontradiksi aritmetika pada contoh di atas. Konsistensi animasi, dashboard, status mati dan meter di perangkat tetap NOT TESTED.

## 6. Kesiapan VR dan Android

| Area | Status | Bukti dan pengujian yang masih diperlukan |
|---|---|---|
| Rig dan input | PARTIAL | S:147480 memuat XR Origin (XR Rig), XRInteractionManager, XRUIInputModule dan EventSystem. Packages/manifest.json dan F11 memuat XRI 3.5.1, OpenXR 1.17.1, Input System 1.20.1. Di Assets/Samples/XR Interaction Toolkit/3.5.1/Starter Assets/, XRI Default Input Actions.inputactions memiliki GripButton, Grip, TriggerButton dan Primary2DAxis untuk kedua sisi. Prefabs/XR Origin (XR Rig).prefab:17,206,674,825,1134 memuat controller, Move, Turn dan Teleportation. Uji aktivasi action map kedua tangan, pose, recenter dan fokus A02–05/A08. |
| OpenXR | PASS statis | Assets/XR/XRGeneralSettingsPerBuildTarget.asset, W\Project\Assets\XR\Settings\OpenXRPackageSettings.asset:3947 targetQuest2 aktif. W\build.log mencatat MetaQuestFeature, OculusTouchControllerProfile, SinglePassInstanced dan nol isu validasi OpenXR saat build. Profil lain ikut aktif, bukan bukti konflik. |
| Simulator | PASS statis | S:665031 EditorOnly, Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset:15–16 tidak otomatis membuat simulator. W\build.log mencatat pemeriksaan scene lolos. F13 A01 memastikan tidak ada kamera ganda. |
| Navigasi dan collision | PARTIAL | F08, VrComfort, S dan F09. Uji stik kiri, snap 30°/45°, kembali ke titik dari lokasi berbeda, tujuan terhalang, pintu menutup dan tinggi lantai A05–07. Hasil SimulatorBodyCollision desktop tidak membuktikan collision kepala Quest. |
| Layer dan UI | PARTIAL | 38 blok m_InteractionLayers langsung di S memakai bit 1 sesuai Default pada Assets/XRI/Settings/Resources/InteractionLayerSettings.asset. S:82500 dan 654958 menunjukkan dua Canvas mode 2, juga ditemukan TrackedDeviceGraphicRaycaster dan GraphicRaycaster. Mask prefab turunan dan prioritas ray/poke belum tervalidasi. Uji satu aksi per tekan, tahan trigger saat halaman berganti, keterbacaan dan popup. |
| Audio | NOT TESTED | Tidak ditemukan blok AudioSource langsung di S. Prefab dan suara runtime belum dikesampingkan. F13 A10 bersyarat, narasi wajib tidak teridentifikasi. |
| Lighting, material, shader | PARTIAL | Enam blok Light langsung di S. Assets/Settings/Project Configuration/Performance URP Config.asset memakai render scale 1, MSAA 4 dan dukungan bayangan utama. ProjectSettings/QualitySettings.asset Android indeks 1. Periksa kedua mata, teks TMP, transparansi kaca, bayangan dan material magenta di Vulkan. Dukungan bayangan bukan pengukuran biaya aktual. |
| APK | PASS statis | F12/F13, W\build.log dan ProjectSettings/ProjectSettings.asset pada salinan. ARM64, IL2CPP, Vulkan, API minimum dan target 34. F12 mencatat signature v2, libUnityOpenXR.so dan libil2cpp.so. Identitas perangkat, ABI dan API aktual NOT TESTED. |
| Performa | NOT TESTED | F09 melaporkan inventaris Editor 6.785 renderer, 492.203 segitiga per penempatan dan 3.944 BoxCollider. Bukan hitungan frame headset. CampusStaticGeometry.cs:10 berjalan setelah load. Periksa lonjakan awal, batching, Physics, alokasi dashboard, grafik dan animasi. Rekam FPS aplikasi, p95/p99 CPU/GPU, PSS, loading, frame hilang dan panas selama 20–30 menit sesuai F11 §8. Target awal 72 FPS dan anggaran 13,89 ms pada 72 Hz. |

## 7. Daftar risiko dan prioritas fase 14

P0 - Critical, P1 - High, P2 - Medium, P3 - Low. Prioritas menunjukkan dampak jika terjadi. Belum ada crash APK yang terkonfirmasi.

| ID | Prioritas dan status | Bukti dan tindakan verifikasi |
|---|---|---|
| K01 | P0 FAIL koneksi terakhir | F13 dua hasil adb kosong. Hambatan pengujian perangkat, bukan diagnosis kerusakan aplikasi. Cek kabel data, Developer Mode, otorisasi dan paket lama. |
| K02 | P1 PARTIAL | EquipmentInfoPopup:11–19 memakai close tanpa pengecekan lalu berhenti diam-diam bila model atau lab tidak ditemukan. OnGridUI:17–23 memakai navigation tanpa guard. FileID inti terisi di S. Cek cold start, resume dan menu hilang lewat logcat sebelum menyimpulkan null reference. |
| K03 | P1 NOT TESTED | S, VrComfort dan F08. Potensi konflik ray, trigger, grip dan titik kembali. Ulangi A03–08 di kedua tangan. Hentikan sesi bila pose atau perpindahan tidak nyaman. |
| K04 | P1 PARTIAL | F03 J06/D06/B05 versus F10. Bukti prediksi dan alasan belum lengkap. Uji satu formulir anonim dengan dua penilai sebelum rekrutmen. |
| K05 | P1 NOT TESTED | F09 dan F11. Waktu frame, panas dan keterbacaan belum diukur. Prioritaskan masalah yang menghambat kedua jalur belajar. |
| K06 | P2 PARTIAL | Assets/FencesPack/Materials/BrickWhite.mat:39 menunjuk 21cbc816b57948b196ced72a3c33a909 tanpa .meta terpetakan. Contoh lain pada Assets/Settings/Project Configuration/Android Preset.asset bagian xrSystemData dan Assets/TextMesh Pro/Resources/TMP Settings.asset. Periksa asal paket dan penggunaan aktual sebelum perbaikan. BrickWhite tidak dijangkau dari S pada pemindaian ini. |
| K07 | P2 PARTIAL | Dua prefab XR dan fallback TMP berubah saat F12. Lihat rincian cadangan berikut. Bandingkan tracking, retikel, glyph dan teleport dengan acuan F08. |
| K08 | P3 NOT APPLICABLE | J07, D08 dan teleport bebas tidak menjadi syarat wajib F03. Jangan menambahkannya untuk menutupi masalah uji inti. |

## 8. Keamanan, Git dan reproduksi

- **PASS integritas artefak.** W\PLTS.apk 86.284.933 byte, SHA-256 E0C458724707B233B1F42CD912C0C4A57AE43D99C5BC45B2B044F079752F3BD7 sama dengan F12. Paket id.ac.itpln.vrplts.test versi 1.0 (1). W\build.log mencatat BuildPipeline awal gagal dua error. W\gradle2.log mencatat BUILD SUCCESSFUL 7 menit 22 detik setelah perbaikan trust store sesi Java. Jangan menganggap build Unity awal sukses atau masalah reproducibility sudah selesai.
- **PASS arsip dan hasil ekstraksi.** C:\Users\Acer\PLTS_Backups\Phase12_20261221_143648_v2\VR_PLTS_ITPLN_prebuild.zip SHA-256 F29A3E1386CA67AEABC2F10A247D7E2FE28F0C0AF57CB4D175E72A98F5A56648 cocok F12. Seluruh 3.670 entri MANIFEST.sha256 cocok dengan RestoreTest, termasuk .git. VERIFIED.txt mencatat git fsck fase 12. EditorRecovery\SampleScene_Unsaved.unity terpisah juga cocok dengan scene.sha256. Tidak diekstrak ulang atau diuji buka. Keadaan memori Editor sekarang tidak diketahui.
- **PARTIAL Git.** main, HEAD 7439010a83b7e43db8c9a4685b658b7fb94d85df. Sebelum laporan ini 21 tracked berubah tanpa staging dan 23 untracked. Dibanding git-before.txt hanya F12 dan F13 baru dalam status Git. F13A menambah satu lagi. Lima script baru beserta .meta dan laporan belum terlindungi oleh HEAD. Tidak ada pemeriksaan remote atau sinkronisasi. Di antara path manifest di luar .git hanya UserSettings/EditorUserSettings.asset berbeda pada sumber. Perubahan preferensi ini tidak membuktikan perubahan scene.
- **PARTIAL reproduksi.** Dibanding manifest v2, enam path terdaftar berbeda di W\Project. Di Assets/Settings/Project Configuration terdapat Performance URP Config.asset, Quality URP Config.asset dan UniversalRenderPipelineGlobalSettings.asset. Tiga lainnya adalah Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset, Assets/XR/Settings/OpenXRPackageSettings.asset dan ProjectSettings/ProjectSettings.asset. Contoh beda berupa prefilter URP, fileID OpenXR dan ID Android asli com.DefaultCompany.VRTemplate menjadi id.ac.itpln.vrplts.test. Tidak semua perubahan serialisasi berarti perubahan perilaku. S dan script asli yang tercantum cocok. Helper Phase12Build.cs hanya pada salinan. Perbandingan manifest tidak mencakup file baru di luar daftar.
- **P1 risiko kehilangan.** F12 mencatat perubahan XR Origin (XR Rig).prefab, Teleport Interactor.prefab dan fallback TMP saat backup pertama. Versi v2 memuat keadaan berikutnya. Drive C yang sama menyimpan proyek, arsip dan APK. Sebelum sinkronisasi, usulkan salinan di media berbeda termasuk EditorRecovery, laporan F12–13A, helper, log, APK dan hash. Jangan menimpa SampleScene saat simulasi pemulihan. Tidak dilakukan penyalinan atau operasi Git yang mengubah proyek pada fase ini.

## 9. Kesiapan penelitian dan urutan keputusan

| Persyaratan | Status | Bukti dan syarat lanjut |
|---|---|---|
| Proposal kedua mahasiswa | PARTIAL | F03 dan F10 menyediakan judul serta tujuan belajar. Cocokkan RJ/RD, batasan, metode, variabel, populasi dan kriteria ilmiah dengan proposal yang disetujui. Jangan menetapkan desain atau ambang nilai dari audit teknis. |
| Ahli materi | NOT TESTED | Gunakan daftar F10 serta bagian 5 untuk meninjau konsep, angka, label, representasi dan batas alat. Simpan versi APK, catatan, keputusan dan hasil revisi. |
| Ahli media | NOT TESTED | F08/F10/F13. Tinjau navigasi, persepsi kedalaman, keterbacaan dan kenyamanan pada headset. Belum ada bukti persetujuan ahli. |
| Instrumen Jaki | PARTIAL | F03 J06, F10. Siapkan lembar prediksi G dan suhu terpisah, uraian mekanisme, V/I/P awal dan akhir serta alasan. Minta persetujuan rubrik. |
| Instrumen Dinda | PARTIAL | F03 D06, F10. Pada G/T tetap, catat prediksi beban, neraca, arah jaringan dan alasan. Simpan skor terpisah dari Jaki. |
| Panduan dan skenario | PARTIAL | F07–08 dan F11–13 memuat kontrol serta uji A–E. Uji panduan tanpa bantuan Editor, termasuk berhenti aman dan kembali ke menu. |
| Data dan dokumentasi | PARTIAL | F03 B05 dan F11 §9. Sepakati persetujuan peserta, ID anonim, versi/hash, kondisi awal, durasi, bukti per ID, akses dan penyimpanan sesuai prosedur institusi. Uji apakah dua penilai dapat merekonstruksi jawaban. |
| Kriteria teknis | NOT TESTED | F11 §8, F13. Jalur A–E harus dapat dituntaskan tanpa crash, kehilangan input menetap atau ketidaknyamanan yang mengharuskan berhenti. Ukur target 72 FPS dengan alat fisik. Ambang akademik memerlukan persetujuan terpisah. |

### Urutan berikutnya

1. Lanjutkan F13 A saat Quest tersedia. Konfirmasi serial terotorisasi, model, API, ABI, paket lama dan hash. Minta izin instalasi dan izin peluncuran secara terpisah.
2. Uji A dan B dahulu, lalu C Jaki, D Dinda dan E alur penuh. Pisahkan log ADB, pengamatan pemakai dan pengukuran profiler. Catat waktu, langkah, ekspektasi, hasil aktual, bukti dan prioritas.
3. Selagi menunggu perangkat, cocokkan matriks dengan proposal dan uji kering formulir terpisah memakai contoh hitung tanpa memasukkannya sebagai data responden.
4. Bawa kegagalan terkonfirmasi ke fase 14, uji ulang pada versi yang dicatat, kemudian lengkapi validasi materi, media dan instrumen sebelum keputusan pengambilan data.

**Batas pekerjaan.** Hanya laporan ini ditulis. Tidak ada peluncuran Unity, pengujian fisik baru, perubahan kode, aset, konfigurasi, scene atau APK, build, instalasi, commit maupun push.
