# Fase 05 · Visualisasi fotovoltaik Jaki

## Ruang lingkup dan integrasi

Acuan [audit](FULL_PROJECT_AUDIT.md), [XR](PHASE_02_VR_STABILITY.md), [J01–J07](PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md) dan [validasi](PHASE_04_SIMULATION_VALIDATION.md). Kegiatan berakhir di potensi DC pada titik daya maksimum (MPP). Tidak ada perubahan pada konversi, distribusi, meter, lingkungan atau aset panel kampus.

- Scene tetap `Assets/Scenes/ITPLNCampusPLTS.unity`. Ada 10 entri judul PANEL SURYA. Jalur masuk memakai EquipmentInfoTarget, XRSimpleInteractable.selectEntered dan EquipmentInfoPopup. Judul ini merupakan kunci akses. Jika diganti, perbarui pencocokan di Show.
- Perubahan di `Assets/PLTS/SolarLearning/EquipmentInfoPopup.cs` menawarkan tombol hanya untuk panel, dengan syarat SolarSimulationSystem aktif dan referensi panel, inverter serta pengendali lingkungan lengkap. Mengasumsikan satu sistem aktif. Popup peralatan lain tetap memakai penjelasan lama.
- Tambahan `Assets/PLTS/SolarLearning/PhotovoltaicLab.cs` dan metadata Unity. Bind menambahkan tombol sekali. Build dan BuildModels membangun objek saat pertama dibuka dan memakainya kembali. Tidak ada prefab baru atau perubahan prefab. GameObject runtime di bawah Equipment explanation popup meliputi Jelajahi sel, PV | Laboratorium sel, Modul 3D (Kaca, EVA depan, Sel silikon, Busbar, EVA belakang, Backsheet), Sel PV 3D (n, p, Sambungan, kontak, penghantar, sakelar, foton, elektron, hole dan kedua penanda jalur luar). Collider primitif dinonaktifkan. UI memakai Button, TextMeshPro, Canvas World Space dan TrackedDeviceGraphicRaycaster yang tersedia.
- Sumber angka di folder yang sama adalah SolarSimulationSystem.panel dan OnGridSimulation.array, keduanya SolarPanelSimulation. Nilai string ditampilkan setelah G dan suhu kedua sumber cocok. Tidak ada rumus PV kedua. SolarIrradianceController dan PanelTemperatureController tetap mengendalikan kondisi bersama. Perubahan manual mempertahankan variabel lain pada nilai saat tombol ditekan. Pembacaan diperbarui sekitar 10 Hz.

## Praktikum

1. Berdiri menghadap panel dengan ruang kosong sekitar 1,2 m di depan. Gunakan ray controller Quest 2 dan aksi Select panel, kemudian UI Press pada **Jelajahi sel**. Di desktop gunakan klik. Popup tetap di tempat saat kepala bergerak.
2. Di Modul pilih **Pisahkan lapisan**, lihat urutan dari atas ke bawah, lalu **Satukan lapisan**. Pilih Foton untuk mengikuti cahaya kuning. Pilih Muatan untuk melihat elektron biru dan hole merah bergerak menuju kontak berlawanan.
3. Di Arus amati gerak elektron luar dari n ke p dan arus konvensional hijau sebaliknya. Buka dan tutup rangkaian. Sakelar hanya memengaruhi ilustrasi. Angka MPP adalah potensi tersedia, bukan pembacaan arus pada sakelar terbuka atau masukan aktual inverter.
4. Di Daya DC prediksi efek menaikkan G pada suhu tetap 25 °C. Pilih 0, 500 dan 1000 W/m². Ulangi pada 50 °C. Bandingkan arus dan daya kedua string. Jelaskan mengapa tegangan model tetap saat modul menerima cahaya. Mode Otomatis mengikuti jam dan suhu sistem lama. Jam maju ketika simulasi utama berjalan.
5. Mulai melanjutkan gerak, Berhenti menjeda partikel, Ulangi memulai siklus tahap aktif dari awal. Pemisahan lapisan tetap dikendalikan tombol. Reset kembali ke Modul tersusun, loop tertutup, jeda, manual 1000 W/m² dan 25 °C. Reset tidak menghapus kWh atau memutus inverter. Tutup menyembunyikan popup. Kondisi G/T tetap berlaku di aplikasi dan dapat memengaruhi eksperimen Dinda. Catat kondisi awal sebelum bergantian.

## Hasil uji Editor

Unity 6000.3.27f2, kompilasi Tundra berhasil. Probe sementara pada preview scene menggunakan event tombol dan LateUpdate langsung. Daya harapan dari model fase 04, toleransi 0,01 W per sumber.

| G (W/m²) | Suhu sel (°C) | Harapan 1S1P / 7S1P (W) | Aktual (W) | Status |
|---:|---:|---:|---:|---|
| 0 | 25 | 0 / 0 | 0 / 0 | Lulus |
| 500 | 25 | 272,5 / 1907,5 | 272,5 / 1907,5 | Lulus |
| 1000 | 25 | 545 / 3815 | 545 / 3815 | Lulus |
| 0 | 50 | 0 / 0 | 0 / 0 | Lulus |
| 500 | 50 | 245,25 / 1716,75 | 245,25 / 1716,75 | Lulus |
| 1000 | 50 | 490,5 / 3433,5 | 490,5 / 3433,5 | Lulus |

Penanda elektron luar aktif saat terang dan loop tertutup, nonaktif ketika terbuka atau gelap. Reset sesudah Otomatis menghasilkan 545 W manual. Tutup menonaktifkan view. Kelima tab dan kontrol dipanggil tanpa exception. Probe tidak mengukur kelancaran animasi atau waktu jeda.

Uji XR sintetis memakai salinan Canvas pada scene tambahan sementara, kamera 1,15 m dan TrackedDeviceEventData dari kamera ke pusat setiap kontrol. Sebelum render, depth -1 menyebabkan seluruh ray diabaikan. Setelah Camera.Render ke tekstur 1024 × 768, kedua tombol popup awal terkena termasuk Jelajahi sel. Seluruh 17/17 tombol laboratorium menjadi sasaran pertama masing-masing ray. Tombol tutup popup lama di belakang tertutup oleh papan sesuai rancangan. Scene uji ditutup tanpa disimpan.

## Batas dan verifikasi lanjutan

- Visualisasi konseptual sel, bukan skala atomik atau solver fisika semikonduktor. Bahan, tebal lapisan, lintasan, warna dan laju partikel ilustratif. Gerak mengikuti G secara kualitatif. Pengaruh suhu dibaca lewat model DC. Vmp tetap saat daya positif, nol saat gelap. Tidak memodelkan Voc, Isc atau kurva I–V. Parameter belum disahkan dengan datasheet alat.
- Belum ada pencatatan prediksi dan rubrik J06 atau grafik historis baru J05. Gunakan lembar observasi untuk dua prediksi dan alasan. Minta ahli materi meninjau skema dan narasi.
- Belum diuji dalam Play Mode penuh, build atau Quest 2 fisik. Verifikasi dari panel asli dengan kedua controller, jarak dan sudut berbeda, fokus saat berpindah tab, keterbacaan stereo, visibilitas material di kondisi gelap, oklusi oleh lingkungan, penutupan dan pembukaan kembali, serta waktu frame. Pastikan sakelar ilustrasi tidak mengubah status sistem konversi.
