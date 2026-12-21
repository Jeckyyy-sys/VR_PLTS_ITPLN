# Fase 09 · Profiling dan optimasi VR PLTS ITPLN

## Ruang lingkup dan syarat keputusan

Target awal **72 FPS** berarti anggaran 1000/72 = **13,89 ms per frame**. Belum ada bukti kelulusan di Meta Quest 2. Semua pengukuran di bawah merupakan observasi Editor dan tidak bisa dipakai sebagai prediksi FPS perangkat.

| Lingkungan | Status |
|---|---|
| Unity Editor | Windows, Unity 6000.3.27f2, DX11, Intel Core i3-N305, Intel UHD Graphics, target StandaloneWindows64, Game View 645 × 315. Scene kampus dipilih sebagai playModeStartScene sementara, lalu dikembalikan ke null. SampleScene yang terbuka di Editor tidak disimpan atau dipakai sebagai sampel. |
| Player desktop | Tidak dibuat atau diuji. Target Editor Windows tidak membuktikan aplikasi berjalan lewat PCVR. |
| Quest 2 standalone | Tidak diuji. Daftar perangkat ADB dari SDK Unity kosong. |
| PCVR | Tidak diuji. Tidak ada Quest/Oculus yang terdeteksi lewat pemeriksaan perangkat Windows dan proses runtime Oculus. |
| Jalur distribusi | Belum dipilih. Tidak ada perubahan platform, build APK, pengaturan XR, scene atau kualitas global. |

## Protokol

1. Buka `Assets/Scenes/ITPLNCampusPLTS.unity` dalam Play Mode. Gunakan kamera dan posisi awal simulator, tanpa memindahkan rig. Gunakan kondisi awal Solar Lab manual 1000 W/m² dan 25 °C. Tutup popup dan tampilkan Pilih Sistem.
2. Probe C# sementara di luar Assets mencatat satu observasi per nomor frame yang berbeda pada EditorApplication.update. Lewati 20 observasi pemanasan lalu rekam 120 per kondisi. Editor dapat melewatkan frame, sehingga ini sampel dan bukan perekaman kontinu GPU. Skenario A adalah menu tanpa produksi. B membuka Konversi energi dan menjalankan off-grid tiga beban 600 W. C memilih on-grid 1500 W, Mulai dan Evaluate(5) untuk langsung melewati fase sinkronisasi sebelum pemanasan. Uji sesi terpisah menunggu sinkronisasi nyata.
3. Gunakan Time.unscaledDeltaTime, FPS = 1000 / rerata ms, p95 = urutan ke-114 dari 120. ProfilerRecorder Main Thread mencakup waktu menunggu. CPU dihitung dari perubahan TotalProcessorTime proses Editor dibagi waktu dinding dan jumlah prosesor logis. GPU Frame Time hanya dibaca pada akhir setiap kondisi. Persentase mesin 3D Windows diambil terpisah. Waktu GPU bukan persentase pemakaian. UnityStats mencakup rendering Editor dan bisa berbeda dari satu mata atau kedua mata Quest.
4. Bandingkan satu rangkaian sebelum dan sesudah dengan urutan sama. Variasi aktivitas Editor, pemanasan cache, kompilasi JIT, logging probe dan GC menghalangi kesimpulan sebab-akibat untuk FPS. Perbandingan jumlah panggilan gambar dan alokasi lebih langsung. Tidak memaksa GC atau mematikan VSync.

## Inventaris sebelum perubahan

Probe mengambil objek scene saat Play Mode termasuk nonaktif. Angka ini bukan jumlah yang semuanya terlihat dalam satu frame.

| Bagian | Hasil dan keputusan |
|---|---|
| Renderer dan mesh | 6785 Renderer, 4505 aktif dan enabled, 6523 MeshFilter bermesh, 199 mesh unik. 39.373 segitiga unik, 492.203 setelah menghitung setiap penempatan MeshFilter. Hitung indeks submesh bertopologi triangle / 3. Renderer lain termasuk teks, garis dan skin tidak seluruhnya terwakili oleh inventaris MeshFilter. |
| Material | 168 shared material unik, 19 berflag instancing. Flag saja tidak membuktikan draw ter-instansiasi. Tidak memaksa instancing pada semua shader URP atau menimpa MaterialPropertyBlock alat. |
| Tekstur | 21 Texture2D unik pada properti material renderer termasuk atlas, bukan seluruh Assets/UI. Format runtime Windows DXT1 5, DXT5 1, Alpha8 2, RGB24 11, BC7 1 dan RGBA32 1. Sisi terpanjang 4096 sebanyak 1, 2048 sebanyak 2, 1024 sebanyak 6, 256 dan 512 masing-masing 1, sisanya ukuran nonpangkat dua. |
| Fisika | 3944 BoxCollider, 109 CapsuleCollider, 37 SphereCollider, 148 MeshCollider dan 1 CharacterController. Tidak ada trigger dalam snapshot. Pertahankan hitbox individual, terutama pintu, panel, kabinet dan baterai. Profil Physics.Simulate dan query ray saat bergerak sebelum menyederhanakan. |
| Cahaya | 6 lampu, 5 aktif, 1 lampu aktif menghasilkan bayangan. 6695 renderer dengan shadowCastingMode selain Off, termasuk objek nonaktif. Angka ini bukan jumlah aktual caster per frame. Pipeline yang dilaporkan Performance URP Config. Periksa `Assets/Settings/Project Configuration/Performance URP Config.asset` dan override lokal `Assets/PLTS/ExteriorPrecision/CampusExteriorLighting.cs` sebelum mengubah atlas atau jarak. Tidak ada referensi m_LightingDataAsset pada scene. |
| Batching | `ProjectSettings/ProjectSettings.asset` mengaktifkan static batching Android dan Standalone, dynamic batching mati. Awalnya 0 renderer isPartOfStaticBatch saat Play Mode. |
| Occlusion dan LOD | Camera.main.useOcclusionCulling aktif, m_OcclusionCullingData kosong pada scene dan tidak ada LODGroup. Flag kamera belum membuktikan occlusion bake. Uji bake terpisah melalui lintasan luar–dalam dengan pintu terbuka dan tertutup. Prioritaskan objek berulang dan biaya submit sebelum membuat LOD untuk mesh sederhana. |
| Visualisasi | 12 EnergyFlowAnimation. Grafik riwayat SolarHistoryGraph menggunakan buffer tetap 150 angka dan diperbarui saat Push atau ClearHistory. SolarMonitoringUI sudah memakai interval sampel 0,4 detik dan penyegaran teks sekitar 0,1 detik. |

### Tekstur prioritas untuk pemeriksaan Android

| Path | Ukuran Windows | Runtime memory size, byte |
|---|---|---:|
| Assets/PLTS/FuelSavePhotoReference/Reference.png | 4096 × 2048 BC7 | 22.370.592 |
| Assets/PLTS/SiteMap/ApprovedSiteMap.png | 2048 × 1024 RGB24 | 19.574.317 |
| Assets/PLTS/FuelSavePhotoReference/Interior3.png | 1724 × 970 RGB24 | 15.605.156 |
| Assets/PLTS/FuelSavePhotoReference/Interior1.png | 1142 × 858 RGB24 | 9.142.448 |

Profiler.GetRuntimeMemorySizeLong adalah ukuran objek yang dilaporkan Editor, bukan ukuran APK atau VRAM headset. Empat tekstur tersebut tidak readable pada snapshot. Jika standalone dipilih, bandingkan override ASTC per aset dengan pemeriksaan keterbacaan plang dari jarak praktik sebelum menerapkan. Tidak menurunkan resolusi atau mengompresi ulang seluruh aset.

## Dasar optimasi

Uji A/B sementara setelah baseline memakai StaticBatchingUtility.Combine pada 793 bagian arsitektur sesuai root dan material, biaya panggilan sekitar 49,39 ms sekali di Editor. Draw call A/B/C turun menjadi 2927/2954/2977, selisih 458 masing-masing. FPS 44,79/33,20/36,08. Ini percobaan sementara, bukan implementasi akhir. Kode akhir membatasi kandidat lebih ketat berdasarkan nama dan jenis komponen.

Pengukuran 60 pemanggilan berulang pada frame off-grid yang sama sebelum perubahan memberi rerata OnGridUI 74,1 µs, ElectricalNetworkUI 192,3 µs, EnergyConversionLab 117,1 µs, 12 jalur aliran bersama 107,3 µs dan SolarSimulationSystem.Evaluate(0) 4,1 µs. Sampel pendek ini mengukur pembaruan berulang tanpa perubahan waktu. Penghitung alokasi per thread memberi nol bahkan untuk pemformatan string, sehingga tidak dipakai untuk atribusi GC. Gunakan penghitung GC per frame di bawah.

## Perubahan yang dipertahankan

Semua path berikut relatif terhadap `Assets/PLTS/SolarLearning/`. Tidak ada perubahan pada rumus PV, inverter, integrasi kWh, proteksi, scene, material, tekstur, input atau collision layer.

- `CampusStaticGeometry.cs` dan .meta baru. Sesudah pemuatan awal scene kampus, StaticBatchingUtility mengelompokkan geometri render kusen, jendela, sirip fasad dan ubin tertentu. Filter meliputi root, nama bagian, material opak, satu submesh readable, tanpa property block, tanpa MonoBehaviour, Rigidbody, Animation atau Animator pada rantai parent. Renderer yang sudah dibatch dilewati. Tidak menggabungkan GameObject atau collider, tidak menyertakan pintu dan peralatan. Hasil akhir 780 renderer dalam static batch, 6785 renderer total, 200 mesh unik termasuk hasil batching, 168 material dan jumlah collider tetap. Periksa kembali daftar bila objek itu menjadi bergerak. Batching runtime menambah pekerjaan awal dan salinan geometri. Validasi biaya memori player sebelum rilis.
- `OnGridUI.cs` melewati teks halaman yang tersembunyi, mempertahankan monitor dalam ruangan dan merespons perubahan status/visibilitas. `Protection/ElectricalNetworkUI.cs` menjaga indikator fisik saat halaman tertutup, memakai ulang MaterialPropertyBlock dan array status, menulis teks cabang sekali per penyegaran.
- `EnergyConversionLab.cs` memisahkan gerak penanda setiap frame dari teks dan pita neraca. Data stabil disegarkan sekitar 10 Hz, perubahan jalur daya, mode, beban atau aksi tombol dapat mempercepat penyegaran. Perhitungan model tetap tiap langkah. Beberapa label dapat terlambat hingga interval penyegaran ditambah waktu satu frame.
- `EnergyFlowAnimation.cs` melewati jalur mati yang sudah disembunyikan, mengubah skala, lebar dan status hanya saat diperlukan serta membatasi akumulasi posisi per panjang lintasan. `InverterWaveformGraphic.cs` tidak meminta pembentukan ulang mesh terus-menerus saat nonaktif. Saat hidup, pembaruan ilustrasi dibatasi maksimal 36 kali per detik simulasi tanpa mengubah frekuensi listrik model.

## Hasil pengukuran

A = menu, B = off-grid aktif, C = on-grid aktif. Sebelum = baseline. Sesudah 1 = pengulangan lengkap pertama dengan kode akhir. Sesudah 2 = pengulangan setelah praktikum dalam Play Mode yang sama. Percobaan awal setelah kompilasi sempat keluar Play Mode sebelum sampel lengkap dan tidak dijadikan sampel FPS.

| Uji | FPS | ms rerata | p95 ms | maks ms | Main Thread ms | CPU proses % | GPU akhir ms |
|---|---:|---:|---:|---:|---:|---:|---:|
| Sebelum A | 32,41 | 30,85 | 53,47 | 67,63 | 30,68 | 23,5 | 6,87 |
| Sebelum B | 30,94 | 32,32 | 42,63 | 67,64 | 32,22 | 24,5 | 9,56 |
| Sebelum C | 39,66 | 25,22 | 30,98 | 34,28 | 25,19 | 29,2 | 10,22 |
| Sesudah 1 A | 8,08 | 123,77 | 365,35 | 1979,39 | 126,30 | 6,8 | 0,49 |
| Sesudah 1 B | 14,13 | 70,79 | 120,23 | 1889,02 | 70,24 | 14,1 | 9,89 |
| Sesudah 1 C | 31,34 | 31,91 | 46,55 | 382,07 | 31,22 | 23,5 | 10,04 |
| Sesudah 2 A | 22,84 | 43,78 | 99,28 | 183,93 | 42,75 | 18,9 | 0,50 |
| Sesudah 2 B | 29,96 | 33,38 | 43,46 | 64,67 | 33,28 | 25,5 | 9,90 |
| Sesudah 2 C | 27,26 | 36,69 | 63,52 | 175,13 | 36,60 | 23,7 | 13,37 |

Pengukuran Windows terpisah selama jendela praktikum sesudah perubahan menggunakan GPU Engine, instance PID Editor dengan engtype_3D. Rerata maksimum antar-engine per sampel 36,3%, puncak 50,8% dari 36 sampel, interval diminta 1 detik. Ini bukan penggunaan total GPU, tidak disinkronkan per tahap, tanpa baseline persen GPU. Nilai GPU akhir yang sangat kecil tidak cukup untuk menetapkan GPU bebas bottleneck. OpenXR juga melaporkan XR_ERROR_RUNTIME_UNAVAILABLE di komputer uji.

| Uji | Draw calls | Batches | Triangle per frame | GC allocated B/frame | Alokasi Unity MiB | Mono used MiB |
|---|---:|---:|---:|---:|---:|---:|
| Sebelum A | 3385 | 3271 | 159827 | 20297 | 924 | 774 |
| Sebelum B | 3412 | 3298 | 176467 | 23555 | 926 | 780 |
| Sebelum C | 3435 | 3319 | 195041 | 22362 | 927 | 785 |
| Sesudah 1 A | 2930 | 2789 | 159827 | 18396 | 925 | 759 |
| Sesudah 1 B | 2957 | 2815 | 176083 | 17533 | 926 | 763 |
| Sesudah 1 C | 2980 | 2837 | 195041 | 14318 | 926 | 766 |
| Sesudah 2 A | 2930 | 2789 | 160147 | 15045 | 531 | 755 |
| Sesudah 2 B | 2957 | 2815 | 176070 | 14926 | 532 | 757 |
| Sesudah 2 C | 2980 | 2837 | 195285 | 15081 | 532 | 758 |

- Setiap kondisi turun 455 draw call (sekitar 13%). GC Allocated In Frame sesudah 2 turun sekitar 26%, 37% dan 33% dari masing-masing baseline. Penghitung GC.CollectionCount(0) tidak bertambah dalam sembilan jendela pendek. Masih ada alokasi per frame.
- Memori adalah snapshot GetTotalAllocatedMemoryLong dan GetMonoUsedSizeLong di akhir jendela. Kedua angka memiliki cakupan berbeda dan tidak dijumlahkan. Penurunan memori Editor antarseri tidak boleh dinyatakan sebagai penghematan pemain atau bukti bebas kebocoran.
- Dalam benchmark ulang 60 panggilan sesudah 2, rata-rata OnGridUI 0,6 µs, ElectricalNetworkUI 0,1 µs, EnergyConversionLab 1,8 µs, semua jalur 45,9 µs dan Evaluate(0) 4,7 µs. Ini menguji jalur cepat pada data stabil, bukan biaya menggambar ulang penuh.
- Kedua seri akhir menunjukkan FPS lebih rendah daripada baseline di semua kondisi. Belum ada bukti peningkatan FPS atau kestabilan 72 FPS. Tidak cukup data untuk menyatakan penyebab lonjakan 1–2 detik. Main Thread mencakup waktu tunggu, sehingga persentase CPU proses saja tidak mengisolasi bottleneck. Perubahan dipertahankan atas penurunan draw call dan alokasi yang terukur, dengan risiko regresi frame time terbuka.

## Pemuatan dan stabilitas pembelajaran

Editor.log melaporkan Total Operation Time pemuatan scene kampus 13,063 s sebelum, 15,773 s saat percobaan pascakompilasi dan 27,760 s saat pengulangan. Ini bukan waktu startup aplikasi sampai frame interaktif. Kondisi cache tidak dikendalikan. Pisahkan biaya startup, batching dan rendering pada uji player berikutnya.

Sesi Play Mode otomatis 9a67a62179 memakai event tombol dan pemilihan target panel. Selesai 13/13 termasuk tutup dan lanjut, sinkronisasi, padam dan reset. Selama 33,5 detik waktu simulasi terdapat 1141 observasi, rerata 32,13 ms, p95 42,11 ms, puncak 2609,40 ms. Tidak ada ketidaksesuaian teramati antara status LineRenderer on-grid dan kanal GridFlow. Memori alokasi Unity akhir berkurang 416.459.033 byte dari awal selama jendela ini, tanpa atribusi penyebab. Ini uji singkat, bukan pengujian kelas penuh.

| Regresi | Aktual | Evaluasi |
|---|---|---|
| 500 W/m², 25 lalu 50 °C, kembali ke acuan | 272,5 / 245,25 / 545 W | Sesuai fase 04 |
| Off-grid 600 lalu 100 W | 512,3 / 100 W | Sesuai |
| Ekspor, impor, jaringan padam | 2162,4 W, 337,6001 W, defisit 4000 W | Sesuai toleransi 0,1 W |
| Ulang dari awal | Meter impor dan energi off-grid 0, dua mode berhenti | Sesuai |
| Gangguan DC 0,26 s lalu pemulihan | Trip dan keluaran nol, kembali 512,3 W. Teks cabang 85,4 / 170,8 / 256,2 W | Sesuai pembulatan |

## Keputusan dan prioritas sebelum uji pengguna

1. Profil ulang pada player yang dipilih. Untuk PCVR pisahkan waktu aplikasi, compositor dan transmisi. Untuk standalone catat CPU/GPU perangkat, RAM, temperatur, refresh rate, dropped frames dan reproyeksi. Gunakan jalur kamera sama dari luar, ruang inverter dan dashboard. Uji 3 pengulangan per kondisi dan sesi nyata 20–30 menit. Targetkan p95 ≤13,89 ms di 72 Hz dan periksa juga p99, frame terlewat dan lonjakan.
2. Ambil CPU Timeline dan Frame Debugger untuk mengisolasi submission, Canvas rebuild, shadow pass, waktu tunggu, pemuatan dan GC. Uji A/B pada perangkat dengan serta tanpa CampusStaticGeometry. Jika frame time atau memori memburuk, nonaktifkan optimasi tersebut sebelum rilis. Jangan menurunkan kualitas global berdasarkan Editor.
3. Validasi arah aliran, fungsi masing-masing kabinet, kedua controller, pergerakan, keterbacaan plang dan pop-up serta objek dekat batas pandang. Uji apakah occlusion bake atau pengaturan bayangan lokal sepadan. Belum ada persetujuan perangkat untuk menyimpulkan siap sidang.
