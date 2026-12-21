using UnityEngine;
namespace ITPLN.SolarLearning {
/// <summary>Dedicated facade PV string and grid-following inverter; no battery energy source.</summary>
public sealed class OnGridSimulation:MonoBehaviour {
 public SolarSimulationSystem environment;
 public SolarPanelSimulation array;
 public Transform[] modules;
 public Transform indoorInverter;
 [Header("Illustrative settings, not verified Sunny Tripower nameplate")]
 public float ratedAcWatts=5000,efficiency=.96f,minimumDcVoltage=150,maximumDcVoltage=800;
 public float gridVoltage=400,gridFrequency=50,powerFactor=1,loadDemandWatts=1500;
 public float reconnectSeconds=5;
 public bool gridAvailable=true,dcClosed=true,acClosed=true;
 public bool Running{get;private set;}
 public bool Connected{get;private set;}
 public float DcPower{get;private set;}
 public float ConversionLossWatts=>Mathf.Max(0,DcPower-AcPower);
 public float UnusedPvWatts=>array?Mathf.Max(0,array.PowerWatts-DcPower):0;
 public float UnservedWatts=>Running?Mathf.Max(0,loadDemandWatts-LocalSolarWatts-ImportWatts):0;
 public float DcCurrent=>array&&array.Voltage>0?DcPower/array.Voltage:0;
 public float AcPower{get;private set;}
 public float AcCurrent=>Connected?AcPower/(Mathf.Sqrt(3)*gridVoltage*Mathf.Clamp(powerFactor,.1f,1)):0;
 public float LocalSolarWatts{get;private set;}
 public float ExportWatts{get;private set;}
 public float ImportWatts{get;private set;}
 public double ProductionKwh{get;private set;}
 public double ExportKwh{get;private set;}
 public double ImportKwh{get;private set;}
 public string State{get;private set;}="STOP";
 public float SyncTime{get;private set;}
 public bool GridHealthy=>gridAvailable&&gridVoltage>=360&&gridVoltage<=440&&gridFrequency>=49&&gridFrequency<=51;
 void Update(){Evaluate(Time.deltaTime);}
 public void Evaluate(float dt){if(!environment||!environment.panel||!array){
   Connected=Running=false;SyncTime=DcPower=AcPower=ImportWatts=ExportWatts=LocalSolarWatts=0;
   State="Referensi PV tidak tersedia";return;
  }
  dt=float.IsFinite(dt)?Mathf.Max(0,dt):0;array.Evaluate(environment.panel.Irradiance,environment.panel.CellTemperature);
  bool valid=Running&&dcClosed&&acClosed&&GridHealthy&&array.Voltage>=minimumDcVoltage&&array.Voltage<=maximumDcVoltage&&array.PowerWatts>.01f;
  if(!valid)SyncTime=0;else SyncTime+=dt;Connected=valid&&SyncTime>=Mathf.Max(0,reconnectSeconds);
  DcPower=Connected?Mathf.Min(array.PowerWatts,Mathf.Max(1,ratedAcWatts)/Mathf.Clamp(efficiency,.5f,1)):0;AcPower=DcPower*Mathf.Clamp(efficiency,.5f,1);
  // Demonstration building load is on the grid bus, independent of inverter AC isolator.
  float demand=Running&&GridHealthy?Mathf.Max(0,loadDemandWatts):0;LocalSolarWatts=Mathf.Min(AcPower,demand);ExportWatts=Mathf.Max(0,AcPower-demand);ImportWatts=Mathf.Max(0,demand-AcPower);
  // Only integrate the part of this step after synchronization; the grid supplies the load during the wait.
  float deliveringSeconds=Connected?Mathf.Min(dt,Mathf.Max(0,SyncTime-Mathf.Max(0,reconnectSeconds))):0;
  ProductionKwh+=(double)AcPower*deliveringSeconds/3600000d;ExportKwh+=(double)ExportWatts*deliveringSeconds/3600000d;ImportKwh+=((double)demand*dt-(double)LocalSolarWatts*deliveringSeconds)/3600000d;
  State=!Running?"STOP":!GridHealthy?"JARINGAN PADAM / TIDAK VALID — ANTI-ISLANDING":!dcClosed?"ISOLATOR DC TERBUKA":!acClosed?"BREAKER AC TERBUKA":array.PowerWatts<=.01f?"MALAM — BEBAN DARI JARINGAN":!valid?"TEGANGAN PV DI LUAR RENTANG":!Connected?$"SINKRONISASI {SyncTime:F1} / {reconnectSeconds:F0} s":"TERHUBUNG — PV MENYUPLAI BUS AC";
 }
 public void StartSystem(){if(environment&&environment.Running)environment.StopSimulation();Running=true;SyncTime=0;Evaluate(0);Debug.Log("[OnGrid] Start facade PV -> indoor Sunny Tripower -> grid bus (assumed ratings).",this);}
 public void StopSystem(){Running=false;Evaluate(0);Debug.Log("[OnGrid] Stop; injection disabled.",this);}
 public void ToggleGrid(){gridAvailable=!gridAvailable;Evaluate(0);Debug.Log("[OnGrid] Grid="+gridAvailable+"; "+State,this);}
 public void ToggleDc(){dcClosed=!dcClosed;Evaluate(0);}
 public void ToggleAc(){acClosed=!acClosed;Evaluate(0);}
 public void LoadUp(){loadDemandWatts=Mathf.Min(10000,loadDemandWatts+500);Evaluate(0);}
 public void LoadDown(){loadDemandWatts=Mathf.Max(0,loadDemandWatts-500);Evaluate(0);}
 float initialDemand;
 bool initialized;
 void Awake(){initialDemand=loadDemandWatts;initialized=true;}
 public void ResetSession(){
  if(initialized)loadDemandWatts=initialDemand;
  gridAvailable=dcClosed=acClosed=true;StopSystem();ResetMeter();
 }
 public void ResetMeter(){ProductionKwh=ExportKwh=ImportKwh=0;}
 void OnDisable(){StopSystem();}
}
}
