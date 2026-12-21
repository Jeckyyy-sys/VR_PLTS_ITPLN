using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ITPLN.SolarLearning
{
    // A view of the existing simulations. No independent electrical state or meter.
    public sealed class EnergyConversionLab : MonoBehaviour
    {
        OnGridUI host;
        OnGridSimulation grid;
        SolarSimulationSystem solar;
        ElectricalNetworkSimulation network;
        RectTransform board;
        TMP_Text status, balance, supply, energy, note, exchange, parameter;
        TMP_Text dcSwitch, acSwitch, gridSwitch;
        readonly TMP_Text[] branch = new TMP_Text[3];
        readonly RectTransform[] markers = new RectTransform[3];
        readonly RectTransform[] bars = new RectTransform[3];
        readonly Image[] stages = new Image[4];
        Image off, on;
        InverterWaveformGraphic waves;
        bool connectedMode;
        static readonly Color Navy = new Color32(9,26,45,255);
        static readonly Color Blue = new Color32(30,64,95,255);
        static readonly Color Teal = new Color32(6,112,101,255);
        static readonly Color Gold = VrPresentation.Dc;
        static readonly Color Mint = VrPresentation.Ac;

        public void Bind(OnGridUI owner)
        {
            host=owner;
            grid=owner.model;
            solar=grid.environment;
            network=solar.network;
            board=(RectTransform)transform;
            Key("Konversi energi",876,780,518,62,Open).color=Teal;
            board=null;
        }

        RectTransform Box(string id,float x,float y,float w,float h)
        {
            var r=(RectTransform)new GameObject(id,typeof(RectTransform)).transform;
            r.gameObject.layer=gameObject.layer;
            r.SetParent(board,false);
            r.anchorMin=r.anchorMax=Vector2.up;
            r.anchoredPosition=new Vector2(x,-y);
            r.sizeDelta=new Vector2(w,h);
            return r;
        }

        TMP_Text Text(string value,float x,float y,float w,float h,int size=22)
        {
            var t=Box("Label",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
            t.font=host.systemHeading.font;
            t.text=value;
            t.fontSize=size;
            t.alignment=TextAlignmentOptions.Center;
            t.raycastTarget=false;
            t.enableAutoSizing=true;
            t.fontSizeMin=18;
            t.fontSizeMax=size;
            return t;
        }

        Image Key(string label,float x,float y,float w,float h,UnityAction handler)
        {
            var img=Box(label,x,y,w,h).gameObject.AddComponent<Image>();
            img.color=Blue;
            var b=img.gameObject.AddComponent<Button>();
            b.targetGraphic=img;
            var colors=b.colors;
            colors.highlightedColor=new Color(1.55f,1.55f,1.55f);
            colors.pressedColor=Color.gray;
            b.colors=colors;
            b.onClick.AddListener(handler);
            b.onClick.AddListener(InvalidateReadout);
            var t=Text(label,0,0,w-10,h-4);
            t.rectTransform.SetParent(img.transform,false);
            t.rectTransform.anchorMin=t.rectTransform.anchorMax=Vector2.one*.5f;
            t.rectTransform.anchoredPosition=Vector2.zero;
            VrPresentation.Style(b);
            if(label=="Stop") t.text="Berhenti";
            return img;
        }

        RectTransform Strip(string name,float x,float y,float w,float h,Color c)
        {
            var r=Box(name,x,y,w,h);
            var img=r.gameObject.AddComponent<Image>();
            img.color=c;
            img.raycastTarget=false;
            return r;
        }

        void InvalidateReadout()=>nextRead=0;

        void Open()
        {
            nextRead=0;
            if(!board)Build();
            board.gameObject.SetActive(true);
            host.systemHeading.text="SOLAR LAB  /  KONVERSI ENERGI";
            Mode(grid.Running);
            Explain(0);
        }

        internal int Stage {get;private set;}
        internal bool GridSelected => connectedMode;
        internal System.Action ReturnToGuide;
        internal void GuidedOpen(Transform parent)
        {
            host.ShowSelection();
            Open();
            board.SetParent(parent,false);
            board.anchorMin=board.anchorMax=Vector2.one*.5f;
            board.anchoredPosition3D=new Vector3(0,0,-9);
            board.localScale=Vector3.one*.6f;
        }

        void Build()
        {
            board=(RectTransform)transform;
            board=Box("Dinda | Konversi energi",600,412,1200,824);
            board.gameObject.AddComponent<Image>().color=Navy;
            off=Key("Off-grid",109,42,182,58,()=>Mode(false));
            on=Key("On-grid",303,42,182,58,()=>Mode(true));
            Key("Mulai",516,42,170,58,()=>{if(connectedMode)grid.StartSystem();else solar.StartSimulation();});
            Key("Stop",698,42,170,58,Stop);
            Key("Reset semua",896,42,202,58,solar.ResetSimulation);
            Key("Kembali",1095,42,170,58,Close);
            status=Text("",600,100,1170,46,23);

            string[] labels={"1   Panel DC","2   Inverter","3   Bus AC","4   Beban"};
            for(int i=0;i<4;i++)
            {
                int j=i;
                stages[i]=Key(labels[i],130+313*i,161,216,58,()=>Explain(j));
            }
            for(int i=0;i<3;i++)
            {
                Strip("Jalur",286+313*i,161,97,5,Blue);
                markers[i]=Strip("Aliran",286+313*i,161,17,17,i==0?Gold:Mint);
            }
            note=Text("",600,224,1150,58,21);
            supply=Text("",600,277,1160,42,22);
            balance=Text("",600,323,1160,42,23);
            bars[0]=Strip("AC",0,357,0,13,Mint);
            bars[1]=Strip("Rugi",0,357,0,13,VrPresentation.Loss);
            bars[2]=Strip("Tidak digunakan",0,357,0,13,new Color32(137,161,199,255));
            parameter=Text("",600,390,1170,38,21);

            Strip("Ruang gelombang",290,498,545,160,Blue);
            // Educational signal chain, one internal block per trace.
            string[] blocks={"Bus DC","Jembatan PWM","Filter AC"};
            for(int k=0;k<3;k++)
            {
                Strip(blocks[k],106,445+52*k,156,41,Navy);
                Text(blocks[k],106,445+52*k,150,39,19);
                if(k<2)Strip("Koneksi",106,471+52*k,3,11,Mint);
            }
            waves=Box("DC | PWM | AC",370,497,365,144).gameObject.AddComponent<InverterWaveformGraphic>();
            waves.system=solar;
            waves.showDc=true;
            waves.raycastTarget=false;
            Text("Ilustrasi lambat • DC kuning | AC hijau toska",290,599,550,36,19);
            exchange=Text("",876,494,595,160,22);
            energy=Text("",880,597,605,56,20);
            dcSwitch=Key("DC",125,666,210,60,()=>{
                if(connectedMode)grid.ToggleDc();else network.ToggleIsolator();
            }).GetComponentInChildren<TMP_Text>();
            acSwitch=Key("AC",354,666,220,60,()=>{
                if(connectedMode)grid.ToggleAc();
                else if(solar.Running){solar.inverter.ToggleAcOutput(null);solar.Evaluate(0);}
            }).GetComponentInChildren<TMP_Text>();
            gridSwitch=Key("Jaringan",600,666,244,60,()=>{
                if(connectedMode)grid.ToggleGrid();else Explain(1);
            }).GetComponentInChildren<TMP_Text>();
            Key("G = 0",847,666,209,60,()=>Light(0));
            Key("G = 1000 W/m²",1072,666,218,60,()=>Light(1000));
            for(int i=0;i<3;i++)
            {
                int j=i;
                branch[i]=Key("Beban "+(i+1),209+i*390,758,375,96,()=>Load(j)).GetComponentInChildren<TMP_Text>();
            }
        }

        void Light(float g)
        {
            solar.temperature.manualCelsius=solar.panel.CellTemperature;
            solar.sunlight.manualIrradiance=g;
            solar.SetManual();
            if(grid.Running)grid.Evaluate(0);
        }

        void Load(int j)
        {
            if(!connectedMode)network.ToggleBranch(j);
            else if(j==0)grid.LoadDown();
            else if(j==2)grid.LoadUp();
            else Explain(3);
        }

        void Stop()
        {
            if(grid.Running)grid.StopSystem();
            if(solar.Running)solar.StopSimulation();
        }

        public void Close()
        {
            if(!board || !board.gameObject.activeSelf)return;
            Stop();
            board.gameObject.SetActive(false);
            if(board.parent!=transform)
            {
                board.SetParent(transform,false);
                board.anchorMin=board.anchorMax=Vector2.up;
                board.anchoredPosition3D=new Vector3(600,-412,0);
                board.localScale=Vector3.one;
                ReturnToGuide?.Invoke();
            }
            host.systemHeading.text="SOLAR LAB  /  PILIH SISTEM";
        }

        void Mode(bool useGrid)
        {
            if(useGrid && solar.Running)solar.StopSimulation();
            if(!useGrid && grid.Running)grid.StopSystem();
            connectedMode=useGrid;
            waves.grid=useGrid?grid:null;
            off.color=useGrid?Blue:Teal;
            on.color=useGrid?Teal:Blue;
            Explain(3);
        }

        void Explain(int index)
        {
            Stage=index;
            for(int i=0;i<4;i++)stages[i].color=index==i?Teal:Blue;
            note.text=index switch {
                0=>"Panel memberi potensi daya DC. Inverter menyerap hanya sebagian bila beban atau rating membatasi.\nDaya yang tidak diserap berbeda dari rugi konversi.",
                1=>"Bus DC memasok sakelar jembatan. Pulsa PWM berganti polaritas. Filter meredam harmonisa sehingga keluaran mendekati sinus.\nEfisiensi hasil = daya AC / DC terserap. Tanpa serapan, rasio tidak berlaku.",
                2=>"AC berganti polaritas. Penanda bergerak menunjukkan arah penyaluran daya rata-rata, bukan gerakan elektron.\nLebar pita menunjukkan bagian daya PV yang menjadi AC, hilang, atau tidak diserap.",
                _=>connectedMode?"Surplus AC diekspor. Jika AC kurang, jaringan sehat memasok selisih, termasuk saat sinkronisasi.\nPutuskan jaringan untuk melihat penghentian injeksi.":"Beban aktif berbagi daya sesuai proporsi permintaan. Pilih cabang untuk mengubah kebutuhan.\nBaterai hanya syarat pemasangan. Tidak ada suplai baterai atau jaringan."
            };
        }

        string OffState()
        {
            var inv=solar.inverter;
            if(!solar.Running)return "Berhenti";
            if(!inv.BatteryInstallationReady)return "Pasang baterai untuk membuka interlock";
            if(!network.DcPathClosed || !network.AcPathClosed)return "Jalur proteksi terputus";
            if(!inv.Powered || !inv.PvConnected || !inv.AcOutputConnected || !inv.pvAvailable)return "Inverter atau sakelar terputus";
            if(network.DemandWatts<=0)return "Tanpa beban";
            if(solar.panel.PowerWatts<=.01f)return "Tanpa daya PV";
            return inv.OutputWatts>0?"Menyuplai beban":"Periksa tegangan DC";
        }

        float nextRead;
        float previousDc,previousAc,previousImport,previousDemand;
        bool previousMode,previousRun;

        void LateUpdate()
        {
            if(!board || !board.gameObject.activeSelf)return;
            var inv=solar.inverter;
            bool g=connectedMode;
            bool run=g?grid.Running:solar.Running;
            var p=g?grid.array:solar.panel;
            if(!p || !inv)return;
            float dc=g?EnergyFlowAnimation.GridFlow(grid,0):run?inv.SolarInputWatts:0;
            float ac=g?EnergyFlowAnimation.GridFlow(grid,1):run?inv.OutputWatts:0;
            float local=g?EnergyFlowAnimation.GridFlow(grid,2):ac;
            float export=EnergyFlowAnimation.GridFlow(grid,3);
            float import=EnergyFlowAnimation.GridFlow(grid,4);
            float loss=g?grid.ConversionLossWatts:run?inv.ConversionLossWatts:0;
            float unused=g?grid.UnusedPvWatts:run?inv.UnusedPvWatts:p.PowerWatts;
            float demand=g?grid.loadDemandWatts:network.DemandWatts;
            // Move the energy markers every frame. Only format the meter text at
            // 10 Hz unless the power path or load has changed.
            for(int i=0;i<3;i++)
            {
                float watts=i==0?dc:i==1?ac:local;
                if(markers[i].gameObject.activeSelf!=(watts>0))markers[i].gameObject.SetActive(watts>0);
                if(watts<=0)continue;
                markers[i].anchoredPosition=new Vector2(247+313*i+78*Mathf.Repeat(Time.time*1.1f,1),-161);
            }
            if(Time.unscaledTime<nextRead && previousMode==g && previousRun==run &&
               previousDc==dc && previousAc==ac && previousImport==import && previousDemand==demand)return;
            previousMode=g;previousRun=run;previousDc=dc;previousAc=ac;
            previousImport=import;previousDemand=demand;
            nextRead=Time.unscaledTime+.1f;
            float missing=g?grid.UnservedWatts:run?Mathf.Max(0,demand-ac):0;
            float eta=Mathf.Clamp(g?grid.efficiency:inv.solarConversionEfficiency,.5f,1);
            string ratio=dc>0?(100*ac/dc).ToString("F1")+"%":"—";
            float amps=g?grid.DcCurrent:run?inv.SolarInputCurrent:0;
            float volts=ac>0?(g?grid.gridVoltage:inv.OutputVoltage):0;
            float hz=ac>0?(g?grid.gridFrequency:inv.frequencyHz):0;
            status.text=$"{p.seriesPanels}S{p.parallelStrings}P   |   {p.Irradiance:F0} W/m²   {p.CellTemperature:F1} °C   |   {(g?grid.State:OffState())}";
            supply.text=$"PV tersedia {p.PowerWatts:F1} W  •  {p.Voltage:F1} V MPP    |    <color=#FFCB58>DC masuk {dc:F1} W</color>  •  {amps:F2} A    |    <color=#46E0D4>AC {volts:F0} V</color> {(g?"L-L":"")}  {hz:F1} Hz";
            balance.text=$"<color=#46E0D4>AC {ac:F1} W</color>     +     <color=#FF8E7E>Rugi {loss:F1} W</color>     +     <color=#A6C6F2>Tak diserap {unused:F1} W</color>     =     PV {p.PowerWatts:F1} W";
            parameter.text=$"Efisiensi model {100*eta:F1}%   |   Hasil {ratio}   |   Kebutuhan {demand:F0} W   |   Tersalur {local+import:F1} W   |   Kurang {(run?missing.ToString("F1")+" W":"—")}";
            float x=30;
            for(int i=0;i<3;i++)
            {
                float part=i==0?ac:i==1?loss:unused;
                float w=p.PowerWatts>0?1140*part/p.PowerWatts:0;
                bars[i].sizeDelta=new Vector2(w,13);
                bars[i].anchoredPosition=new Vector2(x+w/2,-357);
                x+=w;
            }
            dcSwitch.text="DC "+((g?grid.dcClosed:network.isolatorClosed)?"Aktif":"Mati");
            acSwitch.text=!run&&!g?"AC saat aktif":"AC  "+((g?grid.acClosed:inv.AcOutputConnected)?"tertutup":"terbuka");
            if(g)
            {
                gridSwitch.text=grid.gridAvailable?"PLN tersambung":"PLN terputus";
                string direction=export>0?"BUS  →  PLN":import>0?"PLN  →  BUS":"Tanpa pertukaran";
                exchange.text=$"{direction}\nPV ke beban {local:F1} W\nEkspor {export:F1} W   |   Impor {import:F1} W\nAC + impor = beban tersalur + ekspor";
                energy.text=$"Produksi {grid.ProductionKwh:F6} kWh\nEkspor {grid.ExportKwh:F6}  /  Impor {grid.ImportKwh:F6} kWh";
                branch[0].text="Kurangi 500 W";
                branch[1].text=$"Beban gedung {demand:F0} W\nPenjelasan";
                branch[2].text="Tambah 500 W";
            }
            else
            {
                gridSwitch.text="Prinsip inverter";
                exchange.text=$"PV ke beban {local:F1} W\nTanpa impor atau ekspor\nBaterai hanya syarat pemasangan\n{(inv.BatteryInstallationReady?"Syarat terpenuhi":"Syarat belum terpenuhi")}";
                energy.text=$"Energi ke beban {solar.DeliveredEnergyKwh:F6} kWh";
                for(int i=0;i<3;i++)
                {
                    if(i>=network.branches.Length){branch[i].text="Tidak tersedia";continue;}
                    var b=network.branches[i];
                    string label=b.Tripped?"TRIP":b.closed?"Aktif":"Mati";
                    branch[i].text=$"{b.label}  {label}  /  {b.demandWatts:F0} W\n{b.Watts:F1} W   {b.Kwh:F6} kWh";
                }
            }
        }
    }
}
