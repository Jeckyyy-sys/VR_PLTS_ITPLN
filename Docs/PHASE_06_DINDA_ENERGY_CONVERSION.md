# Fase 06 · Konversi energi PLTS

**Nyimas Adinda Paradiza (Dinda)**  
Pengembangan Visualisasi Konversi Energi pada Pembangkit Listrik Tenaga Surya Berbasis Virtual Reality

## Kontribusi dan batas penelitian

Acuan [audit §05](FULL_PROJECT_AUDIT.md), [stabilitas XR](PHASE_02_VR_STABILITY.md), [kebutuhan D01–D08](PHASE_03_REQUIREMENTS_AND_CONTRIBUTIONS.md), [validasi](PHASE_04_SIMULATION_VALIDATION.md) dan [fotovoltaik Jaki](PHASE_05_JAKI_PHOTOVOLTAIC.md). Aplikasi dan scene tetap satu, `Assets/Scenes/ITPLNCampusPLTS.unity`.

Jaki menjelaskan foton hingga potensi listrik DC. Dinda menggunakan hasil MPP untuk menunjukkan berapa banyak daya yang benar-benar masuk inverter, bagaimana karakteristik listrik berubah, ke mana daya disalurkan dan apa akibat pembatasan beban. Pembagian akademik ini tidak mengatribusikan semua kode terdahulu kepada satu penulis.

| Kebutuhan | Implementasi dan bukti belajar |
|---|---|
| D01 | Empat tahap interaktif Panel DC, Inverter, Bus AC, Beban. Diagram internal menghubungkan bus DC, jembatan PWM dan filter AC dengan tiga jejak sinyal. Identifikasi perbedaan polaritas dan jelaskan peran sakelar serta filter. |
| D02 | Baca daya PV, Vmp, serapan DC, arus masuk, daya AC, tegangan dan frekuensi keluaran, efisiensi parameter dan rasio hasil. Pita hijau, jingga dan biru abu-abu membagi PV tersedia menjadi AC, rugi dan tak diserap. Bandingkan 100 W dengan 600 W. |
| D03 | Tiga cabang off-grid menampilkan permintaan, status, daya tersalur dan kWh. Interlock pemasangan baterai tidak menyumbang daya. Uji isolator DC dan sakelar AC. |
| D04 | On-grid menampilkan arah hubungan bus dan PLN, produksi, konsumsi lokal, impor, ekspor, sinkronisasi serta kehilangan jaringan. Kendalikan isolator, breaker AC, PLN dan beban. |
| D05 | Lihat energi per cabang dan total off-grid, serta tiga meter on-grid. Stop mempertahankan meter. Reset semua mengulang kedua sesi Solar Lab. |
| D06–D08 | Praktikum terpandu di bawah. Prediksi dan alasan dicatat manual. Tidak ada penilaian otomatis, simulasi baterai dinamis atau model proteksi baru. Proteksi lama tetap tersedia. |

## Cara menggunakan

1. Masuk ke Solar Lab dan pilih **Pilih Sistem → Konversi energi** menggunakan ray controller dan UI Press. Halaman menggunakan Canvas World Space, kamera, TrackedDeviceGraphicRaycaster serta EventSystem lama. Tidak ada binding controller baru. Pilih salah satu dari empat tahap untuk membaca penjelasannya.
2. **Off-grid**. Pastikan baterai latihan terpasang. Pilih Reset semua lalu Mulai. Amati defisit. Prediksi dampaknya bila kipas dan beban praktik dimatikan. Tekan kedua cabang itu, catat daya tak diserap dan rugi. Putus dan sambung kembali DC atau AC saat latihan berjalan. Bila proteksi terkunci, periksa halaman proteksi.
3. **On-grid**. Perpindahan mode menghentikan mode sebelumnya. Tekan Mulai, amati impor selama sinkronisasi lalu ekspor. Tambah 500 W lima kali. Jelaskan pembalikan panah. Putuskan PLN kemudian sambungkan kembali. Bandingkan kehilangan jaringan dengan G = 0 saat jaringan sehat.
4. Stop menghentikan sesi. Kembali menghentikan dan menutup halaman. Reset semua menghentikan kedua mode, menghapus meter Solar Lab, memulihkan jaringan, cabang dan proteksi serta G manual 1000 W/m² dan suhu sel 25 °C. Posisi fisik baterai tidak diubah. Tombol G menetapkan mode manual dan mempertahankan suhu sel saat ditekan. G/T dipakai bersama Jaki. Sepakati reset sebelum berganti praktikum.
5. Untuk penilaian, catat prediksi, G/T, mode, kebutuhan, lima besaran neraca, impor atau ekspor serta penjelasan hasil. Minta peserta menjelaskan mengapa PV tak terserap tidak dihitung sebagai panas dan mengapa impor bisa terjadi ketika PV masih tersedia.

## Implementasi

Path relatif ke `Assets/PLTS/`. Tidak ada prefab, scene atau model 3D baru. Objek runtime berada di bawah **Choose ON-GRID or OFF-GRID → Dinda | Konversi energi** dan dipakai kembali.

| Script | Peran fase ini |
|---|---|
| SolarLearning/EnergyConversionLab.cs dan .meta | Baru. Tombol akses, halaman, diagram, pita neraca, penanda bergerak, teks tahap, eksperimen dan tampilan hasil pada LateUpdate. |
| SolarLearning/OnGridUI.cs | Memasang halaman pada menu saat Awake dan menutupnya lewat navigasi. Membaca hasil pada LateUpdate. |
| SolarLearning/InverterWaveformGraphic.cs | Memperluas grafik dua jejak lama dengan pilihan jalur grid dan jejak DC. Jejak datar saat konversi tidak aktif. |
| SolarLearning/EnergyFlowAnimation.cs | Kanal yang sama untuk rute 3D dan dashboard. Kanal 0–4 masing-masing DC, AC, PV lokal, ekspor dan impor. Jalur tidak aktif tanpa daya. |
| SolarLearning/Protection/ElectricalLoadVisual.cs | Intensitas lampu dan putaran kipas membaca fraksi daya cabang setelah evaluasi. Menangani cabang yang tidak tersedia. |
| SolarLearning/Protection/ElectricalNetworkUI.cs | Memperbarui bacaan setelah evaluasi model. |
| SolarLearning/SolarPanelSimulation.cs dan SolarLearning/SolarSimulationSystem.cs | Digunakan tanpa perubahan fase ini. Satu model PV, kondisi bersama, kendali sesi dan energi keluaran. |
| OffGridCabinet/InverterSimulation.cs dan SolarLearning/Protection/ElectricalNetworkSimulation.cs | Digunakan tanpa perubahan fase ini. Interlock, pembatasan, sakelar, proteksi, pembagian daya dan meter cabang. |
| SolarLearning/OnGridSimulation.cs | Digunakan tanpa perubahan fase ini. String 7S1P, sinkronisasi, beban gedung, pertukaran dan meter jaringan. |

## Algoritma dan satuan

- Semua daya dalam W. Ppv adalah PowerWatts dari SolarPanelSimulation untuk 1S1P atau 7S1P. Saat jalur off-grid siap, Pin = min(Ppv, kebutuhan / η, rating AC / η). On-grid yang tersinkron menggunakan Pin = min(Ppv, rating AC / η). Jika konversi diblokir, Pin = 0.
- Pac = Pin × η. Rugi = Pin − Pac. Potensi tak diserap = Ppv − Pin. Dengan demikian Ppv = Pac + rugi + tak diserap. Efisiensi hasil = 100 × Pac / Pin jika Pin positif, selain itu N/A. Rasio ini memeriksa konsistensi model, bukan pengukuran independen.
- Off-grid membagi Pac menurut proporsi kebutuhan cabang tertutup tanpa trip. Kekurangan = max(0, kebutuhan − Pac). Tidak ada impor. On-grid sehat melayani beban lokal dengan min(Pac, kebutuhan). Surplus diekspor dan defisit diimpor, tidak bersamaan. Saat jaringan gagal, impor, ekspor dan keluaran grid-following nol.
- Energi kWh = jumlah W × detik simulasi / 3.600.000. Selama tunggu sinkronisasi, beban dapat diimpor. Hanya bagian interval sesudah sinkron yang menghasilkan AC dari inverter. Dashboard tidak mengintegrasikan meter kedua.

## Pengujian

Unity 6.3 LTS 6000.3.27f2. Probe Editor sementara membuka pratinjau scene kampus dan salinan Canvas dalam scene tambahan. Referensi model berasal dari pratinjau. Probe mengatur kesiapan baterai, memanggil event tombol, Evaluate dan LateUpdate secara langsung, lalu menutup scene uji tanpa menyimpan. Kondisi awal 1000 W/m², 25 °C. Toleransi 0,1 W, 0,001 Wh dan 0,1 poin persentase. Status diskret harus cocok.

| Skenario | Harapan | Hasil aktual | Status |
|---|---|---|---|
| Off-grid 600 W | 512,3 W tersalur, kurang 87,7 W, 94% | 512,3 W, kurang 87,7 W, 94% | Lulus |
| Hanya cabang 100 W, 60 s | 100 W, 1,6667 Wh | 100 W, 1,666667 Wh | Lulus |
| Putus DC lalu pulihkan | Saat terbuka 0 W, N/A | 0 W, N/A | Lulus |
| Putus AC lalu pulihkan | Saat terbuka 0 W, N/A | 0 W, N/A | Lulus |
| Baterai dilepas | 0 W, defisit 100 W | 0 W, defisit 100 W | Lulus |
| Grid 1500 W pada 4 s | PLN ke bus, rasio N/A | PLN ke bus, 1500 W tersalur, N/A | Lulus |
| Grid 1500 W pada 5 s | Ekspor 2162,4 W, 96% | Ekspor 2162,4 W, 96% | Lulus |
| Tambah 5 × 500 W | Impor 337,6 W | Impor 337,6001 W | Lulus |
| Padam pada 4000 W | Tanpa pertukaran, kurang 4000 W | Tanpa pertukaran, kurang 4000 W | Lulus |
| Pulih lalu G nol | Jaringan melayani 4000 W | PLN ke bus, 4000 W tersalur | Lulus |
| Reset semua | Kedua mode berhenti, meter impor dan keluaran off-grid nol | Kedua mode berhenti, kedua meter yang diperiksa nol | Lulus |

### Interaksi XR

Canvas dirender ke tekstur 1024 × 768. TrackedDeviceEventData diarahkan ke pusat tiap tombol dari kamera 3 m di depan Canvas. Penempatan percobaan di titik asal dunia hanya mengenai 8/18 tombol. Hasil akhir dengan pemeriksaan oklusi 3D tetap aktif adalah 3/3 kontrol menu pada area kosong, 18/18 kontrol konversi pada area kosong dan 18/18 saat salinan memakai posisi, rotasi serta skala dashboard kampus. Kembali menutup halaman. Posisi kamera uji tidak membuktikan pemain bisa berdiri di sana. Tidak ada perubahan collider lingkungan untuk meloloskan uji.

## Batas dan pengujian lanjutan

- Parameter 94%, 96%, rating, jendela tegangan, frekuensi dan jeda 5 s adalah asumsi pendidikan. Belum dikalibrasi dengan datasheet atau pengukuran kampus. Perbandingan dua mode memakai kapasitas array berbeda. Jangan menyimpulkan pengaruh arsitektur hanya dari selisih daya.
- Diagram internal berupa blok fungsional. Jejak DC menandakan penyaluran aktif. PWM membandingkan sinus dan pembawa segitiga yang diperlambat. Sinus menggambarkan satu fase secara konseptual. Tinggi jejak tidak mengukur voltase. Tidak ada solver transien, harmonisa terukur, dinamika filter atau simulasi SOC. Kecepatan penanda bukan ukuran daya.
- Dashboard mengikuti tiga cabang scene sekarang. Perubahan jumlah cabang membutuhkan penyesuaian UI. Uji Editor memeriksa event dan pembacaan diskret, bukan keseluruhan Play Mode, bentuk gelombang per frame atau kenyamanan stereo.
- Pada Quest 2, periksa akses dari posisi pemain, ray kedua controller, tombol saat berpindah mode, keterbacaan teks dan arah animasi, respons lampu dan kipas, reset bersama, akses kembali ke fitur Jaki serta waktu frame. Jalur standalone atau PCVR belum diputuskan. Tidak ada perubahan platform atau build.
