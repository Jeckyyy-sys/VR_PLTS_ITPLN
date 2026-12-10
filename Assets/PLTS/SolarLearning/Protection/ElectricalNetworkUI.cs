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
 void Update(){Refresh();}
 public void Refresh(){if(!network)return;var s=network.system;var v=s.inverter;
  meters.text=$"DC INPUT   {v.SolarInputVoltage:F1} V   |   {v.SolarInputCurrent:F2} A   |   {v.SolarInputWatts:F1} W\nAC OUTPUT   {v.OutputVoltage:F1} V   |   {v.OutputCurrent:F2} A   |   {v.OutputWatts:F1} W\nFREKUENSI   {(v.OutputWatts>.01f?v.frequencyHz:0):F1} Hz      EFISIENSI   {v.SolarEfficiency*100:F1}%\nENERGI PRODUKSI TERKIRIM   {s.DeliveredEnergyKwh:F6} kWh";
  string[] states={network.FuseBlown?"PUTUS":"OK",network.DcBreakerTripped?"TRIP":"ON",network.isolatorClosed?"ON":"TERBUKA",network.SpdHealthy?"OK":"SERVIS",network.AcMainTripped?"TRIP":"ON"};
  protection.text=$"DC {(s.panel.parallelStrings>1?"COMBINER":"PROTECTION")} BOX  |  {s.panel.seriesPanels}S × {s.panel.parallelStrings}P\nFUSE {network.dcFuseAmps:F0} A: {states[0]}     DC MCB {network.dcBreakerAmps:F0} A: {states[1]}\nISOLATOR: {states[2]}     SPD: {states[3]}     AC MAIN: {states[4]}\nUJI SENSOR (bukan meter): DC {(network.DcTestActive?network.dcTestAmps:0):F0} A / AC {(network.AcTestActive?network.acTestAmps:0):F0} A";
  loads.text="CABANG BEBAN    /    W aktual • A • kWh\n";for(int i=0;i<network.branches.Length;i++){var b=network.branches[i];loads.text+=$"{i+1}. {b.label} [{(b.Tripped?"TRIP":b.closed?"ON":"OFF")}]  {b.Watts:F1} W • {b.Amps:F2} A • {b.Kwh:F6} kWh\n";}
  message.text=v.BatteryInstallationReady?network.LastAction:"BATERAI BELUM TERPASANG — pasang kedua baterai agar keluaran PLTS aktif.";
  for(int i=0;i<indicators.Length;i++){bool ok=i<5?states[i]=="OK"||states[i]=="ON":network.branches[i-5].Watts>.01f;var block=new MaterialPropertyBlock();block.SetColor("_BaseColor",ok?new Color(.1f,.85f,.4f):new Color(.9f,.12f,.06f));block.SetColor("_Color",ok?Color.green:Color.red);indicators[i].SetPropertyBlock(block);if(i<5&&i<equipmentLabels.Length)equipmentLabels[i].text=states[i];}
 }
}
}

