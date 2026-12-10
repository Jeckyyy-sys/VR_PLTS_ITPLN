# Proteksi, distribusi, dan pengukuran energi

Scene: Assets/Scenes/ITPLNCampusPLTS.unity.
Dashboard lama: tombol PROTEKSI / METER membuka/menutup halaman tambahan pada Canvas World Space yang sama. Seluruh tombol memakai XR tracked UI raycaster yang sudah ada.

## Model dan integrasi
- Sumber tetap SolarPanelSimulation, konversi tetap InverterSimulation. ElectricalNetworkSimulation hanya mengatur jalur, proteksi dan pembagian beban. Tidak ada angka acak atau sumber baterai/PLN baru.
- Konfigurasi tersimpan 1S x 1P, Jinko 545 Wp: DC Protection Box satu string. Tidak mengklaim penggabungan string yang tidak ada.
- Input DC dibatasi oleh daya PV, rating inverter dan kebutuhan AC/efisiensi. AC = DC x efisiensi. Tiga beban latihan 100/200/300 W berbagi daya tersedia secara proporsional; ini model pembagian agregat, bukan simulasi transien motor atau aliran daya jaringan.
- Arus AC = W/(V x PF), memakai PF inverter yang sama. Meter DC berada pada sisi input inverter setelah isolator. Tegangan sumber bisa tersedia saat arus nol.
- Energi utama memakai SolarSimulationSystem.DeliveredEnergyKwh; energi cabang diintegrasikan dengan interval dan daya akhir yang sama. Reset simulasi mengosongkan energi, tetapi tidak menghapus trip atau mengganti fuse.
- Mode inverter lama tetap tersedia. Proteksi baru hanya memengaruhi mode pembelajaran PV.

## Proteksi
Rating belum didukung nameplate perangkat: DC breaker 20 A, fuse 25 A, AC main 16 A, cabang 4 A; semuanya asumsi Inspector yang ditampilkan pada UI. Ini bukan validasi koordinasi proteksi instalasi sebenarnya.
- Breaker: arus di atas rating selama 0,25 s mengunci trip.
- Fuse: model excess I-squared-t 900 A²s, bukan kurva pabrikan.
- UJI ARUS DC memberi sensor uji 35 A; UJI ARUS AC 32 A. Sinyal uji tidak dimasukkan ke meter produksi maupun kWh. PV satu string ini tidak secara fisik menghasilkan 35 A.
- SPD dimodelkan sebagai shunt penangan impuls dengan indikator servis, bukan pemutus seri dan bukan waveform surge EMT.
- Pemulihan: HAPUS GANGGUAN -> RESET BREAKER. Fuse/SPD: hapus gangguan -> buka DC ISOLATOR -> SERVIS FUSE / SPD -> reset breaker -> tutup isolator.

## Visual dan kendali
Rak pembelajaran terpisah dari perangkat referensi, dengan fuse, breaker, isolator, SPD, AC main, tiga cabang, lampu, kipas bergerak dan beban resistif. Jalur kabel tetap terlihat; partikel DC emas/AC cyan mengikuti daya aktual. Jalur animasi lama disimpan tetapi dinonaktifkan agar tidak ganda.

## Validasi
ElectricalNetworkValidation.txt: 35 pemeriksaan lulus di Play Mode, termasuk konservasi daya/arus/kWh, curtailment, stop/malam, DC trip, fuse, AC trip, selektivitas cabang, interlock reset/servis, binding tombol dan ray VR ke 12 tombol. Frame bertambah selama pengujian. Ray VR diuji dengan kamera uji di depan Canvas; headset fisik belum diuji.
Kompilasi berhasil. Pemeriksaan visual dilakukan menggunakan screenshot runtime. Console memiliki pesan multicast lama dan warning collider negatif dari lingkungan yang sudah ada; tidak berasal dari sistem baru. Kegagalan awal harness ray karena kamera uji belum disetel telah diperbaiki dan tes diulang lulus.

## Pembaruan interlock baterai off-grid
Sesuai permintaan terbaru, kedua baterai lepas-pasang kini wajib terpasang untuk menyalurkan daya. BatteryCabinetInteraction mengirim perubahan status langsung ke inverter dan distribusi. Salah satu baterai dilepas: AC, daya cabang dan penambahan energi berhenti; potensi tegangan/daya PV tetap mengikuti cahaya. START tidak melewati interlock. Memasang kembali kedua baterai memulihkan keluaran jika simulasi masih berjalan dan proteksi/sakelar mengizinkan. Jika STOP sudah ditekan, pemasangan tidak otomatis menyalakan simulasi. Mode inverter lama tetap memerlukan pengaktifan POWER kembali setelah kehilangan sumber.
Ini syarat operasi simulasi, bukan penambahan model kapasitas/pengisian/discharge baterai. Perhitungan daya PV dan konversi inverter tetap digunakan. BatteryInterlockValidation.txt mencatat 15 pemeriksaan lulus di Play Mode.
