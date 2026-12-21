using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace ITPLN.SolarLearning {
public sealed class SolarMonitoringUI : MonoBehaviour {
 public SolarSimulationSystem system;
 public TMP_Text solarReadout,inverterReadout,status,manualLabels,assumptions,modeLabel;
 public Slider irradianceSlider,temperatureSlider;
 public Button startButton,stopButton,resetButton,automaticButton,manualButton,legacyButton;
 public TMP_Text powerScale,temperatureLabel;
 public SolarHistoryGraph irradianceGraph,temperatureGraph,powerGraph;
 public UnityEngine.UI.Image[] processStages;
 float nextSample,nextRefresh;
 void OnEnable(){if(!system||!startButton||!stopButton||!resetButton||!automaticButton||!manualButton||!irradianceSlider||!temperatureSlider||!irradianceGraph||!temperatureGraph||!powerGraph){Debug.LogError("SolarMonitoringUI: referensi kontrol belum lengkap",this);enabled=false;return;}bound=true;startButton.onClick.AddListener(system.StartSimulation);stopButton.onClick.AddListener(system.StopSimulation);resetButton.onClick.AddListener(system.ResetSimulation);automaticButton.onClick.AddListener(system.SetAutomatic);manualButton.onClick.AddListener(system.SetManual);irradianceSlider.onValueChanged.AddListener(system.SetIrradiance);temperatureSlider.onValueChanged.AddListener(system.SetTemperature);if(legacyButton)legacyButton.onClick.AddListener(system.ReturnToLegacy);}
 bool bound;
 void OnDisable(){if(!bound||!system)return;bound=false;startButton.onClick.RemoveListener(system.StartSimulation);stopButton.onClick.RemoveListener(system.StopSimulation);resetButton.onClick.RemoveListener(system.ResetSimulation);automaticButton.onClick.RemoveListener(system.SetAutomatic);manualButton.onClick.RemoveListener(system.SetManual);irradianceSlider.onValueChanged.RemoveListener(system.SetIrradiance);temperatureSlider.onValueChanged.RemoveListener(system.SetTemperature);if(legacyButton)legacyButton.onClick.RemoveListener(system.ReturnToLegacy);}
 void Update(){if(!system||!system.panel||!system.inverter)return;if(Time.unscaledTime>=nextRefresh){Refresh();nextRefresh=Time.unscaledTime+.1f;}if(system.Running&&system.ElapsedSeconds>=nextSample){irradianceGraph.Push(system.panel.Irradiance);temperatureGraph.Push(system.panel.CellTemperature);powerGraph.maximum=Mathf.Max(600,system.panel.NominalWatts*1.6f);powerGraph.Push(system.inverter.OutputWatts);nextSample=system.ElapsedSeconds+.4f;}}
 public void ClearHistory(){if(!irradianceGraph||!temperatureGraph||!powerGraph)return;irradianceGraph.ClearHistory();temperatureGraph.ClearHistory();powerGraph.ClearHistory();nextSample=0;Refresh();}
 public void Refresh(){if(!system||!system.panel||!system.temperature||!system.sunlight||!system.inverter||!solarReadout||!inverterReadout||!modeLabel||!assumptions||!status)return;var p=system.panel;var inv=system.inverter;bool active=system.Running&&inv.OutputWatts>.01f;
 if(powerScale)powerScale.text=$"0 — {powerGraph.maximum:F0}   |   0 → 60 s";
 solarReadout.text=$"{p.Irradiance:F0} <size=65%>W/m²</size>   |   {p.CellTemperature:F1} <size=65%>°C</size>\n{p.Voltage:F1} V DC     {p.Current:F2} A\n<size=125%>{p.PowerWatts:F1} W</size> <size=65%>PV tersedia</size>";
 inverterReadout.text=$"<color=#FFCB58>DC</color> {inv.SolarInputVoltage:F1} V  ·  {inv.SolarInputCurrent:F2} A  ·  {inv.SolarInputWatts:F1} W\n<color=#46E0D4>AC</color> {inv.OutputVoltage:F0} V   { (active?inv.frequencyHz:0):F0} Hz   η {inv.EfficiencyLabel}\n<size=125%>{inv.OutputWatts:F1} W</size>  <size=65%>{system.DeliveredEnergyKwh:F5} kWh</size>";
 string state=!inv.BatteryInstallationReady?"BATERAI BELUM TERPASANG":!system.Running?"STOP · belum menyalurkan energi":!inv.Powered?"INVERTER OFF":!inv.PvConnected?"PV TERPUTUS":!inv.AcOutputConnected?"AC OUT TERPUTUS":p.PowerWatts<.01f?"MALAM / TANPA CAHAYA":!inv.SolarVoltageValid?"TEGANGAN DC DI LUAR RENTANG":!active?"TIDAK MENYALURKAN DAYA":inv.OutputWatts>=inv.solarRatedAcWatts-.01f?"AKTIF · rating AC membatasi daya":"AKTIF · DC → AC";
 status.text=state;status.color=active?new Color(.3f,1,.68f):new Color(1,.76f,.3f);
 modeLabel.text=(system.automatic?$"OTOMATIS  {Mathf.FloorToInt(system.sunlight.hour):00}:{Mathf.FloorToInt(system.sunlight.hour%1*60):00}":"MANUAL · kondisi panel")+$"   |   {p.seriesPanels}S × {p.parallelStrings}P · {p.NominalWatts:F0} Wp";
 var gridUi=GetComponent<OnGridUI>();if(gridUi&&gridUi.page&&gridUi.page.activeSelf&&system.onGrid&&system.onGrid.array)modeLabel.text=$"ON-GRID · {system.onGrid.array.seriesPanels}S × {system.onGrid.array.parallelStrings}P · {system.onGrid.array.NominalWatts:F0} Wp | " +(system.automatic?"CAHAYA OTOMATIS":"CAHAYA MANUAL");
 if(gridUi&&gridUi.selectionPage&&gridUi.selectionPage.activeSelf)modeLabel.text="Pilih sistem untuk membuka kontrol dan meter";
 float displayedG=system.automatic?p.Irradiance:system.sunlight.manualIrradiance;
 float displayedT=system.automatic?p.CellTemperature:system.temperature.manualCelsius;
 manualLabels.text=$"Iradiansi{(system.automatic?" otomatis":"")}: {displayedG:F0} W/m²";
 if(temperatureLabel)temperatureLabel.text=$"Suhu sel{(system.automatic?" otomatis":"")}: {displayedT:F1} °C";
 irradianceSlider.SetValueWithoutNotify(displayedG);temperatureSlider.SetValueWithoutNotify(displayedT);irradianceSlider.interactable=temperatureSlider.interactable=!system.automatic;
 assumptions.text=$"MODEL BELAJAR  |  γ {p.powerTemperatureCoefficient*100:F2}%/°C (asumsi)  ·  NOCT {system.temperature.noctCelsius:F0}°C (asumsi)  ·  Tamb {system.temperature.ambientCelsius:F0}°C\nVmp tetap {p.referenceMppVoltage:F1} V/panel; η {inv.solarConversionEfficiency*100:F0}%, rating {inv.solarRatedAcWatts:F0} W / {inv.nominalVoltage:F0} V / {inv.frequencyHz:F0} Hz: asumsi. Baterai wajib terpasang; energi baterai belum dihitung.\nRugi {inv.ConversionLossWatts:F1} W · PV tak terpakai {inv.UnusedPvWatts:F1} W · Grafik AC ~60 s aktif · PWM ilustratif.";
 if(processStages!=null)for(int i=0;i<processStages.Length;i++)if(processStages[i])processStages[i].color=active?Color.Lerp(new Color(.05f,.27f,.34f),new Color(.10f,.65f,.65f),.4f+.6f*Mathf.Max(0,Mathf.Sin(system.ElapsedSeconds*3-i*.75f))):new Color(.12f,.17f,.23f);
 }
}
}



