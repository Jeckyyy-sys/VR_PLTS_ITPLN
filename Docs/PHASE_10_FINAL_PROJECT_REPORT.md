# Fase 10 · Laporan akhir proyek VR_PLTS_ITPLN

**Keputusan: siap untuk demonstrasi internal di Unity Editor dan penelaahan awal materi. Belum siap untuk pengambilan data penelitian formal dengan Meta Quest 2.** Dua modul tersedia dalam satu aplikasi. Kelulusan pada perangkat, distribusi dan instrumen penelitian belum dibuktikan. Tidak ada klaim validasi ahli, efektivitas media, jumlah responden atau nilai kuesioner.

| Keputusan | Status dan dasar |
|---|---|
| Satu aplikasi untuk dua skripsi | Terpenuhi di Editor. Satu entry kampus, satu XR Origin, satu perjalanan belajar 13 tahap, dua batas kontribusi. |
| Fungsional inti | Lulus pada skenario Editor yang diuji. Uji event tidak membuktikan seluruh interaksi fisik. |
| Pengujian penelitian | Perlu pekerjaan tambahan. Validasi materi, media, instrumen, pemisahan bukti belajar dan uji coba perangkat mendahului pengambilan data formal. |
| Build akhir | Ditunda atas keputusan pengguna. Belum ada pilihan standalone atau PCVR. Tidak ada APK atau EXE baru, publikasi, commit atau push. |
| Kelulusan teknis perangkat | Belum terpenuhi. Headset tidak terdeteksi, runtime OpenXR Windows tidak tersedia dan target 72 FPS stabil belum terbukti. |
| Sidang | Dapat dipakai untuk latihan demonstrasi Editor dengan pengungkapan batas. Belum dinyatakan siap demonstrasi headset tanpa cadangan. |

## 1. Identitas, sumber bukti dan cara membaca laporan

Snapshot lokal pada branch `main`, HEAD `7439010`. Ada perubahan lokal dan berkas untracked dari fase sebelumnya, termasuk komponen utama aplikasi. HEAD saja tidak dapat mereproduksi hasil. Fase ini memperbarui [README](../README.md), laporan ini dan koreksi kecil pada `Assets/PLTS/SolarLearning/VrComfort.cs`. Tidak ada penyimpanan perubahan scene. Editor sebelumnya membuka SampleScene dengan perubahan belum disimpan. Pengujian memakai override sementara playModeStartScene untuk kampus dan mengembalikannya ke null.

| Bukti | Penggunaan |
|---|---|
| [Audit awal](FULL_PROJECT_AUDIT.md) | Inventaris, asal aset, kesenjangan build awal dan riwayat kontribusi. Tidak ada laporan PHASE_01 terpisah dalam Docs. |
| [02 · Stabilitas](PHASE_02_VR_STABILITY.md) | Entry, loader, simulator dan cakupan pengujian XR. Temuan SampleScene sebagai entry pada audit awal telah dikoreksi. |
| [03 · Kebutuhan](PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md) | Persyaratan J, D dan B serta pemisahan penilaian. |
| [04 · Validasi model](PHASE_04_SIMULATION_VALIDATION.md) | 73 pemeriksaan terdahulu tercatat lulus. Fase 10 mengulang skenario inti, tidak menghitung 73 kasus itu sebagai pengujian baru. |
| [05 · Jaki](PHASE_05_JAKI_PHOTOVOLTAIC.md) dan [06 · Dinda](PHASE_06_DINDA_ENERGY_CONVERSION.md) | Komponen runtime dan uji terpisah modul. |
| [07 · Integrasi](PHASE_07_APPLICATION_INTEGRATION.md) dan [08 · UI/UX](PHASE_08_VR_UI_UX.md) | Urutan dan bukti uji menu, ray sintetis, perpindahan mode dan reset. |
| [09 · Optimasi](PHASE_09_META_QUEST_2_OPTIMIZATION.md) | Profiling, variasi FPS, daftar perbaikan dan risiko. |
| Fase 10 | Play Mode 6000.3.27f2 pada Windows DX11. Probe sementara di luar Assets. Penanda log Editor [PLTS], [PLTS10], [QA10], [BB10] dan [NAV10]. Log lokal dapat berotasi. Hasil penting disalin di bawah. |

## 2. Kesesuaian judul dan arsitektur

**Jaki — Pengembangan Media Pembelajaran Virtual Reality untuk Visualisasi Proses Pembangkitan Energi Listrik pada Panel Surya.** Pertanyaan belajar: bagaimana cahaya, struktur sel dan suhu berkaitan dengan V, I dan P DC yang tersedia? Bukti individu berupa urutan mekanisme sel, prediksi dan perbandingan G/T, penjelasan hubungan sel–modul–string dan konsistensi V × I. Hasil perhitungan AC tidak menjadi skor pembangkitan.

**Nyimas Adinda Paradiza — Pengembangan Visualisasi Konversi Energi pada Pembangkit Listrik Tenaga Surya Berbasis Virtual Reality.** Pertanyaan belajar: dari potensi PV, berapa daya diserap, dikonversi, hilang dan digunakan? Bukti individu berupa penalaran neraca, perilaku inverter, efek beban, arah daya dan respons gangguan. Penghitungan karakteristik sel tidak diulang sebagai kontribusi Dinda.

**Bersama** meliputi kampus, XR, kendali kondisi, akses alat, navigasi, alur praktikum, pencatatan sesi, integrasi dan uji aplikasi. Pembagian ini menyatakan tanggung jawab akademik. Aset template, paket Unity, model pihak ketiga dan pekerjaan bersama tidak dapat diklaim sebagai karya individual berdasarkan nama folder. Kedua judul didukung secara fungsional. Kesesuaian ilmiah dan efektivitas media belum disahkan.

```text
ITPLNCampusPLTS → XR Origin / XRI / EventSystem → menu, alat, praktikum
                           ↓
     SolarSimulationSystem → iradiansi dan suhu sel bersama
                           ↓
     SolarPanelSimulation (instans 1S1P dan 7S1P, satu rumus)
        ├─ PhotovoltaicLab → penjelasan sel dan potensi DC
        ├─ 1S1P → InverterSimulation → ElectricalNetworkSimulation → cabang
        └─ 7S1P → OnGridSimulation → bus AC ↔ jaringan dan beban gedung
                    ↓
     EnergyConversionLab / grafik / indikator / meter / umpan balik
HybridTrainerSimulation → latihan terpisah di dalam aplikasi yang sama
```

| Kelompok | File relatif terhadap Assets/PLTS dan tanggung jawab |
|---|---|
| Pemandu | `SolarLearning/CampusLearningJourney.cs` menguji prasyarat, melanjutkan tahapan dan mencatat ID sesi. `VrComfort.cs` di folder yang sama menangani Y, snap dan titik kembali. |
| Pengenalan | `SolarLearning/EquipmentInfoPopup.cs`, `EquipmentInfoTarget.cs` dan `CampusEquipment.cs` menghubungkan objek dan Canvas world-space. |
| Sumber | `SolarLearning/SolarSimulationSystem.cs`, `SolarIrradianceController.cs`, `PanelTemperatureController.cs`, `SolarPanelSimulation.cs`, `PhotovoltaicLab.cs`. |
| Konversi | `OffGridCabinet/InverterSimulation.cs`, `SolarLearning/OnGridSimulation.cs`, `SolarLearning/Protection/ElectricalNetworkSimulation.cs`. Meter diintegrasikan oleh model, tidak dihitung ulang oleh UI. |
| Representasi | `SolarLearning/EnergyConversionLab.cs`, `OnGridUI.cs`, `EnergyFlowAnimation.cs`, `InverterWaveformGraphic.cs`, `SolarMonitoringUI.cs`, `Protection/ElectricalLoadVisual.cs`, `Protection/ElectricalNetworkUI.cs` di bawah SolarLearning. |
| Peralatan | `BatteryInteraction/BatteryCabinetInteraction.cs`, `HybridTrainer/HybridTrainerSimulation.cs`, `SlidingEntrance/LaboratorySlidingDoor.cs`, `FuelSavePhotoReference/FuelSaveCabinetDoor.cs`, `FuelSavePhotoReference/ArchitecturalSwingDoor.cs`, `OffGridCabinet/CabinetDoor.cs`. |
| Rendering | `SolarLearning/CampusStaticGeometry.cs` membatasi batching pada geometri arsitektur. Tidak ada logika pembangkitan pada kelas ini. |

**Kontrak besaran.** G dalam W/m², suhu sel dalam °C. Model titik daya maksimum menggunakan 545 Wp per modul, Vmp 40,8 V saat berdaya dan koefisien daya −0,004/°C. Ppv = 545 × Ns × Np × G/1000 × max(0, 1 − 0,004 × (Tsel − 25)) pada derating 1 dan rentang latihan. P = V × I. Pada Pin positif, η hasil = Pac/Pin. Ppv = Pac + (Pin − Pac) + (Ppv − Pin). Dua suku terakhir adalah rugi konversi dan potensi tidak diserap. Pac + impor = beban terlayani + ekspor. Energi kWh = jumlah W × detik simulasi / 3.600.000. Jangan menjumlahkan keluaran dua mode yang berjalan bergantian. Tegangan, efisiensi, waktu sinkron dan rating adalah asumsi model.

## 3. Audit terhadap persyaratan fase 03

| ID | Status | Bukti atau kekurangan |
|---|---|---|
| J01, J03, J04 | Tersedia | Manual dan otomatis, G/T, 1S1P dan 7S1P. Enam kombinasi diuji fase 05, sampel ulang di bagian 4. |
| J02 | Implementasi tersedia, validasi ilmiah tertunda | Lapisan, sel 3D, pasangan muatan, rangkaian, dua arah penanda. Penilai materi perlu meninjau. |
| J05, J06 | Sebagian | Nilai instan dan praktikum tersedia. Belum ada riwayat DC lengkap dan penyimpanan dua prediksi, alasan serta umpan balik individual dalam aplikasi. |
| J07 | Opsional, belum tersedia | Tidak membuat kurva I–V berdasarkan Vmp konstan. |
| D01–D05 | Tersedia di Editor | DC, jembatan PWM, AC, neraca, efisiensi, distribusi, gangguan, daya jaringan dan meter. |
| D06 | Sebagian | Percobaan beban dan mode berfungsi. Prediksi dan alasan peserta masih perlu dicatat terpisah. |
| D07, D08 | Proteksi tersedia, baterai dinamis opsional belum tersedia | Baterai utama adalah interlock. SOC trainer tidak terhubung ke neraca utama. |
| B01–B02 | Sebagian | Satu entry, satu rig dan UI terintegrasi. Jalur berjalan menyeluruh, input fisik dan player belum lulus. |
| B03–B04 | Bukti fungsional Editor | Uji mode berulang fase 07, popup, pintu, trainer, proteksi dan reset fase 10. |
| B05 | Sebagian | ID dan jejak langkah ada. Dua skor, alasan dan jawaban tidak otomatis tersimpan. Gunakan formulir terpisah setelah disetujui pembimbing. |
| B06 | Belum lulus | Target performa, build perangkat dan pengujian kelas nyata tertunda. |
| B07 | Sebagian, opsional | Titik kembali terbatas, tidak ada teleport bebas ke seluruh permukaan. |

## 4. Matriks black box dan regresi

**Metode.** Fase 10 menggunakan Game View dan Play Mode pada scene kampus. Probe sementara memanggil aksi publik, event XR atau onClick, menunggu frame, lalu membaca judul, teks, transform dan status. Baris bertanda integrasi memakai akses model atau handler langsung untuk memeriksa keluaran tambahan. Ini tidak setara dengan black box manual memakai controller. Tidak semua kombinasi, jalur ruang atau fitur lama tercakup. Hasil historis ditandai terpisah. Toleransi keluaran daya 0,1 W, arus tampilan 0,01 A, tegangan tampilan 0,1 V. Status diskret harus sesuai.

| ID | Masukan / tindakan | Harapan | Observasi | Putusan |
|---|---|---|---|---|
| T01 | Muat kampus dan periksa komponen runtime | Satu rig dan nol script hilang | 7954 Transform termasuk objek nonaktif/runtime, satu XROrigin, 0 missing script | Lulus integrasi. Tidak membuktikan semua referensi serialized |
| T02 | Kirim selectEntered pada seluruh kelompok Info | Judul cocok, isi tidak kosong, dapat ditutup | 66/66 aktif, nol kegagalan pemeriksaan judul/isi | Lulus event |
| T03 | Pilih target panel | Popup panel dan Jelajahi sel tersedia | 10/10 sesuai | Lulus event |
| T04 | Toggle pintu, tunggu 2,5 detik, toggle kembali | Bergerak lalu kembali | 10/10 berpindah lebih dari 5 cm atau 3°, nol tetap bergeser di luar ambang. Tiga geser, dua ayun, empat FSC dan satu kabinet | Lulus handler. Benturan tangan belum diuji |
| T05 | Pilih Kontrol VR, Navigasi, putar 45° dan 30° | Umpan balik pilihan sesuai | Kedua pesan muncul. Sudut fisik belum diukur | Lulus UI |
| T06 | Simpan posisi awal, pindahkan kamera rig secara terprogram pada lantai kosong, kembali | Selisih mendatar ≤ 0,05 m dan popup hilang | Awalnya menu terbuka lagi. Setelah perbaikan, galat mendatar < 0,001 m dan popup tertutup | Lulus uji ulang Editor |
| T07 | Pisah lapisan, Foton, Muatan, Arus | Tahap bisa dilanjutkan berurutan | Log sesi e5edf8754e langkah 1–5 | Lulus alur. Ketepatan ilustrasi belum divalidasi ahli |
| T08 | Buka rangkaian, tutup, berhenti, ulangi dan mulai | Status rangkaian dan jeda berubah | Berjalan / Terputus lalu Dijeda / Tersambung. Kontrol berikut dapat digunakan | Lulus status |
| T09 | G = 0, 25 °C | Tidak ada daya/arus | Kedua string 0 V, 0 A, 0 W menurut model | Lulus |
| T10 | G = 500, 25 lalu 50 °C | 272,50 lalu 245,25 W untuk satu modul | Log 272,5 dan 245,25 W. Dashboard pada 50 °C menunjukkan 245,3 W dan 1716,8 W, arus keduanya 6,01 A | Lulus |
| T11 | Otomatis lalu reset PV | Mode berubah dan nilai acuan kembali | Otomatis true, reset manual 1000 W/m², 25 °C. 40,8 V / 545 W dan 285,6 V / 3815 W, keduanya 13,36 A | Lulus |
| T12 | Masuk konversi, off-grid 600 W lalu sisakan 100 W | 512,3 W lalu 100 W | Keduanya cocok. Pada 100 W terbaca 106,4 W DC, 6,4 W rugi, 438,6 W tak terserap, η 94%, defisit nol | Lulus |
| T13 | Beban 100 W dan G nol | Daya nol, rasio tidak berlaku, defisit 100 W | Dashboard 0 W, tanda — dan kurang 100 W | Lulus |
| T14 | Lepas dan pasang baterai lewat Removed/Install | Interlock memutus suplai dan mengizinkan pemulihan | 512,3 → 0 → 512,3 W | Lulus integrasi. Grab fisik belum diuji |
| T15 | Aktifkan gangguan DC, coba reset sebelum menghapus | Trip tetap terkunci | DC trip true, AC 0 W, reset ditolak | Lulus |
| T16 | Surja, isolasi, servis, lalu gangguan AC | SPD perlu servis, pulih, AC trip | SPD false → true. AC trip true dan keluaran 0 W | Lulus |
| T17 | Matikan tiga cabang | Keluaran mengikuti beban | 0 W | Lulus |
| T18 | On-grid sehat, 1500 W sebelum dan sesudah sinkron | Impor saat menunggu, lalu ekspor | Pada sekitar 0,5 s impor 1500 W. Sesudah sinkronisasi 3662,4 W AC, ekspor 2162,4 W | Lulus |
| T19 | Naikkan beban 5 × 500 W | Impor 337,6 W tanpa ekspor | Impor 337,6001 W, ekspor 0 W | Lulus |
| T20 | Buka isolator DC, pulihkan, buka breaker AC | Status dashboard sesuai | ISOLATOR DC TERBUKA dan BREAKER AC TERBUKA | Lulus |
| T21 | Putus PLN pada 1500 dan 4000 W | Anti-islanding dan defisit sesuai kebutuhan | Pesan padam pada 1500 W. Pada 4000 W, AC, ekspor dan impor nol, kurang 4000 W | Lulus |
| T22 | Stop dan reset meter grid | Operasi mati dan meter impor nol | Running false, impor 0 kWh | Lulus |
| T23 | Aktifkan 10 kontrol trainer melalui event | Lampu, beban dummy, sumber, langkah waktu, stop dan reset merespons | Angin 38,88 W, PV 160 W, lampu aktif 40 W, dummy 40 W, input 0,8 dan 1, SOC 68,37859% setelah langkah waktu, stop 0 W, reset 65% | Lulus event, bukan kalibrasi SOC |
| T24 | Praktikum lengkap, keluar dan lanjut sebelum on-grid | Ringkasan 13/13, reset sesi membersihkan meter | Sesi e5edf8754e selesai, impor dan keluaran off-grid 0 kWh setelah reset, dua mode berhenti. 707 observasi tanpa ketidaksesuaian status jalur grid | Lulus integrasi |
| T25 | Cek menu, tombol navigasi dan konfirmasi dengan ray sintetis | Hit pertama adalah tombol atau anak yang benar | 12/12 dari kamera simulator | Lulus sampel, bukan controller fisik |
| T26 | Uji kombinasi lanjutan | Energi 100 W × 60 s, tiga siklus ganti mode, sampel ray panel dan inverter | 1,66667 Wh fase 06, 3/3 siklus fase 07, 16/16 ray fase 08 | Bukti historis, tidak semuanya diulang |
| T27 | Uji dua Touch, berjalan dari luar ke interior, hasil stereo, performa dan cold start | Berfungsi pada perangkat yang disepakati | Headset tidak tersedia. Tidak ada player yang diuji | Belum diuji |

### Kesenjangan black box yang tidak boleh dihitung lulus

- Pilih dan manipulasi semua alat dengan kedua tangan, tahan trigger sewaktu UI berganti, uji tekan lama inverter lama, pasang ulang baterai melalui grab, ray dekat dan jauh serta input ganda. Uji mekanisme kembali ke mode lama secara manual.
- Jelajahi pintu, jalur paving, tangga, pagar, kabinet, meja, seluruh ruang dan batas area. Periksa tidak tembus, tidak tersangkut, navigasi saat titik tujuan terhalang, tinggi lantai dan keterbacaan label dari tiap lokasi. Uji perpindahan pendek tidak menggantikan uji rute.
- Uji suspend/resume, recenter, pergantian pengguna, sesi panjang, pemulihan setelah headset dilepas serta keluar player. Uji setiap perangkat pada artefak final yang sama. Ketiadaan missing script tidak membuktikan semua prefab dan reference bebas kesalahan.

## 5. Temuan, risiko dan tindakan

- **NAV-01, diperbaiki.** Awalnya kamera bergeser 0,65 m lalu kembali dengan galat mendatar sekitar 0,000001 m, tetapi popup masih aktif. `VrComfort.ReturnToSpot()` memanggil Hide dari halaman bantuan sehingga menu dibuka lagi. Setelah permintaan teleport diterima, alur kini memakai `CampusLearningJourney.LeaveNavigation()`. Tombol Kembali biasa tetap menuju menu. Uji ulang dengan perpindahan awal yang sama menghasilkan galat sekitar 0,000001 m dan popup=False. Sesi 97c45a8575 mengulang 12 sasaran ray serta 13 langkah sampai reset. Semua hit sesuai dan tidak ada mismatch jalur grid dalam 831 observasi. P95 66,82 ms dan maksimum 13822,51 ms selama pengamatan Editor termasuk probe. Data ini bukan tolok ukur headset.
- **XR-01, penghambat pengujian perangkat.** XRSettings.isDeviceActive false. ADB tidak menampilkan perangkat. Editor.log memuat XR_ERROR_RUNTIME_UNAVAILABLE. Tidak menyimpulkan kerusakan loader Android berdasarkan runtime Windows.
- **PERF-01, terbuka.** Fase 09 mencatat penurunan 455 draw call per kondisi, tetapi FPS Editor setelah perubahan bervariasi dan lebih rendah daripada baseline. Pada sesi awal fase 10 tercatat rerata 49,63 ms, p95 61,97 ms dan maksimum 11739,42 ms saat probe Editor berjalan. Nilai ekstrem belum teratribusi dan tidak mewakili headset. Profil ulang tanpa probe berat. Periksa CPU, GPU, memori, GC, termal dan dropped frames.
- **DATA-01, terbuka.** Log langkah bukan rekaman jawaban atau skor. Sesi hilang setelah keluar. Gunakan kode anonim dan dua lembar hasil di bagian 9, atau kembangkan penyimpanan yang disetujui. Jangan menjadikan 13/13 sebagai bukti kompetensi.
- **REL-01, terbuka.** Identitas produk masih template. Versi HEAD berbeda dari direktori kerja. Periksa dependensi, lisensi distribusi aset dan keberadaan pasangan .meta di salinan bersih sebelum merilis.

## 6. Build, instalasi dan penggunaan

**Status: pemeriksaan konfigurasi saja.** Pengguna memilih “Belum diputuskan, lanjutkan tanpa build”. Tidak ada pergantian target, signing, instalasi atau distribusi. Langkah player berikut adalah prosedur untuk tahap mendatang.

| Pemeriksaan | Bukti aktual |
|---|---|
| Versi dan paket | `ProjectSettings/ProjectVersion.txt` menetapkan Unity 6000.3.27f2. `Packages/manifest.json` memuat XRI 3.5.1, OpenXR 1.17.1, XR Management 4.6.1, Meta OpenXR 2.5.1 dan Input System 1.20.1. |
| Entry dan profil | `ProjectSettings/EditorBuildSettings.asset` mengaktifkan hanya `Assets/Scenes/ITPLNCampusPLTS.unity`. SampleScene nonaktif di build, tetap ada di proyek. BuildProfile.GetActiveBuildProfile kosong, target Editor StandaloneWindows64. |
| Loader | Android dan Standalone pada `Assets/XR/XRGeneralSettingsPerBuildTarget.asset` merujuk GUID OpenXRLoader di `Assets/XR/Loaders/OpenXRLoader.asset.meta`. Oculus Touch aktif pada keduanya. Meta Quest Support dan target Quest 2 aktif pada Android di `Assets/XR/Settings/OpenXRPackageSettings.asset`. |
| Android | `ProjectSettings/ProjectSettings.asset` memuat IL2CPP, ARM64, minimum/target API 34, Input System baru. Modul Android memiliki SDK termasuk android-34, NDK dan OpenJDK. Ketersediaan berkas tidak membuktikan Gradle berhasil. |
| Identitas | DefaultCompany, VR_PLTS_PROJECT, versi 1.0 dan Android com.DefaultCompany.VRTemplate. Sepakati identitas final, kode versi dan signing yang diizinkan sebelum memasang pada perangkat berisi aplikasi lain. |

**Editor, dapat digunakan sekarang.** Tambahkan folder proyek lengkap melalui Unity Hub. Gunakan versi di atas. Tunggu pemulihan paket dan pastikan tidak ada error kompilasi. Buka scene kampus secara eksplisit lalu Play. Jika demo template muncul, hentikan Play dan cek scene aktif serta override Play Mode. Gunakan XR Interaction Simulator untuk pengujian desktop. Baca [README](../README.md) untuk jalur belajar ringkas.

**Jika standalone dipilih.** Buat profil Android lokal, periksa daftar scene dan XR Project Validation. Pastikan IL2CPP, ARM64, OpenXR, Quest 2 dan profil input sesuai. Verifikasi ulang dukungan firmware, versi SDK dan identitas paket. Pastikan simulator desktop tidak ikut aktif. Setelah ada APK yang disetujui untuk uji, hubungkan Quest yang diizinkan untuk pengembangan, setujui debugging dan verifikasi serial dengan `adb devices`. Pada perangkat uji yang tepat, gunakan `adb -s SERIAL install "lokasi-apk"` untuk pemasangan baru. Jangan menimpa paket yang identitasnya belum diverifikasi. Jalankan aplikasi dari pustaka perangkat, periksa cold start dan log. Lepas kabel untuk uji standalone.

**Jika PCVR dipilih.** Gunakan profil Windows x64, runtime OpenXR PC aktif dan Quest Link atau Air Link tersambung. Verifikasi headset serta kedua controller sebelum menjalankan player. Salin seluruh folder keluaran Windows termasuk data dan dependensi dengan struktur tetap. Jalankan EXE di PC. Catat biaya render aplikasi, compositor dan koneksi secara terpisah. Pengujian Game View tidak menggantikan ini.

**Gerbang penerimaan yang diusulkan.** Catat platform, versi firmware, runtime, ID artefak, tanggal dan penguji. Gunakan build yang sama selama satu gelombang pengambilan data. Uji start bersih, kedua tangan, keterbacaan, navigasi, reset, resume dan keluar. Lakukan sedikitnya tiga pengulangan rute yang sama serta satu sesi 20–30 menit. Evaluasi target 72 Hz, p95 waktu frame ≤13,89 ms, p99, frame terlambat, reproyeksi dan suhu. Tinjau lonjakan dan semua kegagalan, jangan hanya melihat rerata. Persyaratan ini masih perlu disepakati pembimbing/tim.

## 7. Checklist validasi ahli materi — belum diisi

Isi kode penilai ___, keahlian ___, tanggal ___, versi ___, perangkat ___, bukti yang ditelaah ___. Untuk tiap butir beri keputusan **sesuai / revisi / belum dapat dinilai** dan cantumkan koreksi atau rujukan. Tanda kotak berarti butir yang perlu diperiksa, bukan hasil validasi.

- [ ] M01 · Jaki — Urutan kaca, enkapsulan, sel, kontak dan lapisan belakang dapat diidentifikasi. Bedakan diagram umum dari spesifikasi modul kampus.
- [ ] M02 · Jaki — Foton, pasangan elektron–hole, medan sambungan dan arah pemisahan ditampilkan akurat untuk model konseptual.
- [ ] M03 · Jaki — Bedakan arah elektron dan arus konvensional serta arti rangkaian terbuka dan tertutup.
- [ ] M04 · Jaki — Periksa matriks 0/500/1000 W/m² × 25/50 °C, P = VI, batas Vmp tetap dan pengaruh hubungan seri.
- [ ] M05 · Dinda — Periksa DC, sakelar PWM, filter, sinus, frekuensi dan label ilustrasi satu fase pada sistem tiga fase.
- [ ] M06 · Dinda — Hitung ulang Pin, Pac, η, rugi dan potensi tidak termanfaatkan untuk 100 W dan 600 W. Pastikan rasio nol masukan tidak dinilai sebagai 0% operasi.
- [ ] M07 · Dinda — Periksa proporsi beban, defisit, interlock baterai, sinkronisasi, impor, ekspor dan anti-islanding.
- [ ] M08 · Dinda — Cocokkan W, Wh dan kWh dengan durasi serta beda trainer hibrida dan latihan PV utama.
- [ ] M09 · Bersama — Cocokkan istilah, label dan parameter dengan referensi ilmiah atau datasheet yang sah. Tandai setiap nilai asumsi.
- [ ] M10 · Bersama — Simulasi gangguan dinyatakan sebagai latihan virtual, bukan instruksi pengoperasian instalasi nyata.

| ID butir | Keputusan | Bukti atau rujukan | Koreksi | Verifikasi ulang |
|---|---|---|---|---|
| ___ | ___ | ___ | ___ | ___ |

Keputusan keseluruhan ahli materi ___ · Catatan pembimbing ___ · Tanggal tinjau ulang ___

## 8. Checklist validasi ahli media — belum diisi

Kode penilai ___ · Tanggal ___ · Versi ___ · Headset dan runtime ___ · Cara navigasi ___

- [ ] V01 · Pengguna baru menemukan Kontrol VR, praktikum dan eksplorasi tanpa arahan tambahan.
- [ ] V02 · Huruf terbaca dari posisi duduk dan berdiri, kedua mata nyaman, popup tidak menutupi sasaran penting.
- [ ] V03 · Trigger, grip, Y, sorot tombol, ray kedua tangan dan input dekat tidak memicu aksi ganda.
- [ ] V04 · Putaran 30°/45°, perpindahan, arah hadap dan penolakan tujuan terhalang dapat dipahami.
- [ ] V05 · Pintu, kabinet, baterai, panel dan trainer dapat dijangkau tanpa menembus objek.
- [ ] V06 · Legenda DC/AC, bentuk gelombang dan arah penanda tetap bisa dibedakan tanpa warna saja.
- [ ] V07 · Prasyarat Menunggu/Lanjut, Kembali, bantuan, konfirmasi ulang dan keluar dapat diprediksi.
- [ ] V08 · Tidak ada potongan teks, clipping, panel tertinggal setelah teleport atau tombol di balik panel lain.
- [ ] V09 · Transisi Jaki–Dinda, perubahan mode dan pengulangan tidak menimbulkan kebingungan atau sisa data peserta lain.
- [ ] V10 · Catat kelancaran, kelelahan, gangguan visual dan kebutuhan istirahat selama rute penuh. Periksa kestabilan sesudah resume.

| ID butir | Sesuai / revisi / belum dinilai | Lokasi dan bukti | Prioritas | Uji ulang |
|---|---|---|---|---|
| ___ | ___ | ___ | ___ | ___ |

Keputusan keseluruhan ahli media ___ · Syarat perbaikan ___ · Tanggal tinjau ulang ___

## 9. Skenario penelitian pengguna dan bukti terpisah

**Rancangan, belum dilaksanakan.** Finalkan instrumen dan persetujuan penelitian sebelum mengambil data. Gunakan kode anonim. Jangan menulis data pribadi di log aplikasi. Siapkan ruang uji, pengawas, waktu istirahat dan hak berhenti kapan saja. Hentikan sesi bila peserta tidak nyaman. Catat interupsi serta bantuan tanpa memaksakan penyelesaian.

| Skenario | Tugas peserta dan pertanyaan netral | Yang dicatat pengamat |
|---|---|---|
| U01 Orientasi | Temukan kontrol, kenali panel, pintu, inverter dan beban. Simpan titik, pindah dan kembali. | Waktu, salah pilih, bantuan, kendala navigasi dan kenyamanan. |
| U02 Pembangkitan | Susun urutan dari foton hingga arus. Buka dan tutup rangkaian. Prediksi efek penurunan G sebelum menekan tombol. | Jaki: prediksi G, alasan, urutan proses, pembacaan dan koreksi. |
| U03 Eksperimen sel | Prediksi efek 25 → 50 °C pada G tetap. Catat V, I, P modul dan string. Jelaskan perbedaannya. | Jaki: prediksi T, hasil dan alasan perubahan, konsistensi satuan dan P = VI. |
| U04 Konversi | Kembali ke acuan. Prediksi dampak 600 → 100 W. Tunjukkan daya terserap, rugi dan potensi tersisa. | Dinda: prediksi, perhitungan, pemahaman η serta pembedaan rugi dan pembatasan. |
| U05 Jaringan | Sebelum mengubah beban, prediksi arah pertukaran pada 1500 dan 4000 W. Putuskan PLN. Jelaskan keadaan sebelum dan sesudahnya. | Dinda: prediksi arah, hasil impor/ekspor, anti-islanding dan defisit. |
| U06 Penutup | Selesaikan rangkaian, jelaskan dua konsep dengan kata sendiri, lalu ulang sesi. | Keberhasilan mandiri / dibantu / gagal / dihentikan, langkah terakhir, alasan, kenyamanan dan komentar. |

**Lembar observasi kosong.** Duplikasi satu lembar per peserta. Gunakan ID sesi di ringkasan untuk menghubungkan log dan formulir. Catat versi model, konfigurasi dan mode sebelum perubahan. Pisahkan waktu praktik dari waktu bantuan dan jeda.

| Kode peserta | ID sesi | Versi/build | Perangkat | Pengamat | Durasi dan bantuan |
|---|---|---|---|---|---|
| ___ | ___ | ___ | ___ | ___ | ___ |

| Bukti | Kondisi awal → akhir | Prediksi sebelum aksi | Observasi angka dan satuan | Penjelasan peserta | Umpan balik |
|---|---|---|---|---|---|
| J-G | ___ | ___ | ___ | ___ | ___ |
| J-T dan string | ___ | ___ | ___ | ___ | ___ |
| D-beban | ___ | ___ | ___ | ___ | ___ |
| D-jaringan | ___ | ___ | ___ | ___ | ___ |

Rubrik usulan, belum tervalidasi. Nilai per indikator 0 jika jawaban telah diberikan tetapi keliru, 1 jika sebagian benar, 2 jika benar dan disertai alasan yang relevan. Gunakan “tidak diamati” untuk bukti yang hilang dan jangan membuat skor total lengkap dari indikator yang belum dinilai. Penilai pertama dan kedua mengisi secara independen. Simpan perbedaan sebelum diskusi. Tidak ada ambang kelulusan akademik yang ditetapkan otomatis.

| Modul | Indikator 1 | Indikator 2 | Indikator 3 | Penilai A | Penilai B |
|---|---|---|---|---|---|
| Jaki | Mekanisme sel | Hubungan G/T | Konsistensi V, I dan P | ___ / 6 | ___ / 6 |
| Dinda | Neraca dan efisiensi | Pembagian beban | Arah daya dan gangguan | ___ / 6 | ___ / 6 |

Jangan menjumlahkan kedua skor sebagai satu hasil skripsi. Catat usability bersama secara terpisah. Jika kuesioner diperlukan, tetapkan instrumen, populasi dan metode analisis bersama pembimbing. Belum ada data untuk menghitung kelayakan atau menyatakan peningkatan hasil belajar.

## 10. Naskah demonstrasi sidang, sekitar tujuh menit

**Persiapan.** Gunakan versi yang sudah diuji. Buka scene kampus dan pastikan baterai latihan terpasang, tiga cabang aktif serta kontrol dapat dijangkau. Siapkan data pembanding fase 04 dan tampilan Game View. Jika belum ada build dan headset teruji, nyatakan secara terbuka bahwa demo menggunakan simulator Editor. Jangan menyebut FPS Editor sebagai FPS Quest.

| Waktu | Pembicara dan tindakan | Narasi yang disarankan |
|---|---|---|
| 00:00–00:40 | Bersama, tampilkan lingkungan dan menu | “Kami menggunakan satu lingkungan PLTS ITPLN untuk dua pertanyaan. Jaki menelusuri pembentukan daya DC. Dinda menelusuri pemanfaatan daya tersebut di sistem.” |
| 00:40–01:15 | Jaki, mulai praktikum, tutup panduan dan pilih panel | “Setiap alat bisa dipelajari dalam konteksnya. Saya mulai dari panel luar dan membuka tampilan sel.” |
| 01:15–02:15 | Jaki, pisahkan lapisan, lanjutkan Foton, Muatan dan Arus | “Cahaya yang diserap dapat membentuk pasangan elektron dan hole. Medan internal membantu memisahkan muatan. Ketika jalur luar ditutup, arus mengalir. Animasi ini konseptual.” |
| 02:15–03:10 | Jaki, atur G 500 pada 25 lalu 50 °C. Pulihkan 1000 dan 25 °C | “Pada G tetap, daya model turun dari 272,5 menjadi sekitar 245,3 W ketika suhu naik. Pada acuan, satu modul menghasilkan potensi 545 W. Angka ini belum menunjukkan daya yang diserap inverter.” |
| 03:10–04:20 | Dinda, Ke inverter, Mulai, pilih Inverter, matikan dua cabang | “Untuk kebutuhan 600 W, tersedia keluaran 512,3 W. Saat kebutuhan menjadi 100 W, serapan DC sekitar 106,4 W. Selisih 6,4 W adalah rugi. Sebanyak 438,6 W tidak diserap. Baterai hanya syarat pemasangan.” |
| 04:20–05:35 | Dinda, gunakan On-grid, mulai dan tunggu sinkronisasi | “Sekarang sumbernya tujuh modul seri, sehingga kapasitasnya berbeda. Selama sinkronisasi, jaringan melayani beban. Sesudahnya daya AC 3662,4 W. Pada kebutuhan 1500 W, surplus 2162,4 W mengalir keluar.” |
| 05:35–06:15 | Dinda, tambah beban lima kali, pilih Beban dan putuskan PLN | “Pada 4000 W, sistem mengimpor sekitar 337,6 W. Ketika jaringan hilang, inverter grid-following menghentikan injeksi. Model ini tidak memberikan suplai cadangan.” |
| 06:15–07:00 | Bersama, tekan Selesai, tunjukkan ID sesi | “Kami menilai proses pembangkitan dan konversi dengan dua rubrik. Penyelesaian 13 langkah menunjukkan alur berfungsi. Kesimpulan efektivitas membutuhkan data ahli dan peserta.” |

**Bila demo terhenti.** Tunjukkan langkah dan kondisi aktual. Jika daya nol, periksa G, mode, baterai, beban, sakelar dan status gangguan. Jika grid belum terhubung, tunggu sinkronisasi. Jika perangkat gagal, jelaskan kendala dan gunakan hasil uji terdokumentasi sebagai bukti terdahulu. Jangan menyajikan rekaman atau tabel sebagai pengukuran langsung.

## 11. Batas model dan penutupan proyek

- Model MPP tidak menyelesaikan dinamika semikonduktor, kurva I–V, partial shading atau MPPT transien. Vmp konstan saat berdaya. Bayangan grafis tidak otomatis berarti rugi produksi.
- Efisiensi 94% dan 96% adalah parameter latihan. Jejak PWM dan sinus diperlambat. Laju penanda tidak mengukur frekuensi. Perbedaan kapasitas 1S1P dan 7S1P membatasi perbandingan antarmode.
- Waktu matahari dapat dipercepat. Meter mengintegrasikan detik simulasi. Nilai sesi singkat tidak boleh dilaporkan sebagai produksi harian aktual. Kondisi model tidak menggantikan pengukuran instalasi.
- Studi bersama perlu mengendalikan urutan belajar, kondisi awal dan bantuan fasilitator. Data tugas peserta yang sama tidak otomatis menjadi dua sampel independen.

| Urutan | Pekerjaan sebelum pengambilan data | Bukti penutupan yang diperlukan |
|---|---|---|
| 1 | Bersama pilih platform dan bekukan satu kandidat pengujian | ID versi yang dapat direproduksi, konfigurasi dan hasil pemasangan bersih |
| 2 | Bersama tutup XR-01 dan PERF-01 | Catatan dua controller, rute eksplorasi, keterbacaan, performa dan sesi panjang pada Quest 2 |
| 3 | Jaki dan Dinda tinjau parameter bersama ahli | Daftar asumsi disetujui atau dikoreksi beserta bukti dan uji ulang |
| 4 | Ahli media dan pembimbing meninjau instrumen | Keputusan tertulis, koreksi, skenario dan rubrik yang disepakati |
| 5 | Lakukan pilot lalu tinjau ulang kelayakan formal | Catatan pilot asli, keputusan lanjut/tunda, daftar kendala tersisa |

**Kesimpulan.** Tujuan integrasi produk tercapai pada cakupan Editor. Status akhir adalah memerlukan verifikasi dan perbaikan lanjutan sebelum penelitian pada headset. Instalasi, validasi ahli dan pengambilan data responden belum dilakukan.
