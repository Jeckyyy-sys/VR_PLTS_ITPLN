using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ITPLN.SolarLearning
{
    // Session coordinator only. All electrical readings come from the scene models.
    public sealed class CampusLearningJourney : MonoBehaviour
    {
        EquipmentInfoPopup popup;
        OnGridUI ui;
        SolarSimulationSystem system;
        EnergyConversionLab conversion;
        PhotovoltaicLab pv;
        RectTransform menu, task;
        TMP_Text hint, action, resume;
        Button next;
        VrComfort comfort;
        RectTransform help, confirm, progress;
        TMP_Text confirmText;
        enum Dialog { Tutorial, Restart, Exit }
        Dialog dialog;
        string session;
        int step;
        bool guiding, converting, showingMenu;
        float nextRead;
        const int Finish=13;
        static readonly string[] instructions={
            "Kenali panel di luar. Pilih PANEL SURYA lalu Jelajahi sel.",
            "Modul  •  Pilih Pisahkan lapisan dan amati letak sel silikon.",
            "Foton  •  Ikuti cahaya kuning sampai ke permukaan sel.",
            "Muatan  •  Amati elektron dan hole menuju sisi berbeda.",
            "Arus  •  Amati dua arah penanda pada rangkaian tertutup.",
            "Pilih Daya DC. Atur 25 °C dan 500 W/m². Catat daya modul.",
            "Pertahankan 500 W/m². Naikkan suhu sel ke 50 °C.",
            "Pilih 1000 W/m² dan 25 °C. Ikuti DC menuju inverter.",
            "Off-grid  •  Mulai dengan 3 beban. Pilih 2 Inverter.",
            "Matikan Kipas dan Beban praktik. Sisakan 100 W.",
            "Pilih On-grid lalu Mulai. Tunggu ekspor ke PLN.",
            "Tambah 500 W hingga kebutuhan 4000 W. Amati impor.",
            "Pilih 4 Beban. Putuskan PLN. Amati kekurangan daya."
        };

        internal bool BlockEquipment => showingMenu || converting || (guiding && pv && pv.Visible);
        internal bool MenuVisible => showingMenu;

        internal void Bind(EquipmentInfoPopup owner, OnGridUI dashboard, EnergyConversionLab lab)
        {
            popup=owner;
            ui=dashboard;
            system=ui.model.environment;
            conversion=lab;
            VrPresentation.Prepare(owner,dashboard);
            comfort=gameObject.AddComponent<VrComfort>();
            comfort.Bind(owner,this);
            conversion.ReturnToGuide=Back;
            var entry=Key(ui.selectionPage.transform,"Panduan VR",0,0,518,62,Menu);
            entry.image.rectTransform.anchorMin=entry.image.rectTransform.anchorMax=Vector2.up;
            entry.image.rectTransform.anchoredPosition=new Vector2(324,-780);
            menu=Box(popup.view.transform,"Pilihan belajar",0,-218,670,74);
            resume=Key(menu,"Praktikum", -218,0,213,61,Begin).GetComponentInChildren<TMP_Text>();
            Key(menu,"Eksplorasi bebas",0,0,211,61,()=>{guiding=false;popup.Hide();});
            Key(menu,"Ulang dari awal",218,0,211,61,()=>Confirm(Dialog.Restart));
            Key(menu,"Kontrol VR",-218,-72,213,61,()=>Confirm(Dialog.Tutorial));
            Key(menu,"Navigasi",0,-72,211,61,Navigation);
            Key(menu,"Keluar",218,-72,211,61,()=>Confirm(Dialog.Exit));
            help=Box(popup.view.transform,"Pengaturan gerak",0,-216,670,74);
            Key(help,"Putar 30°",-165,0,318,60,()=>popup.body.text=comfort.Snap(30));
            Key(help,"Putar 45°",165,0,318,60,()=>popup.body.text=comfort.Snap(45));
            Key(help,"Simpan titik",-165,-70,318,60,()=>popup.body.text=comfort.SaveSpot());
            Key(help,"Kembali ke titik",165,-70,318,60,()=>popup.body.text=comfort.ReturnToSpot());
            confirm=Box(popup.view.transform,"Pilihan dialog",0,-216,670,74);
            Key(confirm,"Kembali",-165,0,318,60,Menu);
            confirmText=Key(confirm,"Konfirmasi",165,0,318,60,Accept).GetComponentInChildren<TMP_Text>();
            help.gameObject.SetActive(false);
            confirm.gameObject.SetActive(false);
            task=Box(popup.view.transform,"Progres praktikum",0,297,748,91);
            task.gameObject.AddComponent<Image>().color=new Color32(11,31,54,255);
            hint=Label(task,"",-81,0,571,86);
            next=Key(task,"Lanjut",288,0,153,68,Advance);
            action=next.GetComponentInChildren<TMP_Text>();
            progress=Box(task,"Kemajuan",0,-42,0,5);
            progress.anchorMin=progress.anchorMax=new Vector2(0,.5f);
            progress.pivot=new Vector2(0,.5f);
            var fill=progress.gameObject.AddComponent<Image>();
            fill.color=VrPresentation.Ac;
            fill.raycastTarget=false;
            menu.gameObject.SetActive(false);
            task.gameObject.SetActive(false);
        }

        RectTransform Box(Transform parent,string id,float x,float y,float w,float h)
        {
            var r=(RectTransform)new GameObject(id,typeof(RectTransform)).transform;
            r.SetParent(parent,false);
            r.gameObject.layer=parent.gameObject.layer;
            r.anchoredPosition=new Vector2(x,y);
            r.sizeDelta=new Vector2(w,h);
            return r;
        }

        TMP_Text Label(Transform parent,string text,float x,float y,float w,float h)
        {
            var t=Box(parent,"Label",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
            t.font=popup.body.font;
            t.text=text;
            t.raycastTarget=false;
            t.enableAutoSizing=true;
            t.fontSizeMin=18;
            t.fontSizeMax=21;
            t.alignment=TextAlignmentOptions.Center;
            return t;
        }

        Button Key(Transform parent,string text,float x,float y,float w,float h,UnityAction handler)
        {
            var r=Box(parent,text,x,y,w,h);
            var image=r.gameObject.AddComponent<Image>();
            image.color=new Color32(12,104,105,255);
            var b=r.gameObject.AddComponent<Button>();
            b.targetGraphic=image;
            b.onClick.AddListener(handler);
            Label(r,text,0,0,w-8,h-6);
            VrPresentation.Style(b);
            return b;
        }

        void Navigation()
        {
            popup.Present("NAVIGASI  /  KENYAMANAN",
                "Stik kiri untuk bergerak. Geser stik kanan ke samping untuk berputar.\nSimpan titik di lantai kosong. Kembali ke titik memindahkan Anda tanpa mengubah arah hadap.");
            menu.gameObject.SetActive(false);
            confirm.gameObject.SetActive(false);
            help.gameObject.SetActive(true);
            popup.close.GetComponentInChildren<TMP_Text>().text="Kembali";
        }

        void Confirm(Dialog choice)
        {
            dialog=choice;
            bool exit=choice==Dialog.Exit;
            if(choice==Dialog.Tutorial)
                popup.Present("KONTROL VR  /  META QUEST 2",
                    "Arahkan ray ke tombol. Saat tombol menyala, tekan lalu lepas trigger.\nPilih alat dengan grip. Tekan Y kiri untuk menutup panel atau membuka menu.");
            else popup.Present(exit?"KELUAR DARI APLIKASI?":"ULANG DARI AWAL?",
                exit?"Progres sesi ini tidak disimpan setelah aplikasi ditutup.":"Langkah praktikum, kondisi panel dan meter energi kedua mode akan diatur ulang.");
            menu.gameObject.SetActive(false);
            confirm.gameObject.SetActive(true);
            confirmText.text=choice==Dialog.Tutorial?"Navigasi":exit?"Ya, keluar":"Ya, ulangi";
        }

        void Accept()
        {
            if(dialog==Dialog.Tutorial){Navigation();return;}
            confirm.gameObject.SetActive(false);
            if(dialog==Dialog.Restart){Restart();return;}
#if UNITY_EDITOR
            UnityEditor.EditorApplication.ExitPlaymode();
#else
            Application.Quit();
#endif
        }

        internal bool ReturnFromHelp()
        {
            if(!help.gameObject.activeSelf)return false;
            Menu();
            return true;
        }

        internal void LeaveNavigation()
        {
            help.gameObject.SetActive(false);
            popup.close.GetComponentInChildren<TMP_Text>().text="Tutup";
            popup.Hide();
        }

        internal void Menu()
        {
            if(converting)return;
            showingMenu=true;
            guiding=false;
            help.gameObject.SetActive(false);
            confirm.gameObject.SetActive(false);
            popup.close.GetComponentInChildren<TMP_Text>().text="Tutup";
            task.gameObject.SetActive(false);
            popup.Present("PLTS ITPLN  /  MENU UTAMA",
                "Ikuti listrik dari panel surya hingga beban dalam 13 langkah atau jelajahi kampus secara bebas.\nArahkan ray dan tekan trigger. Pengguna baru dapat memilih Kontrol VR.");
            resume.text=step==Finish?"Lihat hasil":session==null?"Praktikum":"Lanjut praktik";
            menu.gameObject.SetActive(true);
        }

        void Restart()
        {
            step=0;
            session=null;
            Begin();
        }

        void Begin()
        {
            showingMenu=false;
            menu.gameObject.SetActive(false);
            if(step==Finish){Summary();return;}
            if(session==null)
            {
                session=System.Guid.NewGuid().ToString("N").Substring(0,10);
                system.ResetSimulation();
            }
            guiding=true;
            if(step==0)
            {
                popup.Present("01 / 13   KENALI ALAT",
                    "Panel membangkitkan DC. Inverter mengubah DC menjadi AC untuk beban.\nTutup petunjuk lalu pilih panel di luar. Panduan tersedia di Solar Lab > Pilih Sistem.");
                // Keep the assignment while the learner explores equipment.
                return;
            }
            if(step>=8){ToConversion();return;}
            popup.Present("PANEL SURYA","Pilih Jelajahi sel untuk melanjutkan praktikum.");
            if(pv){pv.Open();ShowTask();}
        }

        internal void PanelSelected(PhotovoltaicLab panel)
        {
            pv=panel;
            if(!guiding)return;
            if(step<8)ShowTask();
        }

        void ShowTask()
        {
            task.gameObject.SetActive(true);
            task.SetAsLastSibling();
            Refresh();
        }

        void ToConversion()
        {
            popup.Present("KONVERSI ENERGI","Ikuti aliran daya DC.");
            converting=true;
            conversion.GuidedOpen(popup.view.transform);
            ShowTask();
        }

        void Back()
        {
            converting=false;
            popup.Hide();
        }

        internal void Dismiss()
        {
            if(converting){conversion.Close();return;}
            confirm.gameObject.SetActive(false);
            showingMenu=false;
            menu.gameObject.SetActive(false);
            task.gameObject.SetActive(false);
            if(step!=0)guiding=false;
        }

        void LateUpdate()
        {
            if(!guiding || !task.gameObject.activeInHierarchy || Time.unscaledTime<nextRead)return;
            nextRead=Time.unscaledTime+.1f;
            Refresh();
        }

        bool Ready()
        {
            var p=system.panel;
            if(step<8 && (!pv || !pv.Visible))return false;
            if(step>=5 && step<=7 && (pv.Stage!=4 || system.automatic))return false;
            var g=ui.model;
            var n=system.network;
            return step switch {
                0=>true,
                1=>pv.Stage==0 && pv.Expanded,
                2=>pv.Stage==1 && p.Irradiance>0,
                3=>pv.Stage==2 && p.Irradiance>0,
                4=>pv.Stage==3 && pv.CircuitActive && p.Current>0,
                5=>p.Irradiance==500 && p.CellTemperature==25,
                6=>p.Irradiance==500 && p.CellTemperature==50,
                7=>p.Irradiance==1000 && p.CellTemperature==25 && p.PowerWatts>0,
                8=>!conversion.GridSelected && conversion.Stage==1 && system.Running &&
                    n.DemandWatts==600 && system.inverter.OutputWatts>0,
                9=>system.Running && n.DemandWatts==100 && n.branches[0].Watts>0,
                10=>g.Connected && g.ExportWatts>0 && g.loadDemandWatts==1500,
                11=>g.Connected && g.ImportWatts>0 && g.loadDemandWatts==4000,
                12=>conversion.Stage==3 && g.Running && !g.gridAvailable &&
                    g.UnservedWatts>0 && g.ImportWatts==0 && g.AcPower==0,
                _=>false
            };
        }

        void Refresh()
        {
            bool ok=Ready();
            next.interactable=ok;
            progress.sizeDelta=new Vector2(748f*(step+(ok?1:0))/Finish,5);
            action.text=!ok?"Menunggu":step==7?"Ke inverter":step==12?"Selesai":"Lanjut";
            string text=instructions[step];
            if(step>0 && step<5 && system.panel.Irradiance==0)text="Atur 1000 W/m² agar sel menerima cahaya.";
            if(step>=10 && !ui.model.Running)text="Pilih On-grid dan Mulai. "+text;
            if(step==8 && !system.inverter.BatteryInstallationReady)
                text="Kembali dan pasang kedua baterai di kabinet. Lanjutkan dari Panduan VR.";
            hint.text=$"{step+1:00} / 13   {(ok?"Siap":"Praktikum")}\n{text}";
        }

        void Advance()
        {
            if(!Ready())return;
            var p=system.panel;
            var g=system.onGrid;
            Debug.Log($"[PLTS] {session} v{Application.version} t={Time.time:F2} langkah={step+1} G={p.Irradiance} T={p.CellTemperature} PV={(g.Running?g.array:p).PowerWatts} AC={(g.Running?g.AcPower:system.Running?system.inverter.OutputWatts:0)} impor={g.ImportWatts} ekspor={g.ExportWatts}");
            step++;
            if(step==Finish){conversion.Close();Summary();}
            else if(step==8)ToConversion();
            else Refresh();
        }

        void Summary()
        {
            guiding=false;
            showingMenu=true;
            task.gameObject.SetActive(false);
            popup.Present("13 / 13   PRAKTIKUM SELESAI",
                "Sesi "+session+"\nPada G tetap, suhu lebih tinggi menurunkan daya model. Beban kecil membatasi serapan DC. Surplus diekspor, defisit diimpor saat PLN sehat.");
            menu.gameObject.SetActive(true);
            resume.text="Lihat hasil";
        }
    }
}
