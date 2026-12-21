# Fase 12 — APK pengujian lokal Meta Quest 2

## Pengamanan sebelum build

Proyek asli di C:\PROYEK MAGANG\VR_PLTS_ITPLN tetap pada target Windows. Branch main, HEAD 7439010a83b7e43db8c9a4685b658b7fb94d85df. Awalnya ada 2.958 file tracked, 18 di antaranya berubah, serta 21 file untracked. Tidak ada staged, konflik Git atau stash. Perubahan meliputi 14 script, scene kampus, pengaturan OpenXR dan build, README, lima script baru beserta metadata, dan sebelas laporan. Jangan melakukan sinkronisasi sampai pekerjaan lokal terlindungi dan dibandingkan dengan perubahan tim.

Folder cadangan di C:\Users\Acer\PLTS_Backups\

- Phase12_20261221_143648 menyimpan keadaan awal. Selama pemeriksaan, XR Origin (XR Rig).prefab, Teleport Interactor.prefab dan LiberationSans SDF - Fallback.asset berubah di sumber. Kedua versi dipertahankan. Penyebab dan dampak ketiga perubahan belum dipastikan.
- Phase12_20261221_143648_v2 adalah sumber build. Inventaris git-before.txt memuat 21 tracked berubah dan 21 untracked. VR_PLTS_ITPLN_prebuild.zip berukuran 955.189.137 byte. SHA-256 F29A3E1386CA67AEABC2F10A247D7E2FE28F0C0AF57CB4D175E72A98F5A56648.
- Arsip mencakup .git, Assets, Packages, ProjectSettings, Docs dan file lokal termasuk semua script Assets dengan .meta. Library, Temp, Logs dan obj dikecualikan. Ekstraksi RestoreTest lolos perbandingan SHA-256 seluruh 3.670 file, 1.087 direktori, status Git dan git fsck. Bukti di MANIFEST.sha256 dan VERIFIED.txt. Untuk memulihkan, ekstrak ke folder kosong, cocokkan hash sebelum membuka dengan Unity yang sama. Simpan juga cadangan di media terpisah untuk mengantisipasi kerusakan drive C.
- Di luar ZIP, simpan juga EditorRecovery dari folder v2. SampleScene_Unsaved.unity merupakan hasil SaveScene sebagai salinan, SHA-256 B0EDECE0DC3ED1D94D5FF795D6D52DD2F4F428E1F3B9B12767404B8992EB8AC1. Editor tetap menunjukkan Assets/Scenes/SampleScene.unity dirty dengan sembilan root, sesuai jumlah root YAML salinan. File asli di disk cocok dengan cadangan. Salinan belum diuji buka. Bila diperlukan, impor dengan nama baru ke proyek pemulihan, hindari GUID .meta ganda. Salinan hanya mencakup keadaan saat disimpan.

## Build pada salinan

Direktori kerja C:\Users\Acer\PLTS12. Assets, Packages, ProjectSettings dan Docs di Project berasal dari RestoreTest v2. Hanya laporan ini ditambahkan secara sengaja ke proyek utama. Tidak ada reset, clean, pull, commit, push, instalasi atau publikasi.

- Pada salinan, Project/Assets/Editor/Phase12Build.cs menjalankan BuildPipeline, menghasilkan .meta dan mengatur ProjectSettings/ProjectSettings.asset. Identitas uji dipilih khusus untuk menghindari ID template generik. VR PLTS ITPLN Uji, id.ac.itpln.vrplts.test, versi 1.0, tanda tangan debug lokal. Jangan gunakan sebagai rilis publik.
- Unity 6000.3.27f2 batchmode Android, IL2CPP ARM64, Vulkan, Performance URP Config, SinglePassInstanced. Gradle launcher memakai compile/min/target SDK 34, NDK 27.2.12479018 dan OpenJDK 17.0.18. Periksa API headset minimal 34 sebelum instalasi.
- ProjectSettings/EditorBuildSettings.asset dan BuildPlayer menggunakan Assets/Scenes/ITPLNCampusPLTS.unity sebagai satu-satunya scene aktif build. SampleScene tetap tersimpan dan dinonaktifkan. Simulator bertanda EditorOnly, pemeriksaan scene build lolos. Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset menonaktifkan instansiasi otomatis.
- build.log mencatat OpenXR Android dengan MetaQuestFeature dan OculusTouchControllerProfile aktif, nol masalah dari OpenXRProjectValidation. Manifest XR menyertakan quest2 dan headtracking wajib. Status tersebut belum membuktikan fungsi controller fisik.
- BuildPipeline pertama gagal setelah 01:06:27, dua error. Gradle 9.3.1 gagal mengambil plugin Android 9.1.1. Uji Java langsung ke Google Maven menghasilkan SSLHandshakeException PKIX, sedangkan trust store Windows berhasil. Proses lanjutan menggunakan JAVA_TOOL_OPTIONS dengan -Djavax.net.ssl.trustStoreType=Windows-ROOT -Djavax.net.ssl.trustStore=NONE hanya dalam sesi build. Verifikasi TLS tetap aktif. Gradle menjalankan assembleRelease pada keluaran Unity di Project/Library/Bee/Android/Prj/IL2CPP/Gradle. Lihat gradle2.log.

## Prosedur setelah persetujuan instalasi

1. Aktifkan mode pengembang Quest 2, hubungkan USB data dan izinkan debugging hanya pada komputer tepercaya. Gunakan adb dari SDK/platform-tools. Jalankan adb devices -l dan pastikan serial berstatus device.
2. Ganti SERIAL dengan serial yang diperiksa. Jalankan adb -s SERIAL shell getprop ro.build.version.sdk dan adb -s SERIAL shell pm path id.ac.itpln.vrplts.test. Berhenti bila API kurang dari 34, ada kesalahan koneksi atau paket sudah terpasang. Jangan menimpa atau menghapus aplikasi.
3. Setelah hash dan tanda tangan APK terverifikasi dan instalasi disetujui, gunakan adb -s SERIAL install "C:\Users\Acer\PLTS12\PLTS.apk" tanpa opsi penggantian.
4. Buka VR PLTS ITPLN Uji dari Unknown Sources. Periksa tampilan stereo, tinggi dan tracking kepala, kedua Touch, ray, tombol, teleport, snap turn, pintu dan popup. Uji pembangkitan DC, inverter, beban, jaringan, dashboard dan reset. Catat logcat, suhu, frame time dan stabilitas satu sesi dengan target awal 72 FPS. Semua pengujian headset masih tertunda.

## Hasil akhir

**APK lokal berhasil dibuat melalui Gradle dan lolos verifikasi paket.** BuildPipeline Unity awal tetap tercatat gagal. Pemulihan menggunakan proyek Gradle yang telah dihasilkan Unity tanpa membuat ulang scene. gradle2.log mencatat BUILD SUCCESSFUL dalam 7 menit 22 detik, 125 tugas dijalankan, exit 0.

- Berkas uji C:\Users\Acer\PLTS12\PLTS.apk, 86.284.933 byte (82,29 MiB). Hash cocok dengan launcher/build/outputs/apk/release/launcher-release.apk.
- SHA-256 E0C458724707B233B1F42CD912C0C4A57AE43D99C5BC45B2B044F079752F3BD7, juga di PLTS.apk.sha256.
- apksigner verify lolos skema v2 dengan satu penanda tangan. aapt memastikan id.ac.itpln.vrplts.test versi 1.0 (1), min dan target 34, arm64-v8a, libil2cpp.so, libUnityOpenXR.so, kategori VR Oculus, quest2 dan headtracking. Check.java di folder kerja hanya untuk diagnosis TLS.
- Status Git terhadap inventaris v2 hanya bertambah laporan ini. Untuk build berikutnya pada komputer ini, gunakan trust store Windows pada sesi Java bila PKIX muncul lagi. Periksa kembali perubahan prefab XR dan font bersama tim sebelum sinkronisasi.
- Belum diinstal. Kecocokan API headset, startup scene, fungsi controller, visual, performa dan kesiapan penelitian harus diuji pada perangkat fisik.
