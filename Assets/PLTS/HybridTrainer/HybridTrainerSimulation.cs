using UnityEngine;
using TMPro;

// Illustrative teaching model; these values are not ratings of the photographed hardware.
public sealed class HybridTrainerSimulation : MonoBehaviour
{
    public bool windOn, solarOn, inverterOn, lampSwitch;
    [Range(0,1)] public float wind = .6f, sunlight = .8f;
    [Range(0,100)] public float batteryPercent = 65;
    [Range(0,4)] public int dummyLevel;
    public TMP_Text display;
    public Transform[] needles;
    public Transform shaft, windHandle, solarHandle, loadHandle, lampHandle;
    public Renderer runIndicator, warningIndicator, lamp;
    public Light lampLight;
    public float WindWatts { get; private set; }
    public float SolarWatts { get; private set; }
    public float DummyWatts { get; private set; }
    public float BatteryWatts { get; private set; }
    public float OutputWatts { get; private set; }
    public float ConversionLossWatts => inverterOn ? OutputWatts/.9f - OutputWatts : 0;
    public float StandbyWatts => inverterOn ? 5 : 0;
    public bool LampLit => inverterOn && lampSwitch;
    public bool Warning => batteryPercent <= 15;
    public string Message { get; private set; } = "Pilih sumber, lalu START inverter.";
    MaterialPropertyBlock colors;
    float refresh;
    bool showControls;
    void Start() { Recalculate(); RefreshVisuals(1); }
    void Update()
    {
        Advance(Time.deltaTime);
        RefreshVisuals(1-Mathf.Exp(-8*Time.deltaTime));
        if(shaft && windOn) shaft.Rotate(Vector3.right, wind * 720 * Time.deltaTime, Space.Self);
    }
    public void Recalculate()
    {
        if(batteryPercent <= 10) inverterOn = false;
        WindWatts = windOn ? 180 * Mathf.Pow(wind,3) : 0;
        SolarWatts = solarOn ? 200 * sunlight : 0;
        OutputWatts = LampLit ? 40 : 0;
        float demand = OutputWatts + ConversionLossWatts + StandbyWatts;
        float supply = WindWatts + SolarWatts;
        // Test load uses generated energy only. Diversion absorbs surplus at full charge.
        DummyWatts = Mathf.Min(dummyLevel*40, supply);
        if(batteryPercent >= 100f) DummyWatts = Mathf.Max(DummyWatts, supply-demand);
        BatteryWatts = supply - DummyWatts - demand;
        if(batteryPercent <= 0) BatteryWatts = Mathf.Max(0, BatteryWatts);
    }
    // Carry fractional charge across frames, even when the change is below float resolution.
    double charge;
    float lastPercent = -1;
    public void Advance(float seconds)
    {
        // One-second integration keeps cutoff and full-charge diversion correct when time is advanced.
        if(lastPercent!=batteryPercent) charge=batteryPercent;
        float remaining = Mathf.Clamp(seconds,0,3600);
        while(remaining > 0) {
            float dt = Mathf.Min(remaining,1); Recalculate();
            charge = System.Math.Clamp(charge + BatteryWatts*(double)dt/3600d,inverterOn?10d:0d,100d);
            lastPercent=batteryPercent=(float)charge; // 100 Wh teaching battery
            remaining -= dt;
        }
        Recalculate();
    }
    public void Operate(int action)
    {
        switch(action) {
            case 0: windOn=!windOn; break;
            case 1: solarOn=!solarOn; break;
            case 2: inverterOn=batteryPercent>10; Message=inverterOn?"Inverter aktif.":"Baterai lemah: isi dahulu sebelum START."; break;
            case 3: inverterOn=false; Message="Inverter dihentikan."; break;
            case 4: lampSwitch=!lampSwitch; break;
            case 5: dummyLevel=(dummyLevel+1)%5; break;
            case 6: wind=wind>=.99f?0:Mathf.Min(1,wind+.2f); break;
            case 7: sunlight=sunlight>=.99f?0:Mathf.Min(1,sunlight+.2f); break;
            case 8: Advance(60); Message="Waktu simulasi dimajukan 1 menit."; break;
            case 9: ResetSimulation(); break;
        }
        Recalculate(); RefreshVisuals(1);
    }
    public void ResetSimulation() {
        windOn=solarOn=inverterOn=lampSwitch=false; dummyLevel=0;
        wind=.6f; sunlight=.8f; batteryPercent=65; lastPercent=-1;
        Message="Pilih sumber, lalu START inverter."; Recalculate();
    }
    void Tint(Renderer r, Color color, bool on) {
        if(!r) return;
        if(colors==null) colors=new MaterialPropertyBlock();
        colors.Clear(); colors.SetColor("_BaseColor",on?color:color*.22f);
        colors.SetColor("_Color",on?color:color*.22f);
        colors.SetColor("_EmissionColor",on?color*1.5f:Color.black); r.SetPropertyBlock(colors);
    }
    void RefreshVisuals(float blend)
    {
        float volts=22+4*batteryPercent/100;
        float[] values={WindWatts/180,WindWatts>0?volts/30:0,WindWatts/180,WindWatts>0?volts/30:0,
            DummyWatts/380,DummyWatts>0?volts/30:0,SolarWatts/200,SolarWatts>0?volts/30:0,SolarWatts/200,
            .5f+BatteryWatts/800,volts/30,OutputWatts/100,inverterOn?230f/300:0};
        for(int i=0;needles!=null && i<needles.Length && i<values.Length;i++)
            if(needles[i]) needles[i].localRotation=Quaternion.Slerp(needles[i].localRotation,Quaternion.Euler(0,0,Mathf.Lerp(-55,55,Mathf.Clamp01(values[i]))),blend);
        if(windHandle) windHandle.localRotation=Quaternion.Euler(0,0,windOn?45:-45);
        if(solarHandle) solarHandle.localRotation=Quaternion.Euler(solarOn?-15:15,0,0);
        if(loadHandle) loadHandle.localRotation=Quaternion.Euler(0,0,-60+30*dummyLevel);
        if(lampHandle) lampHandle.localRotation=Quaternion.Euler(lampSwitch?-15:15,0,0);
        Tint(runIndicator,Color.green,inverterOn); Tint(warningIndicator,Color.yellow,Warning);
        Tint(lamp,new Color(1,.85f,.45f),LampLit); if(lampLight) lampLight.enabled=LampLit;
        refresh-=Time.deltaTime;
        if(display && (refresh<=0 || blend>=1)) {
            refresh=.15f;
            string state=BatteryWatts>1?"MENGISI":BatteryWatts< -1?"DIGUNAKAN":"SIAGA";
            display.text=$"SIMULASI PEMBELAJARAN\nAngin {WindWatts:F0} W | Surya {SolarWatts:F0} W\nBaterai {batteryPercent:F0}% - {state}\nBeban uji {dummyLevel}/4: {DummyWatts:F0} W\nAC {(inverterOn?230:0)} V | Lampu {(LampLit?"ON":"OFF")}\n{(Warning?"BATERAI LEMAH - isi ulang":Message)}";
        }
    }
    void OnGUI() {
        if(UnityEngine.XR.XRSettings.isDeviceActive) return;
        Camera c=Camera.main;
        if(!c || Vector3.Distance(c.transform.position,transform.position+Vector3.up*1.5f)>3.5f) return;
        if(GUI.Button(new Rect(16,16,210,34),showControls?"Tutup kontrol trainer":"Kontrol trainer hibrida")) showControls=!showControls;
        if(!showControls) return;
        GUILayout.BeginArea(new Rect(16,54,300,480),GUI.skin.box);
        GUILayout.Label("SIMULASI PEMBELAJARAN\nNilai ilustratif, bukan spesifikasi alat.");
        string[] labels={"Angin "+(windOn?"ON":"OFF"),"Surya "+(solarOn?"ON":"OFF"),"START inverter","STOP inverter","Lampu "+(lampSwitch?"ON":"OFF"),"Beban dummy: "+dummyLevel+"/4","Intensitas angin: "+(wind*100).ToString("F0")+"%","Cahaya: "+(sunlight*100).ToString("F0")+"%","Majukan 1 menit","Reset simulasi"};
        for(int i=0;i<labels.Length;i++) if(GUILayout.Button(labels[i],GUILayout.Height(28))) Operate(i);
        GUILayout.Label($"Baterai {batteryPercent:F1}% | AC {(inverterOn?230:0)} V\nAngin {WindWatts:F0} W | Surya {SolarWatts:F0} W\n{Message}");
        GUILayout.EndArea();
    }
}
