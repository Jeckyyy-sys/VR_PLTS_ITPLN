# Phase 04 — Validasi model simulasi PLTS ITPLN

**Hasil.** 73 dari 73 pemeriksaan numerik, status, teks dan jalur lolos pada Unity Editor 6000.3.27f2. Hasil ini menguji konsistensi model pembelajaran terhadap persamaan dan asumsi yang dinyatakan. Akurasi instalasi fisik, hasil pengukuran lapangan dan mutu tampilan di headset masih belum terverifikasi.

Acuan internal [audit §05–09 dan §13](FULL_PROJECT_AUDIT.md), [stabilitas VR](PHASE_02_VR_STABILITY.md), [kebutuhan J01–J04, D01–D07 dan B03](PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md), [laporan awal PV](SolarLearning/ImplementationReport.md), [proteksi](SolarLearning/ElectricalNetwork.md), [on-grid](SolarLearning/OnGridConnection.md) dan [trainer](HybridTrainer.md). Hasil di tabel diperoleh pada fase ini, terpisah dari riwayat pengujian sebelumnya.

## Ruang lingkup dan metode

- Baseline main 7439010 dengan perubahan lokal yang sudah ada pada scene kampus, OpenXR, daftar build dan dokumen. Tidak menyimpan scene, mengganti platform, mengubah hierarki, aset visual, rig atau membuat build. Tidak melakukan commit atau push.
- Editor awal dan akhir berada di Assets/Scenes/SampleScene.unity, isDirty=false dan isPlaying=false. Dua kali OpenPreviewScene pada Assets/Scenes/ITPLNCampusPLTS.unity, selalu ditutup lewat finally. Uji memakai komponen dan referensi serialisasi scene tersebut, tanpa menambah model tandingan. Kompilasi berhasil. Tidak ada pengujian Play Mode penuh pada fase ini.
- Panggilan dilakukan langsung melalui evaluasi C# di Editor. Awake on-grid dipanggil untuk menangkap permintaan awal, SetBatteryInstallationAvailable(true) untuk memenuhi interlock, lalu ResetSimulation dan StartSimulation. Waktu disuntikkan melalui Evaluate, Tick atau Advance. Untuk animasi, Start dan LateUpdate dipanggil eksplisit. Ini memeriksa state LineRenderer dan teks TMP, tidak mengukur kehalusan animasi, pemotongan teks, interval render, kontrol fisik atau performa 72 FPS.
- Nilai acuan dihitung terpisah dengan konstanta skenario dan rumus di bawah. Tabel memakai titik desimal, toleransi absolut dalam satuan setiap baris, 1 berarti benar, 0 salah untuk flag. Toleransi nol untuk hitungan, logika dan nol eksak. Toleransi float umumnya 0,01 W/V dan 0,001 A, energi 0,000001 kWh atau 0,0001 Wh. Ini batas pembulatan numerik, bukan kelas akurasi alat ukur.

## Model, bukti dan koreksi

Semua nama di bawah relatif terhadap Assets/PLTS. SL berarti SolarLearning. Satu implementasi SolarPanelSimulation dipakai oleh modul off-grid dan string on-grid dengan konfigurasi berbeda.

| Berkas | Temuan dan tindakan |
|---|---|
| SL/SolarPanelSimulation.cs | Perhitungan daya dan arus dipertahankan. Ambang Vmp positif diselaraskan dengan P > 0 supaya daya sangat kecil tidak mempunyai V dan I nol. Vmp dianggap konstan saat menghasilkan daya. |
| SL/SolarIrradianceController.cs | Pembatas eksplisit jam 06–18 menghindari residu sinus pada malam hari. Iradiansi adalah G pada bidang modul, bukan intensitas Light. |
| SL/PanelTemperatureController.cs | Diperiksa dan diuji tanpa perubahan. Mode manual mengatur suhu sel, mode otomatis memakai respons termal orde satu. |
| SL/SolarSimulationSystem.cs | Waktu negatif atau non-finite dianggap nol. Mulai PV menghentikan grid. Energi sesi dihitung setelah proteksi dan dikirim ke meter inverter. Reset memulihkan lingkungan, proteksi, meter, riwayat dan grid. |
| OffGridCabinet/InverterSimulation.cs | Memisahkan rugi konversi dan PV tak terpakai. Meter latihan mengikuti satu integral sesi, bukan akumulasi lain melalui Update. Nilai meter lama disimpan saat masuk latihan dan dipulihkan saat kembali ke kontrol lama. Tahan POWER tidak menghidupkan kembali latihan yang sudah dihentikan. |
| SL/OnGridSimulation.cs | Tambah nilai rugi, sisa PV dan beban tidak tersuplai. Jaga dari environment, panel atau array hilang dengan menghentikan keluaran. Hentikan off-grid saat mulai, reset permintaan awal dan status, gunakan perkalian double pada integral. |
| SL/Protection/ElectricalNetworkSimulation.cs | Nolkan cabang yang tidak menjalankan latihan. Reset sesi membersihkan trip, uji aktif, timer, fuse, SPD, isolator, energi dan membuka kembali layanan semua cabang. Reset breaker operasional tetap menolak gangguan aktif. |
| HybridTrainer/HybridTrainerSimulation.cs | Pisahkan rugi inverter dan konsumsi siaga. Akumulasi SOC memakai double agar perubahan kecil per frame terjaga. Pengalihan penuh pada 100% dan batas pelepasan 10% saat inverter aktif. |
| SL/EnergyFlowAnimation.cs | Pembaruan pada LateUpdate sesudah model. Jalur tidak lengkap ditangani saat inisialisasi. Keluaran visual dimatikan bila sumber atau array yang diperlukan tidak tersedia. |
| SL/SolarMonitoringUI.cs | Grafik daya adalah AC. Sampling mengikuti waktu aktif sesi. Status tidak menyatakan aktif saat keluaran nol. Tampilkan rugi dan PV tak terpakai serta tanda — saat efisiensi tak terdefinisi. Pemeriksaan referensi inti UI sebelum binding. |
| SL/OnGridUI.cs dan SL/Protection/ElectricalNetworkUI.cs | Pemilih halaman menghentikan mode yang ditinggalkan, grid menunjukkan rugi, sisa PV dan kekurangan. Tampilan efisiensi tanpa serapan diselaraskan. Tidak menambah panel atau mengubah layout. |

## Hitungan manual dan arti fisik

**Pembangkitan Jaki.** Ptersedia = Pstc × Ns × Np × G/1000 × max(0, 1 + γ × (Tsel − 25)) × derating. G dibatasi 0–1.400 W/m², Tsel −20 sampai 100 °C. V = 40,8 × Ns saat berdaya, Itersedia = Ptersedia/V. Untuk 1S1P pada 1.000 W/m² dan 25 °C hasilnya 545 W dan 13,35784 A. Pada 50 °C faktor suhu 0,9 sehingga 490,5 W. Saat gelap V, I dan P disederhanakan nol. Tidak memodelkan Voc, kurva I–V, respons tegangan terhadap suhu, MPPT dinamis, sudut atau bayangan lokal.

Pada mode otomatis G = Gpuncak × transmisi × sin(π × (jam−6)/12) di siang hari. Ttarget = Tamb + (NOCT−20)G/800. Tbaru = Tlama + (Ttarget−Tlama)(1−exp(−Δt/τ)). Pada G 800, Tamb 28, NOCT 45, Tawal 25 dan τ 12 s, setelah 12 s hasil 42,6994 °C.

**Konversi Dinda.** Jika jalur operasi valid, Pdiserap off-grid = min(Ptersedia, permintaan/η, rating AC/η). Pada grid, pembatas permintaan ditiadakan karena ekspor diperbolehkan. Pac = Pdiserap × η. Prugi = Pdiserap − Pac. Ptak terpakai = Ptersedia − Pdiserap. η operasi = Pac/Pdiserap hanya saat Pdiserap positif. Selisih potensi dan serapan bukan panas inverter. I masukan = Pdiserap/Vdc. I satu fase = Pac/(V × PF). I tiga fase seimbang = Pac/(√3 × V antarfase × PF).

| Kondisi acuan | PV tersedia W | DC diserap W | AC W | Rugi W | PV tak terpakai W |
|---|---:|---:|---:|---:|---:|
| 1S1P, permintaan 600 W | 545 | 545 | 512,30 | 32,70 | 0 |
| 1S1P, lampu 100 W | 545 | 106,383 | 100 | 6,383 | 438,617 |
| 1S1P, semua cabang mati | 545 | 0 | 0 | 0 | 545 |
| 7S1P, tersinkron | 3815 | 3815 | 3662,40 | 152,60 | 0 |

Off-grid membagi daya menurut proporsi permintaan cabang aktif. Lampu 100, kipas 200 dan beban praktik 300 W meminta 600 W. Pada 512,3 W tersalur, kekurangan 87,7 W. Baterai kabinet adalah syarat kesiapan pada latihan ini. Tidak ada tambahan energi baterai pada neraca PV. Uji sensor DC 35 A selama 0,26 s melampaui ambang pemutus 20 A selama 0,25 s. Arus uji tidak dimasukkan sebagai produksi.

On-grid 7 × 545 × 0,96 = 3.662,4 W. Daya lokal = minimum AC dan permintaan pada bus sehat. Ekspor = kelebihan AC, impor = sisa permintaan. Beban 1.500 W memberi ekspor 2.162,4 W. Beban 4.000 W memberi impor 337,6 W. Ketika jaringan hilang, injeksi dan impor nol serta permintaan tidak dipenuhi. Sinkronisasi 5 s menghitung impor selama menunggu. Langkah 10 s yang dimulai saat START hanya memproduksi 5 s × 3.662,4 W / 3.600 = 5,08667 Wh.

**Waktu.** Wh = Σ(W × detik)/3.600, kWh = Wh/1.000. Beban 100 W selama 60 s memberi 1,66667 Wh. Model memakai Time.deltaTime, yaitu waktu permainan berskala, mendekati detik nyata pada timeScale 1 dengan frame normal. Pause, timeScale dan pembatas dt dapat membedakannya dari jam dinding. Jam matahari bergerak 480 kali lebih cepat pada 180 detik per hari visual. Meter dan τ tetap memakai detik percobaan, sehingga hasil satu putaran bukan kWh harian. Grafik 150 sampel tiap sekitar 0,4 s aktif adalah jendela perkiraan. Uji manual memakai masukan konstan per langkah, bukan integrasi lintasan matahari selama satu langkah besar.

**Reset.** STOP membekukan meter. Perpindahan mode menghentikan jalur yang ditinggalkan tanpa menghapus hasil. ResetMeter pada grid hanya menghapus tiga penghitung energi. ResetSimulation merupakan reset seluruh latihan PV, termasuk jaringan kembali sehat dan beban awal, G 1.000, Tsel 25, jam 9, manual, semua cabang aktif dan kedua jalur berhenti. Tidak memindahkan baterai fisik, menghapus energi mode lama, atau mereset trainer mandiri. Trainer punya ResetSimulation lokal.

**Trainer hibrida.** Dengan angin 60% dan cahaya 80%, suplai ilustratif 180 × 0,6³ + 200 × 0,8 = 198,88 W. Lampu 40 W meminta 44,444 W DC dan siaga 5 W. Sisa 149,436 W masuk baterai jika dummy nol. Untuk kapasitas contoh 100 Wh, kenaikan persen sama secara numerik dengan Wh. Dummy manual maksimal 4 × 40 W dan dibatasi suplai. Pada penuh, surplus dialihkan. Langkah internal hingga satu detik membatasi ketelitian saat melintasi ambang. Jangan menjumlahkan hasil trainer dengan PLTS utama.

## Hasil aktual

Kondisi standar tabel adalah 1S1P, G 1.000, suhu 25, tiga cabang aktif dan baterai tersedia kecuali dinyatakan lain. Variasi G/T diuji sebelum reset ke STC. Pengukuran lampu menyusul 60 s beban penuh sehingga meter inverter mencakup dua interval. Grid diuji mulai kondisi berhenti, 5 s sinkronisasi, 60 s produksi, kemudian 60 s gelap dan jaringan dipadamkan. Reset diuji sesudah beban dinaikkan 500 W. Uji kedua memakai preview baru. Clip memakai rating 200 W, lalu rating dipulihkan. Uji 72 Hz memakai 4.320 panggilan 1/72 s dengan surya 80% saja. Uji UI memeriksa keberadaan teks rugi dan tanda efisiensi, bukan hasil render. Uji array hilang melepas referensi sementara di preview.

| No. | Skenario / nilai diperiksa | Harapan | Aktual | Toleransi ± | Status |
|---:|---|---:|---:|---:|---|
| 1 | PV W G=0 T=25 | 0 | 0 | 0.01 | Lulus |
| 2 | Arus DC A G=0 T=25 | 0 | 0 | 0.001 | Lulus |
| 3 | PV W G=500 T=25 | 272.5 | 272.5 | 0.01 | Lulus |
| 4 | Arus DC A G=500 T=25 | 6.678921569 | 6.6789217 | 0.001 | Lulus |
| 5 | PV W G=1000 T=25 | 545 | 545 | 0.01 | Lulus |
| 6 | Arus DC A G=1000 T=25 | 13.35784314 | 13.3578434 | 0.001 | Lulus |
| 7 | PV W G=0 T=50 | 0 | 0 | 0.01 | Lulus |
| 8 | Arus DC A G=0 T=50 | 0 | 0 | 0.001 | Lulus |
| 9 | PV W G=500 T=50 | 245.25 | 245.25 | 0.01 | Lulus |
| 10 | Arus DC A G=500 T=50 | 6.011029412 | 6.01102972 | 0.001 | Lulus |
| 11 | PV W G=1000 T=50 | 490.5 | 490.5 | 0.01 | Lulus |
| 12 | Arus DC A G=1000 T=50 | 12.02205882 | 12.02205944 | 0.001 | Lulus |
| 13 | Vmp V STC | 40.8 | 40.79999924 | 0.01 | Lulus |
| 14 | DC W STC | 545 | 545 | 0.01 | Lulus |
| 15 | AC W STC | 512.3 | 512.2999878 | 0.01 | Lulus |
| 16 | Rugi W STC | 32.7 | 32.70001221 | 0.01 | Lulus |
| 17 | Efisiensi fraksi | 0.94 | 0.9399999976 | 0.0001 | Lulus |
| 18 | Defisit W | 87.7 | 87.70001221 | 0.01 | Lulus |
| 19 | Cabang kWh 60 s | 0.008538333333 | 0.00853833313 | 1E-06 | Lulus |
| 20 | AC W lampu | 100 | 100 | 0.01 | Lulus |
| 21 | DC W lampu | 106.3829787 | 106.3829803 | 0.01 | Lulus |
| 22 | Rugi W lampu | 6.382978723 | 6.382980347 | 0.01 | Lulus |
| 23 | Sisa PV W lampu | 438.6170213 | 438.6170044 | 0.01 | Lulus |
| 24 | Wh lampu 60 s | 1.666666667 | 1.666666667 | 0.0001 | Lulus |
| 25 | Meter inverter kWh | 0.010205 | 0.0102049998 | 1E-06 | Lulus |
| 26 | Dashboard rugi | 1 | 1 | 0 | Lulus |
| 27 | Semua cabang OFF W | 0 | 0 | 0.01 | Lulus |
| 28 | Trip DC W | 0 | 0 | 0.01 | Lulus |
| 29 | Reset proteksi W | 512.3 | 512.2999878 | 0.01 | Lulus |
| 30 | Off-grid masih jalan | 0 | 0 | 0 | Lulus |
| 31 | Tunggu produksi kWh | 0 | 0 | 1E-06 | Lulus |
| 32 | Tunggu impor kWh | 0.002083333333 | 0.002083333333 | 1E-06 | Lulus |
| 33 | String V | 285.6 | 285.6000061 | 0.01 | Lulus |
| 34 | String W | 3815 | 3815 | 0.01 | Lulus |
| 35 | Grid AC W | 3662.4 | 3662.399902 | 0.01 | Lulus |
| 36 | Rugi grid W | 152.6 | 152.6000977 | 0.01 | Lulus |
| 37 | Ekspor W | 2162.4 | 2162.399902 | 0.01 | Lulus |
| 38 | Ekspor kWh | 0.03604 | 0.03603999837 | 1E-06 | Lulus |
| 39 | Produksi Wh | 61.04 | 61.03999837 | 0.0001 | Lulus |
| 40 | Impor malam W | 1500 | 1500 | 0.01 | Lulus |
| 41 | Impor kumulatif Wh | 27.08333333 | 27.08333333 | 0.0001 | Lulus |
| 42 | Impor padam W | 0 | 0 | 0.01 | Lulus |
| 43 | Defisit padam W | 1500 | 1500 | 0.01 | Lulus |
| 44 | Reset meter | 0 | 0 | 0 | Lulus |
| 45 | Reset beban W | 1500 | 1500 | 0 | Lulus |
| 46 | Reset jaringan | 1 | 1 | 0 | Lulus |
| 47 | Jam setelah 45 s | 12 | 12 | 0.001 | Lulus |
| 48 | G siang | 1000 | 1000 | 0.01 | Lulus |
| 49 | G sore | 0 | 0 | 0.01 | Lulus |
| 50 | T 12 s G800 | 42.69937565 | 42.69937515 | 0.001 | Lulus |
| 51 | Trainer net W | 149.4355556 | 149.4355621 | 0.01 | Lulus |
| 52 | SOC 60 s | 67.49059259 | 67.49059296 | 0.001 | Lulus |
| 53 | Baterai penuh W | 0 | -3.814697266E-06 | 0.001 | Lulus |
| 54 | Cutoff SOC | 10 | 10 | 0.001 | Lulus |
| 55 | Jalur terpasang | 12 | 12 | 0 | Lulus |
| 56 | Cabang menyala | 3 | 3 | 0 | Lulus |
| 57 | Clip AC W | 200 | 200 | 0.01 | Lulus |
| 58 | Clip DC W | 212.7659574 | 212.7659607 | 0.01 | Lulus |
| 59 | Rute gelap aktif | 0 | 0 | 0 | Lulus |
| 60 | Efisiensi tanpa daya | 1 | 1 | 0 | Lulus |
| 61 | Produksi langkah melintasi sinkron Wh | 5.086666667 | 5.086666531 | 0.0001 | Lulus |
| 62 | Jalur ekspor | 1 | 1 | 0 | Lulus |
| 63 | Jalur impor siang | 0 | 0 | 0 | Lulus |
| 64 | Impor W beban 4000 | 337.6 | 337.6000977 | 0.01 | Lulus |
| 65 | Jalur impor aktif | 1 | 1 | 0 | Lulus |
| 66 | Arus tiga fase A | 5.286219065 | 5.28621912 | 0.001 | Lulus |
| 67 | UI on-grid rugi | 1 | 1 | 0 | Lulus |
| 68 | Sinkron ulang 4 s W | 0 | 0 | 0.01 | Lulus |
| 69 | Sinkron ulang 5 s W | 3662.4 | 3662.399902 | 0.01 | Lulus |
| 70 | Halaman off-grid stop grid | 0 | 0 | 0 | Lulus |
| 71 | Meter berhenti kWh | 0 | 0 | 0 | Lulus |
| 72 | Array hilang W | 0 | 0 | 0 | Lulus |
| 73 | SOC 72 Hz 60 s | 67.66666667 | 67.66666412 | 0.0001 | Lulus |

## Asumsi dan risiko tersisa

- 545 Wp, 40,8 V dan identitas modul di kode diperlakukan sebagai masukan proyek. Belum ada verifikasi datasheet yang mengikat model ke peralatan nyata. Nilai γ −0,004/°C, derating 1, NOCT 45, Tamb 28, τ 12 s dan transmisi 1 adalah asumsi. Konfigurasi 1S1P dan 7S1P menggambarkan scene, bukan kapasitas kampus terukur.
- Efisiensi tetap 94% dan 96%, rating 3 dan 5 kW, 230/400 V, PF 0,85/1, 50 Hz, jendela tegangan, ambang jaringan, waktu sinkronisasi, proteksi, faktor beban serta semua parameter trainer adalah nilai model. Efisiensi yang dihitung kembali dari keluaran memeriksa konsistensi rumus saja. Belum ada rugi kabel, kurva efisiensi parsial, respons transien atau kalibrasi. Grafik PWM dan laju partikel bersifat ilustratif.
- Cabang dan kontrol UI masih memerlukan referensi Inspector yang lengkap. Pemeriksaan array hilang mencakup model grid, bukan semua kombinasi elemen null. Perubahan referensi path saat runtime, objek grafis yang dihancurkan, panjang array indikator yang salah dan nilai konfigurasi tidak valid memerlukan pengujian tambahan.
- Verifikasi berikutnya di Play dan Quest 2 perlu memastikan keterbacaan teks baru, perubahan halaman berulang, status meter lama, arus per cabang, gangguan AC, pemulihan baterai, jeda dan durasi terhadap stopwatch. Bandingkan data pengukuran berstempel waktu dengan konfigurasi array yang sama sebelum menyimpulkan akurasi fisik.
