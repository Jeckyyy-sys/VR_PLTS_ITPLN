# VR_PLTS_ITPLN

Satu aplikasi VR untuk mengikuti perubahan energi dari cahaya sampai ke beban di lingkungan virtual PLTS Institut Teknologi PLN.

- **Jaki** meneliti visualisasi proses pembangkitan listrik pada panel surya, dari lapisan modul dan efek fotovoltaik sampai keluaran DC tersedia.
- **Nyimas Adinda Paradiza (Dinda)** meneliti konversi energi tingkat sistem, dari DC yang diserap inverter sampai AC, rugi, distribusi, impor dan ekspor.

**Status fase 10 — siap untuk demonstrasi internal di Unity Editor.** Pengujian penelitian formal dengan Meta Quest 2 masih menunggu keputusan jalur distribusi, build, verifikasi headset, performa dan validasi instrumen. Belum ada paket instalasi fase 10. Baca [laporan akhir, matriks uji dan naskah sidang](Docs/PHASE_10_FINAL_PROJECT_REPORT.md).

## Menjalankan di Unity Editor

1. Gunakan Unity Hub dan Unity **6000.3.27f2** (6.3 LTS). Tambahkan direktori proyek yang berisi `Assets`, `Packages` dan `ProjectSettings`. Tunggu impor paket dari [manifest](Packages/manifest.json).
2. Buka [ITPLNCampusPLTS](Assets/Scenes/ITPLNCampusPLTS.unity) secara eksplisit. Periksa nama scene pada Hierarchy. Editor dapat membuka SampleScene meskipun daftar build menggunakan kampus.
3. Masuk Play Mode. Gunakan XR Interaction Simulator yang tersedia untuk uji desktop. Untuk perangkat fisik, siapkan jalur OpenXR yang sudah diuji terlebih dahulu. Jangan menambahkan XR Origin kedua.
4. Pilih **Kontrol VR** untuk petunjuk atau **Eksplorasi bebas** untuk mengenali alat. Pada controller, arahkan ray dan gunakan trigger untuk UI, grip untuk memilih alat, serta Y kiri untuk membuka menu atau menutup popup. Binding fisik masih perlu dikonfirmasi pada Quest 2.
5. Untuk praktikum, pilih **Praktikum**, tutup petunjuk, pilih panel luar lalu **Jelajahi sel**. Ikuti 13 tahap. Bila tombol menampilkan **Menunggu**, periksa petunjuk dan kondisi alat. Setelah membaca DC, pilih **Ke inverter**.
6. Di Solar Lab → **Pilih Sistem**, gunakan **Panduan VR** untuk melanjutkan sesi atau **Konversi energi** untuk percobaan bebas. Baterai harus terpasang pada latihan off-grid. Periksa isolator dan sakelar jika keluaran nol. On-grid memerlukan sekitar 5 detik sinkronisasi saat syarat terpenuhi.
7. **Ulang dari awal** mereset sesi dan meter kedua mode. Progres tidak disimpan setelah aplikasi keluar. Gunakan formulir pada laporan untuk mencatat prediksi dan hasil sebelum reset.

## Batas hasil

Angka simulasi bersifat edukatif. Efisiensi dan parameter belum dikalibrasi terhadap instalasi nyata. Daya tersedia berbeda dari serapan inverter. W menyatakan daya dan kWh menyatakan energi. Tampilan sel serta gelombang bersifat konseptual. Timer animasi tidak menunjukkan laju proses fisik.

Jangan menggunakan hasil Play Mode sebagai pengukuran Quest 2. Ikuti [prosedur instalasi bersyarat dan pemeriksaan rilis](Docs/PHASE_10_FINAL_PROJECT_REPORT.md) setelah memilih standalone atau PCVR.

## Dokumentasi

| Topik | Dokumen |
|---|---|
| Inventaris dan kesiapan awal | [Audit proyek](Docs/FULL_PROJECT_AUDIT.md) · [Stabilitas XR](Docs/PHASE_02_VR_STABILITY.md) |
| Pembagian penelitian dan model | [Kebutuhan](Docs/PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md) · [Validasi simulasi](Docs/PHASE_04_SIMULATION_VALIDATION.md) |
| Modul penelitian | [Fotovoltaik Jaki](Docs/PHASE_05_JAKI_PHOTOVOLTAIC.md) · [Konversi Dinda](Docs/PHASE_06_DINDA_ENERGY_CONVERSION.md) |
| Aplikasi bersama | [Integrasi](Docs/PHASE_07_APPLICATION_INTEGRATION.md) · [UI/UX](Docs/PHASE_08_VR_UI_UX.md) · [Profiling](Docs/PHASE_09_META_QUEST_2_OPTIMIZATION.md) |
| Keputusan kesiapan | [Laporan akhir fase 10](Docs/PHASE_10_FINAL_PROJECT_REPORT.md) |

## Catatan kolaborasi

Sebelum demonstrasi di komputer lain, pastikan sumber yang dibagikan mencakup script baru, file .meta yang berpasangan, scene, pengaturan dan dokumentasi. Cocokkan versi proyek dan ulangi uji dari instalasi bersih. Fase 10 mendokumentasikan kondisi direktori kerja lokal, sehingga HEAD Git saja belum mereproduksi hasilnya.
