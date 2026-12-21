# Fase 08 · Antarmuka dan kenyamanan VR PLTS ITPLN

## Tujuan dan cara pakai

Satu aplikasi pada `Assets/Scenes/ITPLNCampusPLTS.unity`. Acuan [kesiapan headset](PHASE_02_VR_STABILITY.md), [kebutuhan B01–B07](PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md) dan [integrasi](PHASE_07_APPLICATION_INTEGRATION.md). Tidak ada penggantian lingkungan, model PV, inverter, jaringan, persamaan atau meter energi.

1. Menu utama menawarkan **Praktikum** untuk 13 tahap, **Eksplorasi bebas** untuk alat dan **Ulang dari awal** untuk sesi baru. Pilih **Kontrol VR** untuk membaca fungsi ray, trigger dan grip. Pilih **Navigasi** untuk mengatur putaran atau menyimpan titik berdiri.
2. Arahkan ray sampai tombol terang. Tekan lalu lepas trigger. Gunakan grip untuk memilih alat. Y pada controller kiri memanggil menu saat popup tertutup. Saat popup terbuka, Y menjalankan tindakan tutup atau kembali. Alternatif di lingkungan adalah Solar Lab → Pilih Sistem → Panduan VR. Menu tidak menghentikan waktu simulasi secara global.
3. Stik kiri untuk bergerak, stik kanan ke samping untuk putaran bertahap. Putaran awal 30°, pilihan 45°, jeda input 0,5 detik, tanpa rotasi balik 180° otomatis. Pilihan berlaku selama sesi. Periksa binding di perangkat sebelum pengambilan data.
4. Gunakan **Simpan titik** saat berdiri di lantai rata di lokasi yang ingin dikunjungi kembali. Dari lokasi lain pilih **Kembali ke titik**. Permintaan menggunakan TeleportationProvider XRI dengan MatchOrientation.None supaya orientasi pengguna dipertahankan. Hanya satu titik lokal per sesi. Tidak ada area teleport bebas.
5. **Kembali** menutup pengaturan. **Tutup** menyingkirkan informasi alat. **Keluar** meminta konfirmasi sebelum Application.Quit pada player atau keluar Play Mode di Editor. **Ulang dari awal** juga meminta konfirmasi. Reset lokal pada panel dan Reset semua di dashboard tetap mengikuti [fase 05](PHASE_05_JAKI_PHOTOVOLTAIC.md) dan [fase 06](PHASE_06_DINDA_ENERGY_CONVERSION.md).

## Temuan dan perubahan

Semua path berikut relatif terhadap `Assets/PLTS/SolarLearning/`. Perubahan dibuat saat runtime tanpa menulis scene, prefab, input asset atau material bersama.

| Area | Implementasi |
|---|---|
| Menu dan petunjuk | `CampusLearningJourney.cs` memisahkan panduan controller, kenyamanan gerak dan pilihan belajar. Dua baris kontrol menggunakan tombol utama 211–213 × 61 unit Canvas dengan jarak vertikal 11 unit. Ada dialog konfirmasi dan tombol kembali. |
| Progres dan umpan balik | Tahap xx/13, petunjuk tindakan, status Menunggu/Lanjut serta panjang pita berdasarkan langkah terpenuhi. Warna tombol berubah saat diarahkan, ditekan dan dinonaktifkan. Indikator tahap tidak menggantikan label. |
| Informasi alat | `EquipmentInfoPopup.cs` dan `VrComfort.cs` memakai Canvas World Space lama. Orientasi mendatar mengikuti arah horizontal saat dibuka, tidak terus mengikuti kepala. Informasi alat diposisikan lebih rendah (18% jarak), papan utama 8%. Jarak awal 1,35 m, disesuaikan sampai minimum 0,85 m bila SphereCast pusat mendeteksi penghalang. Pada headset, skala lokal 0,00136 × jarak agar ukuran sudut relatif stabil. Ini tidak menjamin semua sudut bebas oklusi. |
| Tipografi | `VrPresentation` dalam `VrComfort.cs` menyatukan kontras, warna dan respons tombol. Judul popup 21–31, isi 20–26, label praktikum dinamis umumnya minimal 18 unit TMP. Ukuran ini harus dinilai secara stereo, karena ukuran font pada Canvas bukan ukuran tampak di headset. |
| Pembangkitan | `PhotovoltaicLab.cs` memusatkan kembali papan ketika tampilan sel dibuka, memakai penyesuaian ukuran teks dan menandai potensi DC. `SolarMonitoringUI.cs` memakai istilah iradiansi dan kode warna terminal. |
| Konversi | `EnergyConversionLab.cs`, `InverterWaveformGraphic.cs`, `OnGridUI.cs` membedakan DC, PWM, AC, daya hilang dan daya tak diserap. Keterangan gelombang tetap ilustrasi lambat. Istilah tombol utama dan status diseragamkan ke bahasa Indonesia. |
| Aliran daya | `EnergyFlowAnimation.cs` mewarnai rute dan penanda per renderer melalui MaterialPropertyBlock. Penentuan arah, daya dan kondisi aktif tetap mengikuti model lama. |
| Kenyamanan | `VrComfort.cs` dan .meta baru. Audit sebelum perubahan menemukan SnapTurnProvider 45°, jeda 0,5 s dan putaran balik aktif, ContinuousTurnProvider serta TeleportationProvider, tanpa tujuan TeleportationArea/Anchor standar. Pengelola input Starter Assets diarahkan ke snap. Tidak ada perubahan permanen pada rig. |

### Legenda

| Warna | Arti |
|---|---|
| Kuning #FFCB58 | DC dari panel atau masukan inverter |
| Toska #46E0D4 | AC keluaran, bus serta distribusi |
| Ungu muda | PWM konseptual |
| Koral #FF8E7E | Rugi konversi |
| Biru abu-abu | PV yang tidak diserap |

Warna muatan pada model sel mengikuti legenda elektron/hole fase 05. Warna itu menjelaskan pembawa muatan, terpisah dari legenda aliran daya sistem.

### Batas teleportasi

Penyimpanan memeriksa lantai di bawah posisi horizontal kamera dalam rentang ±0,24 m terhadap tinggi origin, normal vertikal minimal 0,98 dan tanpa Rigidbody. Ruang berdiri diperiksa dengan kapsul radius 0,30 m dan tinggi acuan minimum 1,95 m. Sebelum kembali, collider lantai harus sama, titik masih dalam toleransi 0,03 m dan ruang tidak terhalang. Trigger dan rig diabaikan untuk pemeriksaan ruang. Tidak ada klaim pemeriksaan batas ruang fisik Quest atau validasi seluruh lintasan. Gunakan area bermain fisik yang lapang.

## Pengujian Editor

Unity 6000.3.27f2, Windows DX11. Probe sementara menjalankan event UI di Play Mode, memberi jeda render antarhalaman, memeriksa TMP isTextOverflowing serta mengarahkan TrackedDeviceGraphicRaycaster dari kamera aktif ke pusat kontrol. Hit pertama atau induknya harus sesuai dengan Button sasaran. Uji ini tidak menekan trigger fisik.

Percobaan pertama berakhir setelah langkah 10 sebelum hasil akhir terekam. Penyebab tidak terkonfirmasi. Pengulangan memakai waktu simulasi sebagai acuan tunggu. Sesi 278d7046b8 menyelesaikan seluruh alur. Pemeriksaan gambar Game View menemukan model tangan simulator menutupi sebagian teks walaupun tidak ada laporan overflow TMP. Menu tanpa perangkat XR aktif kemudian dinaikkan sebesar 0,316 × jarak dari tinggi kamera dan menggunakan skala 0,00120 × jarak. Penyesuaian ini hanya untuk menu desktop. Label tombol dibatasi hingga 23 unit TMP.

| Uji | Hasil Editor |
|---|---|
| Menu dan dialog | Kontrol VR → Navigasi, kembali, pembatalan Keluar dan pembatalan Ulang dari awal berhasil. Konfirmasi keluar menghentikan Play Mode pada uji terpisah. |
| Putaran | Tombol 45° menghasilkan pesan aktif, lalu pilihan 30° dipanggil. Sudut rotasi aktual dengan stik belum diukur. |
| Teleportasi | Kembali sebelum menyimpan ditolak dengan petunjuk. Titik awal berhasil disimpan dan perintah kembali dipanggil di titik yang sama. Perpindahan dari lokasi berbeda, tujuan yang kemudian terhalang dan kenyamanan harus diuji lagi. |
| Ray sintetis | 16/16 pusat kontrol sesuai pada sesi 278d7046b8. Sampel terdiri atas enam tombol menu, dua dialog, empat navigasi, dua fotovoltaik/progres serta dua konversi. |
| Regresi pembangkitan | Pada 500 W/m², 25 lalu 50 °C menghasilkan 272,5 dan 245,25 W. Kembali ke 1000 W/m², 25 °C menghasilkan 545 W. |
| Regresi konversi | Off-grid 512,3 W lalu 100 W, ekspor 2162,4 W lalu impor 337,6001 W. Saat jaringan diputus, defisit 4000 W. Sesuai fase 07 dalam toleransi 0,1 W. |
| Progres dan reset | Ringkasan 13/13 tercapai. Ulang dari awal dikonfirmasi. Meter impor dan energi off-grid nol, kedua mode berhenti. |

### Regresi setelah penyesuaian menu

Sesi akhir ec80ea802f pada Play Mode kembali mencapai 13/13, ray 16/16 dan nol laporan overflow dari komponen TMP aktif yang disampel di popup. Jarak lurus dari kamera ke pusat menu desktop sekitar 1,416 m termasuk offset vertikal. Pemeriksaan Game View memperlihatkan menu di atas posisi awal controller. Model tangan atau ray tetap dapat melintas ketika digerakkan. Hasil PV, konversi, defisit serta reset sesuai tabel di atas. Pemeriksaan git diff --check untuk folder SolarLearning tidak menemukan masalah spasi.

## Pemeriksaan yang masih memerlukan perangkat

Daftar perangkat ADB SDK Unity kosong. Tidak ada build atau perubahan platform. Uji Quest 2 fisik masih diperlukan sebelum menyimpulkan keterbacaan dan kenyamanan.

- Periksa label, legenda dan kontras di kedua mata saat berdiri dan duduk. Periksa setiap popup panjang, terutama dekat dinding dan dengan tangan di depan panel. Bila objek menutupi teks, tutup dan buka kembali dari ruang lebih lapang.
- Periksa ray kiri/kanan, trigger, grip, Y dan interaksi saat tombol ditahan. Pastikan input tidak aktif ganda dan tidak berbenturan dengan tombol perangkat lain.
- Uji putaran 30°/45° dan teleportasi kembali dari lokasi lain. Periksa tinggi lantai, arah hadap, pintu yang menutup dan ruang kepala. Ukur kenyamanan dan waktu frame. Belum ada validasi untuk semua permukaan atau sistem batas ruang fisik.
- Jalankan ulang praktikum dan eksplorasi bebas pada jalur distribusi yang dipilih. Periksa tombol keluar di player. Status lulus Editor tidak membuktikan kesiapan sidang pada headset.
