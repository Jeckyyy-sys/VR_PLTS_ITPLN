using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

namespace ITPLN.SolarLearning
{
    // Match the visible parts of the campus model, keeping controls on their own XR bindings.
    internal static class CampusEquipment
    {
        static readonly Dictionary<string,string> Notes = new()
        {
            ["Modul surya"] = "Sel surya mengubah cahaya matahari menjadi listrik arus searah (DC).",
            ["Inverter Huawei"] = "Inverter ini mengubah listrik DC dari panel surya menjadi listrik AC untuk instalasi gedung.",
            ["Sunny Island"] = "Inverter baterai ini mengatur pengisian baterai dan memasok listrik AC saat energi tersimpan digunakan.",
            ["Sunny Tripower"] = "Inverter ini mengubah listrik DC dari panel surya menjadi listrik AC tiga fase yang selaras dengan jaringan.",
            ["Multicluster Box"] = "Kotak ini menghubungkan beberapa kelompok inverter baterai agar dapat memasok beban bersama.",
            ["Pengendali inverter"] = "Perangkat ini digunakan untuk melihat status dan mengatur kerja inverter.",
            ["Pengendali PLTS"] = "Pengendali ini mengatur daya PLTS agar sesuai dengan kebutuhan sistem hibrida.",
            ["Antarmuka kontrol"] = "Modul ini meneruskan sinyal antara pengendali dan peralatan listrik.",
            ["Akuisisi data"] = "Modul ini mengumpulkan hasil pengukuran untuk memantau kerja pembangkit.",
            ["Inverter off-grid"] = "Inverter ini mengubah listrik DC dari baterai menjadi listrik AC untuk beban tanpa bergantung pada jaringan PLN.",
            ["Kabinet off-grid"] = "Kabinet ini melindungi inverter, sakelar, dan perangkat pengaman sistem listrik mandiri.",
            ["Kabinet baterai"] = "Kabinet ini menampung dan melindungi baterai penyimpan energi.",
            ["Baterai"] = "Baterai menyimpan energi listrik untuk digunakan saat daya pembangkit tidak mencukupi.",
            ["Pengisi baterai"] = "Alat ini mengatur arus dan tegangan pengisian baterai.",
            ["Alat uji listrik"] = "Alat ini digunakan saat praktikum untuk mengamati besaran listrik pada rangkaian uji.",
            ["Motor listrik"] = "Motor mengubah energi listrik menjadi gerakan putar pada poros.",
            ["Mesin trainer"] = "Dalam simulasi ini, putaran poros menggambarkan kerja turbin angin saat menghasilkan listrik.",
            ["Unit pendukung"] = "Unit ini terhubung ke rangkaian praktikum pada panel listrik hibrida.",
            ["Soket beban uji"] = "Dudukan lampu ini digunakan untuk memasang beban saat menguji rangkaian.",
            ["Lampu"] = "Lampu mengubah energi listrik menjadi cahaya dan menunjukkan saat beban mendapat daya.",
            ["Kipas"] = "Motor kipas menggunakan energi listrik untuk memutar baling-baling dan mengalirkan udara.",
            ["Beban resistif"] = "Beban ini mengubah energi listrik menjadi panas untuk menguji kemampuan sumber daya.",
            ["Panel proteksi"] = "Panel ini membagi daya ke beberapa cabang dan melindungi rangkaian dari gangguan listrik.",
            ["Sekring"] = "Sekring memutus rangkaian saat arus berlebih membuat elemen di dalamnya meleleh.",
            ["Pemutus arus"] = "Pemutus ini menghentikan aliran listrik ketika arus melebihi batas aman rangkaian.",
            ["Isolator DC"] = "Sakelar ini memisahkan sumber arus searah dari rangkaian berikutnya.",
            ["Isolator"] = "Sakelar ini memisahkan bagian instalasi dari sumber listrik saat diperlukan.",
            ["Panel distribusi AC"] = "Panel ini membagi listrik arus bolak-balik ke beberapa rangkaian beban.",
            ["Kotak komunikasi"] = "Kotak ini menghubungkan perangkat PLTS dengan sistem pemantauan data.",
            ["Terminal listrik"] = "Terminal menjadi titik sambung kabel untuk meneruskan listrik antarperangkat.",
            ["Saluran kabel"] = "Saluran ini menjaga kabel tetap rapi dan terlindung.",
            ["Konektor MC4"] = "Konektor ini menyambungkan kabel DC antarbagian sistem panel surya.",
            ["Dudukan panel"] = "Rel dan penjepit menahan modul surya agar tetap pada posisinya.",
            ["Meter energi"] = "Meter ini mencatat energi listrik yang melewati instalasi dalam kilowatt-jam (kWh).",
            ["Alat ukur"] = "Alat ini menampilkan hasil pengukuran listrik pada rangkaian.",
            ["Panel kendali"] = "Panel ini memuat sakelar dan indikator untuk mengendalikan serta memantau instalasi listrik.",
            ["Pencatat data"] = "Alat ini merekam hasil pengukuran agar perubahan kondisi PLTS dapat dipantau dari waktu ke waktu.",
            ["Monitor"] = "Layar ini menampilkan informasi untuk membantu pengamatan saat praktikum.",
            ["Pendingin ruangan"] = "AC memindahkan panas dari dalam ruangan ke luar agar suhu ruangan tetap nyaman.",
            ["Lemari APAR"] = "Lemari ini menyimpan alat pemadam api ringan agar mudah ditemukan saat darurat.",
            ["Katup pipa"] = "Katup mengatur atau menghentikan aliran fluida di dalam pipa.",
            ["Tiang instrumen"] = "Tiang ini menjadi dudukan alat ukur di area luar laboratorium.",
            ["Penerangan jalan"] = "Lampu ini menerangi jalur di sekitar area PLTS.",
            ["Tiang listrik"] = "Tiang ini menopang kabel listrik agar berada di atas jalur aktivitas.",
            ["Pemantauan PLTS"] = "Layar ini menampilkan perubahan daya panel saat intensitas cahaya dan suhu berubah."
        };

        static string Identify(string group, string n)
        {
            bool Is(string prefix) => n.StartsWith(prefix, System.StringComparison.Ordinal);
            if (group.StartsWith("FSC ") && group.EndsWith("hollow cabinet"))
                return group[4] == '1' ? "Pengendali PLTS" : group[4] == '2' ? "Antarmuka kontrol" : "Akuisisi data";
            switch (group)
            {
                case "Huawei inverter wall assembly":
                    if (Is("Huawei") || Is("Inverter lower") || n.EndsWith("INVERTER")) return "Inverter Huawei";
                    if (Is("ACDB") || Is("Meter digit")) return "Panel distribusi AC";
                    if (Is("Isolator") || n.EndsWith("ISOLATOR")) return "Isolator";
                    if (Is("Communications") || n.EndsWith("COMMS BOX")) return "Kotak komunikasi";
                    if (Is("AC trunking") || Is("White vertical") || n.EndsWith("TRUNKING")) return "Saluran kabel";
                    break;
                case "Right bank - six Sunny Island inverters":
                    if (Is("Sunny remote") || Is("Remote")) return "Pengendali inverter";
                    if (Is("Distribution") || Is("Transparent distribution") || Is("Electrical caution")) return "Isolator DC";
                    if (Is("Sunny Island") || Is("Yellow rounded") || Is("Inverter") || Is("Display button") || Is("Side cooling")) return "Sunny Island";
                    break;
                case "Distribution switches behind covers": return "Isolator DC";
                case "Right bank - fuel save and multicluster":
                    if (Is("Sunny Island") || Is("Multicluster")) return "Multicluster Box";
                    if (Is("Blue inverter") || Is("Sunny Tripower") || Is("Tripower")) return "Sunny Tripower";
                    if (Is("Terminal box") || Is("Visible terminal")) return "Terminal listrik";
                    if (Is("Lower electrical") || Is("Reference breaker")) return "Pemutus arus";
                    if (Is("Right auxiliary") || Is("Isolator")) return "Isolator";
                    if (Is("Black floor") || Is("Motor") || Is("Yellow motor")) return "Motor listrik";
                    break;
                case "Rear battery racks and test bench":
                case "Low battery rack forward of main rack":
                    if (Is("Deep cycle") || Is("Battery") || Is("Blue battery") || Is("Low rack") || Is("Low battery")) return "Baterai";
                    break;
                case "Charger assembly clearance": return "Pengisi baterai";
                case "Lengthwise right-wall test bench":
                    if (!Is("Test bench") && !Is("Bench lower")) return "Alat uji listrik";
                    break;
                case "Blue training panel and motor":
                    if (Is("Green motor") || Is("Motor")) return "Mesin trainer";
                    if (Is("Black auxiliary")) return "Unit pendukung";
                    if (Is("Dummy load")) return "Soket beban uji";
                    break;
                case "Trainer projecting lamp holders": return "Soket beban uji";
                case "Hybrid trainer interactive additions": if (Is("Virtual output lamp")) return "Lampu"; break;
                case "Overhead demonstration PV module":
                case "Leaning demonstration PV samples": return "Modul surya";
                case "Separated accessory samples":
                    if (Is("MC4")) return "Konektor MC4";
                    if (Is("Top clamp") || Is("Clamp bolt") || Is("Hollow rail") || Is("Rail channel")) return "Dudukan panel";
                    break;
                case "OffGridCabinet":
                    if (Is("Inverter Output Lamp")) return "Lampu";
                    if (Is("Inverter") || Is("LCD")) return "Inverter off-grid";
                    if (Is("MCB")) return "Pemutus arus";
                    if (Is("Fuse") || Is("Angled Fuse")) return "Sekring";
                    if (n.Contains("Terminal")) return "Terminal listrik";
                    if (Is("Slotted") || Is("Duct")) return "Saluran kabel";
                    return "Kabinet off-grid";
                case "Battery Cabinet Case": return Is("Small terminal") ? "Terminal listrik" : "Kabinet baterai";
                case "Simulated AC Motor":
                case "Motor Rotor": return "Motor listrik";
                case "Electrical protection and distribution trainer":
                    if (Is("Lamp load")) return "Lampu";
                    if (Is("Resistive")) return "Beban resistif";
                    if (Is("Cartridge")) return "Sekring";
                    if (Is("DC ISOLATOR") || n == "Protection device handle 2") return "Isolator DC";
                    if (Is("AC branch") || Is("Protection device")) return "Pemutus arus";
                    return "Panel proteksi";
                case "Fan load rotor": return "Kipas";
                case "Solar Learning Station": if (Is("Dashboard")) return "Pemantauan PLTS"; break;
                case "Entrance service panels and washbasin":
                    if (n.Contains("PLN") || Is("Meter weather") || Is("Meter lower") || Is("Meter pink")) return "Meter energi";
                    if (Is("3D electrical") || Is("Control") || Is("Green push") || Is("Meter LCD")) return "Panel kendali";
                    break;
                case "Rear doorway window and reference notices":
                    if (Is("Wall meter") || Is("Analog") || Is("Meter selector")) return "Alat ukur"; break;
                case "Rear reference correction November29": if (Is("Small rear")) return "Meter energi"; break;
                case "Exterior reference finishing":
                    if (Is("Instrument PV")) return "Modul surya";
                    if (Is("Instrument logger")) return "Pencatat data";
                    if (Is("Valve")) return "Katup pipa";
                    break;
                case "Exterior video details IMG_6688":
                    if (Is("Streetlight")) return "Penerangan jalan";
                    if (Is("Utility")) return "Tiang listrik";
                    if (Is("Slender instrument")) return "Tiang instrumen";
                    break;
                case "Office glazing detail": if (Is("Office TV")) return "Monitor"; break;
                case "Left safety storage beside demonstration": if (Is("Fire")) return "Lemari APAR"; break;
                case "PLTS Laboratory Interior":
                case "Laboratory Video Details":
                    if (Is("Wall split") || Is("Wall AC") || Is("AC outlet") || Is("AC front")) return "Pendingin ruangan";
                    if (Is("Ceiling light")) return "Lampu";
                    break;
            }
            return null;
        }

        internal static void Bind(EquipmentInfoPopup popup, Dictionary<Collider,string> hits)
        {
            var groups = new Dictionary<(Transform parent, string title), List<Collider>>();
            // Some cabinet switches also own handles located on sibling objects.
            var reserved = new HashSet<Collider>();
            foreach (var root in popup.gameObject.scene.GetRootGameObjects())
            foreach (var existing in root.GetComponentsInChildren<XRBaseInteractable>(true))
                reserved.UnionWith(existing.colliders);
            foreach (var root in popup.gameObject.scene.GetRootGameObjects())
            foreach (var mesh in root.GetComponentsInChildren<MeshRenderer>(true))
            {
                var t = mesh.transform;
                if (!t.parent || t.TryGetComponent<TMPro.TMP_Text>(out _) || t.GetComponentInParent<EquipmentInfoTarget>()) continue;
                var title = Identify(t.parent.name, t.name);
                if (title == null || t.GetComponentInParent<XRBaseInteractable>(true)) continue;
                if (!mesh.enabled || !t.TryGetComponent<MeshFilter>(out var filter) || !filter.sharedMesh) continue;
                if (!t.TryGetComponent<Collider>(out var hit))
                {
                    if (mesh.bounds.size.magnitude < .035f) continue;
                    hit = t.gameObject.AddComponent<BoxCollider>();
                }
                if (!hit.enabled || hit.isTrigger || reserved.Contains(hit)) continue;
                hits[hit] = title;
                var key = (t.parent, title);
                if (!groups.TryGetValue(key, out var list)) groups[key] = list = new List<Collider>();
                list.Add(hit);
            }
            foreach (var pair in groups)
            {
                var title = pair.Key.title;
                var node = new GameObject("Info - " + title);
                node.SetActive(false);
                node.transform.SetParent(pair.Key.parent, false);
                var xr = node.AddComponent<XRSimpleInteractable>();
                xr.colliders.AddRange(pair.Value);
                xr.selectEntered.AddListener(_ => Show(popup, title));
                node.SetActive(true);
            }
            // Existing grabs and hinges retain Select. Activate gives a second way to request information.
            foreach (var root in popup.gameObject.scene.GetRootGameObjects())
            foreach (var item in root.GetComponentsInChildren<XRBaseInteractable>(true))
            {
                string title = item.name switch
                {
                    "SMT12200 Battery 1" or "SMT12200 Battery 2" => "Baterai",
                    "Battery front cover hinge" => "Kabinet baterai",
                    "Door Hinge - Open 105 degrees" => "Kabinet off-grid",
                    "FSC door 1 - PV main controller" => "Pengendali PLTS",
                    "FSC door 2 - Interface" => "Antarmuka kontrol",
                    "FSC door 3 - Data acquisition" or "FSC door 4 - Data acquisition" => "Akuisisi data",
                    _ => null
                };
                if (title == null) continue;
                foreach (var hit in item.colliders) if (hit) hits[hit] = title;
                item.activated.AddListener(_ => Show(popup, title));
            }
        }

        internal static void Show(EquipmentInfoPopup popup, string title)
        {
            if (!popup.view.activeSelf) popup.Show(title.ToUpperInvariant(), Notes[title]);
        }
    }
}
