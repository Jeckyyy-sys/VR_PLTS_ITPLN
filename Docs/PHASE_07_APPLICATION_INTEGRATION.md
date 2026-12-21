# Fase 07 · Integrasi aplikasi VR PLTS ITPLN

## Keputusan integrasi

Satu aplikasi dibuka melalui `Assets/Scenes/ITPLNCampusPLTS.unity`, urutan pertama aktif di `ProjectSettings/EditorBuildSettings.asset`. SampleScene tetap tersedia sebagai referensi. Fase ini tidak menulis scene, prefab, pengaturan XR atau build. Acuan [audit](FULL_PROJECT_AUDIT.md), [kesiapan VR](PHASE_02_VR_STABILITY.md), [B01–B05](PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md), [model](PHASE_04_SIMULATION_VALIDATION.md), [Jaki](PHASE_05_JAKI_PHOTOVOLTAIC.md) dan [Dinda](PHASE_06_DINDA_ENERGY_CONVERSION.md).

## Alur penggunaan

Saat masuk ke kampus, baca Panduan VR. Arahkan ray, gunakan Select/grip untuk memilih alat dan UI Press/trigger untuk tombol sesuai binding controller. Gunakan stik untuk bergerak dan berputar. Tutup panel sebelum berpindah posisi. Tidak perlu berpindah scene atau aplikasi.

- **Eksplorasi bebas** memberi akses langsung ke informasi alat, Jelajahi sel, Solar Lab dan kontrol lama. Buka kembali panduan lewat Solar Lab → Pilih Sistem → Panduan VR. Trainer hibrida tetap latihan tersendiri di lingkungan yang sama.
- **Praktikum** memulai sesi dari kondisi reset. Tutup petunjuk pertama, amati peralatan lalu pilih salah satu panel luar. Tekan Jelajahi sel. Indikator Menunggu berubah ke Lanjut saat kondisi tahap terpenuhi. Menekan Lanjut memeriksa ulang keadaan, bukan sekadar menambah penghitung.
- **Lanjut praktik** kembali ke target terakhir dalam sesi runtime. Bila simulasi dihentikan saat meninggalkan halaman, pilih kembali mode dan Mulai. Jika baterai belum siap, kembali ke kabinet dan pasang kedua baterai. **Ulang dari awal** memulai sesi baru dan menghapus meter Solar Lab. Reset di dalam submodul tetap mengikuti fungsi masing-masing fase.

| Langkah | Aktivitas dan umpan balik |
|---|---|
| 01 | Kenali fungsi panel, inverter dan beban. Pilih panel dan buka tampilan sel. |
| 02 | Pisahkan lapisan modul sampai animasi selesai. |
| 03–05 | Pilih Foton, Muatan dan Arus secara berurutan. Untuk arus gunakan rangkaian tertutup dan animasi aktif. |
| 06–07 | Pilih Daya DC. Bandingkan 500 W/m² pada suhu sel 25 dan 50 °C. |
| 08 | Kembalikan 1000 W/m² dan 25 °C. Ke inverter menampilkan dashboard konversi pada posisi popup. |
| 09 | Mulai off-grid dengan tiga beban aktif. Pilih Inverter untuk melihat blok dan gelombang. |
| 10 | Matikan dua cabang agar hanya beban 100 W tersisa. Amati penurunan serapan DC. |
| 11 | Pilih On-grid, Mulai, tunggu sinkronisasi dengan kebutuhan 1500 W hingga surplus diekspor. |
| 12 | Naikkan kebutuhan ke 4000 W dan amati pembalikan arah daya. |
| 13 | Pilih Beban, putuskan PLN, lalu Selesai saat beban kekurangan daya dan impor serta AC inverter nol. Baca ringkasan. |

## Kode dan data

Path relatif terhadap `Assets/PLTS/SolarLearning/`.

- `CampusLearningJourney.cs` dan metadata Unity baru. Koordinator memasang menu, tombol masuk kembali, indikator, validasi, ringkasan dan ID sesi anonim. Log Editor berawalan [PLTS] merekam sesi, versi aplikasi, waktu Unity, langkah, G, suhu, potensi PV, AC, impor dan ekspor saat lanjut.
- `EquipmentInfoPopup.cs` menyambungkan panduan setelah inisialisasi dan meneruskan pemilihan panel. Popup alat tetap digunakan. Panel lain tidak menimpa papan saat praktikum aktif.
- `PhotovoltaicLab.cs` mengekspos status tampilan, lapisan, tahapan dan rangkaian yang sudah ada. Tidak membuat ulang model sel.
- `EnergyConversionLab.cs` berbagi ruang menu dengan Panduan VR. Papan yang sama dipindahkan sementara ke Canvas popup dan dikembalikan ke dashboard ketika ditutup. Hanya satu pengendali konversi.
- `SolarSimulationSystem` tetap pemilik kondisi lingkungan. `SolarPanelSimulation` untuk 1S1P dan 7S1P memakai model yang sama dengan konfigurasi berbeda. Jalur inverter membaca DC dari array masing-masing. Pergantian mode menghentikan penyaluran sebelumnya tanpa menyalin kWh antarmode. Baterai hanya interlock. Tidak ada kalkulator daya atau meter baru di koordinator.

## Hasil pengujian aktual

Unity 6000.3.27f2, Play Mode pada scene kampus yang sudah terbuka dan bersih di Editor. Kompilasi berhasil. Probe sementara memanggil EquipmentInfoTarget.Show dan event Button yang sama dengan UI, memeriksa interactable sebelum Lanjut dan memberi waktu antaraksi untuk Update, LateUpdate serta sinkronisasi. Ini uji alur aplikasi dari menu sampai ringkasan, tanpa meniru gerak tangan atau perjalanan fisik. Sesi log `4fb15ea9b0`, versi aplikasi 1.0. Toleransi numerik 0,1 W, kondisi diskret harus sama.

| Skenario | Harapan | Aktual | Status |
|---|---|---|---|
| Masuk, eksplorasi, pilih alat | Panduan kemudian popup panel | PANDUAN VR lalu PANEL SURYA | Lulus |
| Praktikum 01–05 | Panel, lapisan terbuka, tahap foton, muatan dan arus lolos berurutan | Log 1–5 berurutan | Lulus |
| G 500, suhu 25 lalu 50 °C | 272,5 lalu 245,25 W | 272,5 lalu 245,25 W | Lulus |
| G 1000, suhu 25 °C, pindah ke inverter | PV 545 W dan AC 512,3 W | 545 dan 512,3 W | Lulus |
| Lepas dua beban | AC 100 W | 100 W | Lulus |
| Kembali lalu lanjut, on-grid 1500 W | Langkah 11, ekspor 2162,4 W | 3815 W DC, 3662,4 W AC, ekspor 2162,4 W | Lulus |
| Beban 4000 W | Impor 337,6 W, ekspor nol | Impor 337,6001 W, ekspor nol | Lulus |
| Putus PLN | Kekurangan 4000 W, AC dan pertukaran nol | 4000 W tidak terlayani, AC, impor dan ekspor nol | Lulus |
| Penyelesaian | Ringkasan setelah langkah terakhir | 13 / 13 PRAKTIKUM SELESAI | Lulus |
| Ulang dari awal | Mode berhenti, meter impor dan keluaran off-grid nol | False, False, 0, 0 | Lulus |
| Tiga siklus off-grid → on-grid → off-grid | Satu mode aktif, meter sebelumnya berhenti, G/T kedua array cocok | 3/3 sesuai | Lulus |

Uji siklus terpisah menggunakan tombol dan langkah Evaluate terkontrol selama Play Mode. Uji ray sintetis dengan TrackedDeviceGraphicRaycaster pada frame pembukaan langsung belum menghasilkan sasaran. Setelah memberi jeda satu detik per halaman, hit pertama atau induk Button sesuai untuk 6/6 kontrol yang diuji dari kamera aktif (Praktikum, Eksplorasi bebas, Ulang dari awal, Jelajahi sel, Lanjut, Pisahkan lapisan). Ini sampel integrasi, bukan pengujian semua tombol dengan controller.

## Batas dan tindak lanjut

- Tidak ada perangkat dalam daftar ADB SDK Unity dan tidak terdeteksi Quest/Oculus di Windows. Log OpenXR memuat XR_ERROR_FUNCTION_UNSUPPORTED ketika polling. Belum ada bukti runtime headset berfungsi. Tidak ada build APK, perubahan platform atau uji PCVR fisik.
- Di Quest 2, ulangi dari cold start, periksa tinggi lantai dan posisi petunjuk, jangkauan tombol, keterbacaan stereoskopis, grip/select dan trigger kedua tangan, menahan trigger saat transisi, snap turn, oklusi, akses kabinet dan jalur panel–dashboard, pause/resume serta waktu frame. Periksa ulang pintu, kabinet, trainer dan popup di luar sampel. Jangan menganggap uji pemanggilan event membuktikan navigasi fisik.
- Langkah ditujukan untuk konfigurasi kampus 100/200/300 W dan beban awal grid 1500 W. Nilai itu sasaran latihan, bukan sumber perhitungan daya. Setelah mengubah kondisi di luar instruksi, kembalikan parameter yang diminta atau ulang dari awal.
- Progres hanya hidup selama sesi aplikasi. Log memuat hasil tiap langkah, belum jawaban terstruktur atau dua skor B05. Gunakan lembar observasi terpisah untuk penalaran Jaki dan Dinda. Menyelesaikan langkah tidak mengukur pemahaman atau menjamin durasi pengamatan animasi. Batas model fase 04–06 tetap berlaku.
