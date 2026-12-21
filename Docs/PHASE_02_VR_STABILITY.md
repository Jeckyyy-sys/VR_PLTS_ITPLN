# Fase 02 — Stabilitas VR PLTS ITPLN untuk Meta Quest 2

Satu aplikasi, dua jalur penelitian. Jaki meneliti pembangkitan pada panel surya dan Dinda meneliti konversi energi. Acuan awal [audit lengkap](FULL_PROJECT_AUDIT.md). Semua path relatif terhadap root kecuali yang disebutkan. Hasil ini membedakan konfigurasi, uji Editor dan bukti perangkat.

## Baseline dan perubahan

- Sebelum menulis file, git status --short --branch menunjukkan main...origin/main, hanya ?? Docs/FULL_PROJECT_AUDIT.md. Berkas audit lama dipertahankan. HEAD, origin/main lokal dan origin/HEAD melalui main menunjuk 7439010a83b7e43db8c9a4685b658b7fb94d85df, nyimasadindap, 2026-12-21T04:43:59+07:00, “Bagian Luar dan dalam (penjelasan semua alat)”. Tidak melakukan fetch, commit atau push.
- Unity tidak sedang berjalan saat pemeriksaan awal. Library/LastSceneManagerSetup.txt menunjukkan Assets/Scenes/ITPLNCampusPLTS.unity aktif terakhir. ProjectSettings/ProjectVersion.txt menetapkan 6000.3.27f2. Pengujian menggunakan editor versi tersebut dalam batch tanpa grafis. Tidak ada pengalihan target dan tidak ada APK atau pemain Windows yang dibuat.
- Library/BuildProfiles/SharedProfile.asset dan kedua PlatformProfile.*.asset (target 13 dan 19) mencatat m_OverrideGlobalSceneList 0 dan daftar lokal kosong. Tidak ditemukan profil build khusus di Assets. Daftar global relevan untuk kedua jalur. Periksa ulang bila tim memakai profil override atau build script dengan daftar scene sendiri.

| File yang dipertahankan sebagai perubahan | Sebelum | Sesudah |
|---|---|---|
| ProjectSettings/EditorBuildSettings.asset | Hanya Assets/Scenes/SampleScene.unity aktif | Assets/Scenes/ITPLNCampusPLTS.unity aktif pertama dengan GUID f5d02dd5a9e1da442b73e627d838796b sesuai .meta. SampleScene tetap ada sebagai entri nonaktif. |
| Assets/Scenes/ITPLNCampusPLTS.unity | Skala Y paving negatif dan simulator tanpa tag khusus | Koreksi tanda skala serta override EditorOnly pada simulator saja. |
| Docs/PHASE_02_VR_STABILITY.md | Belum ada | Catatan fase ini |

Masalah yang diperbaiki adalah risiko startup ke demo pada build standar. Mengganti daftar build tidak memaksa Play dari scene lain di editor. Tidak ada kebutuhan membuat bootstrap baru. Tidak ada scene dibangun ulang, aset lama dihapus, desain diubah atau fitur pembelajaran ditambah.

## XR dan toolchain

- Packages/manifest.json memuat XR Interaction Toolkit 3.5.1, XR Management 4.6.1, OpenXR 1.17.1, XR Hands 1.8.1 dan Input System 1.20.1.
- Assets/XR/XRGeneralSettingsPerBuildTarget.asset mengaktifkan inisialisasi saat startup dan menunjuk Assets/XR/Loaders/OpenXRLoader.asset (17afc41331b61634396db4295dfabe3b) pada Android dan Standalone. Ini bukti konfigurasi saja.
- Di Assets/XR/Settings/OpenXRPackageSettings.asset, penelusuran fileID dari settings Android dan Standalone menunjukkan OculusTouchControllerProfile aktif pada keduanya. MetaQuestFeature Android aktif dan daftar target menyertakan quest2 aktif. AndroidXRSupportFeature yang dirujuk Android nonaktif. Salinan fitur yatim tidak dihitung. PCVR tetap memakai konfigurasi semula.
- ProjectSettings/ProjectSettings.asset mencatat Android IL2CPP (1), ARM64 (2), min dan target API 34. Di instalasi editor Data/PlaybackEngines/AndroidPlayer ditemukan modul Android, Variations/il2cpp, SDK platforms 34, 35, 36 dan 37.0, build-tools 36.0.0, NDK r27c 27.2.12479018 dan OpenJDK Temurin 17.0.18 melalui java -version. Keberadaan alat belum memastikan jalur External Tools, Gradle, signing, izin, kompatibilitas API firmware headset atau instalasi APK. Identitas com.DefaultCompany.VRTemplate masih generik. Tidak mengubah SDK, paket, grafis atau platform sambil menunggu keputusan pemakaian.

## Rig, input dan integritas aset

Pemeriksaan dilakukan pada scene yang dibuka lewat EditorBuildSettings.scenes, termasuk anak nonaktif dan isi prefab terinstansiasi. Data aktif berikut adalah status di editor sebelum pergantian modalitas perangkat, bukan jaminan semua action akan aktif bersamaan.

- Satu XROrigin, satu XRUIInputModule, 3 dari 4 TrackedPoseDriver aktif. Assets/Samples/XR Interaction Toolkit/3.5.1/Starter Assets/Prefabs/XR Origin (XR Rig).prefab menyimpan referensi kamera, requested tracking mode 0 (default), offset 1,36144 dan snap 45°. Perlu menguji tinggi mata dan pose fisik.
- Dua NearFarInteractor, dua XRPokeInteractor dan dua XRRayInteractor aktif. Interaksi dekat memakai Near-Far dan Poke. Tidak ada XRDirectInteractor terpisah yang terdeteksi. Belum ada bukti sentuhan tangan atau trigger fisik berhasil. Jangan menambah interaktor duplikat hanya karena nama komponennya berbeda.
- DynamicMoveProvider, SnapTurnProvider, ContinuousTurnProvider dan TeleportationProvider masing-masing satu aktif. GrabMoveProvider 0/2 dan TwoHandedGrabMoveProvider 0/1. Provider yang aktif belum membuktikan binding efektif. Periksa pemilihan snap versus continuous, deadzone dan tidak ada putaran ganda. Jangan menambahkan permukaan teleport tanpa keputusan area tujuan aman.
- Canvas Solar Monitoring World Space dan Equipment explanation popup keduanya WorldSpace dengan TrackedDeviceGraphicRaycaster. UI berada di Assets/PLTS/SolarLearning. Pemanggilan event langsung tidak membuktikan ray menembus geometri, fokus tombol atau keterbacaan dua mata.
- Dari 7.171 transform, GameObjectUtility.GetMonoBehavioursWithMissingScriptCount menghasilkan 0, PrefabUtility.IsPrefabAssetMissing menghasilkan 0, dan properti ObjectReference MonoBehaviour dengan nilai null tetapi instance ID tidak nol berjumlah 0. Nilai null ber-ID nol, aset material, shadow, shader, referensi dinamis dan properti opsional tidak otomatis tervalidasi. Hitungan berbeda dari 6.868 dokumen GO pada audit karena prefab telah diekspansi.
- Secara statis semua 471 entri m_SourcePrefab yang dicocokkan pada .unity dan .prefab di Assets memiliki GUID .meta. Scene utama merujuk langsung rig, simulator dan Assets/PLTS/OffGridCabinet/OffGridCabinet.prefab. Pemeriksaan rekursif mengikuti referensi YAML dari kampus ke 423 path termasuk sumber. Dua dari 18 kandidat audit lama muncul di rantai ini, masing-masing dua slot m_Sprite pada Assets/Samples/XR Interaction Toolkit/3.5.1/XR Interaction Simulator/UI/XR Interaction Simulator UI.prefab (ac2724ca4693e43b8b66f8ef01bd8e3c dan 25a7ddcf659944c8d89baff5fcdf9d2e). Keduanya tidak ditemukan pada metadata aset atau cache paket. Periksa ikon UI simulator di editor. Tidak menebak sprite pengganti. Pemeriksaan tidak mencakup seluruh resource implisit atau hasil stripping player.

## Dua koreksi terbatas pada scene kampus

1. Transform 180709474 pada Environment detail pass 20261125/Entrance connection paving memakai Y −0,02025. Log awal menyatakan BoxCollider tidak mendukung skala negatif. Mesh kubus simetris 10202, collider unit terpusat, tanpa anak. Tanda diubah menjadi +0,02025. Tidak ada translasi, rotasi, perubahan material atau perubahan dimensi absolut. Uji kedua setelah Physics.SyncTransforms menghasilkan pusat (4,55, 0,035, 0,57) dan ukuran (13,8, 0,02025, 2,95) pada renderer dan collider, selisih di bawah 0,0001 unit. Peringatan ini tidak berulang. Tampilan permukaan perlu dilihat dengan grafis aktif.
2. Instance 2055002194 pada root XR Interaction Simulator sebelumnya aktif tanpa tag khusus. Assets/Samples/XR Interaction Toolkit/3.5.1/XR Interaction Simulator/XR Interaction Simulator.prefab mengaktifkan m_RemoveOtherHMDDevices. Sumber paket com.unity.xr.interaction.toolkit/Runtime/Inputs/Simulation/SimulatedDeviceLifecycleManager.cs, OnEnable, dapat mengeluarkan HMD non-simulasi dari Input System. Ini risiko kode yang terverifikasi, belum direproduksi dengan perangkat fisik. Ditambahkan override m_TagString EditorOnly khusus instance tersebut untuk mengecualikannya dari player. Rig dan prefab sumber tetap utuh. Assets/XRI/Settings/Resources/XRDeviceSimulatorSettings.asset mencatat auto-instantiate 0. Assets/PLTS/FuelSavePhotoReference/SimulatorBodyCollision.cs sudah keluar lebih awal saat simulator tidak ada. Konsekuensi yang disengaja adalah simulator keyboard tetap tersedia di Editor, tidak tersedia dari instance ini pada player desktop. Untuk PCVR lewat Play di Editor, nonaktifkan sementara simulator sebelum Play dan kembalikan setelah tes. Tag ini hanya menyaring build.

## Hasil pengujian Unity

Unity 6000.3.27f2, batchmode dan nographics, tanpa argumen buildTarget. Editor melaporkan StandaloneWindows64, dukungan Android True, tanpa profil khusus aktif. Percobaan pertama memverifikasi entry dan menemukan peringatan paving. Percobaan kedua menambah uji batas collider, tombol dashboard, metadata engsel dan permukaan teleport. Percobaan terakhir memeriksa tag simulator setelah koreksi. Probe sementara Assets/Editor/Phase02Probe.cs menggunakan EditorSceneManager.OpenScene, pemindaian komponen, EnterPlaymode, event dan evaluasi model setelah beberapa frame, lalu ExitPlaymode tanpa menyimpan scene. Probe dan .meta miliknya dibersihkan setelah uji. Log di folder sementara Windows bernama PLTS_Phase02_7439010.log, PLTS_Phase02_7439010_final.log dan PLTS_Phase02_7439010_regression.log. Hasil inti disalin di bawah agar tidak tergantung keberadaan log lokal.

| Uji | Bukti dan batas |
|---|---|
| Startup | Editor membaca entri enabled pertama dan membuka scene kampus. Belum menguji boot dari player. |
| Integrasi | SolarSimulationSystem terhubung ke monitoring, panel, network, inverter, on-grid, tujuh referensi modul dan inverter indoor. Assets/PLTS/SolarLearning/SolarSimulationSystem.cs dan OnGridSimulation.cs. |
| PV dan AC | Setelah memasang baterai dan reset manual, 545 W DC menghasilkan 512,3 W AC serta 512,3 W total cabang. Irradiansi nol menghentikan daya. Assets/PLTS/OffGridCabinet/InverterSimulation.cs. |
| Proteksi | InjectDcFault dan evaluasi 0,26 s memutus DC dan keluaran. ClearFaults dan ResetBreakers memulihkan daya. Assets/PLTS/SolarLearning/Protection/ElectricalNetworkSimulation.cs. |
| Baterai | BatteryCabinetInteraction.Removed(0) memutus kesiapan dan daya. Install(0) memulihkan kesiapan. Belum menguji lepas genggaman dengan tangan fisik. |
| On-grid | Belum terhubung sebelum sinkronisasi. Sesudah evaluasi 5 s, 3662,4 W AC. ToggleGrid menghilangkan koneksi dan daya. |
| Trainer | Sepuluh kontrol terdeteksi. Event select angin, surya, START dan lampu menghasilkan dua sumber positif serta lampu aktif. STOP memadamkan lampu. Assets/PLTS/HybridTrainer/HybridTrainerSimulation.cs. |
| Akses mekanis | Event select mengubah IsOpen tiga pintu geser dan empat kabinet FSC. Event persisten engsel OffGridCabinet menunjuk CabinetDoor.Toggle. Belum mengukur ayunan fisik, benturan, pintu kantor, gerbang atau lintasan penuh. |
| Informasi dan dashboard | 66/66 kelompok Info - memberi judul sesuai nama dan pop-up dapat ditutup. SolarMonitoringUI memakai raycaster XR dan mode world space. Event tombol stop/start mengubah Running. Ini uji callback, belum menguji akurasi bidik. |
| Navigasi | Pencarian XRBaseInteractable termasuk nonaktif menghasilkan nol TeleportationArea/TeleportationAnchor standar. Provider ada tetapi teleportasi kampus belum dapat dinyatakan berfungsi. Tidak menandai lantai atau jalan sebagai area teleport secara otomatis. |

## Batas teknis dan prioritas berikut

- **P0 sebelum menyatakan siap VR.** Log mencatat XR_ERROR_RUNTIME_UNAVAILABLE, inisialisasi OpenXR Display gagal pada sesi tanpa grafis dan xrPollEvent tidak tersedia. Ini tidak menentukan kondisi runtime di Quest. Ada pesan pembaruan token lisensi gagal saat sesi awal, meskipun kompilasi dan Play berhasil. Lakukan validasi OpenXR pada mode yang dipilih. Jangan menyamakan lulus simulasi dengan lulus deployment.
- **P0 pilih jalur.** Untuk PCVR pastikan runtime OpenXR dan sambungan Link atau Air Link aktif, jalankan player Windows dan verifikasi pose fisik menguasai rig. Untuk standalone setelah disepakati, periksa kebutuhan API firmware Quest 2 terhadap min SDK 34, konfigurasi Android, Project Validation, build development ARM64 IL2CPP, instal bersih dan baca log perangkat. Untuk keduanya verifikasi entry kampus, tidak ada simulator desktop pada player dan uji suspend/resume.
- **P1 perangkat.** Uji kedua Touch, tinggi lantai, recenter, trigger, grip, ray jauh, manipulasi dekat, poke, snap turn dan gerak kontinu. Telusuri pagar, tangga, paving dan kedua ruang. Putuskan apakah teleport dibutuhkan. Jika ya tentukan zona aman dan lapisan interaksi, lalu uji tujuan invalid dan valid. Periksa input dobel, tembus kabinet, keterbacaan dashboard, tutup pop-up, lepas/pasang kedua baterai dan kontrol trainer.
- **P1 regresi.** Ulangi nilai acuan tabel sambil memeriksa panah energi, grafik, lampu dan reset antarmode. Ukur CPU/GPU frame time, GC, frame hilang dan suhu selama minimal 20 menit di rute terberat. Pada 72 Hz anggaran satu frame sekitar 13,89 ms. Belum ada hasil performa perangkat di fase ini.
- **P2** tinjau ikon simulator dan temuan GUID lain dari audit. Periksa ulang basis waktu energi harian sebelum memakai data sebagai hasil penelitian. Perhitungan dan materi penelitian tidak diubah.

## Bukti regresi terakhir

Tiga sesi selesai dengan exit code 0. Regresi terakhir menghasilkan 22 pemeriksaan PASS, tidak ada PH02 FAIL atau error kompilasi. OpenXR Display tetap gagal pada sesi tanpa runtime. Selama impor Unity mengganti tiga fileID di Assets/XR/Settings/OpenXRPackageSettings.asset dengan subaset lain untuk AndroidXRPerformanceMetrics, AndroidXRSupportFeature dan AndroidXRHandMeshData. Ketiga pasangan sama-sama nonaktif. Berkas ini bersih sebelum uji dan dikembalikan ke baseline setelah editor keluar untuk mempertahankan pengaturan tim. Tidak ada perubahan paket.

~~~text
PH02 target StandaloneWindows64 Android True profile 
PH02 PASS entry Assets/Scenes/ITPLNCampusPLTS.unity
PH02 PASS simulator isolated from rig
PH02 PASS paving (4.55000, 0.03500, 0.57000) (13.80000, 0.02025, 2.95000)
PH02 objects 7171 missing scripts 0 broken prefab 0 unresolved MB 0
PH02 XROrigin 1/1, TrackedPoseDriver 3/4, XRPokeInteractor 2/2, NearFarInteractor 2/2, XRRayInteractor 2/2, SnapTurnProvider 1/1, ContinuousTurnProvider 1/1, DynamicMoveProvider 1/1, GrabMoveProvider 0/2, TwoHandedGrabMoveProvider 0/1, TeleportationProvider 1/1, ClimbTeleportInteractor 1/1, ClimbTeleportDestinationIndicator 1/1, XRUIInputModule 1/1
PH02 canvas Solar Monitoring World Space WorldSpace ray True
PH02 canvas Equipment explanation popup WorldSpace ray True
PH02 PASS bindings
PH02 PASS PV AC network 545 512.3 512.3
PH02 PASS dark
PH02 PASS trip
PH02 PASS recovery
PH02 PASS battery interlock
PH02 PASS battery restored
PH02 PASS sync
PH02 PASS grid 3662.4
PH02 PASS grid loss
PH02 PASS trainer 10
PH02 PASS stop
PH02 PASS sliding
PH02 PASS FSC
PH02 PASS popup 66/66
PH02 PASS dashboard
PH02 PASS dashboard stop
PH02 PASS dashboard start
PH02 PASS offgrid hinge
PH02 teleport surfaces 0
PH02 simulator XR Interaction Simulator (UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation.XRInteractionSimulator)
PH02 test end
PH02 done
~~~

## Lanjutan tanpa build — input dan ray UI

Keputusan pengguna adalah menunda pilihan PCVR atau APK. Tidak ada pergantian target, build atau instalasi. Pemeriksaan Windows tidak menemukan perangkat aktif dengan nama Quest, Oculus, Meta XR atau Android ADB maupun nilai ActiveRuntime pada HKLM\SOFTWARE\Khronos\OpenXR\1. Ini tidak membuktikan keadaan headset atau koneksi nirkabel.

Dua sesi tambahan Unity Editor batch tanpa grafis selesai dengan kode 0. Probe sementara Assets/Editor/Phase02InputProbe.cs dan metadata miliknya dibersihkan. Perubahan otomatis tiga fileID OpenXR dikembalikan ke keadaan sebelum sesi. Hanya laporan ini yang diperbarui pada tahap lanjutan.

Pada Assets/Samples/XR Interaction Toolkit/3.5.1/Starter Assets/, XRI Default Input Actions.inputactions memetakan Select ke grip, Activate dan UI Press ke trigger di kedua tangan. Prefabs/XR Origin (XR Rig).prefab dan Scripts/ControllerInputActionManager.cs mengatur gerak kontinu kiri (2,5 unit/detik), snap kanan (45°) dan mode teleport kanan. Tidak ada tujuan teleport standar pada pengujian sebelumnya. Di Play, aset input melaporkan kontrol simulasi untuk pose kepala, Select, Activate dan UI Press. Move, Turn, Snap Turn dan Teleport Mode juga terbaca enabled bersamaan pada aset di kedua sisi. Ini belum mengukur aksi efektif setelah filter pengendali. Periksa potensi input ganda dengan perangkat fisik sebelum mengubah binding.

Uji menggunakan TrackedDeviceGraphicRaycaster pada Canvas scene, kamera sementara 3 m di depan Canvas dan ray tegak lurus melalui pusat setiap kontrol. Lulus jika hasil pertama mengarah ke Selectable yang dimaksud dan kontrol dapat dioperasikan. Perpindahan halaman dilakukan lewat callback tombol. Ini bukan uji akurasi bidikan fisik atau keterjangkauan dari posisi pemain.

| Halaman | Saat pergantian halaman dalam frame yang sama | Setelah jeda minimal 8 frame |
|---|---:|---:|
| Pilih sistem | 2/2 | 2/2 |
| Off-grid termasuk slider | 8/10 | 10/10 |
| Proteksi | 0/12 | 12/12 |
| On-grid | 0/8 | 8/8 |
| Kembali | 1/1 | 1/1 |
| Tutup pop-up | 0/1 | 1/1 |
| Total titik uji | 11/34 | 34/34 |

Pada pengujian langsung setelah aktivasi, beberapa ray mengenai latar dan tombol tutup belum terdeteksi. Setelah jeda semua sasaran menjadi hasil pertama. Delapan frame adalah interval pengujian, bukan pengukuran latensi minimum. Tidak ada bukti hambatan menetap yang memerlukan perubahan UI. Periksa klik cepat saat berpindah halaman dan trigger yang masih ditahan pada Quest 2. Log lokal sementara berada di %TEMP%\PLTS_Phase02_7439010_inputs.log dan %TEMP%\PLTS_Phase02_7439010_inputs2.log.
