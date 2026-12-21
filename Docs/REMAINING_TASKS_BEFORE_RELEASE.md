# VR PLTS ITPLN — Daftar kerja sebelum rilis

Status fase 14 · PARTIAL. Gunakan bersama PHASE_14_PROJECT_STABILIZATION.md dan BUG_TRACKER.md. Kotak kosong berarti bukti belum lengkap. Jangan menganggap hasil Editor sebagai hasil perangkat.

## Sebelum uji Quest

- [ ] Bersama · Salin proyek, .git, berkas untracked dan .meta, cadangan v2 beserta EditorRecovery, bukti PLTS13B/PLTS14, laporan terbaru serta APK dan checksum ke media lain. Cocokkan hash dan coba pulihkan di direktori kosong. Pertahankan kedua versi font fallback.
- [ ] Bersama · Catat hash APK fase 12, versi dan ID paket pada lembar sesi. Bekukan hanya artefak tersebut untuk pilot. Jangan menimpa kandidat bila ada revisi.
- [ ] Bersama · Selesaikan verifikasi manual berikut per langkah. Simpan kode langkah, platform, tangan, hasil aktual, waktu dan screenshot. Gunakan PASS, FAIL, PARTIAL, NOT TESTED atau NOT APPLICABLE. Laporkan hambatan sebelum lanjut.

## Simulator M01–M04

Buka salinan C:\Users\Acer\PLTS13B\Project setelah proses tes selesai. Buka Assets/Scenes/ITPLNCampusPLTS.unity, Play dan fokus Game. Hindari menyimpan scene. Jika sesi dimulai kembali, buka Praktikum, pilih panel luar, Jelajahi sel dan ulangi 01–05 sesuai pemandu. Jangan mengandalkan progres sesi sebelumnya.

- [ ] M04 Jaki 06 · Pilih Daya DC, 500 W/m² dan 25 °C. Turunkan controller agar angka dan indikator Siap terlihat. Catat bacaan modul dan string.
- [ ] 07 · Klik Lanjut dan hanya ubah suhu menjadi 50 °C. Catat kembali G, suhu, V, I dan W serta perubahannya.
- [ ] 08 · Lanjut, pulihkan 1.000 W/m² dan 25 °C. Catat keluaran modul. Pilih Ke inverter. Pastikan satu panel konversi muncul, menu lama tidak menghalangi dan G/T tetap.
- [ ] Dinda 09 · Off-grid, tiga beban, Mulai, tab 2 Inverter. Periksa input, AC, rugi, defisit, legenda DC kuning dan AC toska, serta ilustrasi PWM.
- [ ] 10 · Matikan Kipas dan Beban praktik. Sisakan 100 W. Catat daya terserap, rugi dan potensi tidak digunakan.
- [ ] 11 · On-grid, Mulai, tunggu sinkronisasi. Catat arah pertukaran dengan beban 1.500 W dan perubahan konfigurasi 1S1P ke 7S1P.
- [ ] 12 · Naikkan kebutuhan 500 W lima kali menjadi 4.000 W. Cocokkan angka impor dan arah animasi. Pastikan ekspor nol.
- [ ] 13 · Pilih 4 Beban dan putuskan PLN virtual. Periksa defisit serta AC dan impor nol. Tekan Selesai. Simpan ringkasan dan ID sesi sebelum reset.
- [ ] M01 · Amati startup, halaman, interior, eksterior, kaca, material magenta, clipping dan posisi panel dari beberapa arah. Bandingkan Game View normal dan diperbesar. Uji apakah angka kembali terbaca saat tangan diturunkan.
- [ ] M02 · Uji stik, snap 30°/45°, simpan titik lalu kembali setelah berpindah. Uji tangga, pagar, dinding dan pintu virtual. Jangan gunakan penghalang fisik.
- [ ] M03 · Uji kiri dan kanan terpisah. Buka/tutup popup, grip panel, pintu, kabinet, baterai dan trainer. Tahan lalu lepas trigger saat berpindah halaman. Catat aksi ganda atau salah sasaran.
- [ ] M04 tambahan · Konfirmasi gerak foton, pemisahan muatan dan dua arah arus. Buka/tutup rangkaian dan satukan lapisan. Uji Kembali, batal ulang, ulang terkonfirmasi, ID baru, meter nol dan langkah awal. Batal keluar sebelum menguji konfirmasi keluar terakhir. Catat perilaku Editor terpisah dari penutupan APK.

## Headset dan validasi

- [ ] Bersama · Ulangi F13 A. Cek Developer Mode, otorisasi ADB, serial target, SDK ≥34, ARM64 dan aplikasi yang sudah terpasang. Berhenti jika ada paket lama. Izin instalasi dan peluncuran terpisah.
- [ ] Bersama · Jalankan A–E fase 13 pada Quest. Rekam logcat, tracking kedua Touch, stereo, startup, sesi penuh, keluar dan buka ulang. Ukur FPS aplikasi, CPU/GPU, memori, panas serta kenyamanan menurut F11 §8. Target awal 72 FPS. Hentikan sesi jika tidak nyaman.
- [ ] Dinda dan ahli materi · Tinjau selektivitas fuse/breaker virtual, batas waktu dan asumsi. Jaki dan ahli materi meninjau arah muatan, Vmp tetap dan koefisien suhu. Ahli media menilai teks, oklusi dan kontrol di headset.
- [ ] Pembimbing · Setujui kesesuaian proposal, instrumen terpisah, perlindungan data, rubrik, metode dan kriteria sebelum pengambilan data. Jangan memakai catatan pilot sebagai hasil responden.
- [ ] Bersama · Putuskan tindak lanjut tiap temuan. Perubahan kode atau build memerlukan keputusan terpisah. Uji regresi dan cocokkan hash versi yang benar-benar diuji.

## Lembar eksternal B05 — gunakan salinan kosong per sesi

ID peserta anonim ____ · ID sesi anonim aplikasi ____ · ID percobaan ____ · waktu relatif ____ · versi dan hash ____ · platform ____ · mode ____ · kode bukti ____ · kode pengamat ____.

Gunakan pasangan ID peserta dan sesi yang sama pada kedua lembar. Jangan merekam nama, NIM atau serial perangkat pada formulir. Setelah reset buat baris sesi baru. Catat prediksi sebelum menampilkan hasil. Simpan jawaban asli, pisahkan hitungan pemeriksa, dan tandai data yang tertutup sebagai tidak terbaca. Jangan mengisi pengamatan dari perhitungan. Simpan bukti tanpa identitas di lokasi yang disepakati, di luar repositori.

### J06 — Lembar Jaki

ID peserta ____ · sesi ____ · percobaan ____ · identitas versi/bukti B05 ____.

| Percobaan | Prediksi peserta sebelum perubahan | Pengamatan G, Tsel, V, A, W modul dan string | Alasan peserta | Hitungan pemeriksa P = V × I, perubahan W dan selisih pembulatan | Umpan balik |
|---|---|---|---|---|---|
| G 1.000 ke 500 W/m² pada 25 °C | | | | | |
| Suhu 25 ke 50 °C pada 500 W/m² | | | | | |
| Pulihkan acuan dan jelaskan sel → modul → string | | | | | |

Penjelasan pembentukan dan pemisahan muatan ____ · kode penilai ____ · versi rubrik disetujui ____ · penilaian Jaki saja ____ · bukti ____.

### D06 — Lembar Dinda

ID peserta ____ · sesi ____ · percobaan ____ · identitas versi/bukti B05 ____.

| Percobaan pada G/T tetap | Prediksi peserta | Pengamatan PV tersedia, DC masuk, AC, beban, impor/ekspor dan defisit dalam W | Alasan peserta | Hitungan pemeriksa dan selisih terhadap layar | Umpan balik |
|---|---|---|---|---|---|
| Off-grid 600 W ke 100 W | | | | | |
| On-grid 1.500 W ke 4.000 W | | | | | |
| PLN virtual padam | | | | | |

Hitung rugi = DC masuk − AC, potensi tidak digunakan = PV tersedia − DC masuk, efisiensi = 100 × AC / DC masuk jika input positif. Catat rasio tak terdefinisi jika input nol. Pisahkan impor dan ekspor. Jangan menjumlahkan kapasitas dua mode.

Kode penilai ____ · versi rubrik disetujui ____ · penilaian Dinda saja ____ · bukti ____.

Kedua penilai harus dapat menelusuri hasil masing-masing dari ID, versi, kondisi awal, jawaban, observasi dan hitungan. Kolom penilaian tetap kosong sampai rubrik disetujui. Tidak ada skor gabungan atau ambang yang ditentukan di sini.
