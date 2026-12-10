# Hubungan panel luar ke on-grid dalam ruangan

Scene: Assets/Scenes/ITPLNCampusPLTS.unity.

Tujuh modul di deretan dekat gedung yang kemiringannya telah dibetulkan terhubung ke objek Sunny Tripower original front pada rak dalam ruangan. Jalur emas menunjukkan DC dan jalur cyan menunjukkan AC. Jalur mengikuti deretan panel, naik ke lintasan atas, masuk ke rak melalui isolator DC, kemudian inverter, breaker AC, meter, dan bus gedung/jaringan. Komponen tambahan ditandai MODEL untuk membedakannya dari detail perangkat pada foto referensi. Fuel Save Controller tetap merupakan perangkat kontrol, bukan jalur konversi daya seri.

Gunakan dashboard Solar Lab -> ON-GRID -> START ON-GRID. Setelah 5 detik sinkronisasi simulasi, daya mulai masuk bus AC. Tombol JARINGAN ON/OFF menguji kehilangan jaringan; DC/AC ON/OFF memutus sisi inverter terkait. Beban dapat diubah per 500 W. Tombol ON-GRID kembali ke halaman PV untuk mengubah irradiance/suhu. Halaman PROTEKSI tetap untuk sistem off-grid sebelumnya.

Perhitungan PV memakai SolarPanelSimulation yang sama, dengan instance array terpisah 7S1P. Irradiance dan suhu menggunakan model lingkungan bersama; mode automatic tetap berjalan ketika hanya on-grid aktif. Panel off-grid yang lain tidak dihitung ke array ini. Meter on-grid terpisah sehingga tidak menjumlahkan produksinya ke meter off-grid.

Asumsi eksplisit (belum diverifikasi dari nameplate/wiring): tiap modul 545 Wp / Vmp 40,8 V, array 7S1P 3815 Wp / Vmp 285,6 V; inverter 5 kW, efisiensi 96%, rentang DC 150–800 V; grid 400 V line-to-line 3 fasa, 50 Hz, PF 1. Grid dianggap layak pada 360–440 V / 49–51 Hz. Waktu reconnect 5 detik dipercepat untuk pembelajaran. Semua ini model demonstrasi, bukan konfigurasi atau setting proteksi instalasi sebenarnya.

P_AC = min(P_PV, ratingAC/eta) * eta. I_AC = P_AC / (sqrt(3) * V_LL * PF).
PV ke beban = min(P_AC, permintaan beban). Ekspor = max(P_AC-beban,0); impor = max(beban-P_AC,0). Grid padam memutus injeksi, ekspor, impor dan suplai beban; tidak ada sumber baterai cadangan on-grid. Di malam hari inverter tidak menginjeksi tetapi grid dapat memenuhi beban. Waktu sinkronisasi tidak dihitung sebagai produksi PV; energi impor selama jeda tetap dihitung. STOP menghentikan seluruh latihan/meter on-grid.

Baterai lepas-pasang dan interlock off-grid tidak menghalangi on-grid. Pemodelan MPPT adalah titik kerja MPP kuasi-statik dari model PV yang ada, bukan switching/transien atau sertifikasi anti-islanding.

Validasi: OnGridValidation.txt. Termasuk konservasi daya, rumus arus 3 fasa, kWh, waktu sinkronisasi, blackout, rentang grid, isolator, malam, impor/ekspor, independensi baterai, pemetaan tujuh panel, referensi inverter dan ray VR pada seluruh tombol. Headset fisik belum diuji. Screenshot runtime: Screenshots/SolarLearning/OnGridDashboard.png dan OnGridIndoorPath.png.

Tooling mengikuti skills unity-cli, unity-pipeline dan ui-ugui; referensi perintah yang dibaca: Library/PackageCache/com.unity.pipeline@303cb578aa66/Documentation~/commands/scripts.md. Scene backup dibuat sebelum pemasangan.

Hasil akhir: 38 pemeriksaan on-grid dan 15 pemeriksaan regresi interlock baterai off-grid lulus. Play Mode benar-benar bertambah frame; tidak ada error Console baru. Scene dikembalikan ke Edit Mode dan disimpan.

Dashboard kini dibuka melalui menu PILIH SISTEM dengan dua pilihan: BUKA OFF-GRID dan BUKA ON-GRID. Off-grid mempertahankan kontrol awal, proteksi, dan interlock baterai. On-grid membuka kontrol Sunny Tripower dan jaringan. Perpindahan halaman tidak mengubah status START/STOP maupun energi masing-masing. Validasi CheckSystemSelector lulus: halaman default, perpindahan dua arah, status simulasi tetap, dan ray VR ketiga tombol navigasi.
