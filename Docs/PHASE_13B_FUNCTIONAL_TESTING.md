# Fase 13B — Pengujian fungsional dan simulator VR

21 Desember 2026 · Satu aplikasi VR PLTS ITPLN · Target akhir Meta Quest 2 standalone

## 1. Keputusan dan baseline

**PARTIAL.** Alur logis praktikum mencapai langkah 13 dan dapat dimulai kembali di Play Mode. Belum ada bukti keberhasilan penggunaan dua controller fisik, kelayakan visual stereo, kenyamanan atau kinerja Quest. Pengambilan data penelitian masih ditunda.

- Acuan Docs/FULL_PROJECT_AUDIT.md dan PHASE_02 sampai PHASE_13A. F03 menetapkan kebutuhan, F04 angka acuan, F05–08 integrasi dan kontrol, F09–10 baseline Editor, F11–13 paket dan protokol. F13A K01–K08 digunakan untuk menilai risiko. Daftar dokumen yang dibaca ada di inputs.txt.
- Proyek utama pada main, baseline 21 tracked berubah dan 24 untracked sebelum penulisan laporan. Unity utama PID 20520 menampilkan ITPLNCampusPLTS Windows DX11. Tidak masuk Play Mode pada proyek utama. Pengujian memakai data tersimpan di disk, bukan perubahan yang mungkin masih ada dalam memori Editor.
- Direktori bukti W = C:\Users\Acer\PLTS13B. Project di dalam W berasal dari salinan Assets, Packages dan ProjectSettings. Scene S = Assets/Scenes/ITPLNCampusPLTS.unity. Unity 6000.3.27f2 Windows batchmode dengan grafis, Test Framework 1.6.0, XRI 3.5.1, XR Interaction Simulator versi proyek. Tidak memasang simulator kedua.
- Console diperiksa lewat log Editor salinan. import.log selesai exit 0. UPM mencatat peringatan sertifikat di %LOCALAPPDATA%\Unity\Editor\upm.log, resolusi paket tetap selesai. Ada peringatan shader Hidden/Simulation/Synthetic Lit. play.log mencatat XR_ERROR_RUNTIME_UNAVAILABLE dan OpenXR Display gagal saat startup Windows. Ini membatasi bukti XR native. Tidak ada kesimpulan shader APK rusak dari peringatan tersebut.
- Interpretasi PASS hanya untuk asersi yang disebut. FAIL berarti kriteria yang diuji tidak terpenuhi. PARTIAL berarti ada bagian yang belum terbukti. NOT TESTED berarti belum ada pengujian. NOT APPLICABLE berarti tidak relevan dengan konfigurasi. Tidak ada penilaian visual dari tangkapan layar atau headset di fase ini.

## 2. Metode dan jejak bukti

Runner memakai -runTests -testPlatform PlayMode -testFilter PLTS13B. Skrip eksternal hanya di salinan W\Project\Assets\Phase13BTests. W\first.cs menyimpan versi awal. Tiap kasus memuat ulang S, menunggu beberapa frame dan mengambil komponen runtime. Metode dipanggil lewat refleksi untuk memeriksa perilaku model. Event Button.onClick dan input keyboard sintetik dilaporkan terpisah. Tidak ada injeksi langsung ke field langkah untuk meloloskan praktikum. Beberapa waktu simulasi dipercepat melalui Evaluate(dt). Ini tidak menguji waktu respons manusia.

Putaran pertama W\results.xml, W\events.txt dan W\play.log berisi 14 kasus, 11 Passed dan 3 Failed. Exit 2. Tiga kasus bermasalah adalah Buttons, Protect dan Simulator. Detail uji ulang di akhir laporan. Angka, koordinat dan status berikut berasal dari W\events.txt kecuali disebut berbeda. Nomor baris mengacu pada play.log. Tidak ada data headset baru.

## 3. Lingkungan dan interaksi bersama

| Cakupan | Hasil aktual | Status dan batas |
|---|---|---|
| Startup, posisi dan menu | Campus:2374 dan setup berulang menampilkan S, kamera (13,96 / 1,36 / 0,45), menu aktif, satu XROrigin. 7.817 transform, 0 komponen null dalam hierarki S pada snapshot, 4.239 collider. | PASS struktur. Tampilan loading, tinggi pengguna dan kesesuaian interior/eksterior NOT TESTED secara visual. |
| Navigasi, teleport, collision | Campus menolak kembali sebelum simpan. Physics:7965 CharacterController.Move ke bawah mendapat Below. Setelah digeser 0,55 m, posisi z 1,00 kembali 0,45. Tinggi kamera akhir 1,42 dibanding awal 1,36. | PASS kontak lantai dan kembali horizontal. PARTIAL untuk dinding, tangga, gerakan stik, heading dan target terhalang. |
| Rotasi | Campus memanggil VrComfort.Snap 30 dan 45, keduanya menghasilkan pesan sudut aktif. | PARTIAL. Belum diukur transform rotasi akibat stik. |
| Pintu dan kabinet | Doors:3289 membalik IsOpen lalu mengembalikannya untuk tiga pintu geser, dua ayun, empat penutup FSC. Cabinet:2122 membuka kabinet baterai, Removed(0) membuat interlock tidak siap dan Install(0) mengembalikan flag terpasang. | PASS logika. Animasi penuh, grip, jarak dock dan collision saat menutup NOT TESTED. |
| Trainer | Trainer:10610 menjalankan Operate(0–9), menegaskan status inverter aktif setelah START dan mati setelah STOP. | PARTIAL. Daya setiap sumber, visual lampu dan tombol fisik belum diverifikasi satu per satu. |
| Panel, informasi dan UI | Journey:5617 memanggil popup PANEL SURYA lalu membuka lab. Campus mendeteksi 13 EquipmentInfoTarget dan dua TrackedDeviceGraphicRaycaster. Jumlah komponen tidak sama dengan jumlah kelompok informasi. | PARTIAL. Judul dan deskripsi tes dikirim langsung. Cakupan seluruh target dari ray belum terbukti. |
| Dashboard dan inverter | Off:7450, Balance:978 dan Grid:3839 menguji keluaran dan pembaruan tampilan. SolarMonitoringUI dan ElectricalLoadVisual ditemukan. | PARTIAL. Sakelar inverter manual lama, keterbacaan, tombol keluar dan ray fisik belum diuji. |
| Audio | Campus tidak menemukan AudioSource pada snapshot hierarki S. | NOT APPLICABLE untuk pemutaran sumber yang tidak ditemukan. Audio yang dibuat belakangan NOT TESTED. |

## 4. Jaki — Pembangkitan DC

Detail:2826, Journey:5617 dan PV:8618. Bukti pada SL = Assets/PLTS/SolarLearning, khususnya PhotovoltaicLab.cs, SolarPanelSimulation.cs, SolarMonitoringUI.cs dan CampusLearningJourney.cs.

- PASS kondisi modul terpisah. Pada tahap 1 indeks internal, Advance terlalu dini tertahan, lalu setelah Toggle dan waktu animasi syarat Expanded diterima. Penyatuan kembali dan ketepatan masing-masing lapisan secara visual belum dinilai.
- PASS status animasi. Foton aktif pada tahap foton, elektron dan hole aktif di y lokal +26,16 dan −26,16. Rangkaian dapat dibuka dan ditutup menurut CircuitActive. Pada G nol objek foton mati. PARTIAL untuk bentuk sel 3D, arah arus konvensional, keterbacaan dan penjelasan pendidikan.
- Tiga SolarHistoryGraph masing-masing memuat empat sampel setelah pengamatan. PARTIAL karena bentuk kurva, skala dan riwayat seluruh variabel belum diverifikasi.

### Matriks PV manual

Setiap baris menunjukkan W harapan → aktual untuk 1S1P, dibulatkan dua desimal. Toleransi absolut 0,02 dalam satuan besaran yang diuji. Daya acuan = 545 × G/1000 × (1 − 0,004 × (Tsel − 25)). G dan suhu aktual tercatat sesuai masukan. Untuk setiap kombinasi diuji juga V × I, P string = 7 × P modul dan kesamaan arus kedua konfigurasi.

| G W/m² | 25 °C | 50 °C | Status |
|---:|---:|---:|---|
| 0 | 0 → 0 | 0 → 0 | PASS |
| 100 | 54,50 → 54,50 | 49,05 → 49,05 | PASS |
| 500 | 272,50 → 272,50 | 245,25 → 245,25 | PASS |
| 1.000 | 545 → 545 | 490,50 → 490,50 | PASS |
| 1.400 | 763 → 763 | 686,70 → 686,70 | PASS |

Saat gelap V dan I nol. Saat daya positif model menahan Vmp modul pada 40,8 V. Arus pada 1.000 W/m² turun dari 13,358 A menjadi 12,022 A ketika suhu naik dari 25 ke 50 °C. Tegangan tidak dimodelkan sebagai kurva suhu nyata. G 1.400 adalah pengujian batas lewat API model, bukan bukti tersedia tombol dengan nilai tersebut.

## 5. Dinda — Konversi dan distribusi

Bukti SL/EnergyConversionLab.cs, EnergyFlowAnimation.cs, InverterWaveformGraphic.cs, OnGridSimulation.cs, SL/Protection/ElectricalNetworkSimulation.cs dan Assets/PLTS/OffGridCabinet/InverterSimulation.cs. Toleransi numerik sama dengan bagian 4.

| Kasus | Harapan dan hasil aktual | Status |
|---|---|---|
| Off-grid, PV 545 W, permintaan 600 W | Input 545 → 545 W. AC 512,30 → 512,30 W. Dashboard 94%, defisit 87,7 W. Rugi 32,7 W dihitung dari selisih. | PASS |
| Beban 100 W lalu nol | Input 106,38 W dan AC 100 W sesuai acuan. Setelah seluruh cabang mati AC 0 W. Stop juga 0 W. | PASS |
| Dashboard dan neraca | Balance membandingkan nilai internal DC/AC terakhir UI dengan inverter untuk permintaan 600, 500, 300 dan 0 W. AC masing-masing 512,30 / 500 / 300 / 0 W. AC + rugi + tak diserap tetap 545 W. Efisiensi tanpa input tampil sebagai tanda pisah. | PASS numerik |
| Perubahan DC, PWM, AC, aliran energi | Explain(0–3) dipanggil. Status Live grafik benar saat AC positif lalu mati tanpa beban. Ada 12 EnergyFlowAnimation saat snapshot. | PARTIAL. Bentuk gelombang, animasi penanda, polaritas, jalur sampai beban dan teks materi belum diperiksa secara visual. |
| On-grid, 7S1P | Setelah Evaluate(30), AC 3.662,40 W. Permintaan 1.500 W menghasilkan ekspor 2.162,40 W. Lima kenaikan 500 W menghasilkan impor 337,60 W dan ekspor nol pada 4.000 W. | PASS |
| PLN padam dan reset | Saat daya diminta 4.000 W, AC serta impor nol dan kekurangan 4.000 W. Reset mengembalikan permintaan 1.500 W dan produksi 0 kWh. Tiga siklus Grid lulus. | PASS |
| Proteksi | Protect:8186 dan play.log:8441 merekam putusnya sekring virtual. Reset breaker saja tidak memulihkan daya. | Lihat uji ulang. Pengujian fisik peralatan listrik di luar lingkup. |

## 6. Integrasi, kondisi ekstrem dan regresi

Journey menggunakan Begin, Hide, Show, Open, Select, Experiment, Mode, Explain, Load, StartSystem dan Advance. Setiap transisi memeriksa nomor langkah aktual. Ini menguji gerbang logika, bukan navigasi pengguna dari satu objek ke objek lain. Bukti W\play.log:5617–7449 dan W\events.txt.

| Langkah pengguna | Observasi | Status |
|---|---|---|
| 1–2 | Membuka panel dan lab. Tombol lanjut secara logis tertahan sebelum modul dipisah, kemudian diterima. | PASS |
| 3–5 | Tahap foton, muatan dan arus memiliki Ready True dengan fase animasi bergerak dan P 545 W. | PASS |
| 6–8 | G 500 pada 25 dan 50 °C menghasilkan 272,5 dan 245,25 W. Kembali G 1.000 dan 25 °C menghasilkan 545 W. | PASS |
| 9–10 | Konversi off-grid menerima hasil pembangkitan. AC awal 512,30 W, sesudah dua cabang dinonaktifkan 100 W. | PASS |
| 11–12 | Beralih ke on-grid menghentikan off-grid. AC 3.662,40 W dan kondisi ekspor lalu impor memenuhi Ready. | PASS |
| 13 | PLN diputus, AC nol. play.log:7168 mencatat langkah 13. Advance mencapai 13, Restart kembali 0 dan grid berhenti. | PASS |

**Cakupan ekstrem.** G nol, rendah, sedang dan batas atas serta perubahan suhu diuji PV. Inverter trainer diuji START/STOP, StopSimulation off-grid diuji saat beban sudah nol sehingga pemutusan inverter manual berbeban belum terbukti. Permintaan 600 W melebihi keluaran 512,3 W. Beban nol, jaringan putus dan reset saat sistem berjalan diuji Grid dan Balance. Grid mengulang transisi off-grid ke on-grid lalu reset tiga kali. Pergantian halaman berulang tanpa reset, keluar saat praktikum berlangsung, resume OS dan pengembalian semua status mekanis belum diuji. Tidak ditemukan NaN atau Infinity pada nilai yang tercatat dalam events.txt. Ini bukan jaminan untuk seluruh state internal.

**Regresi.** Hasil model sejalan dengan sampel F04–06, gerbang alur F07 dan fungsi kembali F08. Uji ulang hanya sebagian dari cakupan F10. Tidak ada bukti regresi terkonfirmasi pada jalur yang lulus. F13A K02 tidak muncul pada startup normal. K03 tetap terbuka untuk input fisik. K04 pencatatan prediksi dan alasan peserta tetap PARTIAL. K05 performa Quest dan K06–K07 tampilan aset belum diuji. K08 kurva I–V, baterai dinamis dan teleport bebas tetap di luar cakupan wajib. Reload scene di tiap setup bukan cold start APK.

## 7. Pengujian manual yang menunggu pengguna

Gunakan salinan W\Project setelah runner selesai. Jangan simpan perubahan scene. Buka S di Unity 6000.3.27f2, masuk Play Mode dan fokuskan Game. Gunakan petunjuk kontrol pada overlay XR Interaction Simulator sesuai mode yang aktif. Untuk headset kelak, ikuti persetujuan instalasi dan peluncuran F13 secara terpisah.

1. **M01** Amati loading, satu kamera, tinggi, kampus, plang, panel, interior, tangga, shader magenta dan teks. Catat lokasi atau tangkapan layar bila ada masalah.
2. **M02** Ikuti bantuan simulator untuk bergerak dan mengubah arah. Coba putar 30° dan 45°, simpan titik lalu kembali dari lokasi berbeda. Cek collision dinding, pintu dan tujuan virtual terhalang.
3. **M03** Pilih tangan kiri lalu kanan, arahkan ray dan tekan trigger. Uji grip, panel informasi, sakelar, kabinet, baterai, pintu serta trainer. Pastikan satu aksi per tekan dan tidak terjadi klik tembus.
4. **M04** Jalankan Praktikum sampai selesai tanpa skrip. Cek urutan lapisan, penjelasan dan arah elektron, grafik, penanda DC/AC, PWM, filter, rugi dan arah aliran PLN. Bandingkan dengan angka bagian 4–5. Uji tutup dan lanjutkan, reset, keluar dan buka kembali.
5. **M05** Khusus Quest. Periksa stereo, tracking dua Touch, kenyamanan, suspend/resume dan stabilitas 20–30 menit. Ikuti F11 §8 untuk target 72 FPS. Hentikan bila tidak nyaman.

Kirim per ID perangkat, tindakan, hasil aktual, status dan bukti. Hasil simulator dan headset dicatat terpisah.

### Konfirmasi manual lanjutan

- M01 PARTIAL. Screenshot pengguna codex-clipboard-5ecc8936-60fb-4bba-ada1-36803514889c.png memperlihatkan Game View, eksterior kampus, menu utama, dua model controller dan ray. Teks beberapa tombol tampak berdekatan pada ukuran tangkapan ini. Periksa kembali pada Game View yang diperbesar sebelum menyimpulkan ada masalah tata letak.
- M02 PASS untuk gerak dasar kamera berdasarkan konfirmasi pengguna “bisa bergerak”. M02 keseluruhan PARTIAL. Tombol spesifik, putaran, collision dan teleport manual belum dikonfirmasi. Hasil ini melengkapi uji sintetis bagian 8.
- M03 dan M04 PARTIAL. Screenshot pengguna codex-clipboard-0cb80f82-3f91-449f-8265-246e0d5883f3.png memperlihatkan petunjuk 01/13 KENALI ALAT dan tombol Tutup di simulator. PASS untuk tampilan petunjuk awal. Metode input, penutupan petunjuk, pemilihan panel dan kelanjutan praktikum belum dikonfirmasi.
- M03/M04 lanjutan · PASS untuk tampilan lab Fotovoltaik pada tab Modul dengan indikator 01/13 Siap. Screenshot codex-clipboard-129b5394-d0e7-4207-b581-d6ec8592d1e8.png menunjukkan lapisan masih menyatu, 1.000 W/m², 40,8 V, 13,36 A, 545 W dan 3.815 W untuk string. Model controller menutupi sebagian angka dan tombol pada pose ini. Pemisahan manual dan transisi 02/13 belum dikonfirmasi.
- M04 · PASS untuk tampilan modul terpisah di simulator. Screenshot codex-clipboard-2edf211b-1c42-4b78-a14e-5ed2fa7cb98e.png menunjukkan 02/13 Siap, lima lapisan dengan sel silikon biru di antara dua lapisan EVA, dan tombol Satukan lapisan. Kelancaran animasi dan penyatuan kembali belum dikonfirmasi.
- M04 · PASS untuk tampilan Foton di simulator. Screenshot codex-clipboard-aa311dd5-fd3c-4917-b692-2a7e6acad49f.png menunjukkan 03/13 Siap, tab 2 Foton aktif, penanda kuning di area biru sel, G 1.000 W/m² dan suhu sel 25 °C. Gerakan foton belum dikonfirmasi pengguna.
- M04 · PASS untuk tampilan Muatan di simulator. Screenshot codex-clipboard-f95ce086-770a-4a76-aa4f-4b3a5ab634fc.png menunjukkan 04/13 Siap, tab 3 Muatan aktif, elektron biru di atas dan hole merah di bawah garis sambungan. Arah gerak kedua penanda belum dikonfirmasi pengguna.
- M04 · PASS untuk gerakan penanda Arus di simulator. Pengguna mengonfirmasi “ada pergerakan”. Screenshot codex-clipboard-ad45ee9f-de03-42cb-bfc9-9e8aa35486d6.png menunjukkan 05/13 Siap, tab 4 Arus aktif dan rangkaian tertutup. Arah relatif kedua penanda serta respons saat rangkaian dibuka belum dikonfirmasi.
- M04 · Eksperimen Daya DC 06/13 PARTIAL. Screenshot codex-clipboard-6b6a61e3-67c7-4ae9-8696-67298cb3f9b6.png menunjukkan 25 °C, modul 40,8 V dan 6,68 A, string 7S1P 285,6 V, 6,68 A dan 1.907,5 W. Daya modul yang dihitung dari string adalah 272,5 W. Controller menutupi nilai irradiance dan sebagian daya modul. Indikator Siap di luar bingkai.
- M05 NOT TESTED. Belum ada hasil headset fisik.

## 8. Hasil uji ulang dan keputusan akhir

W\retry.xml mencatat Buttons, Protect dan Simulator Passed. W\retry-events.txt dan W\retry.log menyimpan observasi. Skrip pengujian kedua ada di W\Project\Assets\Phase13BTests\PLTS13B.cs. Perubahan hanya pada alat uji di luar proyek utama.

| Kasus | Penyebab hasil pertama dan bukti uji ulang | Keputusan |
|---|---|---|
| Buttons | Pencarian Invoke lewat refleksi ambigu. Uji ulang menggunakan UnityEvent.Invoke pada onClick sebenarnya, tiga kali per tombol. Berhenti menghasilkan playing false, Mulai true, Ulangi true, Reset false dengan phase 0. | PASS callback. Bukan bukti ray dan trigger. |
| Protect | Satu panggilan Evaluate(2) pada injeksi 35 A menyebabkan fuse putus. Setelah ClearFaults dan ResetBreakers, AC tetap 0 W sebagaimana mestinya. Isolasi, servis fuse/SPD dan penyambungan kembali memulihkan 512,30 W. Setelah injeksi berikutnya, 20 × 0,02 s menghasilkan breaker trip dan fuse utuh. Reset setelah hapus gangguan memulihkan 512,30 W. | PASS kedua prosedur. PARTIAL konsistensi waktu. Durasi total berbeda sehingga belum membuktikan bug pada durasi identik. AC fault dan surge terpisah NOT TESTED. |
| Simulator | Awalnya Keyboard.current null. Uji ulang menambah keyboard virtual ke Input System. Simulator aktif, satu XRSimulatedHMD dan dua XRSimulatedController terdaftar. Dua belas frame W sintetis tidak mengubah posisi kamera pada presisi log (13,96 / 1,36 / 0,45). Tes memeriksa ketersediaan perangkat, tanpa asersi perpindahan. | PASS registrasi saja. PARTIAL gerak. Ulangi manual setelah memilih target FPS, tunggu lebih dari satu detik, tekan W di Game. |

**Rekap.** 11 kasus lulus pada putaran awal dan tiga kasus lulus setelah revisi pengujian. Ini bukan satu putaran bersih 14/14 dan bukan persentase fitur yang siap digunakan. Tidak ditemukan NullReferenceException atau MissingReferenceException pada pencarian log Play Mode. Tidak ada bukti crash selama skenario yang dicatat. Tidak ada pengukuran FPS headset.

## 9. Prioritas dan tindakan fase 14

Lihat Docs/BUG_TRACKER.md. P0 tetap pada hambatan perangkat F13, P1 pada pembuktian kontrol dan data penelitian, P2 pada sensitivitas proteksi dan peringatan grafis. Tiga kegagalan awal tidak dihitung sebagai tiga bug aplikasi. Simpan log asli. Reproduksi dengan input pengguna terlebih dahulu dan bedakan lingkungan Windows dari target Android. Jangan mengubah proteksi sebelum membandingkan interval total identik dan batas deltaTime runtime. Lakukan regresi ulang jika ada perubahan yang disetujui.

## 10. Integritas

SHA-256 S pada proyek utama dan salinan setelah tes sama, E385D68AEF20FCBBD6B78BD34C09650A82B2B200DF471A6CA52D1843B217EACF. Hash APK tetap E0C458724707B233B1F42CD912C0C4A57AE43D99C5BC45B2B044F079752F3BD7 sesuai F12. Proyek utama menerima dua dokumen saja. Tidak dilakukan build APK, instalasi, commit, push atau perbaikan aplikasi.
