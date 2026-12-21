using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace ITPLN.SolarLearning {
public sealed class ElectricalNetworkUI : MonoBehaviour {
 public ElectricalNetworkSimulation network;
 public GameObject page;
 public Button navigation;
 public Button[] controls;
 public TMP_Text meters,protection,loads,message;
 public Renderer[] indicators;
 public TMP_Text[] equipmentLabels;
 void Start(){navigation.onClick.AddListener(()=>page.SetActive(!page.activeSelf));
  controls[0].onClick.AddListener(network.system.StartSimulation);controls[1].onClick.AddListener(network.system.StopSimulation);
  controls[2].onClick.AddListener(network.ToggleIsolator);controls[3].onClick.AddListener(network.InjectDcFault);
  controls[4].onClick.AddListener(network.InjectAcFault);controls[5].onClick.AddListener(network.InjectSurge);
  controls[6].onClick.AddListener(network.ClearFaults);controls[7].onClick.AddListener(network.ResetBreakers);controls[8].onClick.AddListener(network.ServiceFuseAndSpd);
  for(int i=0;i<3;i++){int index=i;controls[9+i].onClick.AddListener(()=>network.ToggleBranch(index));}
 }
 readonly string[] states=new string[5];
 MaterialPropertyBlock block;
 int lastMask=-1;
 float nextRead;
 bool wasVisible;
 void LateUpdate(){
  if(!network)return;
  bool visible=page&&page.activeInHierarchy;
  int mask=(network.FuseBlown?1:0)|(network.DcBreakerTripped?2:0)|(network.isolatorClosed?4:0)|
    (network.SpdHealthy?8:0)|(network.AcMainTripped?16:0);
  for(int i=0;i<network.branches.Length;i++)if(network.branches[i].Watts>.01f)mask|=32<<i;
  bool changed=mask!=lastMask;
  if(changed){
   lastMask=mask;
   UpdateIndicators();
  }
  if(visible&&(changed||!wasVisible||Time.unscaledTime>=nextRead)){
   RefreshText();
   nextRead=Time.unscaledTime+.1f;
  }
  wasVisible=visible;
 }
 public void Refresh(){if(!network)return;UpdateIndicators();RefreshText();}
 void UpdateIndicators(){
  states[0]=network.FuseBlown?"PUTUS":"OK";
  states[1]=network.DcBreakerTripped?"TRIP":"ON";
  states[2]=network.isolatorClosed?"ON":"TERBUKA";
  states[3]=network.SpdHealthy?"OK":"SERVIS";
  states[4]=network.AcMainTripped?"TRIP":"ON";
  block??=new MaterialPropertyBlock();
  for(int i=0;i<indicators.Length;i++){bool ok=i<5?states[i]=="OK"||states[i]=="ON":network.branches[i-5].Watts>.01f;block.SetColor("_BaseColor",ok?new Color(.1f,.85f,.4f):new Color(.9f,.12f,.06f));block.SetColor("_Color",ok?Color.green:Color.red);indicators[i].SetPropertyBlock(block);if(i<5&&i<equipmentLabels.Length)equipmentLabels[i].text=states[i];}
 }
 void RefreshText(){
  var s=network.system;var v=s.inverter;
  meters.text=$"DC INPUT   {v.SolarInputVoltage:F1} V   |   {v.SolarInputCurrent:F2} A   |   {v.SolarInputWatts:F1} W\nAC OUTPUT   {v.OutputVoltage:F1} V   |   {v.OutputCurrent:F2} A   |   {v.OutputWatts:F1} W\nFREKUENSI   {(v.OutputWatts>.01f?v.frequencyHz:0):F1} Hz      EFISIENSI   {v.EfficiencyLabel}\nENERGI PRODUKSI TERKIRIM   {s.DeliveredEnergyKwh:F6} kWh";
  protection.text=$"DC {(s.panel.parallelStrings>1?"COMBINER":"PROTECTION")} BOX  |  {s.panel.seriesPanels}S × {s.panel.parallelStrings}P\nFUSE {network.dcFuseAmps:F0} A: {states[0]}     DC MCB {network.dcBreakerAmps:F0} A: {states[1]}\nISOLATOR: {states[2]}     SPD: {states[3]}     AC MAIN: {states[4]}\nUJI SENSOR (bukan meter): DC {(network.DcTestActive?network.dcTestAmps:0):F0} A / AC {(network.AcTestActive?network.acTestAmps:0):F0} A";
  var list="CABANG BEBAN    /    W aktual • A • kWh\n";for(int i=0;i<network.branches.Length;i++){var b=network.branches[i];list+=$"{i+1}. {b.label} [{(b.Tripped?"TRIP":b.closed?"ON":"OFF")}]  {b.Watts:F1} W • {b.Amps:F2} A • {b.Kwh:F6} kWh\n";}
  loads.text=list;
  message.text=v.BatteryInstallationReady?network.LastAction:"BATERAI BELUM TERPASANG — pasang kedua baterai agar keluaran PLTS aktif.";
 }
}
}

