# Fase 11 · Persiapan pengujian fisik Meta Quest 2

**VR_PLTS_ITPLN · Satu aplikasi untuk penelitian Jaki dan Nyimas Adinda Paradiza**  
Snapshot lokal 21 Desember 2026 menurut jam komputer. Ruang lingkup fase ini hanya pemeriksaan dan prosedur. Semua kotak pengujian fisik masih kosong.

## 1. Keputusan yang diperlukan

**Rekomendasi awal adalah standalone APK untuk pilot Quest 2, jika headset dapat dipakai dalam mode pengembang.** Laptop Acer ini bisa dipersiapkan untuk menyusun APK, tetapi GPU Intel UHD tidak tercantum dalam daftar dukungan Meta Horizon Link. Untuk PCVR, siapkan komputer lain dengan GPU yang didukung, runtime OpenXR PC dan modul Windows yang lengkap. Jika APK tidak memenuhi target performa, ukur penyebabnya sebelum memindahkan penelitian ke PCVR. Perubahan jalur berarti kondisi penelitian berubah.

| Pertanyaan | Keputusan saat ini |
|---|---|
| Apakah boleh membuat build? | **Belum.** Tunggu pemilihan metode dan persetujuan eksplisit. Tidak ada build, pergantian platform, instalasi, perubahan aset, commit atau push dalam fase ini. |
| Apa yang dapat dilakukan sekarang? | Amankan salinan kerja dan pekerjaan Editor, inventarisasi perangkat, pastikan akses pengembang, pilih PC bila diperlukan, siapkan instrumen dan rute uji. |
| Apakah siap mengumpulkan data? | **Belum.** Hasil Editor mendukung persiapan pilot. Kinerja, kontrol fisik, instalasi bersih dan validitas instrumen masih harus dibuktikan. |
| Siapa mencatat keputusan? | Metode ___ · Alasan ___ · PC/headset uji ___ · Penanggung jawab ___ · Persetujuan dan tanggal ___ · ID kandidat ___ |

**Urutan praktis pada hari persiapan:** lindungi perubahan lokal → cocokkan headset dan dua controller → cek akses ADB atau Link → tetapkan jalur dan izin → siapkan kandidat → uji dasar → regresi kedua modul → profiling → tinjau temuan bersama pembimbing. Jika suatu tahap gagal, catat dan jangan menganggap langkah berikutnya lulus.

## 2. Bukti yang dipakai

Seluruh sembilan laporan fase 02–10 dibaca. Hasil yang lebih baru dipakai jika kondisi berubah.

| Laporan | Implikasi untuk pengujian |
|---|---|
| [02 · Stabilitas](PHASE_02_VR_STABILITY.md) | Entry kampus, simulator EditorOnly, satu rig, loader, Near-Far, poke, ray dan UI. Provider teleport dahulu ada tanpa area standar. |
| [03 · Kebutuhan](PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md) | Periksa J01–J06, D01–D07 dan B01–B07. J07 dan D08 opsional. Bedakan bukti proses panel dan distribusi sistem. |
| [04 · Validasi](PHASE_04_SIMULATION_VALIDATION.md) | Acuan nilai dan toleransi. 73 pemeriksaan terdahulu adalah bukti model di Editor. |
| [05 · Fotovoltaik](PHASE_05_JAKI_PHOTOVOLTAIC.md) | Uji lima tahap, matriks G/T, perbedaan loop ilustratif dengan potensi MPP, keterbacaan popup dan 17 kontrol lab. |
| [06 · Konversi](PHASE_06_DINDA_ENERGY_CONVERSION.md) | Uji 18 kontrol, DC terserap, PWM konseptual, AC, rugi, pembatasan, impor dan ekspor. |
| [07 · Integrasi](PHASE_07_APPLICATION_INTEGRATION.md) | Uji perjalanan 13 langkah, keluar dan lanjut sebelum on-grid serta tiga siklus pergantian mode. |
| [08 · UI/UX](PHASE_08_VR_UI_UX.md) | Y kiri, snap turn 30°/45°, satu titik kembali. Penempatan menu desktop berbeda dari headset. |
| [09 · Optimasi](PHASE_09_META_QUEST_2_OPTIMIZATION.md) | Profiling harus dilakukan di player pada jalur yang dipilih. Pantau penurunan FPS, lonjakan, memori, batching dan panel dinamis. |
| [10 · Finalisasi](PHASE_10_FINAL_PROJECT_REPORT.md) | Gunakan matriks T01–T27, checklist ahli dan formulir U01–U06. NAV-01 sudah dikoreksi di Editor, wajib diuji ulang pada headset. |

Fase 10 mencatat satu rig, nol missing script pada snapshot runtime dan 13/13 tahap sesi regresi di Editor. Ada 66 kelompok popup, 10 target panel, 10 pintu/penutup serta 10 kontrol trainer yang diperiksa lewat event atau handler. Hasil sintetis ini belum membuktikan jangkauan tangan, ketepatan bidikan, kenyamanan atau interaksi fisik. Fase 11 tidak mengulang pengembangan atau mengklaim pengujian fisik tersebut.

## 3. Perlindungan pekerjaan dan risiko Git

Akar proyek `C:\PROYEK MAGANG\VR_PLTS_ITPLN`. Sebelum laporan ini ditambahkan, branch `main`, HEAD dan origin/main lokal serta hash main pada server melalui `git ls-remote origin refs/heads/main` sama, yaitu `7439010a83b7e43db8c9a4685b658b7fb94d85df`. Selisih 0/0 saat pengecekan. Tidak ada staged file, entri unmerged atau stash pada pemeriksaan ini. Tidak ada jaminan bahwa rekan tidak akan mendorong commit baru kemudian.

**38 berkas lokal di luar HEAD sebelum fase 11** terdiri dari 18 berkas tracked berubah (+397/−62 baris) dan 20 berkas untracked. Laporan ini menjadi satu berkas untracked tambahan. Salinan dari GitHub saja belum berisi aplikasi terintegrasi yang diuji.

| Kelompok | Isi dan risiko |
|---|---|
| 14 script tracked | Di `Assets/PLTS/` terdapat `HybridTrainer/HybridTrainerSimulation.cs`, `OffGridCabinet/InverterSimulation.cs`. Di `SolarLearning/` terdapat EnergyFlowAnimation, EquipmentInfoPopup, InverterWaveformGraphic, OnGridSimulation, OnGridUI, SolarIrradianceController, SolarMonitoringUI, SolarPanelSimulation, SolarSimulationSystem, ditambah Protection/ElectricalLoadVisual, Protection/ElectricalNetworkSimulation dan Protection/ElectricalNetworkUI, seluruhnya .cs. Konflik dapat memisahkan kontrak data dan UI. |
| 4 tracked lain | `Assets/Scenes/ITPLNCampusPLTS.unity` (+5/−1, koreksi skala Y dan tag EditorOnly simulator), `Assets/XR/Settings/OpenXRPackageSettings.asset` (+79/−9), `ProjectSettings/EditorBuildSettings.asset` (+3 untuk entry) dan `README.md`. Jangan memilih satu versi YAML secara menyeluruh tanpa meninjau GUID, fileID dan override prefab. |
| 10 untracked kode dan metadata | `Assets/PLTS/SolarLearning/` berisi CampusLearningJourney, CampusStaticGeometry, EnergyConversionLab, PhotovoltaicLab dan VrComfort, masing-masing .cs beserta .cs.meta. Kehilangan satu pasangan dapat memutus kompilasi, referensi atau perilaku runtime. |
| 10 untracked dokumen | FULL_PROJECT_AUDIT.md dan fase 02–10 di Docs. Tidak tercakup dalam git diff biasa. |
| Peringatan | git diff --check melaporkan tujuh spasi akhir pada nilai kosong OpenXRPackageSettings.asset. Ada peringatan LF ke CRLF di HybridTrainerSimulation.cs. Hindari konversi massal saat menyiapkan kandidat. Ini bukan bukti konflik aktif atau error runtime. |

**Risiko di luar Git:** Unity membuka `SampleScene` dengan isDirty=true, bukan scene kampus. Penyebab perubahan belum diketahui. Perubahan dalam memori belum tentu masuk ke cadangan folder. Editor dibiarkan apa adanya.

### Prosedur sebelum sinkronisasi atau berganti PC

1. Pemilik pekerjaan meninjau perubahan SampleScene yang belum tersimpan. Bila perlu, gunakan Save As ke lokasi kerja terpisah yang disepakati. Jangan menimpa kampus dengan SampleScene. Jangan tutup Editor atau ganti platform sambil mengabaikan prompt simpan.
2. Setelah kondisi Editor diamankan, buat cadangan terpisah di luar direktori proyek yang memuat seluruh sumber, Packages, ProjectSettings, Assets beserta .meta, Docs, README, AgentScripts dan dependensi lokal lain. Untuk riwayat lokal sertakan metadata Git dalam cadangan privat. Tidak perlu membawa cache Library/Temp. Verifikasi kelima pasangan script baru dan pastikan cadangan dapat dibuka terpisah. Tahap ini belum dijalankan.
3. Sebelum pull, ulangi pemeriksaan di bawah. Jika remote berubah, koordinasikan pemilik scene dan konfigurasi XR. Integrasikan di salinan kerja aman setelah persetujuan. Jangan memakai Discard All, clean atau reset keras. Stash biasa dan patch tracked saja tidak menjamin berkas untracked tersimpan.
4. Setelah disetujui, bekukan kandidat yang dapat direproduksi dan catat manifest/hash. Gunakan kandidat identik di seluruh sesi. Jangan mengirim kredensial, keystore, serial headset atau data responden ke repositori.

```powershell
Set-Location -LiteralPath 'C:\PROYEK MAGANG\VR_PLTS_ITPLN'
git status --short --branch
git diff --stat
git diff --cached --stat
git ls-files --others --exclude-standard
git ls-files -u
git stash list
git rev-parse HEAD
git ls-remote origin refs/heads/main
```

## 4. Pemeriksaan Unity dan perangkat

| Pemeriksaan aktual | Bukti dan pekerjaan tersisa |
|---|---|
| Komputer | Acer Aspire A314-36M, Windows 11 Home Single Language, Intel Core i3-N305, Intel UHD Graphics, RAM yang dilaporkan Windows 7,70 GiB. C: memiliki sekitar 67,3 GiB kosong saat dicek. Siapkan ruang tambahan untuk reimport dan cache sesuai kebutuhan. |
| Editor | Unity 6000.3.27f2 sesuai `ProjectSettings/ProjectVersion.txt`. Pemeriksaan API Editor menunjukkan tidak sedang Play, scriptCompilationFailed=false, target StandaloneWindows64, profil default. Tidak melakukan kompilasi player. |
| Entry | `ProjectSettings/EditorBuildSettings.asset` dan daftar efektif Editor mengaktifkan hanya `Assets/Scenes/ITPLNCampusPLTS.unity`. SampleScene dinonaktifkan untuk build. Saat profil dipilih ulang, cek override Scene List dan indeks 0. |
| Paket | `Packages/manifest.json` mencatat XRI 3.5.1, OpenXR 1.17.1, XR Management 4.6.1, Meta OpenXR 2.5.1, Android XR OpenXR 1.3.1 dan Input System 1.20.1. Paket terpasang tidak berarti semua fitur aktif. |
| XR | `Assets/XR/XRGeneralSettingsPerBuildTarget.asset` menunjuk OpenXRLoader untuk kedua target, init saat startup. `Assets/XR/Settings/OpenXRPackageSettings.asset` memuat Oculus Touch Controller Profile aktif untuk Android dan Standalone, Meta Quest Support serta target Quest 2 aktif pada Android. Verifikasi ulang melalui Project Validation pada platform yang disetujui. Jangan menambah rig, loader kedua atau menyalakan semua fitur Android XR. |
| Android | API Editor melaporkan dukungan Android, ARM64, IL2CPP, Vulkan. `ProjectSettings/ProjectSettings.asset` mencatat min/target API 34 dan Input System baru. Android Build Support, Variations/il2cpp, SDK platform 34/35/36/37.0, build-tools 36.0.0, NDK 27.2.12479018 dan OpenJDK 17.0.18 ditemukan. Periksa External Tools dan kompatibilitas firmware. API sistem headset harus memenuhi minSdk. Tidak ada validasi Gradle/signing dalam fase ini. |
| Windows | BuildPipeline.IsBuildTargetSupported true, urutan API D3D11/D3D12. Standalone memakai backend terserialisasi 1 (IL2CPP). Visual Studio Community dan C++ x86/x64 serta Windows SDK 10.0.26100.0 terdeteksi. Folder `Editor/Data/PlaybackEngines/windowsstandalonesupport/Variations` hanya menunjukkan Mono. Variasi win64 IL2CPP tidak ditemukan. Konfirmasi dan lengkapi Windows Build Support (IL2CPP) di Hub pada PC build sebelum mencoba Windows dengan backend ini. Jangan mengganti backend diam-diam. |
| Identitas | DefaultCompany, VR_PLTS_PROJECT, 1.0 dan `com.DefaultCompany.VRTemplate` masih generik. Tetapkan identitas unik, kode versi dan signing yang disetujui sebelum distribusi atau pemasangan yang berisiko menimpa aplikasi lain. |
| Perangkat | ADB SDK Unity tidak mencantumkan perangkat. Tidak ditemukan entri Quest/Oculus/ADB aktif melalui pencarian nama Windows, proses OVRServer_x64/OculusClient, klien Oculus di lokasi standar atau nilai ActiveRuntime pada pemeriksaan registry Windows 64-bit. Log Editor sebelumnya memuat XR_ERROR_RUNTIME_UNAVAILABLE. Instalasi di lokasi lain belum dikesampingkan. Status PC ini tidak membuktikan kegagalan Android. |
| Simulator | GUID prefab XR Interaction Simulator sesuai override EditorOnly di scene lokal. Pastikan simulator serta overlay desktop memang tidak hadir di player. `Assets/PLTS/SolarLearning/VrComfort.cs` menangani snap dan titik kembali. Uji dua tangan pada rig yang sama. |

## 5. Memilih jalur distribusi

| Faktor | Standalone APK | PCVR Windows |
|---|---|---|
| Eksekusi | Quest menghitung dan merender. Laptop diperlukan untuk persiapan, pemasangan atau diagnosis. | PC menjalankan player, lalu mengirim tampilan ke headset. |
| Keunggulan | Pengguna bebas kabel saat pengujian. Lebih mudah menyamakan perangkat antarresponden. Tidak bergantung pada GPU laptop untuk render selama sesi. | PC yang sesuai dapat memberi ruang render lebih besar. Inspeksi CPU/GPU dan iterasi desktop relatif mudah. |
| Kekurangan | Anggaran CPU, GPU, RAM, panas dan baterai headset ketat. Kualitas teks, transparansi, shader Vulkan dan kompresi Android perlu diperiksa langsung. | Harus ada GPU PC yang didukung, runtime, kabel data atau jaringan stabil. Latensi transmisi dan compositor dapat memengaruhi kenyamanan. Kabel dapat memengaruhi eksplorasi. |
| Kesiapan setempat | Konfigurasi lebih dekat ke prasyarat. Belum ada otorisasi ADB, bukti instalasi atau hasil 72 Hz. | Tidak direkomendasikan pada Acer ini. Gunakan PC laboratorium yang memenuhi persyaratan, periksa modul IL2CPP dan uji runtime terlebih dahulu. |
| Variabel penelitian | Catat perangkat, firmware, refresh, skala render, daya dan termal. | Catat juga CPU/GPU, driver, jenis Link, jaringan, bitrate, resolusi dan status reproyeksi. |

[Persyaratan resmi Meta Horizon Link](https://www.meta.com/help/quest/140991407990979/) menetapkan minimum CPU kelas i5-4590/Ryzen 5 1500X atau lebih tinggi, RAM minimal 8 GB, Windows 10/11, USB dan GPU yang didukung. Intel UHD tidak tercantum pada daftar tersebut. Angka 7,70 GiB yang tampak pada Windows tidak otomatis menunjukkan kapasitas RAM fisik terpasang di bawah 8 GB. GPU dan runtime tetap menjadi hambatan utama.

**Aturan perbandingan.** Jangan mencampur hasil standalone, Link kabel, Air Link dan Game View menjadi satu rerata. Bila jalur berubah, ulangi validasi perangkat dan pilot. Catat perubahan sebagai kondisi berbeda.

## 6. Prosedur instalasi dan sesi pertama

### 6.1 Sebelum build, berlaku untuk kedua jalur

- [ ] Catat kode perangkat anonim, versi OS, baterai headset dan dua Touch. Pastikan controller sudah dipasangkan, pelacakan berfungsi dan tombol dasar diuji di lingkungan bawaan headset.
- [ ] Periksa ruang bermain, batas fisik, tali controller, posisi duduk/berdiri dan recenter. Siapkan pendamping. Hentikan uji jika peserta tidak nyaman, kehilangan orientasi atau pelacakan. Jangan mengandalkan collider Unity sebagai batas ruang nyata.
- [ ] Amankan pekerjaan lokal sesuai bagian 3. Pastikan satu kandidat, satu scene kampus, satu rig serta satu set kondisi awal untuk kedua penelitian.
- [ ] Pilih satu jalur dan catat persetujuan. Langkah pembuatan artefak dan instalasi di bawah bersifat kondisional, belum dilakukan.
- [ ] Setelah disetujui, periksa Build Profiles, Scene List, Player Settings, OpenXR Project Validation, aksi input, paket, build target dan console pada salinan kandidat. Tinjau dampak setiap peringatan sebelum perubahan. Bedakan build diagnosis dari kandidat pengujian pengguna. Jangan menerbitkan artefak.

### 6.2 Standalone APK

1. Ikuti [penyiapan perangkat Meta](https://developers.meta.com/vr/documentation/android-apps/enable-developer-mode/) pada akun dan headset yang diizinkan. Pastikan akses pengembang tersedia, aktifkan Developer Mode dan hubungkan kabel data USB. Terima permintaan debugging hanya untuk komputer tepercaya.
2. Periksa nama alat di Unity Preferences → External Tools. Contoh PowerShell menggunakan ADB bawaan yang ditemukan pada komputer ini. Ganti SERIAL_UJI dengan serial perangkat yang benar, simpan serial hanya di catatan internal.
3. Pastikan status `device`. Jika kosong, cek kabel data, port, mode pengembang dan driver. Jika `unauthorized`, pakai headset untuk meninjau dialog otorisasi. Jika `offline`, sambungkan ulang lalu periksa lagi. Jangan mencoba instalasi ketika perangkat salah. Periksa API ≥34 untuk kandidat sekarang. Bila lebih rendah, hentikan dan evaluasi kompatibilitas bersama tim.
4. Setelah persetujuan standalone, pilih profil Android, ARM64, IL2CPP, Vulkan dan OpenXR Quest. Periksa dukungan shader, arsitektur plugin, identitas serta signing. Buat APK lokal untuk pengujian langsung. Jangan menganggap App Bundle dapat dipasang dengan perintah APK. Simpan log, nama file, versi dan SHA-256.
5. Cek apakah paket sudah ada. Bila ada, jangan menimpa atau uninstall otomatis. Pastikan pemilik, identitas dan kebijakan data dahulu. Contoh di bawah hanya untuk instalasi baru. Lihat [panduan ADB Android](https://developer.android.com/tools/adb).

```powershell
$adb = 'C:\Program Files\Unity\Hub\Editor\6000.3.27f2\Editor\Data\PlaybackEngines\AndroidPlayer\SDK\platform-tools\adb.exe'
& $adb devices -l
$serial = 'SERIAL_UJI'
& $adb -s $serial shell getprop ro.build.version.sdk
& $adb -s $serial shell getprop ro.product.cpu.abilist
$paket = 'ID_PAKET_YANG_DISETUJUI'
& $adb -s $serial shell pm path $paket
```

Hanya setelah ada APK yang disetujui dan pemeriksaan di atas lolos:

```powershell
$apk = 'C:\BuildUji\KANDIDAT.apk'
Get-FileHash -LiteralPath $apk -Algorithm SHA256
& $adb -s $serial install $apk
& $adb -s $serial shell pm path $paket
```

6. Buka aplikasi dari pustaka perangkat untuk aplikasi yang dipasang lokal. Pastikan kampus, UI world-space dan kedua Touch berfungsi. Catat waktu sampai tombol pertama merespons. Tutup, lepaskan USB dan ulangi cold start tanpa streaming Link. Jika gagal, catat pesan persis, API, manifest dan log aplikasi yang relevan. Hilangkan data privat dari bukti yang dibagikan.

### 6.3 PCVR dengan kabel atau Air Link

1. Siapkan PC dengan GPU yang didukung dan driver sesuai. Ikuti [panduan resmi Link dan Air Link](https://www.meta.com/help/quest/509273027107091/). Pasang dan buka Meta Horizon Link, hubungkan Quest 2, periksa kedua controller. Pastikan runtime OpenXR PC yang dipilih aktif dan dapat menjalankan konten VR.
2. Mulai dengan kabel data yang telah diuji bila tersedia. Atur lintasan kabel agar aman. Untuk Air Link, gunakan jaringan lokal stabil dan catat kondisi, lokasi AP serta koneksi PC. Uji kembali bila transport berubah.
3. Setelah persetujuan PCVR, pastikan Windows x64 dan modul yang sesuai backend tersedia. Tinjau OpenXR Standalone, Oculus Touch, API grafis dan indeks scene. Jalankan smoke test di Editor saat Link aktif, kemudian buat player Windows lokal yang disetujui.
4. Pindahkan seluruh folder keluaran termasuk EXE, folder data, DLL dan dependensi. Jalankan EXE di PC setelah koneksi headset aktif. Bukti lulus awal meliputi tampilan stereo dan pelacakan di headset. Tampilan monitor saja tidak cukup. Tidak ada pemasangan APK untuk jalur ini.
5. Jika tampilan hanya muncul di monitor, cek runtime OpenXR aktif, status Link, loader Standalone, log player dan keberadaan simulator desktop. Jika Link tersendat, pisahkan masalah render aplikasi dari encode, jaringan dan decode.

## 7. Checklist pengujian fisik

Semua kotak berikut **belum diuji di headset**. Gunakan satu lembar per perangkat dan versi. Tanda kotak berarti pemeriksaan selesai, bukan otomatis lulus. Isi status **lulus / gagal / terhalang / tidak berlaku** dan bukti pada tabel bagian 9. Setiap tombol yang mendukung ray harus dicoba dengan kedua tangan. Uji Y di kiri sesuai binding. Ulangi setiap kegagalan, termasuk bila hanya muncul pada salah satu controller.

### A. Masuk, navigasi, fokus dan pemulihan

- [ ] A01 · Mulai dari aplikasi tertutup. Kampus dan menu muncul satu kali, tanpa SampleScene, simulator atau dua kamera yang berebut pose.
- [ ] A02 · Periksa stereo, tinggi lantai dan posisi mata saat duduk dan berdiri. Gerakkan kepala, recenter dan lepas/pasang headset. Tidak ada lompatan tinggi atau UI menempel pada rotasi kepala.
- [ ] A03 · Uji baterai dan pose kedua Touch. Arahkan ray kiri dan kanan ke pusat dan tepi tombol. Sorot, tekan dan lepas trigger. Coba grip/select, interaksi dekat Near-Far dan poke pada target pendukung. Tidak ada klik tembus atau aksi ganda.
- [ ] A04 · Uji keenam pilihan utama, Kontrol VR, Kembali, Navigasi, Y kiri, Tutup, pembatalan Ulang dan pembatalan Keluar. Tahan trigger selama perubahan halaman. Satu input tidak boleh memilih tombol pada halaman berikutnya.
- [ ] A05 · Uji stik kiri maju, mundur, menyamping dan berhenti. Uji putar kanan/kiri 30° lalu 45° pada stik kanan. Tidak ada putaran kontinu ganda. Pastikan jeda dan pelepasan stik nyaman.
- [ ] A06 · Uji Kembali ke titik tanpa simpan, penyimpanan di lantai datar, perpindahan ke posisi lain dan kembali. Arah hadap tetap, menu hilang, galat posisi virtual ≤0,05 m bila dapat diukur. Ulangi dengan tujuan virtual terhalang. Harus ditolak. Jangan menaruh penghalang fisik di area bermain.
- [ ] A07 · Jelajahi pintu masuk, jalan, tangga, plang, pagar, panel luar, kabinet, meja, ruang inverter dan dashboard. Periksa akses dari dua arah, tabrakan, keterbacaan, tinggi jangkau dan tidak tersangkut.
- [ ] A08 · Coba kehilangan fokus, suspend/resume, controller tidur lalu aktif, tutup dan buka ulang. Tidak ada tangan tertinggal, kontrol terkunci, lonjakan meter tak terjelaskan atau popup ganda.

### B. Peralatan dan eksplorasi bebas

- [ ] B01 · Buka setiap kelompok informasi di dalam dan luar. Jadikan 66 kelompok dan 10 target panel fase 10 sebagai daftar hitung awal. Catat nama objek, lokasi, tangan dan hasil per target. Judul, isi, fungsi Tutup dan Jelajahi sel sesuai alat. Jika jumlah berbeda, jelaskan perubahan kandidat.
- [ ] B02 · Buka/tutup tiga pintu geser, dua pintu ayun, empat penutup FSC dan satu pintu kabinet. Periksa batas gerak, akses pegangan dan pemulihan posisi. Uji ketika pengguna berdiri dekat.
- [ ] B03 · Uji kabinet baterai, grip, lepas dekat dan jauh dari dock, PASANG, percobaan menutup saat masih digenggam, serta pelepasan ketika berbeban. Interlock memutus keluaran. Memasang kembali mengembalikan kesiapan tanpa membuat baterai menjadi sumber PV.
- [ ] B04 · Pada kontrol inverter lama uji sakelar BATT/PV, AC IN/OUT, tahan daya sekitar satu detik, lepas dini, pindah halaman LCD, naik/turun beban dan pemulihan mode lama. Pastikan tindakan operasional tidak membuka informasi alat secara tidak sengaja.
- [ ] B05 · Trainer hibrida terpisah. Uji 10 fungsi angin, surya, mulai, stop, lampu, beban dummy, tingkat angin, tingkat cahaya, maju 60 s dan reset. Periksa jarum, indikator, SOC, lampu 40 W dan reset SOC 65%. Mode ini tidak mengubah meter inti.

### C. Pembangkitan Jaki

- [ ] C01 · Pilih panel luar dengan grip dan buka Jelajahi sel melalui trigger. Periksa seluruh tombol dari kedua tangan, kenyamanan jarak, ukuran angka dan oklusi oleh tangan.
- [ ] C02 · Pisahkan dan satukan lapisan hingga selesai. Amati kaca, EVA, sel, EVA belakang dan pelindung belakang. Periksa sel tiga dimensi, kontak, n/p dan sambungan.
- [ ] C03 · Telusuri Modul, Foton, Muatan, Arus dan Daya DC. Periksa pembentukan pasangan, pemisahan, arah elektron dan arah arus konvensional. Buka loop, tutup kembali, lalu gelapkan panel. Penanda luar berhenti bila terbuka atau gelap. Nilai MPP tetap diberi makna potensi.
- [ ] C04 · Uji Mulai, Berhenti, Ulangi, Reset, manual dan otomatis. Cek respons siang/malam ketika jam berjalan, status jeda dan perbedaan reset tampilan dengan reset sesi.
- [ ] C05 · Jalankan keenam kombinasi di bawah. Bandingkan label G, suhu sel, V, I dan P kedua array setelah stabil. Pastikan pengaturan bersama diteruskan ke sistem konversi.

| G W/m² | Suhu sel °C | Harapan 1S1P W | Harapan 7S1P W | Aktual 1S1P / 7S1P | Status |
|---:|---:|---:|---:|---|---|
| 0 | 25 | 0 | 0 | ___ | ___ |
| 500 | 25 | 272,50 | 1907,50 | ___ | ___ |
| 1000 | 25 | 545,00 | 3815,00 | ___ | ___ |
| 0 | 50 | 0 | 0 | ___ | ___ |
| 500 | 50 | 245,25 | 1716,75 | ___ | ___ |
| 1000 | 50 | 490,50 | 3433,50 | ___ | ___ |

Harapan mengikuti model fase 04, bukan pengukuran panel kampus. Toleransi pembacaan UI ±0,1 W, ±0,1 V dan ±0,01 A. Pada acuan, Vmp 40,8 V dan 285,6 V, arus sekitar 13,36 A pada masing-masing array. Saat G nol, V, I dan P model nol.

### D. Konversi Dinda dan distribusi

- [ ] D01 · Buka Konversi energi melalui dashboard dan melalui praktikum. Uji pilihan mode, Mulai, Berhenti, Reset semua, Kembali, empat tombol penjelasan, DC, AC, PLN, G dan beban. Pastikan tampilan tidak tertinggal saat panel dipindah kembali.
- [ ] D02 · Cocokkan penanda rute DC kuning dan AC toska, blok bus DC, PWM dan filter. Pastikan grafik dilabeli konseptual. Putus jalur dan periksa perubahan angka, lampu, kipas serta penanda. Bedakan pasokan jaringan dengan injeksi inverter.
- [ ] D03 · Pada acuan 1000 W/m² dan 25 °C dengan baterai terpasang, uji tiga cabang 100/200/300 W. Harapan Pin 545 W, Pac 512,3 W, η 94%, rugi 32,7 W, kurang 87,7 W. Jumlah cabang mengikuti output dengan memperhitungkan pembulatan.
- [ ] D04 · Sisakan 100 W. Harapan Pin sekitar 106,4 W, rugi 6,4 W, daya tak diserap 438,6 W. Dalam 60 detik simulasi, perubahan energi sekitar 1,667 Wh atau 0,001667 kWh. Gunakan selisih meter dan waktu aktual, bukan asumsi waktu reaksi operator. Matikan semua cabang lalu uji G nol. Hasil efisiensi tanpa serapan tidak berlaku.
- [ ] D05 · Di halaman proteksi virtual uji isolator, beban, gangguan sensor DC/AC, reset saat gangguan masih aktif, hapus gangguan, reset breaker, surja dan pemulihan fuse/SPD saat terisolasi. Jangan menerapkan skenario ini pada peralatan fisik.
- [ ] D06 · On-grid 1500 W pada acuan. Selama sekitar 5 detik sinkronisasi, impor melayani kebutuhan. Sesudahnya 3815 W DC, 3662,4 W AC, η 96%, rugi 152,6 W dan ekspor 2162,4 W. Periksa riwayat produksi dan pertukaran.
- [ ] D07 · Tambah 500 W lima kali sampai 4000 W. Impor sekitar 337,6 W, ekspor nol. Kurangi lagi. Buka DC atau AC saat PLN sehat lalu pulihkan. Pada G nol jaringan tetap dapat memasok beban.
- [ ] D08 · Putus PLN. Harapan AC inverter grid-following, impor dan ekspor nol serta defisit sama dengan permintaan. Pulihkan PLN dan periksa tunggu sinkronisasi kembali. Hentikan sistem dan periksa meter tidak bertambah.
- [ ] D09 · Lakukan off-grid → on-grid → off-grid tiga kali. Tidak ada dua mode aktif bersamaan. G/T tetap saat tidak direset. Periksa konsistensi dashboard luar, monitor dalam, alat 3D dan grafik setelah tiap perubahan.

### E. Alur penuh kedua penelitian

- [ ] E01 · Jalankan 13 langkah dari menu sampai ringkasan tanpa bantuan Editor. Coba Lanjut sebelum syarat terpenuhi. Periksa indikator, interaksi, nomor tahap dan tidak ada lompatan karena trigger ditahan.
- [ ] E02 · Keluar dan lanjutkan sebelum masuk on-grid dalam sesi yang sama. Periksa pemandu dapat dipulihkan melalui Panduan VR serta output DC diteruskan tanpa duplikasi model.
- [ ] E03 · Catat ID sesi dan jawaban peserta secara terpisah. Uji konfirmasi Ulang dari awal. G kembali 1000 W/m², suhu 25 °C, kedua mode berhenti dan meter sesi kembali nol. Pastikan peserta berikut tidak melihat data sebelumnya.
- [ ] E04 · Konfirmasi keluar di player, buka ulang dan cek cold start. Uji sesi 20–30 menit. Hentikan bila pelacakan atau kenyamanan terganggu.

## 8. Profiling fisik dan kriteria penerimaan

**Pisahkan tiga sumber bukti.** Fase 09 di Editor Windows DX11, Game View 645 × 315, menghasilkan 2930/2957/2980 draw call pada menu/off-grid/on-grid setelah optimasi, turun 455 per kondisi. Pengulangan kedua menghasilkan 22,84/29,96/27,26 FPS dan p95 99,28/43,46/63,52 ms. FPS menurun terhadap baseline dan terdapat lonjakan. Jangan menyalin angka tersebut ke hasil headset. Tidak tersedia pengukuran player PCVR atau Android pada fase ini.

### Protokol

1. **Kunci kondisi.** Pakai ID kandidat dan versi aset tetap, dua controller, posisi awal serta rute sama. Catat refresh yang diminta dan aktual, skala render, resolusi per mata, kualitas URP, tingkat baterai, suhu awal bila tersedia, metode koneksi, kabel/jaringan dan apakah sesi direkam. Verifikasi 72 Hz benar-benar aktif. Jika berbeda, dokumentasikan frekuensi dan gunakan anggaran 1000/Hz untuk analisis tambahan.
2. **Pisahkan diagnosis dari penerimaan.** Setelah build diizinkan, pakai Development Build dan [Unity Profiler](https://docs.unity3d.com/6000.3/Documentation/Manual/profiler-profiling-applications.html) untuk diagnosis. Hubungkan ke proses player yang benar, bukan Editor. Gunakan Timeline CPU, Rendering, Memory, Physics, UI serta GPU bila backend mendukung. Matikan Deep Profile untuk pengambilan baseline. Jangan mencampur sesi dengan profiler berat dan versi rilis.
3. **Standalone.** Gunakan [OVR Metrics Tool](https://developers.meta.com/vr/documentation/unity/ts-ovrmetricstool/) bila tersedia untuk mengamati FPS aplikasi, refresh, waktu CPU/GPU, utilisasi, dropped/stale frames, termal dan level kinerja yang tersedia. Pisahkan sesi dengan kabel debugging dari sesi pemakaian mandiri. Jika sensor tertentu tidak tersedia, tulis “tidak tersedia”. Pantau RAM proses melalui profiler atau `adb -s SERIAL shell dumpsys meminfo ID_PAKET` di awal dan akhir di luar interval pengukuran utama.
4. **PCVR.** Ukur proses EXE dengan Unity Profiler untuk diagnosis dan overlay performa runtime Link untuk kondisi headset. Pisahkan waktu CPU main/render thread, GPU PC, compositor, FPS aplikasi, frame sintetis, latensi encode, jaringan dan decode jika tersedia. Jangan menilai render PC dari beban decoder Quest atau dari FPS monitor.
5. **Pengulangan.** Usulan protokol tim: tiga cold start per kandidat (aplikasi benar-benar ditutup), ukur waktu dari buka sampai menu bisa ditekan. Untuk rute performa, pemanasan 60 detik lalu minimal 60 detik per titik P1–P6, tiga putaran. Gunakan sesi baru 20–30 menit untuk stabilitas. Dokumentasikan jeda, urutan dan kondisi termal. Bandingkan hasil antarjalur secara terpisah.
6. **Hitung per segmen.** FPS rata-rata = jumlah frame aplikasi / durasi, p95 dan p99 dari distribusi waktu frame mentah, bukan rerata FPS per detik. P95 menyatakan waktu yang tidak dilampaui 95% frame. Catat maksimum, jumlah frame >13,89 ms, dropped/stale frames dan reproyeksi. Jangan menjumlahkan waktu CPU dan GPU yang saling tumpang tindih. Bila hanya ada rerata per detik, tandai persentil frame belum tersedia.
7. **Kriteria usulan.** Pada 72 Hz, target aplikasi 72 FPS stabil, p95 ≤13,89 ms, tanpa freeze, crash, kehilangan input menetap atau pola frame hilang berulang. Tinjau p99, puncak, panas dan penurunan performa akhir sesi. Nilai tinggi pada compositor saja belum cukup. Tunda penelitian jika reproyeksi menutupi frame aplikasi rendah atau peserta tidak nyaman. Tetapkan ambang lanjutan bersama tim sebelum mengukur.

| ID | Beban uji yang diulang | Fokus diagnosis |
|---|---|---|
| P1 | Diam di pintu masuk, lihat gedung dan pagar, putar kedua arah | Draw call, SetPass, triangle, bayangan, culling dan aliasing |
| P2 | Jalan ke panel luar dan buka popup | CPU fisika/ray, collider, lonjakan pembukaan pertama, keterbacaan |
| P3 | Pecah lapisan, lihat sel, ubah G/T dan sakelar | GPU transparansi, UI rebuild, GC, respons marker |
| P4 | Masuk ruang alat, buka pintu, kabinet dan trainer | Occlusion, overdraw, memori tekstur, collider bergerak |
| P5 | Off-grid aktif 600 → 100 W, proteksi dan grafik | Waktu script, Canvas, waveform, meter, GC dan konsistensi |
| P6 | On-grid sinkron, ekspor → impor, gangguan → pulih | Arah penanda, waktu frame saat transisi, UI dan status |
| P7 | Praktikum 13 langkah, reset berulang, suspend/resume dan sesi panjang | Stabilitas, suhu, memori awal/akhir, input, keluhan dan pemulihan |

**Jika gagal:** cari segmen buruk dahulu. Bila main/render thread berat, pisahkan submission, Canvas, fisika dan GC. Bila GPU berat, periksa resolusi, overdraw, shadow pass dan material. Bila memori tumbuh, bandingkan snapshot sebelum dan sesudah reset. Fase 09 menandai tekstur Reference, ApprovedSiteMap, Interior3 dan Interior1. Jangan mengubah kualitas global atau menggabungkan alat interaktif. Setiap eksperimen optimalisasi berikutnya perlu keputusan tersendiri dan uji A/B dengan rute yang sama.

## 9. Formulir kosong siap pakai

Duplikasi per kandidat. Simpan log performa, hasil kontrol dan data peserta secara terpisah. Jangan menggunakan angka acuan sebagai hasil aktual.

| Keterangan | Isi oleh penguji |
|---|---|
| Penguji / tanggal / kode unit / firmware | ___ |
| Metode, PC, GPU, runtime, kabel atau jaringan | ___ |
| ID kandidat, hash, tipe build dan profil | ___ |
| Refresh aktual, resolusi, render scale dan level kualitas | ___ |
| Baterai awal/akhir, waktu pemanasan dan durasi | ___ |
| Kondisi G/T, beban, posisi, sesi dan bukti | ___ |

| ID kasus | Tangan | Masukan / kondisi | Harapan | Aktual | Status | Bukti / bug / uji ulang |
|---|---|---|---|---|---|---|
| ___ | ___ | ___ | ___ | ___ | ___ | ___ |

| Segmen / putaran | FPS aplikasi | Frame ms rata-rata / p95 / p99 / maks | CPU / GPU ms dan % | Frame hilang / sintetik | RAM / GC | Draw / triangle | Termal / keluhan |
|---|---|---|---|---|---|---|---|
| ___ | ___ | ___ | ___ | ___ | ___ | ___ | ___ |

Waktu menu siap cold start 1 ___ s · 2 ___ s · 3 ___ s. Setiap kegagalan memuat langkah reproduksi, frekuensi, kondisi awal, dampak, lampiran, pemilik dan versi retest. Cantumkan “belum diuji” bila tidak ada pengamatan.

## 10. Prioritas sebelum pengambilan data penelitian

| Prioritas | Masalah | Penanggung jawab usulan dan bukti penutupan |
|---|---|---|
| P0 | Perubahan lokal belum diamankan dan SampleScene masih dirty | Bersama. Salinan dapat dipulihkan, seluruh pasangan script/.meta ada, identitas dan hash kandidat dicatat, entry terbukti di instalasi bersih. |
| P0 | Metode, akses headset dan build belum disetujui | Bersama. Pilihan tercatat, dua Touch terhubung, artefak terpasang di jalur pilihan. Bila PCVR pilih PC kompatibel, selesaikan runtime dan modul Windows dahulu. |
| P0 | Performa dan kenyamanan belum dibuktikan | Bersama. Tutup kegagalan kritis kontrol, pelacakan, tampilan stereo dan rute. Lampirkan profil fisik, cold start dan sesi panjang. Jangan memakai hasil Editor sebagai kelulusan. |
| P0 | Validasi ahli dan instrumen belum selesai | Pembimbing dan kedua peneliti. Gunakan formulir fase 10 bagian 7–9. Peroleh persetujuan, tindak lanjuti revisi dan lakukan pilot sebelum data formal. |
| P1 | Prediksi, alasan dan skor belum tersimpan secara otomatis | Jaki mencatat G, T, V/I/P dan mekanisme sel. Dinda mencatat Pin/Pac, rugi, pembatasan dan arah pertukaran. Gunakan dua lembar terpisah dengan ID sesi anonim yang sama, catat sebelum reset. Jika pencatatan manual tidak disetujui, tunda pengambilan data. |
| P1 | Parameter asumsi dan risiko interpretasi | Kedua peneliti bersama ahli materi. Verifikasi datasheet atau pertahankan label asumsi. Jangan mengartikan Vmp tetap, animasi PWM, SOC trainer atau kapasitas dua array berbeda sebagai pengukuran lapangan. |
| P1 | Regresi NAV-01, oklusi, akses alat dan sisa data | Bersama. Simpan bukti A–E, catatan pengecualian dan retest per versi. Naikkan ke P0 bila menghalangi tugas atau mengubah hasil penelitian. |

**Keputusan akhir penguji:** lanjut pilot / revisi dan uji ulang / tunda ___ · Bukti ___ · Disetujui oleh ___ · Tanggal ___. Semua pengujian fisik, jawaban ahli dan data responden tetap belum diisi. Proyek saat ini siap untuk persiapan teknis dan demonstrasi Editor, belum dinyatakan siap untuk penelitian formal di Quest 2.
