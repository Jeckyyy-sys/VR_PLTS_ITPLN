# Fase 14 — Verifikasi akhir bug dan stabilisasi

## Keputusan awal

Satu aplikasi, dua jalur pembelajaran. Pertahankan APK fase 12 sebagai artefak acuan pilot Quest 2 yang tidak ditimpa. Belum ada dasar untuk membekukan seluruh proyek sebagai rilis akhir, mengklaim kelulusan headset atau memulai pengambilan data. Tidak ada perubahan aplikasi, algoritma, scene utama, parameter, desain, build, instalasi atau operasi Git yang mengubah riwayat pada fase ini.

Acuan di Docs meliputi PHASE_10_FINAL_PROJECT_REPORT.md untuk regresi, PHASE_12_APK_BUILD.md untuk identitas dan arsip, PHASE_13A_FINAL_PRE_HEADSET_AUDIT.md untuk risiko, PHASE_13B_FUNCTIONAL_TESTING.md untuk hasil otomatis serta screenshot, BUG_TRACKER.md untuk enam temuan dan PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md untuk J06, D06 serta B05.

## A. Kondisi dan perlindungan data

- Pemeriksaan awal di C:\PROYEK MAGANG\VR_PLTS_ITPLN. Unity tidak berjalan sebelum audit sehingga tidak ada sesi aktif yang dapat diperiksa untuk dirty scene. Ini tidak memastikan semua perubahan terdahulu telah tersimpan. Pertahankan salinan SampleScene dari F12.
- main pada 7439010a83b7e43db8c9a4685b658b7fb94d85df. Sebelum dokumentasi ada 2.958 tracked, 20 modified tanpa staging dan 26 untracked, tanpa entri konflik atau stash. Tidak menghubungi remote. Inventaris verbatim dari git status --porcelain -uall ada di bawah. Simbol M menyatakan perubahan lokal dan ?? menyatakan file di luar indeks.
- Cadangan C:\Users\Acer\PLTS_Backups\Phase12_20261221_143648 dan varian _v2 tersedia. ZIP v2 VR_PLTS_ITPLN_prebuild.zip SHA-256 F29A3E1386CA67AEABC2F10A247D7E2FE28F0C0AF57CB4D175E72A98F5A56648 cocok dengan F12. Semua 3.670 file hasil ekstraksi RestoreTest cocok dengan MANIFEST.sha256. Tidak mengekstrak ulang. EditorRecovery\SampleScene_Unsaved.unity di luar ZIP cocok dengan B0EDECE0DC3ED1D94D5FF795D6D52DD2F4F428E1F3B9B12767404B8992EB8AC1.
- C:\Users\Acer\PLTS12\PLTS.apk, id.ac.itpln.vrplts.test 1.0 (1), ARM64 IL2CPP API min 34 menurut F12. Hash aktual E0C458724707B233B1F42CD912C0C4A57AE43D99C5BC45B2B044F079752F3BD7 cocok. Hash memastikan identitas file, bukan fungsi runtime.
- Perbandingan path non-.git yang ada di manifest v2 menemukan tiga beda byte. Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Fallback.asset kini tidak muncul sebagai modified terhadap HEAD. UserSettings/EditorUserSettings.asset dan UserSettings/Layouts/default-6000.dwlt berbeda. Tidak diasumsikan penyebabnya. Arsipkan kedua keadaan sebelum sinkronisasi.
- Di luar inventaris v2 terdapat BUG_TRACKER.md, F12, F13, F13A, F13B, kedua dokumen baru F14, bukti tes di PLTS13B dan PLTS14, serta keluaran PLTS12. Lima script baru dan .meta sudah terlindungi v2 tetapi tidak oleh HEAD. Berkas tambahan yang diabaikan Git di luar manifest tidak tercakup oleh perbandingan ini.
- Semua lokasi masih pada drive C. Prioritaskan media eksternal terpisah dengan versi bertanggal, akses terbatas, manifest dan uji pemulihan. Tidak membuat cadangan baru atau menghapus versi lama. Jangan bergantung pada clone Git untuk memulihkan file untracked.

~~~text
 M Assets/PLTS/HybridTrainer/HybridTrainerSimulation.cs
 M Assets/PLTS/OffGridCabinet/InverterSimulation.cs
 M Assets/PLTS/SolarLearning/EnergyFlowAnimation.cs
 M Assets/PLTS/SolarLearning/EquipmentInfoPopup.cs
 M Assets/PLTS/SolarLearning/InverterWaveformGraphic.cs
 M Assets/PLTS/SolarLearning/OnGridSimulation.cs
 M Assets/PLTS/SolarLearning/OnGridUI.cs
 M Assets/PLTS/SolarLearning/Protection/ElectricalLoadVisual.cs
 M Assets/PLTS/SolarLearning/Protection/ElectricalNetworkSimulation.cs
 M Assets/PLTS/SolarLearning/Protection/ElectricalNetworkUI.cs
 M Assets/PLTS/SolarLearning/SolarIrradianceController.cs
 M Assets/PLTS/SolarLearning/SolarMonitoringUI.cs
 M Assets/PLTS/SolarLearning/SolarPanelSimulation.cs
 M Assets/PLTS/SolarLearning/SolarSimulationSystem.cs
 M "Assets/Samples/XR Interaction Toolkit/3.5.1/Starter Assets/Prefabs/Interactors/Teleport Interactor.prefab"
 M "Assets/Samples/XR Interaction Toolkit/3.5.1/Starter Assets/Prefabs/XR Origin (XR Rig).prefab"
 M Assets/Scenes/ITPLNCampusPLTS.unity
 M Assets/XR/Settings/OpenXRPackageSettings.asset
 M ProjectSettings/EditorBuildSettings.asset
 M README.md
?? Assets/PLTS/SolarLearning/CampusLearningJourney.cs
?? Assets/PLTS/SolarLearning/CampusLearningJourney.cs.meta
?? Assets/PLTS/SolarLearning/CampusStaticGeometry.cs
?? Assets/PLTS/SolarLearning/CampusStaticGeometry.cs.meta
?? Assets/PLTS/SolarLearning/EnergyConversionLab.cs
?? Assets/PLTS/SolarLearning/EnergyConversionLab.cs.meta
?? Assets/PLTS/SolarLearning/PhotovoltaicLab.cs
?? Assets/PLTS/SolarLearning/PhotovoltaicLab.cs.meta
?? Assets/PLTS/SolarLearning/VrComfort.cs
?? Assets/PLTS/SolarLearning/VrComfort.cs.meta
?? Docs/BUG_TRACKER.md
?? Docs/FULL_PROJECT_AUDIT.md
?? Docs/PHASE_02_VR_STABILITY.md
?? Docs/PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md
?? Docs/PHASE_04_SIMULATION_VALIDATION.md
?? Docs/PHASE_05_JAKI_PHOTOVOLTAIC.md
?? Docs/PHASE_06_DINDA_ENERGY_CONVERSION.md
?? Docs/PHASE_07_APPLICATION_INTEGRATION.md
?? Docs/PHASE_08_VR_UI_UX.md
?? Docs/PHASE_09_META_QUEST_2_OPTIMIZATION.md
?? Docs/PHASE_10_FINAL_PROJECT_REPORT.md
?? Docs/PHASE_11_HEADSET_TEST_PREPARATION.md
?? Docs/PHASE_12_APK_BUILD.md
?? Docs/PHASE_13A_FINAL_PRE_HEADSET_AUDIT.md
?? Docs/PHASE_13B_FUNCTIONAL_TESTING.md
?? Docs/PHASE_13_HEADSET_TESTING.md
~~~

## B. Verifikasi temuan

| ID | Klasifikasi dan hasil | Keputusan |
|---|---|---|
| B13B-01 | Masalah lingkungan, P0. adb devices -l kembali kosong. | Hambatan uji perangkat. Jangan memasang APK. |
| B13B-02 | Selesai untuk gerak manual sesuai F13B §7. Keterbatasan alat uji keyboard sintetis untuk 12 frame W. | Pertahankan PASS manual. Jangan menyimpulkan dua Touch berfungsi. |
| B13B-03 | Masalah lingkungan Windows, P1 bila membutuhkan OpenXR native. Waktu F13B terdapat XR_ERROR_RUNTIME_UNAVAILABLE. | Bukan bukti kerusakan standalone. Jangan mengganti platform. |
| B13B-04 | Ketergantungan proteksi pada interval, diuji di bagian C. | Pisahkan hasil model virtual dari kejadian di headset. |
| B13B-05 | Risiko grafis belum terkonfirmasi. F13B import.log menandai Hidden/Simulation/Synthetic Lit. | Lihat pemeriksaan renderer dan M01. Jangan mengganti shader berdasarkan warning saja. |
| B13B-06 | Kebutuhan penelitian, P1. F13B Journey mencapai 13 tetapi log tidak memuat alasan dan penilaian terpisah. | Gunakan lembar eksternal dan persetujuan pembimbing. |

## C. Metode pengujian ulang

W = C:\Users\Acer\PLTS14. Salinan pengujian C:\Users\Acer\PLTS13B\Project memakai S = Assets/Scenes/ITPLNCampusPLTS.unity. Sebelum menjalankan tes, SHA-256 S dan setiap .cs di Assets/PLTS dibandingkan dengan sumber utama tanpa selisih. Perangkat uji baru hanya pada salinan di Assets/Phase13BTests/PLTS14.cs. Unity Test Framework Play Mode Windows batchmode, filter PLTS14. Bukti W\events.txt, play.log dan results.xml. Tidak ada kontak dengan instalasi listrik fisik.

Check memanggil ResetSimulation dan StartSimulation sebelum setiap seri. Asersi memeriksa kesiapan baterai, fuse dan breaker normal, panas dan timer nol, 1.000 W/m², 25 °C dan 512,3 W AC. Kemudian InjectDcFault dan N pemanggilan SolarSimulationSystem.Evaluate(2/N) sinkron tanpa frame antara, total 2 s. Sinyal uji virtual 35 A, breaker 20 A dengan tunda 0,25 s, fuse 25 A dengan ambang kelebihan I²t 900 A²s. Pencatatan waktu pertama trip pada batas langkah, bukan waktu kontinu.

### Hasil aktual dan penafsiran

Dua kasus UTF Check dan Menu berstatus Passed di results.xml. Check membuktikan kesamaan keadaan awal dan penghentian AC, bukan invariansi hasil. W\events.txt merekam hasil berikut. Waktu total numerik 1,99999654–2,00000024 s akibat float. Semua daya AC akhir 0 W.

| N | dt s | Deteksi pertama s | Pemutus aktif | Wh tersalur dari DeliveredEnergyKwh × 1.000 |
|---:|---:|---:|---|---:|
| 1 | 2 | 2 | Fuse | 0 |
| 2 | 1 | 1 | Breaker | 0 |
| 6 | 0,333333 | 0,333333 | Breaker | 0 |
| 8 | 0,25 | 0,25 | Breaker | 0 |
| 10 | 0,2 | 0,40 | Breaker | 0,028461 |
| 20 | 0,1 | 0,30 | Breaker | 0,028461 |
| 100 | 0,02 | 0,26 | Breaker | 0,034153 |
| 144 | 1/72 | 0,25 | Breaker | 0,033600 |

**B13B-04 · P2 Medium · cacat numerik terkonfirmasi dalam model diskret.** Dua konsekuensi berbeda perlu dipisahkan.

1. Assets/PLTS/SolarLearning/Protection/ElectricalNetworkSimulation.cs:45–53 menambahkan panas dan waktu untuk seluruh dt, lalu memeriksa fuse terlebih dahulu. Pada 35 A kelebihan adalah 600 A². Dengan sinyal tetap, ambang fuse tercapai secara matematis setelah 1,5 s dan breaker memenuhi tunda pada 0,25 s. Langkah 2 s melintasi kedua ambang sekaligus. Hasil fuse pada N=1 merupakan efek pemanggilan langsung dengan langkah besar. Time.maximumDeltaTime yang terukur 0,3333333 s sesuai ProjectSettings/TimeManager.asset. N=1 dan 2 melampaui batas Update normal. Tidak ada bukti salah pemutus selama sesi headset.
2. Assets/PLTS/SolarLearning/SolarSimulationSystem.cs menjalankan Prepare, pembaruan inverter, Commit lalu memakai daya akhir untuk seluruh interval. Bahkan pada dt yang diizinkan, N=8 dan 144 mendeteksi trip pada waktu sama 0,25 s tetapi meter berbeda 0 versus 0,033600 Wh. Pembulatan waktu saja tidak menjelaskan selisih ini. Jika daya 512,3 W bertahan sampai tunda selesai, acuan kontinu adalah 512,3 × 0,25 / 3.600 ≈ 0,035576 Wh. Ini acuan matematis bersyarat, bukan hasil ukur alat ITPLN atau syarat akademik. N=144 merepresentasikan langkah simulasi, bukan pengukuran 72 FPS.

**Usulan, belum diterapkan.** Dinda meninjau bersama ahli materi apakah peristiwa pertama harus menentukan pemutus, cara menangani ambang bersamaan, pendinginan, sifat sensor virtual dan penagihan energi sebelum trip. Jika disetujui, batasi perubahan pada jalur waktu gangguan DC. Tentukan waktu ambang paling awal dalam interval, catat kontribusi energi hanya untuk bagian yang masih menyuplai, lalu terapkan kondisi putus pada sisa waktu. Selaraskan meter inverter, sistem dan cabang. Jangan mengganti parameter nominal. Risiko termasuk hitung ganda, pergeseran reset, beda angka dashboard dan perubahan perilaku proteksi lain. Ulangi tabel, bandingkan meter, uji tepat sebelum/saat/sesudah 0,25 s, gangguan yang dihapus dini, fuse terkunci, reset, AC, on-grid dan seluruh Journey. Toleransi penerimaan perlu disepakati sebelum implementasi.

## D. UI dan visual

| Pemeriksaan | Hasil aktual dan batas |
|---|---|
| Menu, keterbacaan dan clipping | Menu memeriksa enam label TMP. Semua isTextOverflowing=False. PreferredWidth 208,47–550,05 dibanding lebar rect 203–205 unit. Ukuran preferensi dan auto-sizing tidak membuktikan clipping. CampusLearningJourney.cs menempatkan tombol berjarak pusat horizontal 218 dengan lebar 211–213, celah sekitar 6–7 unit. Screenshot F13B 5ecc8936 menunjukkan kesan padat. Periksa jarak nyaman dan akurasi ray secara manual. |
| Posisi dan tangan | Bukti F13B M04 screenshot 129b5394 dan 6b6a61e3 menunjukkan sebagian angka tertutup model tangan. Oklusi pada pose itu terkonfirmasi. Belum diketahui apakah tetap terjadi setelah menurunkan tangan atau di Quest. Tidak ada dasar redesign. |
| Material dan shader | Menu memperoleh 4.495 Renderer pada objek aktif. Pada slot sharedMaterials yang diperiksa ada 0 material/shader null, 0 tidak didukung atau ErrorShader, 0 nama mengandung Synthetic Lit. B13B-05 belum terbukti berdampak. Tidak mencakup semua varian Android, objek nonaktif atau warna hasil render. |
| Warna | EnergyConversionLab.cs mencantumkan DC kuning dan AC hijau toska. Verifikasi penanda, legenda, arah serta kontras saat perubahan beban di M04 Dinda masih NOT TESTED. |
| Navigasi dan popup | Event onClick Kontrol VR, Ulang dari awal dan Keluar masing-masing membuka dialog Tutorial, Restart dan Exit. Kembali memulihkan menu ketiganya. Tiga siklus Hide/Show PANEL SURYA/Hide lulus. Panggilan langsung tidak membuktikan grip atau ray. |
| Reset dan penutupan | F13B menguji Restart logis. F14 menguji pembatalan. Konfirmasi keluar aktual belum dilakukan. CampusLearningJourney.Accept membedakan EditorApplication.ExitPlaymode dan Application.Quit. Periksa keduanya secara terpisah. |

## E–F. Bukti yang masih diperlukan

M01 PARTIAL untuk tampilan kampus dan menu. M02 PASS gerak dasar manual dan PARTIAL untuk rotasi, teleport serta collision. M03 PARTIAL untuk akses panel, belum kedua tangan. M04 01–05 memiliki screenshot, gerakan Arus dikonfirmasi. 06 PARTIAL karena angka dan header tidak terbaca penuh. 07–13, transisi Jaki ke Dinda, pengulangan dan keluar manual NOT TESTED. Tidak menaikkan status dari asersi programatis. M05 dan performa Quest NOT TESTED. ADB tetap kosong dan play.log kembali mencatat XR_ERROR_RUNTIME_UNAVAILABLE pada Windows.

Docs/REMAINING_TASKS_BEFORE_RELEASE.md memuat urutan instruksi M01–M04 dan dua formulir kosong. J06 mengisolasi perubahan radiasi dan suhu, D06 mengisolasi permintaan dan kondisi jaringan. B05 mengikat bukti dengan pasangan ID anonim tanpa skor gabungan. Pembimbing perlu menyetujui rancangan, rubrik, prosedur dan kriteria. Ahli materi menilai model PV, proteksi, batas interlock dan neraca. Ahli media memeriksa UI dan kenyamanan secara fisik.

## G–H. Rekomendasi keputusan

Pertahankan hash APK saat ini sebagai kandidat pilot teknis terbatas untuk startup, kontrol dan observasi di Quest setelah izin. Tunda pemakaian angka energi saat gangguan untuk penelitian sampai B13B-04 diputuskan. Belum ada persetujuan perubahan kode. Lanjutkan pengujian manual dari langkah 06, amankan media kedua dan rekam hasil perangkat. Jika perubahan disetujui, lakukan regresi pada salinan sebelum meminta keputusan terpisah mengenai build berikutnya.
