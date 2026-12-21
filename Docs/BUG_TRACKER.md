# VR_PLTS_ITPLN — Daftar bug dan hambatan fase 13B

21 Desember 2026. W = C:\Users\Acer\PLTS13B. S = Assets/Scenes/ITPLNCampusPLTS.unity. Penanggung jawab di bawah merupakan usulan tindak lanjut berdasarkan F03, bukan atribusi kesalahan. Prioritas P0 Critical, P1 High, P2 Medium dan P3 Low. Tidak ada perbaikan aplikasi pada fase ini. Belum ada regresi kode aplikasi yang terkonfirmasi.

## B13B-01 · P0 · Koneksi Quest · Bersama · FAIL terakhir, lingkungan

- Reproduksi sebelumnya di Docs/PHASE_13_HEADSET_TESTING.md bagian bukti otomatis. Hubungkan headset, periksa adb devices -l serta deteksi USB Windows.
- Harapan satu perangkat berstatus device. Hasil terakhir daftar kosong. Tidak diuji ulang dalam fase ini. Objek terkait perangkat USB dan ADB, tidak ada GameObject penyebab yang teridentifikasi.
- Tindakan sebelum pengujian fisik. Periksa kabel data, Developer Mode, otorisasi dan paket lama. Tunggu persetujuan sebelum instalasi serta peluncuran.

## B13B-02 · P1 awal · Gerak dasar simulator · Bersama · PASS manual

- Reproduksi PLTS13B.Simulator pada S di Windows batchmode. Keyboard.current awalnya null. Tambahkan keyboard virtual dan kirim W selama 12 frame.
- Harapan pada target translasi yang aktif, kamera bergerak saat jalur bebas. Aktual posisi tercatat sama sebelum dan sesudah. W\results.xml, retry.xml dan retry-events.txt. Tidak ada asersi jarak. Target input aktif tidak direkam.
- Terkait XR Interaction Simulator, Assets/Samples/XR Interaction Toolkit/3.5.1/XR Interaction Simulator/XR Interaction Simulator Controls.inputactions, Main/Z Translate dan Cycle Devices. Library/PackageCache/com.unity.xr.interaction.toolkit@63ca3b7ce776/Runtime/Inputs/Simulation/XRInteractionSimulator.cs:1491 memeriksa mode FPS dan waktu.
- Pengguna mengonfirmasi “bisa bergerak” di Game View. Lihat F13B §7, M02. Hambatan gerak dasar ditutup untuk penggunaan manual. Penyebab hasil sintetis belum diketahui. Tidak ada dasar untuk mengubah kode gerak. Uji ray kedua tangan tetap terbuka di M03.

## B13B-03 · P1 · OpenXR Windows · Bersama · FAIL lingkungan

- Reproduksi Play Mode di salinan tanpa runtime XR Windows yang tersedia. Harapan inisialisasi display bila runtime tersedia. Aktual XR_ERROR_RUNTIME_UNAVAILABLE dan kegagalan OpenXR Display di W\play.log, juga kegagalan display di retry.log. Simulator tetap terdaftar.
- Terkait OpenXRLoader dan Assets/XR/Settings/OpenXRPackageSettings.asset. Pisahkan hasil simulator, Windows native dan Quest Android. Tidak perlu mengganti platform aplikasi untuk menyelesaikan tes simulator. Verifikasi startup standalone pada F13.

## B13B-04 · P2 · Urutan proteksi DC · Dinda · PARTIAL, risiko model

- Pada S dengan 1.000 W/m² dan 25 °C jalankan sistem, InjectDcFault kemudian Evaluate(2). Harapan awal penguji pemulihan setelah reset breaker. Aktual fuse putus, reset tidak mengalirkan daya sampai diservis dalam kondisi terisolasi. Pada uji berikutnya dengan 20 langkah 0,02 detik breaker trip lebih dahulu. W\play.log:8441 dan retry-events.txt.
- Assets/PLTS/SolarLearning/Protection/ElectricalNetworkSimulation.cs, Prepare. S memuat sensor uji 35 A, fuse 25 A, batas kelebihan I²t 900 dan jeda breaker 0,25 detik. Satu langkah 2 detik menambah 1.200 pada akumulator sehingga kondisi fuse diperiksa lebih dahulu. Ini pemanggilan langsung, bukan bukti kegagalan saat frame normal.
- Tindakan. Bandingkan kondisi awal identik dengan 1 × 2 s, 10 × 0,2 s dan 100 × 0,02 s. Sepakati prioritas waktu kejadian dengan ahli sebelum mempertimbangkan koreksi. Jangan menerapkan skenario ke perangkat listrik fisik.

## B13B-05 · P2 · Shader simulasi · Bersama · PARTIAL

- Reproduksi impor salinan baru Unity Windows. Harapan shader yang dipakai tampil benar. W\import.log memperingatkan Hidden/Simulation/Synthetic Lit tanpa subshader didukung. Dampak pada objek S belum terbukti.
- Periksa material aktual pada M01 dan cocokkan dengan referensi yang dilaporkan F13A K06. Jangan mengubah seluruh material berdasarkan log shader tersembunyi.

## B13B-06 · P1 · Bukti praktikum · Jaki dan Dinda · PARTIAL, celah kebutuhan

- Selesaikan Journey lalu periksa jejak pada W\play.log:7168 dan SL/CampusLearningJourney.cs bagian Advance (SL = Assets/PLTS/SolarLearning). Harapan F03 B05/J06/D06 mencakup prediksi, alasan, hasil dan penilaian terpisah. Log langkah berisi ID dan angka model, belum membuktikan jawaban individual dapat direkonstruksi.
- Siapkan dan uji lembar jawaban terpisah sesuai keputusan pembimbing. Jangan mengartikan langkah ke-13 sebagai skor atau kelulusan mahasiswa.

## Catatan alat uji

AmbiguousMatchException pada Buttons berasal dari pemilihan overload oleh W\first.cs. Pemanggilan event bertipe eksplisit lolos uji ulang. Keyboard yang semula tidak tersedia dan asumsi reset fuse juga ditangani pada alat uji. Tidak ada perubahan source aplikasi. Hasil manual yang belum diberikan tetap NOT TESTED. P3 belum ada temuan baru.

## Pembaruan fase 14 — status terkini menggantikan penilaian awal

Rincian dan tabel bukti pada PHASE_14_PROJECT_STABILIZATION.md, log lokal C:\Users\Acer\PLTS14\events.txt dan results.xml.

| ID | Klasifikasi terbaru | Keputusan |
|---|---|---|
| B13B-01 | P0 · lingkungan · FAIL | ADB kembali kosong. Menunggu Quest. |
| B13B-02 | Selesai · PASS gerak manual | W sintetik adalah keterbatasan uji. Ray dua tangan tetap menunggu M03. |
| B13B-03 | P1 · lingkungan Windows · FAIL | XR_ERROR_RUNTIME_UNAVAILABLE muncul lagi. Jalur Play Mode tetap menjalankan kedua tes. |
| B13B-04 | P2 · bug numerik model terkonfirmasi · FAIL invariansi interval | Belum ada bukti salah pemutus pada frame normal Quest. Menunggu keputusan. |
| B13B-05 | P2 · risiko visual · PARTIAL | Tidak ada shader hilang, unsupported atau Synthetic Lit pada slot renderer aktif yang diperiksa. Pantau Android. |
| B13B-06 | P1 · kebutuhan penelitian · PARTIAL | Draf J06, D06 dan B05 tersedia di REMAINING_TASKS_BEFORE_RELEASE.md. Belum disetujui atau diuji dengan penilai. |

### B13B-04 · Rencana koreksi minimal untuk persetujuan

Dinda · proteksi virtual. Jalankan PLTS14.Check pada S. Reset, mulai dengan 1.000 W/m², 25 °C, beban 600 W, sensor gangguan DC 35 A. Ulangi dari keadaan sama untuk setiap N dengan N × Evaluate(2/N). Harapan waktu dan energi konsisten untuk kejadian yang sama. Pada N=8 dan N=144 breaker trip pada 0,25 s tetapi energi sistem 0 dan 0,033600 Wh. N=1 memutus fuse karena langkah 2 s melewati dua ambang dan melebihi batas frame. N=2,6,8,10,20,100,144 memicu breaker. Semua hasil akhir 0 W.

File terkait di Assets/PLTS/SolarLearning adalah Protection/ElectricalNetworkSimulation.cs dan SolarSimulationSystem.cs. Usulan menghitung batas peristiwa paling awal dan energi bagian interval sebelum putus. Pertahankan parameter. Tinjau dengan ahli sebelum mengubah kode. Risiko penghitungan ganda, desinkronisasi cabang dan inverter serta perubahan reset. Regresi mencakup delapan interval, meter sistem/cabang/inverter, gangguan singkat, pemulihan, mode jaringan dan 13 langkah.

### UI14-01 · P2 · Bersama · oklusi teramati, penyebab belum dipastikan

M04 06 di PhotovoltaicLab dan EquipmentInfoPopup. Arahkan tangan virtual di depan angka seperti screenshot 6b6a61e3 fase 13B. Angka seharusnya dapat dibaca saat pengguna selesai memilih. Pada pose tersebut sebagian G dan daya modul tertutup. Ulangi dengan tangan diturunkan dan kedua ray. Bila tetap mengganggu, tinjau jarak panel secara lokal setelah persetujuan. Hindari perubahan global yang menggeser sasaran ray. Uji ulang seluruh tombol, keterbacaan dan kedua mata di Quest.
