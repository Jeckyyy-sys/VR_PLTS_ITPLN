using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

namespace ITPLN.SolarLearning
{
    // Lives on the existing XR popup, so all controls share its event camera and raycasters.
    public sealed class PhotovoltaicLab : MonoBehaviour
    {
        EquipmentInfoPopup popup;
        SolarSimulationSystem system;
        RectTransform board, launch;
        TMP_Text explanation, numbers, toggle, state, mode;
        readonly Image[] tabs = new Image[5];
        Transform module, cell, gap;
        readonly Transform[] layers = new Transform[5];
        Transform photon, electron, hole, external, conventional;
        float phase, spread, nextRead;
        int step;
        bool exploded, closed = true, playing;
        static readonly Color Navy = Hex("0B1C32"), Blue = Hex("214364"), Teal = Hex("087469");
        static Color Hex(string s) => ColorUtility.TryParseHtmlString("#" + s, out var c) ? c : Color.white;

        public void Bind(EquipmentInfoPopup owner, SolarSimulationSystem source)
        {
            popup = owner;
            system = source;
            launch = Key((RectTransform)transform, "Jelajahi sel", 0,-210,270,56,Open).rectTransform;
            launch.gameObject.SetActive(false);
        }

        public void Offer(bool panel)
        {
            if (board) board.gameObject.SetActive(false);
            launch.gameObject.SetActive(panel);
        }

        RectTransform Rect(Transform parent, string id, float x,float y,float w,float h)
        {
            var r = (RectTransform)new GameObject(id,typeof(RectTransform)).transform;
            r.SetParent(parent,false);
            r.gameObject.layer = parent.gameObject.layer;
            r.sizeDelta = new Vector2(w,h);
            r.anchoredPosition = new Vector2(x,y);
            return r;
        }

        TMP_Text Label(Transform parent,string value,float x,float y,float w,float h,int size)
        {
            var t = Rect(parent,"Text",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
            t.font = popup.body.font;
            t.fontSize = size;
            t.enableAutoSizing=true;
            t.fontSizeMin=18;
            t.fontSizeMax=size;
            t.alignment = TextAlignmentOptions.Center;
            t.raycastTarget = false;
            t.text = value;
            return t;
        }

        Image Key(Transform parent,string id,float x,float y,float w,float h,UnityAction action)
        {
            var img = Rect(parent,id,x,y,w,h).gameObject.AddComponent<Image>();
            img.color = Blue;
            var b = img.gameObject.AddComponent<Button>();
            b.targetGraphic = img;
            var colors = b.colors;
            colors.highlightedColor = new Color(1.6f,1.6f,1.6f);
            colors.colorMultiplier = 1.2f;
            colors.pressedColor = Color.gray;
            b.colors = colors;
            b.onClick.AddListener(action);
            Label(img.transform,id,0,0,w-6,h,22);
            VrPresentation.Style(b);
            return img;
        }

        internal int Stage => step;
        internal bool Expanded => exploded && spread>=.99f;
        internal bool CircuitActive => closed && playing;
        internal bool Visible => board && board.gameObject.activeInHierarchy;
        internal void Open()
        {
            if (!board) Build();
            if(popup.canvas.worldCamera) VrPresentation.Place(transform,popup.canvas.worldCamera,false);
            launch.gameObject.SetActive(false);
            board.gameObject.SetActive(true);
            Select(0);
            playing = true;
            Read();
        }

        void Build()
        {
            board = Rect(transform,"PV | Laboratorium sel",0,0,1060,708);
            board.localScale = Vector3.one * .68f;
            board.localPosition = new Vector3(0,0,-8);
            board.gameObject.AddComponent<Image>().color = Navy;
            Label(board,"FOTOVOLTAIK    /    Dari cahaya ke listrik DC", -85,314,800,50,28);
            Key(board,"Tutup",440,314,138,52,popup.Hide);
            string[] names = {"1  Modul","2  Foton","3  Muatan","4  Arus","5  Daya DC"};
            for (int i=0;i<5;i++)
            {
                int index=i;
                tabs[i]=Key(board,names[i],(i-2)*205,250,195,56,()=>Select(index));
            }

            explanation = Label(board,"",245,111,505,200,21);
            toggle = Key(board,"Pisahkan lapisan",245,-24,354,54,Toggle).GetComponentInChildren<TMP_Text>();
            Label(board,"Model konseptual sel | Bukan skala atom atau solver fisika semikonduktor",0,-79,1040,38,19);
            numbers = Label(board,"",0,-137,1040,76,23);
            mode = Label(board,"", -417,-209,202,62,19);
            for(int i=0;i<3;i++)
            {
                int g=i*500;
                Key(board,g+" W/m²",-239+i*151,-209,142,56,()=>Experiment(g,null));
            }
            Key(board,"25 °C",197,-209,103,56,()=>Experiment(null,25));
            Key(board,"50 °C",308,-209,103,56,()=>Experiment(null,50));
            Key(board,"Otomatis",440,-209,143,56,()=>{system.SetAutomatic(); Read();});
            state=Label(board,"",-417,-296,210,60,19);
            Key(board,"Mulai",-211,-296,185,60,()=>playing=true);
            Key(board,"Berhenti",-12,-296,185,60,()=>playing=false);
            Key(board,"Ulangi",187,-296,185,60,()=>{Select(step); playing=true;});
            Key(board,"Reset",403,-296,210,60,ResetLab);
            BuildModels();
        }

        void Experiment(float? g,float? temp)
        {
            // Capture the other variable before leaving automatic mode.
            var p=system.panel;
            system.sunlight.manualIrradiance=g??p.Irradiance;
            system.temperature.manualCelsius=temp??p.CellTemperature;
            system.SetManual();
            Read();
        }

        void ResetLab()
        {
            playing=false;
            exploded=false;
            spread=0;
            closed=true;
            Experiment(1000,25);
            Select(0);
        }

        void Select(int index)
        {
            step=index;
            phase=0;
            for(int i=0;i<tabs.Length;i++) tabs[i].color=i==step?Teal:Blue;
            module.gameObject.SetActive(step==0);
            cell.gameObject.SetActive(step!=0);
            Describe();
        }

        void Toggle()
        {
            if(step==0) exploded=!exploded;
            else closed=!closed;
            Describe();
        }

        void Describe()
        {
            toggle.text=step==0 ? (exploded?"Satukan lapisan":"Pisahkan lapisan") :
                (closed?"Buka rangkaian":"Tutup rangkaian");
            explanation.text=step switch
            {
                0=>"Dari atas ke bawah\nKaca pelindung  /  EVA perekat\nSel silikon biru  /  EVA perekat\nLembar pelindung belakang\n\nPilih Foton untuk memperbesar satu sel.",
                1=>"Foton kuning membawa energi cahaya. Bila energinya cukup dan diserap silikon, elektron dapat berpindah ke pita konduksi.\n\nCoba 0 lalu 1000 W/m².",
                2=>"Di dekat sambungan p-n, medan internal memisahkan pasangan muatan. Elektron (biru) menuju sisi n atas. Hole (merah) menuju sisi p bawah. Garis putih menandai sambungan.",
                3=>"Kontak atas n (-), bawah p (+). Di jalur luar, elektron biru bergerak dari - ke +. Arus konvensional hijau berlawanan arah. Buka sakelar untuk menghentikan arus luar.",
                _=>"Sel membentuk modul. Tujuh modul seri menaikkan tegangan, arus tetap sama. P = V × I. Bandingkan 500 dan 1000 W/m², lalu 25 dan 50 °C. Vmp tetap adalah asumsi model."
            };
        }

        void Read()
        {
            var p=system.panel;
            var a=system.onGrid ? system.onGrid.array : null;
            string Line(SolarPanelSimulation m) =>
                $"{m.seriesPanels}S{m.parallelStrings}P    {m.Voltage:F1} V    {m.Current:F2} A    {m.PowerWatts:F1} W";
            numbers.text=$"<color=#FFCB58>Potensi MPP DC</color>   |   {p.Irradiance:F0} W/m²   |   Suhu sel {p.CellTemperature:F1} °C\n"+Line(p);
            if(a && Mathf.Approximately(a.Irradiance,p.Irradiance) && Mathf.Approximately(a.CellTemperature,p.CellTemperature))
                numbers.text+="      /      "+Line(a);
            mode.text=system.automatic?"Otomatis\nJam simulasi "+system.sunlight.hour.ToString("F1"):"Manual\nG dan suhu sel";
            state.text=(playing?"Berjalan":"Dijeda")+"\n"+(p.Irradiance<=0?"Gelap":closed?"Tersambung":"Terputus");
        }

        Transform Group(string id)
        {
            var root=new GameObject(id).transform;
            root.SetParent(board,false);
            root.localPosition=new Vector3(-265,79,-125);
            return root;
        }

        Transform Part(Transform parent,string id,Vector3 pos,Vector3 size,string color,bool ball=false)
        {
            var go=GameObject.CreatePrimitive(ball?PrimitiveType.Sphere:PrimitiveType.Cube);
            go.name=id;
            go.layer=board.gameObject.layer;
            go.GetComponent<Collider>().enabled=false;
            var r=go.GetComponent<MeshRenderer>();
            r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            r.receiveShadows=false;
            var props=new MaterialPropertyBlock();
            props.SetColor("_BaseColor",Hex(color));
            props.SetColor("_Color",Hex(color));
            r.SetPropertyBlock(props);
            var t=go.transform;
            t.SetParent(parent,false);
            t.localPosition=pos;
            t.localScale=size;
            return t;
        }

        void BuildModels()
        {
            module=Group("Modul 3D");
            module.localRotation=Quaternion.Euler(19,-16,0);
            string[] ids={"Kaca","EVA depan","Sel silikon","EVA belakang","Backsheet"};
            string[] shades={"96E4FC","F2CE89","1659B8","F2CE89","C8D2DE"};
            for(int i=0;i<5;i++)
                layers[i]=Part(module,ids[i],Vector3.zero,new Vector3(320,8,130),shades[i]);
            for(int i=-2;i<=2;i++)
                Part(layers[2],"Busbar",new Vector3(i*.17f,.54f,0),new Vector3(.009f,.1f,.95f),"E9F6FA");

            cell=Group("Sel PV 3D");
            cell.localRotation=Quaternion.Euler(7,-6,0);
            void Bar(string id,float x,float y,float w,float h,string color,float depth=8)
                =>Part(cell,id,new Vector3(x,y,0),new Vector3(w,h,depth),color);
            Bar("n",-55,21,252,40,"2853AE",82);
            Bar("p",-55,-21,252,40,"A53F53",82);
            Bar("Sambungan",-55,0,252,3,"FFFFFF",84);
            for(int sign=-1;sign<=1;sign+=2)
            {
                Bar(sign>0?"Kontak n (-)":"Kontak p (+)",-55,sign*46,254,8,"DFEAF2",84);
                Bar("Penghantar",125,sign*46,110,6,"F6BD60");
                Bar("Terminal",180,sign*33,6,30,"F6BD60");
            }
            gap=Part(cell,"Sakelar",new Vector3(180,0,0),new Vector3(7,38,8),"F6BD60");
            Transform Dot(string id,string color)=>Part(cell,id,Vector3.zero,Vector3.one*17,color,true);
            photon=Dot("Foton","FFDA22");
            electron=Dot("Elektron","46DEFF");
            hole=Dot("Hole","FF8070");
            external=Dot("Elektron luar","46DEFF");
            conventional=Dot("Arus konvensional","44FF99");
        }

        // Top contact to bottom contact, with a small offset between the two markers.
        static Vector3 Wire(float t)
        {
            float d=t*312;
            if(d<110) return new Vector3(70+d,46,-12);
            if(d<202) return new Vector3(180,156-d,-12);
            return new Vector3(382-d,-46,-12);
        }

        void LateUpdate()
        {
            if(!board || !board.gameObject.activeSelf || !system || !system.panel) return;
            if(Time.unscaledTime>=nextRead){Read();nextRead=Time.unscaledTime+.1f;}
            if(step==0)
            {
                spread=Mathf.MoveTowards(spread,exploded?1:0,Time.deltaTime*2);
                for(int i=0;i<5;i++) layers[i].localPosition=Vector3.up*((2-i)*(9+34*spread));
                return;
            }
            var p=system.panel;
            bool light=p.Irradiance>0;
            if(playing && light) phase=Mathf.Repeat(phase+Time.deltaTime*Mathf.Clamp(p.Irradiance/3000,.1f,.5f),1);
            float arrival=step==1?1:.36f;
            photon.gameObject.SetActive(light && phase<arrival);
            photon.localPosition=Vector3.Lerp(new Vector3(-115,107,-56),new Vector3(-55,0,-56),phase/arrival);
            bool pair=light && step>=2 && phase>=arrival;
            electron.gameObject.SetActive(pair);
            hole.gameObject.SetActive(pair);
            float split=Mathf.InverseLerp(arrival,.72f,phase);
            electron.localPosition=new Vector3(-55,10+35*split,-56);
            hole.localPosition=new Vector3(-55,-10-35*split,-56);
            gap.gameObject.SetActive(closed);
            bool current=step>=3 && closed && p.Current>0;
            external.gameObject.SetActive(current);
            conventional.gameObject.SetActive(current);
            external.localPosition=Wire(phase)+Vector3.right*10+Vector3.up*10;
            conventional.localPosition=Wire(1-phase)-Vector3.right*10-Vector3.up*10;
        }
    }
}
