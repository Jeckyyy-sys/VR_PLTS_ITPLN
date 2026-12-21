# Fase 13 — Uji fisik Meta Quest 2

Sesi persiapan 21 Desember 2026, 19.18 WIB. **PARTIAL**. APK terverifikasi di laptop. Koneksi belum tersedia sehingga aplikasi belum siap dinyatakan lolos uji fisik atau digunakan untuk pengambilan data. Tidak ada instalasi, peluncuran, perubahan aplikasi, build ulang atau operasi Git yang mengubah riwayat.

## Bukti otomatis di laptop

| Pemeriksaan | Status | Bukti |
|---|---|---|
| File C:\Users\Acer\PLTS12\PLTS.apk | PASS | 86.284.933 byte, Get-FileHash SHA-256 E0C458724707B233B1F42CD912C0C4A57AE43D99C5BC45B2B044F079752F3BD7 cocok dengan Docs/PHASE_12_APK_BUILD.md |
| Metadata aapt dump badging dan xmltree | PASS | VR PLTS ITPLN Uji 1.0 (1), id.ac.itpln.vrplts.test, API min/target 34, arm64-v8a, VR headtracking, quest2 tercantum |
| adb version | PASS | 1.0.41, platform-tools 37.0.1-15733141 dari SDK Unity 6000.3.27f2 |
| USB | FAIL | Dua kali adb devices -l hanya menghasilkan List of devices attached tanpa baris perangkat. Filter Get-PnpDevice untuk VID_2833, Quest, Oculus dan ADB Interface juga kosong. |
| Otorisasi, kompatibilitas dan aplikasi lama | NOT TESTED | Belum ada serial yang dapat dituju. Tidak dapat menyimpulkan status Developer Mode. |
| Instalasi, startup dan logcat | NOT TESTED | Belum diminta persetujuan karena perangkat belum teridentifikasi. |

Target Meta Quest 2. Kode perangkat, model aktual, OS, SDK, ABI, baterai, versi controller, refresh rate dan operator belum dicatat. Gunakan kode anonim dalam bukti.

## Langkah berikutnya melalui ADB

1. Nyalakan headset dan aktifkan Developer Mode di Meta Horizon untuk Quest yang dipasangkan. Sambungkan kabel data langsung ke laptop. Kenakan headset, izinkan USB debugging hanya untuk komputer sendiri. Periksa ulang adb devices -l. Jika kosong coba port dan kabel data lain. Jika unauthorized periksa dialog di headset. Jika offline sambungkan ulang.
2. Setelah status device, arahkan setiap perintah dengan adb -s SERIAL. Periksa shell getprop ro.product.model, ro.build.version.release, ro.build.version.sdk dan ro.product.cpu.abilist secara terpisah. Cocokkan Quest 2, API ≥34, arm64-v8a dan shell pm list features untuk headtracking. Periksa shell pm path id.ac.itpln.vrplts.test serta shell pm list packages -u id.ac.itpln.vrplts.test. Bila paket ada atau hasil meragukan, hentikan dan minta keputusan.
3. Tampilkan identitas perangkat dan APK, cek ulang hash, tunggu izin instalasi. Hanya untuk pemasangan baru gunakan adb -s SERIAL install "C:\Users\Acer\PLTS12\PLTS.apk". Verifikasi Success, pm path dan dumpsys package untuk ID dan versi. Jangan gunakan -r atau uninstall.
4. Tunggu persetujuan terpisah untuk menjalankan. Rekam logcat bertanda waktu sejak sebelum startup tanpa menghapus log. Resolusi activity launcher harus sesuai paket. Catat am start -W, pidof, log Unity, OpenXR, AndroidRuntime, ANR dan fatal signal. Bedakan waktu activity dengan waktu kampus benar-benar interaktif. Simpan bukti yang disamarkan di luar proyek.

## Uji manual di headset

Daftar berikut meneruskan skenario bagian 7 fase 11. Semua angka acuan adalah ekspektasi model fase 04, bukan pengukuran headset. Acuan implementasi di Assets/PLTS/SolarLearning meliputi PhotovoltaicLab.cs, SolarSimulationSystem.cs, EnergyConversionLab.cs, OnGridUI.cs, CampusLearningJourney.cs dan VrComfort.cs. Jaki menangani proses sampai DC, Dinda menangani konversi dan distribusi. Lingkungan, peralatan dan perjalanan belajar diuji bersama. Ringkasan praktikum tidak membuktikan adanya kuis bernilai. Kuis otomatis belum teridentifikasi.

Gunakan PASS bila seluruh kriteria dikonfirmasi, FAIL bila hasil aktual menyimpang, PARTIAL bila baru sebagian diperiksa, NOT TESTED bila belum dilakukan. Catat per ID hasil aktual, tangan, waktu, bukti dan keluhan. Uji tombol ray dengan kedua tangan. Berhenti jika tidak nyaman.

- [ ] A09 **NOT TESTED** · Dari kondisi tertutup, ukur waktu sampai menu merespons dan catat layar gelap, kedipan atau loading tersangkut. Tidak disyaratkan layar loading khusus.
- [ ] A10 **NOT TESTED** · Periksa audio bila ada sumber suara yang terkonfirmasi. Catat distorsi atau putus. Belum ada kewajiban narasi yang terverifikasi.
- [ ] A11 **NOT TESTED** · Nilai kenyamanan sebelum, saat bergerak dan setelah sesi. Catat pusing, mual dan kelelahan mata. Jangan memaksakan sesi.
 
### A. Masuk, navigasi, fokus dan pemulihan

- [ ] A01 **NOT TESTED** · Mulai dari aplikasi tertutup. Kampus dan menu muncul satu kali, tanpa SampleScene, simulator atau dua kamera yang berebut pose.
- [ ] A02 **NOT TESTED** · Periksa stereo, tinggi lantai dan posisi mata saat duduk dan berdiri. Gerakkan kepala, recenter dan lepas/pasang headset. Tidak ada lompatan tinggi atau UI menempel pada rotasi kepala.
- [ ] A03 **NOT TESTED** · Uji baterai dan pose kedua Touch. Arahkan ray kiri dan kanan ke pusat dan tepi tombol. Sorot, tekan dan lepas trigger. Coba grip/select, interaksi dekat Near-Far dan poke pada target pendukung. Tidak ada klik tembus atau aksi ganda.
- [ ] A04 **NOT TESTED** · Uji keenam pilihan utama, Kontrol VR, Kembali, Navigasi, Y kiri, Tutup, pembatalan Ulang dan pembatalan Keluar. Tahan trigger selama perubahan halaman. Satu input tidak boleh memilih tombol pada halaman berikutnya.
- [ ] A05 **NOT TESTED** · Uji stik kiri maju, mundur, menyamping dan berhenti. Uji putar kanan/kiri 30° lalu 45° pada stik kanan. Tidak ada putaran kontinu ganda. Pastikan jeda dan pelepasan stik nyaman.
- [ ] A06 **NOT TESTED** · Uji Kembali ke titik tanpa simpan, penyimpanan di lantai datar, perpindahan ke posisi lain dan kembali. Arah hadap tetap, menu hilang, galat posisi virtual ≤0,05 m bila dapat diukur. Ulangi dengan tujuan virtual terhalang. Harus ditolak. Jangan menaruh penghalang fisik di area bermain.
- [ ] A07 **NOT TESTED** · Jelajahi pintu masuk, jalan, tangga, plang, pagar, panel luar, kabinet, meja, ruang inverter dan dashboard. Periksa akses dari dua arah, tabrakan, keterbacaan, tinggi jangkau dan tidak tersangkut.
- [ ] A08 **NOT TESTED** · Coba kehilangan fokus, suspend/resume, controller tidur lalu aktif, tutup dan buka ulang. Tidak ada tangan tertinggal, kontrol terkunci, lonjakan meter tak terjelaskan atau popup ganda.

### B. Peralatan dan eksplorasi bebas

- [ ] B01 **NOT TESTED** · Buka setiap kelompok informasi di dalam dan luar. Jadikan 66 kelompok dan 10 target panel fase 10 sebagai daftar hitung awal. Catat nama objek, lokasi, tangan dan hasil per target. Judul, isi, fungsi Tutup dan Jelajahi sel sesuai alat. Jika jumlah berbeda, jelaskan perubahan kandidat.
- [ ] B02 **NOT TESTED** · Buka/tutup tiga pintu geser, dua pintu ayun, empat penutup FSC dan satu pintu kabinet. Periksa batas gerak, akses pegangan dan pemulihan posisi. Uji ketika pengguna berdiri dekat.
- [ ] B03 **NOT TESTED** · Uji kabinet baterai, grip, lepas dekat dan jauh dari dock, PASANG, percobaan menutup saat masih digenggam, serta pelepasan ketika berbeban. Interlock memutus keluaran. Memasang kembali mengembalikan kesiapan tanpa membuat baterai menjadi sumber PV.
- [ ] B04 **NOT TESTED** · Pada kontrol inverter lama uji sakelar BATT/PV, AC IN/OUT, tahan daya sekitar satu detik, lepas dini, pindah halaman LCD, naik/turun beban dan pemulihan mode lama. Pastikan tindakan operasional tidak membuka informasi alat secara tidak sengaja.
- [ ] B05 **NOT TESTED** · Trainer hibrida terpisah. Uji 10 fungsi angin, surya, mulai, stop, lampu, beban dummy, tingkat angin, tingkat cahaya, maju 60 s dan reset. Periksa jarum, indikator, SOC, lampu 40 W dan reset SOC 65%. Mode ini tidak mengubah meter inti.

### C. Pembangkitan Jaki

- [ ] C01 **NOT TESTED** · Pilih panel luar dengan grip dan buka Jelajahi sel melalui trigger. Periksa seluruh tombol dari kedua tangan, kenyamanan jarak, ukuran angka dan oklusi oleh tangan.
- [ ] C02 **NOT TESTED** · Pisahkan dan satukan lapisan hingga selesai. Amati kaca, EVA, sel, EVA belakang dan pelindung belakang. Periksa sel tiga dimensi, kontak, n/p dan sambungan.
- [ ] C03 **NOT TESTED** · Telusuri Modul, Foton, Muatan, Arus dan Daya DC. Periksa pembentukan pasangan, pemisahan, arah elektron dan arah arus konvensional. Buka loop, tutup kembali, lalu gelapkan panel. Penanda luar berhenti bila terbuka atau gelap. Nilai MPP tetap diberi makna potensi.
- [ ] C04 **NOT TESTED** · Uji Mulai, Berhenti, Ulangi, Reset, manual dan otomatis. Cek respons siang/malam ketika jam berjalan, status jeda dan perbedaan reset tampilan dengan reset sesi.
- [ ] C05 **NOT TESTED** · Jalankan keenam kombinasi di bawah. Bandingkan label G, suhu sel, V, I dan P kedua array setelah stabil. Pastikan pengaturan bersama diteruskan ke sistem konversi.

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

- [ ] D01 **NOT TESTED** · Buka Konversi energi melalui dashboard dan melalui praktikum. Uji pilihan mode, Mulai, Berhenti, Reset semua, Kembali, empat tombol penjelasan, DC, AC, PLN, G dan beban. Pastikan tampilan tidak tertinggal saat panel dipindah kembali.
- [ ] D02 **NOT TESTED** · Cocokkan penanda rute DC kuning dan AC toska, blok bus DC, PWM dan filter. Pastikan grafik dilabeli konseptual. Putus jalur dan periksa perubahan angka, lampu, kipas serta penanda. Bedakan pasokan jaringan dengan injeksi inverter.
- [ ] D03 **NOT TESTED** · Pada acuan 1000 W/m² dan 25 °C dengan baterai terpasang, uji tiga cabang 100/200/300 W. Harapan Pin 545 W, Pac 512,3 W, η 94%, rugi 32,7 W, kurang 87,7 W. Jumlah cabang mengikuti output dengan memperhitungkan pembulatan.
- [ ] D04 **NOT TESTED** · Sisakan 100 W. Harapan Pin sekitar 106,4 W, rugi 6,4 W, daya tak diserap 438,6 W. Dalam 60 detik simulasi, perubahan energi sekitar 1,667 Wh atau 0,001667 kWh. Gunakan selisih meter dan waktu aktual, bukan asumsi waktu reaksi operator. Matikan semua cabang lalu uji G nol. Hasil efisiensi tanpa serapan tidak berlaku.
- [ ] D05 **NOT TESTED** · Di halaman proteksi virtual uji isolator, beban, gangguan sensor DC/AC, reset saat gangguan masih aktif, hapus gangguan, reset breaker, surja dan pemulihan fuse/SPD saat terisolasi. Jangan menerapkan skenario ini pada peralatan fisik.
- [ ] D06 **NOT TESTED** · On-grid 1500 W pada acuan. Selama sekitar 5 detik sinkronisasi, impor melayani kebutuhan. Sesudahnya 3815 W DC, 3662,4 W AC, η 96%, rugi 152,6 W dan ekspor 2162,4 W. Periksa riwayat produksi dan pertukaran.
- [ ] D07 **NOT TESTED** · Tambah 500 W lima kali sampai 4000 W. Impor sekitar 337,6 W, ekspor nol. Kurangi lagi. Buka DC atau AC saat PLN sehat lalu pulihkan. Pada G nol jaringan tetap dapat memasok beban.
- [ ] D08 **NOT TESTED** · Putus PLN. Harapan AC inverter grid-following, impor dan ekspor nol serta defisit sama dengan permintaan. Pulihkan PLN dan periksa tunggu sinkronisasi kembali. Hentikan sistem dan periksa meter tidak bertambah.
- [ ] D09 **NOT TESTED** · Lakukan off-grid → on-grid → off-grid tiga kali. Tidak ada dua mode aktif bersamaan. G/T tetap saat tidak direset. Periksa konsistensi dashboard luar, monitor dalam, alat 3D dan grafik setelah tiap perubahan.

### E. Alur penuh kedua penelitian

- [ ] E01 **NOT TESTED** · Jalankan 13 langkah dari menu sampai ringkasan tanpa bantuan Editor. Coba Lanjut sebelum syarat terpenuhi. Periksa indikator, interaksi, nomor tahap dan tidak ada lompatan karena trigger ditahan.
- [ ] E02 **NOT TESTED** · Keluar dan lanjutkan sebelum masuk on-grid dalam sesi yang sama. Periksa pemandu dapat dipulihkan melalui Panduan VR serta output DC diteruskan tanpa duplikasi model.
- [ ] E03 **NOT TESTED** · Catat ID sesi dan jawaban peserta secara terpisah. Uji konfirmasi Ulang dari awal. G kembali 1000 W/m², suhu 25 °C, kedua mode berhenti dan meter sesi kembali nol. Pastikan peserta berikut tidak melihat data sebelumnya.
- [ ] E04 **NOT TESTED** · Konfirmasi keluar di player, buka ulang dan cek cold start. Uji sesi 20–30 menit. Hentikan bila pelacakan atau kenyamanan terganggu.


## Performa perangkat fisik

Semua metrik **NOT TESTED**. Ikuti protokol Docs/PHASE_11_HEADSET_TEST_PREPARATION.md bagian 8. Gunakan OVR Metrics Tool bila tersedia pada perangkat. Rekam FPS aplikasi dan refresh aktual secara terpisah, CPU dan GPU frame time p95/p99, frame hilang dan reproyeksi. Target awal 72 FPS pada 72 Hz dengan anggaran 13,89 ms per frame. Jangan mengganti metrik aplikasi dengan FPS compositor.

Bandingkan kondisi awal, kampus, animasi sel, konversi aktif dan akhir sesi 20–30 menit. Ambil PSS dari adb shell dumpsys meminfo id.ac.itpln.vrplts.test, waktu cold start sampai interaktif, suhu bila tersedia, freeze, crash, penurunan performa dan laporan kenyamanan. Catat alat serta timestamp. Biarkan metrik yang tak tersedia tanpa angka.

## Temuan dan prioritas

- K01 · P0 penghambat sesi. Perangkat tidak terdeteksi. Penyebab belum diketahui. Ulangi verifikasi USB sebelum instalasi. Ini belum menjadi bukti bug APK.
- Belum ada bug aplikasi yang bisa dikonfirmasi. Untuk fase 14 prioritaskan P0 gagal mulai atau crash, P1 tracking, interaksi atau simulasi utama gagal, P2 keterbacaan atau gangguan kecil. Catat reproduksi, ekspektasi, hasil, frekuensi dan bukti sebelum mengusulkan perbaikan.

Keputusan pengujian berikutnya menunggu perangkat terotorisasi, hasil pemeriksaan paket lama, izin pengguna dan konfirmasi manual. Jangan menyalin hasil Editor sebagai hasil headset.
