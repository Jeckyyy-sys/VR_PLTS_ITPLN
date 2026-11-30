# Trainer listrik hibrida

Scene: `Assets/Scenes/ITPLNCampusPLTS.unity`. Objek: `Blue training panel and motor`.

## Penggunaan

Jalankan Play. Di VR, arahkan ray lalu tekan select pada kontrol. Pada desktop, dekati trainer (kurang dari 3,5 m) lalu buka **Kontrol trainer hibrida** di kiri atas Game view.

1. Aktifkan sakelar angin dan/atau surya di kiri panel.
2. Tekan tombol hijau START. Baterai harus di atas 10%.
3. Aktifkan sakelar hitam lampu. Lampu demonstrasi di atas kanan menyala.
4. Putar bertingkat kontrol virtual BEBAN UJI dengan select: 0–4 lalu kembali 0.
5. Tombol tambahan ANGIN % dan CAHAYA % mengubah masukan. +1 MENIT mempercepat pengamatan perubahan baterai.
6. Merah STOP mematikan inverter; RESET mengembalikan kondisi awal.

Indikator hijau dan kuning, meter, lampu, serta poros bergerak otomatis. Rumah motor tetap diam. Soket dummy asli tidak dianggap knob. Pengatur beban virtual diberi label terpisah.

## Batas model

Fungsi mengikuti rancangan pembelajaran pada referensi pengguna https://chatgpt.com/share/6b0d4fe9-3d6c-83ec-a834-f49fd0dbcdff, bukan manual terverifikasi alat asli. Semua nilai adalah asumsi: baterai 100 Wh, bus 22–26 V, angin maksimum 180 W, surya maksimum 200 W, inverter 230 V, lampu 40 W, efisiensi 90%, konsumsi diam 5 W. Kapasitas awal 65%.

Beban uji mengambil maksimal daya yang dihasilkan. Pada baterai penuh, sisa daya dialihkan otomatis. Inverter berhenti pada 10%; indikator peringatan aktif pada 15% atau kurang. Setelah mengisi kembali, START diperlukan; tidak menyala sendiri. Ini tidak mensimulasikan rangkaian proteksi atau SOP alat fisik.

Meter: 1–4 angin (arus/tegangan dua titik ilustratif), 5–6 dummy, 7–9 surya, 10 arus baterai dengan nol di tengah, 11 tegangan baterai, 12 arus keluaran, 13 tegangan AC. Jarum memperlihatkan respons relatif; cetakan skala foto bukan kalibrasi model. Nilai pada layar simulasi menjadi acuan.

Komponen runtime berada di `Assets/PLTS/HybridTrainer`. Pemasangan editor dilakukan oleh `HybridTrainerSetup.Build()` dengan salinan cadangan scene. Setup menolak memasang ulang apabila komponen sudah ada. Perubahan tidak menyentuh konfigurasi XR atau simulasi kabinet luar.
