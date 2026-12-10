# Simulasi PV dan inverter — ITPLNCampusPLTS

Implementasi 3 Desember 2026. Scene: `Assets/Scenes/ITPLNCampusPLTS.unity`.

## Audit dan konfigurasi

- Unity 6000.3.27f2, URP 17.3, XR Interaction Toolkit 3.5.1, Input System 1.20.1.
- XR Origin, simulator desktop, Near-Far Interactor, Poke Interactor, dan XRUIInputModule sudah tersedia.
- Kabinet `OffGridCabinet` sudah mempunyai `InverterSimulation`, sakelar BATT/PV/AC OUT/AC IN, indikator beban dan motor. Simulasi sebelumnya menggunakan permintaan beban; irradiance/suhu belum terhubung.
- Sistem baru memakai panel bernama `Solar Panel - Select for information` di atas area kabinet (sekitar 9.28, 2.66, 7.77), sakelar PV, inverter, AC OUT, dan indikator beban yang sudah ada.
- Garis energi adalah overlay jalur pembelajaran yang menghubungkan titik-titik tersebut, bukan klaim survei rute kabel aktual atau diagram pengawatan instalasi tersertifikasi.
- Tidak ditambahkan baterai, SCC, atau komponen listrik lain. Baterai yang sudah ada tetap di scene; kontribusi energi baterai tidak dimodelkan dalam latihan PV. Tombol **INVERTER LAMA** mengembalikan status sakelar dan daya inverter sebelum latihan.

## Model dan batasannya

`Pdc = Pstc × G / 1000 × max(0, 1 + gamma × (Tcell − 25)) × derating`.

- Kapasitas 545 Wp dan Vmp 40.8 V memakai label Jinko JKM545M-72HL4-V yang diberikan pengguna.
- Default hanya **1 panel seri × 1 string paralel** untuk latihan, bukan jumlah total kapasitas PLTS kampus. Dapat diubah lewat Inspector.
- Gamma = **−0.004/°C**, setara −0.4%/°C: asumsi simulasi, bukan koefisien datasheet yang sudah diverifikasi.
- G adalah irradiance **pada bidang panel**, 0–1400 W/m²; bukan nilai intensity Unity Light. Suhu sel −20 sampai 100°C. Model tidak menghasilkan daya negatif.
- Vmp dijaga pada nilai referensi × panel seri. Arus = Pdc/Vdc. Tidak digunakan koefisien tegangan atau model I–V yang belum diketahui.
- Otomatis: envelope sinus deterministik dari pukul 06–18, maksimum 1000 W/m², transmission 1, 180 detik nyata per 24 jam simulasi. Ini bukan perhitungan ephemeris/geografis atau cuaca nyata.
- Termal: target `Tamb + (NOCT−20) × G/800`, diikuti respons orde satu. Default Tamb 28°C, NOCT 45°C dan konstanta waktu 12 detik adalah asumsi yang bisa diubah.
- Inverter: efisiensi tetap 94%, batas AC 3000 W, 230 V, 50 Hz, rentang DC 20–500 V, semuanya asumsi model karena nameplate inverter belum tersedia. AC = DC terserap × efisiensi. Jika rating membatasi, DC terserap dikurangi; daya PV tersedia tetap ditampilkan terpisah.
- DC tidak valid, gelap, PV terputus, AC OUT terputus, atau Stop → tidak ada daya AC. Keluaran pulih saat matahari kembali jika Start masih aktif.
- Energi dashboard = integral daya AC terhadap **detik nyata yang berjalan**, bukan pengali waktu matahari, dalam kWh. Grafik menyimpan sekitar 60 detik nyata (150 sampel, interval 0.4 detik).
- PWM dan gelombang AC adalah diagram animasi ternormalisasi yang diperlambat. Tahap DC-link, switching dan filter adalah visualisasi konseptual, bukan simulasi rangkaian transien/THD atau osiloskop 50 Hz.
- Parameter matahari tidak melakukan ray-traced shading antarbangunan/panel. Efek sinar menunjukkan arah visual; iluminasi URP dan G tetap merupakan besaran berbeda.

## File dibuat

Script runtime di `Assets/PLTS/SolarLearning/`:

| File | Fungsi |
|---|---|
| SolarPanelSimulation.cs | Rumus daya, tegangan MPP sederhana, arus dan konfigurasi seri/paralel |
| SolarIrradianceController.cs | Jam otomatis/manual, irradiance dan arah/intensitas matahari |
| PanelTemperatureController.cs | Suhu manual dan model termal NOCT |
| SolarSimulationSystem.cs | Start/Stop/Reset, koordinasi model, integrasi energi |
| SolarMonitoringUI.cs | Pengikatan tombol/slider, pengukuran, status dan histori |
| SolarHistoryGraph.cs | Grafik uGUI dengan buffer tetap 150 sampel |
| InverterWaveformGraphic.cs | Diagram PWM dan AC terfilter |
| EnergyFlowAnimation.cs | Pulsa DC/AC di sepanjang waypoint |
| SolarIlluminationVisual.cs | Sinar matahari dan indikator penerimaan panel |

Material DC gold energy, AC cyan energy, Monitoring stand serta metadata Unity di folder yang sama. Semua material dibuat lokal tanpa mengubah material panel lama.

Script editor/in-memory di `AgentScripts/`:

- `BuildSolarLearningStation.cs`: pemasangan station, UI, visual, dan referensi. Untuk pembangunan baru: jalankan Build, AddLegacyControl, lalu RepairGraphics; **jangan menjalankan Build lagi pada scene yang sudah terpasang**.
- `VerifySolarLearning.cs`: uji numerik, kontrol UI, ray VR/desktop, slider drag, sakelar lama, aliran, grafik, energi, dan pemulihan mode lama.
- `CaptureSolarAutomaticRun.cs`: uji otomatis 45 detik dengan data aktual yang dihitung model.
- `CaptureSolarPreview.cs`: gambar dashboard saat model otomatis benar-benar berjalan dan gambar overlay aliran DC/AC pada kabinet yang ada.

## File dimodifikasi

- `Assets/PLTS/OffGridCabinet/InverterSimulation.cs`: menambahkan mode PV opsional dan pengukuran DC/AC yang terhubung, rating/efisiensi Inspector, serta pemulihan kontrol lama. Nama/class lama tetap dipakai; tidak dibuat `InverterSimulation` kedua.
- `Assets/Scenes/ITPLNCampusPLTS.unity`: station, dashboard World Space, penyangga, waypoint dan pulsa, referensi model, pengaturan UI mouse/XR.
- Scene copy sebelum pemasangan tersimpan di `Backups/SolarLearning/Before-*.unity`.
- Laporan validasi di folder ini; gambar hasil di `Screenshots/SolarLearning/`.

## Referensi Inspector

**Sudah dihubungkan otomatis; tidak perlu drag-and-drop tambahan.**

- `Solar Learning Station` / SolarSimulationSystem: Panel, Sunlight, Temperature pada root, InverterSimulation pada OffGridCabinet, Monitoring pada Canvas anak.
- SolarIrradianceController.sun → Directional Light.
- OffGridCabinet.solarSource → SolarPanelSimulation pada station.
- SolarMonitoringUI → semua tombol, dua slider, tiga grafik, enam indikator tahap, teks pengukuran/status/asumsi.
- Dua EnergyFlowAnimation → system, material, LineRenderer, waypoint dan 16 pulsa masing-masing.
- SolarIlluminationVisual → panel anchor, system, tiga ray, indikator penerimaan.
- Canvas → World Space, kamera XR, TrackedDeviceGraphicRaycaster serta GraphicRaycaster untuk mouse. Memakai EventSystem/XRUIInputModule yang sudah ada; Near-Far UI diaktifkan.

Jika memindahkan kabel/peralatan, sesuaikan waypoint overlay pada anak station. Jika mengganti tipe panel atau inverter, ubah parameter model; jangan menganggap default sebagai rating instalasi.

## Cara menjalankan

1. Buka scene ITPLNCampusPLTS, tekan Play.
2. Cari papan **SOLAR LAB / LIVE SIMULATION** di depan halaman PV, posisi sekitar **(8.25, 1.85, 0.45)**, menghadap ke arah luar/sisi −Z. Papan berada di kanan area gerbang, bukan di dalam laboratorium.
3. Pilih **MANUAL**, lalu **START**. Start mengaktifkan jalur PV/AC OUT pada mode latihan.
4. Geser slider G dan suhu; nilai panel, inverter, waveform, dan aliran energi langsung menyesuaikan.
5. Pilih **AUTOMATIC** untuk waktu/matahari bergerak serta suhu mengikuti model termal. Slider dinonaktifkan sampai kembali ke Manual.
6. **STOP** menghentikan penyaluran AC dan kemajuan waktu, tetapi tetap menampilkan potensi panel untuk kondisi yang dipilih. **RESET** mengosongkan grafik/energi dan kembali ke manual 1000 W/m², 25°C dalam keadaan berhenti.
7. **INVERTER LAMA** mengakhiri latihan dan memulihkan kontrol inverter sebelumnya. Klik START untuk kembali ke latihan PV.

## Uji VR dan desktop

- Gunakan rig/controller yang sudah ada. Arahkan ray Near-Far ke tombol, gunakan UI Select. Untuk slider, tahan UI Select pada handle lalu drag sepanjang track; lepaskan setelah mencapai nilai yang diinginkan.
- Poke tersedia melalui interactor proyek; penggunaan ray sudah diperiksa melalui TrackedDeviceGraphicRaycaster. Konfirmasi perilaku fisik poke, jangkauan, dan keterbacaan pada headset target tetap diperlukan.
- Untuk desktop: Play, gunakan simulator/WASD menuju papan, lalu gunakan klik kiri dan drag UI. Jika simulator sedang menangkap mouse untuk look/manipulasi perangkat, beralih ke mode interaksi UI/kursor simulator terlebih dahulu.
- Uji sakelar fisik PV dan AC OUT: keduanya harus memutus aliran/daya dashboard.
- Tidak dibuat VRInteractionController tambahan; UI terhubung langsung ke sistem XR yang tersedia.

## Uji produksi yang dapat diulang

Gunakan default 1S×1P, gamma −0.004, derating 1, efisiensi 0.94, rating 3000 W.

| G (W/m²) | Suhu sel (°C) | DC (W) | AC (W) |
|---:|---:|---:|---:|
| 1000 | 25 | 545.00 | 512.30 |
| 500 | 25 | 272.50 | 256.15 |
| 1000 | 50 | 490.50 | 461.07 |
| 0 | 25 | 0 | 0 |

Rating AC dapat diuji dengan mengubah solarRatedAcWatts menjadi 200: keluaran harus 200 W maksimum dan DC terserap tidak melebihi PV tersedia. Kembalikan ke 3000 setelah pengujian.

## Hasil verifikasi

Lihat `RuntimeValidation.txt` dan `SustainedRun.txt`. Uji memakai Play Mode dengan frame benar-benar berjalan, event tombol UI, raycast mouse dan tracked VR, serta drag slider, bukan hanya gambar UI. Pengujian belum dilakukan dengan headset/controller fisik.

Uji otomatis 45 detik menghasilkan 110 sampel; pada sekitar pukul 12 simulasi: G 1000 W/m², Tcell 54.8°C, dan AC 451.2 W. Penurunan terhadap STC berasal dari model temperatur, bukan noise acak. Pengamatan dilanjutkan sampai malam dan keluaran menjadi nol. Gambar `AutomaticNight.png` menunjukkan transisi sore–malam; `Dashboard.png` menunjukkan operasi siang.

Warning lama yang terdeteksi: BoxCollider dengan scale negatif pada `Environment detail pass 20261125/Entrance connection paving`. Ini bukan dari sistem simulasi baru; geometri tersebut tidak diubah oleh pekerjaan ini.
