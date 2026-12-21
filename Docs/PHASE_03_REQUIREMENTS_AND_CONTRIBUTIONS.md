# Phase 03 — Kebutuhan dan pembagian kontribusi VR_PLTS_ITPLN

**Keputusan rancangan:** satu aplikasi, satu lingkungan `Assets/Scenes/ITPLNCampusPLTS.unity`, satu model pembangkitan, dua pertanyaan penelitian. Jaki bertanggung jawab sampai potensi listrik DC di terminal modul. Dinda bertanggung jawab atas pemanfaatan potensi itu oleh inverter, jaringan dan beban. Keduanya bertanggung jawab atas kesinambungan pengalaman VR dan mutu bukti uji.

Analisis ini memakai [audit lengkap](FULL_PROJECT_AUDIT.md) bagian 05–10 dan 13–18, [stabilitas VR](PHASE_02_VR_STABILITY.md) termasuk uji ray lanjutan, serta pemeriksaan kode dan nilai scene lokal sesudah Phase 02. Baseline Git 7439010 dengan perubahan lokal Phase 02. Hasil uji di bawah berasal dari laporan sebelumnya. Tidak ada pelaksanaan uji baru, perubahan scene, kode, build atau keputusan antara PCVR dan APK pada fase ini.

## 1. Pembagian tugas untuk dua skripsi

| Aspek | Jaki | Dinda | Pekerjaan bersama |
|---|---|---|---|
| Judul dan tujuan | Pengembangan Media Pembelajaran Virtual Reality untuk Visualisasi Proses Pembangkitan Energi Listrik pada Panel Surya. Peserta menjelaskan bagaimana cahaya menghasilkan keluaran DC. | Pengembangan Visualisasi Konversi Energi pada Pembangkit Listrik Tenaga Surya Berbasis Virtual Reality. Peserta menelusuri ke mana energi mengalir dan mengapa keluaran berubah. | Satu sesi di laboratorium PLTS ITPLN, target Meta Quest 2. |
| Titik awal nyata | Pengendali iradiansi, suhu, visual sinar, dua konfigurasi modul dan nilai DC sudah tersedia. | Inverter, jaringan, proteksi, animasi jalur, grafik gelombang dan beban sudah tersedia. | Rig, scene, pemilih sistem, dashboard, pop-up dan uji Editor tersedia. |
| Pekerjaan pengembangan utama | Tampilan struktur sel, urutan fotovoltaik, kaitan sel–modul–string, eksperimen terkontrol G dan suhu. | Visual neraca DC–AC, rugi versus pembatasan daya, pembacaan kWh dan perbandingan distribusi off-grid/on-grid. | Kontrak data, reset, navigasi, aksesibilitas, protokol uji, identitas sesi dan rilis. |
| Bukti skripsi individual | Diagram sel tervalidasi, matriks G × suhu, rekaman respons DC dan rubrik penalaran fotovoltaik. | Diagram aliran tervalidasi, tabel neraca dan gangguan, rekaman respons beban dan rubrik konversi. | Satu versi aplikasi dan set kondisi awal yang dapat diulang, rekaman perangkat dan laporan kenyamanan. |
| Peninjau silang | Memastikan Dinda membaca konfigurasi dan potensi PV yang benar. | Memastikan Jaki membedakan arus tersedia dari arus operasi. | Bergiliran menjadi integrator scene. Catat pembuat, pemeriksa dan bukti setiap ID fitur. |

Pembagian ini merupakan usulan tanggung jawab ke depan. Audit bagian 08 mengaitkan kode simulasi dan pekerjaan lingkungan dengan sejumlah commit yang bersinggungan. Penulis commit tidak otomatis menjadi pemilik akademik semua fitur di dalamnya. Untuk keseimbangan, masing-masing memimpin satu visualisasi inti baru, satu rangkaian eksperimen, satu paket validasi ahli dan satu instrumen penilaian. Jaki memimpin validasi parameter bersama, Dinda memimpin regresi perpindahan mode. Keduanya bergantian menangani uji headset.

## 2. Apa yang sudah tersedia dan apa yang masih kurang

**Selesai di Editor** berarti perilaku yang disebut telah lulus pemeriksaan terbatas pada Phase 02. **Sebagian** berarti ada implementasi, tetapi bagian dari tujuan atau bukti uji masih kurang. **Baru** berarti belum ditemukan implementasi terhubung untuk kebutuhan spesifik tersebut. Status berbeda dari prioritas. Kriteria di bagian 3 adalah target penerimaan yang diusulkan, termasuk pengujian ulang fitur lama.

| Status | Fitur dan bukti | Batas kesimpulan |
|---|---|---|
| Selesai di Editor | Entry kampus, rig terpisah dari simulator, perbaikan collider, 7.171 transform diperiksa, 0 missing script dan 0 prefab hilang yang terdeteksi. Phase 02 dan `ProjectSettings/EditorBuildSettings.asset`. | Temuan SampleScene sebagai entry di audit awal sudah ditangani. Boot player belum terbukti. |
| Selesai di Editor | 545 W DC → 512,3 W AC dan total cabang sama, kondisi gelap, trip/pemulihan, interlock baterai, sinkronisasi on-grid → 3.662,4 W dan pemutusan jaringan. Phase 02 mencatat 22 pemeriksaan regresi. | Angka menunjukkan konsistensi model pada skenario uji. Belum membuktikan akurasi terhadap alat fisik atau pemahaman peserta. |
| Selesai di Editor | Tiga pintu geser, empat kabinet FSC, trainer, 66 kelompok informasi, start/stop dashboard. Ray mengenai 34/34 sasaran setelah jeda, 11/34 saat halaman baru diaktifkan pada frame yang sama. | Event dan ray sintetis. Jeda delapan frame adalah kondisi uji, bukan persyaratan UX. |
| Sebagian | J01, J03–J05. Sinar menuju panel, suhu dan DC sudah dimodelkan. Struktur dan pembentukan muatan belum dijelaskan oleh animasi sinar. | Kondisi otomatis disederhanakan. Bayangan mesh dan sudut panel tidak menentukan G. Vmp konstan saat menghasilkan daya. |
| Sebagian | D01–D05. Ada visual jalur, PWM/sinus ilustratif, kontrol sumber, jaringan, grafik dan meter. | Belum ada satu penjelasan yang merekonsiliasi potensi, serapan, rugi dan kebutuhan beban. Validasi arah panah, waktu dan keterbacaan masih diperlukan. |
| Sebagian | B01–B04. Infrastruktur input dan pemilih mode tersedia. | Runtime OpenXR tidak tersedia saat batch. Tidak ditemukan tujuan teleport standar. Pemilihan halaman belum menjamin proses sebelumnya berhenti. |
| Baru | J02, J06, D06, B05. Tampilan bagian dalam sel dan urutan pembentukan DC, praktikum berumpan balik per penelitian, serta rekaman hasil per sesi yang dapat dipisahkan. | Belum ditemukan rangkaian lengkap pada kode dan binding yang diperiksa. Materi eksternal di luar repositori belum dinilai. |
| Baru, opsional | J07, D08, B07. Kurva I–V tervalidasi, penyimpanan dinamis jalur utama, dan tujuan teleport khusus. | Tidak diperlukan untuk menyatakan dua pertanyaan inti terjawab. |

### Peta bukti teknis

Path berikut relatif terhadap `Assets/PLTS/`. Awalan SL berarti `SolarLearning/`. Lihat juga fileID di [audit bagian 13](FULL_PROJECT_AUDIT.md).

- **J01–J05.** SL/SolarIrradianceController.cs mengatur G manual atau sinus harian. SL/PanelTemperatureController.cs menghitung target suhu berbasis NOCT dan respons orde satu. SL/SolarIlluminationVisual.cs menggambar sinar dan membatasi kekuatan visual di 1.000 W/m². SL/SolarPanelSimulation.cs memuat PowerAt dan Evaluate. SL/SolarMonitoringUI.cs serta SL/SolarHistoryGraph.cs menampilkan hasil. Grafik daya yang diisi oleh UI perlu dibedakan dari data panel karena nilai yang dimasukkan ke powerGraph adalah inverter.OutputWatts.
- **D01–D03.** OffGridCabinet/InverterSimulation.cs membatasi daya dengan rating, beban dan efisiensi. BatteryInteraction/BatteryCabinetInteraction.cs menangani syarat pemasangan. SL/InverterWaveformGraphic.cs menggambar PWM dan sinus yang diperlambat. SL/Protection/ElectricalNetworkSimulation.cs mengatur cabang, uji gangguan dan proteksi. SL/Protection/ElectricalLoadVisual.cs serta ElectricalNetworkUI.cs memberi respons visual dan pengukuran.
- **D04–D05.** SL/OnGridSimulation.cs membaca lingkungan bersama dan mengevaluasi string tersendiri dengan kelas panel yang sama. SL/EnergyFlowAnimation.cs memilih daya DC, AC, cabang, lokal, ekspor atau impor. Audit mencatat 12 komponen aliran. Jumlah objek bukan jumlah pembangkit.
- **B01–B06.** SL/SolarSimulationSystem.cs mengatur urutan simulasi. SL/OnGridUI.cs mengatur halaman seleksi. SL/CampusEquipment.cs dan EquipmentInfoPopup.cs menghubungkan alat dengan penjelasan. HybridTrainer/HybridTrainerSimulation.cs memiliki baterai, turbin dan input surya ilustratif sendiri. SimulatorBodyCollision.cs di FuelSavePhotoReference khusus simulator desktop. Detail rig dan kesiapan Android ada di Phase 02.

## 3. Daftar fitur dan kriteria penerimaan

**Wajib** menghambat penerimaan penelitian inti bila gagal. **Pendukung** memperkuat pemahaman atau menjaga fungsi yang sudah tersedia. **Opsional** hanya masuk setelah pengujian inti stabil dan ruang lingkup disepakati. Status selesai pada komponen dasar tidak berarti seluruh kriteria lanjutan sudah terpenuhi.

Untuk uji hitung, gunakan mode manual, derating 1, γ = −0,004/°C, kondisi stabil, sakelar dan proteksi sesuai skenario. Usulan toleransi terhadap perhitungan referensi tanpa pembulatan tampilan adalah ±0,1 W, ±0,1 V, ±0,01 A, ±0,1 poin persentase dan ±0,00001 kWh untuk interval terkontrol. Kalibrasi terhadap perangkat nyata memerlukan toleransi berbeda menurut alat ukur dan pembimbing.

### Jaki — mekanisme sel dan keluaran DC

| ID | Fitur · prioritas | Kriteria penerimaan |
|---|---|---|
| J01 | Iradiansi dan suhu · wajib | G manual 0, 500 dan 1.000 W/m² dapat dipilih pada suhu tetap. Suhu 25 dan 50 °C dapat dibandingkan pada G tetap. Mode otomatis memperlihatkan malam, siang dan respons suhu. Label membedakan suhu sel dari suhu udara dan iradiansi dari energi radiasi kumulatif. |
| J02 | Struktur sel dan efek fotovoltaik · wajib | Dari panel yang sama peserta membuka tampilan sel, mengenali kontak, daerah p/n, sambungan dan jalur luar. Urutan menunjukkan penyerapan foton, pasangan elektron–hole, pemisahan muatan dan arus pada rangkaian tertutup. Arah elektron dibedakan dari arus konvensional. Pada gelap tidak ada pembangkitan terilustrasi. Ahli materi menyetujui gambar dan narasi. |
| J03 | Tegangan, arus dan daya tersedia · wajib | Satu modul pada 1.000 W/m², 25 °C menghasilkan 40,8 V, sekitar 13,36 A dan 545 W. Pada 500 W/m² daya 272,5 W. Pada 1.000 W/m² dan 50 °C daya 490,5 W. Saat G nol, daya dan arus nol tanpa NaN. Uji enam kombinasi J01 dan cek V × I = P pada data mentah. |
| J04 | Sel, modul dan string · wajib | Peserta dapat menelusuri sel → modul → string. Tampilkan 1S1P dan 7S1P dengan ID berbeda. Pada kondisi acuan, 7S1P memberi 285,6 V dan 3.815 W dengan arus sama seperti satu modul. Gunakan kelas yang sama dan jelaskan Vmp tetap sebagai asumsi. |
| J05 | Grafik eksperimen DC · pendukung | Grafik atau tabel menampilkan G, suhu sel, Vmp, Imp dan Pdc tersedia beserta satuan dan waktu. Mengurangi beban tanpa mengubah G/T tidak menurunkan kurva daya tersedia. Reset menghapus riwayat percobaan terkait. |
| J06 | Praktikum pembangkitan · wajib | Peserta memprediksi efek perubahan G dan suhu secara terpisah, menguji, lalu menjelaskan hasil. Simpan dua prediksi, hasil, alasan dan umpan balik. Rubrik menilai mekanisme sel, hubungan G/T dan konsistensi V–I–P. |
| J07 | Kurva I–V dan P–V · opsional | Hanya diterima bila data Voc, Isc, Vmp, Imp dan koefisien berasal dari referensi modul yang tervalidasi. Validasi titik acuan dan puncak daya. Perluas model sumber yang sama. Jangan menggambar kurva fisik dari Vmp konstan saja. |

### Dinda — konversi, penyaluran dan pemanfaatan

| ID | Fitur · prioritas | Kriteria penerimaan |
|---|---|---|
| D01 | DC menjadi AC · wajib | Peserta dapat mengikuti terminal DC → inverter → keluaran AC. Saat aktif, indikator DC, PWM ilustratif dan sinus sesuai status. Ketika input terputus, penyaluran berhenti. Tandai animasi lambat sebagai ilustrasi dan tampilkan nilai operasi dari model, bukan dari kecepatan animasi. |
| D02 | Efisiensi, rugi dan pembatasan · wajib | Tampilkan daya tersedia, diserap, AC, rugi dan daya tak dimanfaatkan secara berdampingan. Lulus kedua contoh pada bagian 4. Ketika serapan nol tampilkan efisiensi aktual tidak berlaku, hindari pembagian nol. Pisahkan η parameter dari η hasil. |
| D03 | Off-grid dan beban · wajib | Dengan tiga cabang 100/200/300 W dan PV acuan, total tersalur 512,3 W. Tampilkan kekurangan 87,7 W. Matikan dua cabang hingga tinggal 100 W, lalu semua cabang. Total cabang selalu sama dengan keluaran. Pelepasan baterai memutus operasi. Pemasangan mengembalikan kesiapan. Jangan menampilkan baterai menyuplai defisit pada latihan ini. |
| D04 | On-grid dan aliran dua arah · wajib | Jalur 7S1P menunggu sinkronisasi 5 s. Pada G acuan, hasil AC 3.662,4 W, beban 1.500 W, ekspor 2.162,4 W. Saat gelap dan jaringan sehat, impor 1.500 W. Saat jaringan hilang, injeksi dan impor nol. Penyambungan kembali menunggu sinkronisasi. Panah mengikuti arah dan status, tanpa impor serta ekspor positif bersamaan. |
| D05 | Distribusi dan energi · wajib | Setiap cabang memperlihatkan kondisi serta W dan kWh. Uji beban tetap 100 W selama 60 detik menghasilkan 0,001667 kWh. Saat berhenti meter tidak bertambah. Energi cabang menjumlah ke energi keluaran untuk interval yang sama. Pada jalur grid hitung impor selama tunggu dan jangan mencatat produksi sebelum sinkron. |
| D06 | Praktikum konversi · wajib | Peserta memprediksi akibat perubahan beban pada G/T tetap, menelusuri dua mode, menjelaskan selisih daya dan memilih arah pertukaran jaringan. Simpan prediksi, hasil, alasan dan umpan balik. Rubrik menilai neraca, efisiensi serta aliran energi. |
| D07 | Proteksi dan pemulihan · pendukung | Uji sensor DC 35 A selama 0,26 s memicu trip, keluaran nol, reset ditolak selama gangguan aktif dan pulih setelah gangguan dihapus serta reset. Arus uji tidak muncul sebagai produksi energi. Bedakan uji ini dari prosedur peralatan nyata. |
| D08 | Baterai dinamis off-grid · opsional | Bila disetujui, validasi kapasitas Wh, batas SOC dan efisiensi pengisian terhadap rujukan. Uji penyimpanan surplus dan suplai defisit dengan neraca energi tertutup. Jangan mengambil SOC dari trainer atau mengubah latihan lama tanpa versi skenario. |

### Bersama — prasyarat aplikasi dan bukti uji

| ID | Fitur · prioritas | Kriteria penerimaan |
|---|---|---|
| B01 | Satu entry dan rig VR · wajib | Pada jalur distribusi yang disepakati, cold start ke kampus dengan satu XR Origin, tanpa simulator desktop di player. Uji kedua Touch, recenter, pause/resume, keluar dan masuk ulang pada Quest 2. Tidak ada exception penghambat. |
| B02 | Navigasi dan UI terpadu · wajib | Satu pengguna mencapai panel luar, kabinet, inverter dalam dan dashboard tanpa melewati penghalang. Uji gerak dan snap, grip/select, trigger/UI, keterbacaan dan 34 sasaran setelah halaman siap. Uji trigger ditahan saat pindah halaman tanpa aktivasi tak disengaja. Satu rute yang nyaman cukup, teleport bukan syarat otomatis. |
| B03 | Data bersama dan pergantian mode · wajib | Lulus kontrak bagian 4. Jalankan off-grid → on-grid → off-grid tiga kali. Pembacaan sesuai ID array, G/T tetap bila diminta, waktu dan meter mode yang ditinggalkan berhenti untuk sesi terpandu. Tidak ada perhitungan atau callback ganda. |
| B04 | Konteks lab dan interaksi alat · pendukung | Regresi 66 kelompok informasi, tiga pintu, empat FSC, akses kabinet dan 10 kontrol trainer. Tombol operasional tidak membuka pop-up lain. Trainer diberi konteks eksperimen terpisah dan tidak mengubah hasil dua modul inti. |
| B05 | Bukti dan penilaian terpisah · wajib | Satu ID sesi anonim memuat ID percobaan, versi, parameter awal, hasil, waktu, jawaban serta dua skor terpisah. Dua penilai dapat merekonstruksi satu hasil Jaki dan satu hasil Dinda melalui lembar observasi atau ekspor. Ekspor otomatis tidak wajib. |
| B06 | Kesiapan uji · wajib | Dua alur selesai berurutan dan setelah reset di Quest 2 selama sesi minimal 20 menit. Catat CPU/GPU p95, frame terlewat, kenyamanan, suhu dan versi. Tetapkan target sebelum uji, misalnya anggaran 13,89 ms pada 72 Hz. Tidak ada crash, kehilangan input menetap atau hambatan kritis. |
| B07 | Teleportasi terarah · opsional | Jika diperlukan, tujuan valid hanya di permukaan yang disepakati. Tolak pagar, atap panel, interior alat dan daerah tanpa ruang kepala. Uji batal dan tujuan di kedua zona. |

## 4. Kontrak antara pembangkitan dan konversi

**Gunakan satu implementasi `SolarPanelSimulation.Evaluate` untuk kedua konfigurasi.** Di scene, SolarSimulationSystem #180668632 menghubungkan panel #180668631, pengendali cahaya #180668630, suhu #180668629, inverter #815173570, monitoring #241283631, on-grid #168231203 dan network #908890184. Dua instance dengan jumlah modul berbeda diperlukan untuk dua array fisik. Keduanya mengikuti lingkungan yang sama. UI, animasi dan penilaian cukup membaca hasil yang sudah dihitung.

Nama data berikut adalah kontrak konseptual yang diusulkan. Beberapa kolom belum tersedia sebagai satu rekaman terstruktur.

| Tahap dan pemilik | Masukan | Keluaran, penerima dan aturan |
|---|---|---|
| Sesi bersama | ID sesi, percobaan, mode, array, langkah, waktu dan reset | Satu penanda langkah serta Δt dalam detik untuk semua pembaca. Tetapkan apakah sesi dimulai, berhenti atau diulang. |
| Lingkungan Jaki | Manual atau otomatis, waktu hari, suhu udara, NOCT, transmisi | G dalam W/m² dan Tsel dalam °C untuk kedua array pada langkah yang sama. Dalam mode manual peserta mengatur G dan Tsel langsung. |
| PV Jaki | G, Tsel, Ns, Np, Pstc, Vmp referensi, γ dan derating | PowerWatts sebagai Ptersedia, Voltage sebagai Vmp model, Current sebagai Imp tersedia. Sertakan ID 1S1P atau 7S1P. Dinda dan grafik membaca tanpa menulis ulang. |
| Operasi Dinda | Data array yang dipilih, kondisi sakelar, batas inverter, jaringan, beban dan interlock | Off-grid membaca SolarInputWatts dan OutputWatts. On-grid membaca DcPower dan AcPower. Laporkan V, I operasi, status dan alasan pembatasan. Serapan selalu antara 0 dan potensi array. |
| Distribusi Dinda | Pac, permintaan, proteksi, kondisi grid dan Δt | W per cabang atau W lokal, impor, ekspor, kebutuhan tak terpenuhi dan kWh masing-masing. Semua angka ditampilkan per mode. |
| Presentasi bersama | Rekaman langkah yang sama, satuan, status | Label dan panah mengambil sumber yang sama. Jaki memeriksa grafik DC, Dinda memeriksa grafik AC. Simpan nilai mentah sebelum pembulatan tampilan. |

### Aturan integrasi dan contoh uji

1. Urutan yang diinginkan adalah masukan → lingkungan → evaluasi tiap array yang dibutuhkan → konversi → distribusi → integrasi energi → tampilan dan pencatatan. Evaluasi ulang dengan Δt = 0 boleh memperbarui tampilan, tetapi tidak menambah energi. Pisahkan waktu percobaan dari jam matahari. Satu hari visual berlangsung 180 detik secara default. Gunakan detik berlalu untuk hasil praktikum awal. Jangan menamai integral itu produksi harian. Untuk studi harian diperlukan basis waktu model yang konsisten dan tervalidasi.
2. Pertahankan rumus tunggal di SolarPanelSimulation.cs. Pada pengujian, rujukan analitisnya Ptersedia = Pstc × Ns × Np × G/1000 × max(0, 1 + γ(Tsel − 25)) × derating. Vmp dijaga tetap selama ada daya. Perubahan suhu dalam model ini memengaruhi daya dan arus. Hindari mengajarkan bahwa tegangan fisik selalu konstan. Animasi sel bersifat kualitatif. Jangan menurunkan arus baru dari jumlah partikel.
3. Pada batas inverter, Ptak terpakai = Ptersedia − Pdiserap, Prugi = Pdiserap − Pac, η = Pac/Pdiserap bila Pdiserap > 0. Energi kWh = Σ(P dalam W × Δt dalam detik)/3.600.000. Meter inverter, meter sesi dan jumlah cabang untuk aliran yang sama dibandingkan, tidak dijumlah ulang.
4. Untuk off-grid, Pac = ΣPcabangan dan kebutuhan tak terpenuhi = permintaan aktif − daya tersalur. Untuk on-grid, Pac = Plokal + Pekspor dan permintaan = Plokal + Pimpor + Ptak terpenuhi. Saat jaringan padam, pisahkan permintaan awal dari beban yang dilayani. Nilai permintaan internal dapat menjadi nol saat bus tidak sehat. Arah animasi mengikuti sumber aktif.
5. SL/OnGridUI.cs mengubah visibilitas halaman. SL/SolarSimulationSystem.cs dan SL/OnGridSimulation.cs memiliki status Running dan meter sendiri. Untuk praktikum terpandu, usulkan berhenti dan simpan hasil sebelum berpindah. Reset percobaan hanya mereset lingkup terkait. Reset sesi harus menghentikan kedua jalur, mengembalikan G/T, status proteksi dan meter kedua mode. ResetSimulation saat ini tidak memanggil ResetMeter on-grid. Jangan menganggap perilaku usulan ini sudah ada.

| Skenario pada 1S1P, 25 °C, G 1.000 W/m² | Potensi DC Jaki | Serapan DC Dinda | AC | Rugi konversi | Potensi tak terpakai |
|---|---:|---:|---:|---:|---:|
| Permintaan 600 W, η 94% | 545 W | 545 W | 512,3 W | 32,7 W | 0 W |
| Permintaan 100 W, η 94% | 545 W | 106,38 W | 100 W | 6,38 W | 438,62 W |
| Keluaran dibuka atau seluruh beban dimatikan dalam model latihan | 545 W | 0 W | 0 W | 0 W | 545 W |

Baris kedua adalah uji pembeda utama. Jaki menjelaskan mengapa potensi tetap 545 W. Dinda menjelaskan mengapa hanya 106,38 W diserap dan ke mana sisanya. Arus tersedia sekitar 13,36 A, sedangkan arus operasi pada beban 100 W sekitar 2,61 A. Perbedaan ini mencegah kesimpulan keliru bahwa inverter kehilangan 445 W.

## 5. Pencegahan tumpang tindih penelitian

| Titik rawan | Batas keputusan | Cara menguji secara terpisah |
|---|---|---|
| Kata konversi juga berlaku pada sel | Jaki membahas cahaya menjadi DC sampai terminal. Dinda membahas pemrosesan DC dan penyaluran sesudah terminal. | Jaki mengubah G/T, konfigurasi lain tetap. Dinda menahan G/T dan mengubah beban atau jaringan. |
| Panah dan partikel | Jaki menangani sinar serta muatan di sel. Dinda menangani arah daya di kabel dan bus. | Uji nol cahaya dan uji isolator terbuka saat terang. Pada kondisi kedua sinar masih terlihat, aliran keluar berhenti. |
| Dashboard dan grafik | Kerangka serta gaya UI bersama. Kurva tersedia milik Jaki, kurva terserap dan AC milik Dinda. | Simpan seri berbeda dengan waktu sama. Jangan mengganti label kurva AC menjadi PV. |
| Perbandingan on-grid dan off-grid | Jumlah modul dan rating berbeda. Jangan menyimpulkan topologi lebih efisien hanya dari watt keluaran. | Gunakan Pac/Pdiserap dan catat kondisi operasi yang setara. Pisahkan pengaruh ukuran array dan pembatasan beban. |
| Trainer dan baterai | Trainer hibrida adalah demonstrasi pendukung. Model surya internalnya terpisah. Interlock kabinet tidak membuktikan baterai menyuplai energi. | Matikan trainer saat eksperimen inti dan pastikan angka tidak berubah. Jangan menyalin model input trainer ke modul PV. |
| Penilaian | Kenyamanan VR adalah bukti bersama. Hasil belajar dibedakan menurut tujuan dan butir soal. | Satu sesi dapat dipakai bersama. Pisahkan kode soal, variabel, skor, grafik, hipotesis dan interpretasi. Jangan mengklaim dua efek dari satu skor kepuasan. |

## 6. Alur belajar terpadu

1. **Orientasi bersama.** Masuk kampus, pelajari grip dan trigger, pilih sesi. Rekam prediksi awal untuk kedua topik. Gunakan rute yang sudah ada tanpa memindahkan alat.
2. **Panel luar bersama Jaki.** Pilih modul, lihat struktur sel, telusuri foton hingga arus DC. Prediksi apa yang berubah ketika G turun atau sel memanas. Tampilan sel adalah kebutuhan baru.
3. **Eksperimen Jaki.** Pertahankan satu modul. Bandingkan G 1.000 dan 500 pada 25 °C lalu uji 50 °C pada G 1.000. Catat V, I, P dan penjelasan. Kembali ke kondisi acuan.
4. **Serah terima.** Tampilkan satu rekaman 1S1P dengan 545 W tersedia. Minta peserta memprediksi apakah seluruhnya dipakai oleh lampu 100 W. Pertahankan waktu dan parameter acuan.
5. **Jalur off-grid bersama Dinda.** Periksa baterai dan interlock, jalankan inverter, ikuti daya ke tiga cabang, sisakan lampu. Bandingkan serapan, rugi dan daya tak terpakai. Lakukan trip dan pemulihan bila waktu memungkinkan.
6. **Jalur on-grid bersama Dinda.** Simpan hasil pertama. Tunjukkan peralihan ke tujuh modul fasad dan inverter dalam ruang. Amati sinkronisasi, konsumsi lokal, ekspor siang, impor malam dan kondisi jaringan padam.
7. **Refleksi bersama.** Peserta menjelaskan dua kasus berbeda, yaitu penurunan G dan penurunan beban. Rekam jawaban dan dua skor. Simpan hasil sebelum reset. Pengguna tetap berada di scene kampus.

Usulan penilaian individual memakai tiga indikator per mahasiswa. Jaki menilai urutan proses sel, penalaran G/T dan hitungan DC. Dinda menilai mekanisme inverter, neraca rugi dan arah distribusi. Berikan 0 untuk keliru, 1 untuk benar sebagian dan 2 untuk benar disertai alasan serta bukti. Laporkan dua skor 0–6 secara terpisah. Validasi butir setara sebelum/sesudah, kunci dan ambang keberhasilan dengan pembimbing sebelum penelitian. Kriteria perangkat lunak tidak menggantikan validasi efektivitas belajar.

## 7. Roadmap berdasarkan ketergantungan

| Prioritas dan waktu usulan | Jaki | Dinda | Gerbang selesai bersama |
|---|---|---|---|
| P0 · pekan 1 | Bekukan input, asumsi modul dan matriks J03–J04. | Petakan meter dan status D02–D05 serta kondisi reset. | B03 disepakati dan pasangan data acuan direkam. Tentukan jalur Quest 2 sebelum build dan lakukan uji awal B01 ketika perangkat ada. |
| P1 · pekan 2 | J01–J02 dan diagram sel disetujui ahli. | D01–D02 dan neraca tiga kondisi disetujui ahli. | Kedua visualisasi membaca data yang sama. Uji 100 W lulus. |
| P1 · pekan 3 | J03–J04 dan J06, tambahkan J05 jika diperlukan. | D03–D06, ulangi pengaman D07. | Dua eksperimen berurutan lulus tanpa pencampuran meter. Berkas bukti B05 dapat dibaca ulang. |
| P1 · pekan 4 | Tinjau pemahaman sel dan keterbacaan data DC. | Tinjau arah aliran, interlock dan data AC. | B01–B04 dan B06 diuji pada Quest 2 fisik. Jika perangkat belum ada, status siap VR tetap tertunda. |
| P2 · pekan 5 | Uji coba rubrik dan revisi materi pembangkitan. | Uji coba rubrik dan revisi materi konversi. | Pisahkan hasil, ulangi regresi, dokumentasikan versi aplikasi, risiko dan skenario sidang. |
| P3 · setelah inti stabil | J07 jika tersedia data modul. | D08 jika penyimpanan masuk rumusan masalah. | B07 jika dibutuhkan untuk kenyamanan. Evaluasi ulang waktu dan risiko sebelum menambah lingkup. |

**Keputusan praktis untuk tahap berikutnya.** Mulai dengan memvalidasi satu tabel data bersama untuk skenario 600 W dan 100 W, lalu rancang tampilan sel Jaki dan visual neraca Dinda secara paralel. Gunakan kembali instalasi, model dan dashboard yang sudah ada. Tidak diperlukan aplikasi kedua, scene penelitian kedua atau salinan rumus pembangkitan.
