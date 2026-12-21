using System;
using UnityEngine;
namespace ITPLN.SolarLearning {
/// <summary>Protection and load dispatch only; PV and inverter remain the sole power calculators.</summary>
public sealed class ElectricalNetworkSimulation : MonoBehaviour {
 [Serializable] public sealed class Branch {
  public string label;
  [Min(0)] public float demandWatts=200;
  [Min(.1f)] public float breakerAmps=4;
  public bool closed=true;
  public bool Tripped {get;internal set;}
  public float Watts {get;internal set;}
  public float Amps {get;internal set;}
  public double Kwh {get;internal set;}
  internal float tripTime;
 }
 public SolarSimulationSystem system;
 [Header("Assumed learning ratings, not installation certification")]
 [Min(1)] public float dcFuseAmps=25,dcBreakerAmps=20,acMainBreakerAmps=16;
 [Min(.01f)] public float breakerDelaySeconds=.25f;
 [Tooltip("Simplified excess I-squared-t threshold; not a manufacturer's fuse curve.")]
 [Min(1)] public float fuseExcessI2t=900;
 [Min(1)] public float dcTestAmps=35,acTestAmps=32;
 public Branch[] branches={new Branch{label="Lampu",demandWatts=100},new Branch{label="Kipas",demandWatts=200},new Branch{label="Beban praktik",demandWatts=300}};
 public bool isolatorClosed=true;
 public bool DcBreakerTripped {get;private set;}
 public bool FuseBlown {get;private set;}
 public bool AcMainTripped {get;private set;}
 public bool SpdHealthy {get;private set;}=true;
 public bool DcTestActive {get;private set;}
 public bool AcTestActive {get;private set;}
 public float DcSensorAmps {get;private set;}
 public float AcSensorAmps {get;private set;}
 public string LastAction {get;private set;}="Proteksi siap. Rating adalah asumsi model.";
 float dcTime,acTime,fuseHeating;
 public bool Engaged=>system&&system.inverter&&system.inverter.SolarLearningActive;
 public bool DcPathClosed=>isolatorClosed&&!DcBreakerTripped&&!FuseBlown;
 public bool AcPathClosed=>!AcMainTripped;
 public float DemandWatts {get {float w=0;foreach(var b in branches)if(b.closed&&!b.Tripped)w+=Mathf.Max(0,b.demandWatts);return w;}}
 public float DeliveredWatts {get {float w=0;foreach(var b in branches)w+=b.Watts;return w;}}
 public float DeliveredAmps {get {float a=0;foreach(var b in branches)a+=b.Amps;return a;}}
 public bool OvercurrentTestPending=>DcTestActive||AcTestActive;
 bool DcEnergized=>Engaged&&system.inverter.BatteryInstallationReady&&system.Running&&system.inverter.Powered&&system.inverter.PvConnected&&system.inverter.pvAvailable&&system.panel.PowerWatts>.01f&&DcPathClosed;
 void Log(string message){LastAction=message;Debug.Log("[ElectricalNetwork] "+message,this);}
 public void Prepare(float dt){
  if(!Engaged){DcSensorAmps=AcSensorAmps=0;return;}
  DcSensorAmps=DcEnergized?(DcTestActive?Mathf.Max(0,dcTestAmps):system.inverter.SolarInputCurrent):0;
  if(!DcEnergized){dcTime=0;return;}
  // Sensor-test injection is separate from actual V/I/W metering; it supplies no energy.
  fuseHeating=Mathf.Max(0,fuseHeating+(DcSensorAmps*DcSensorAmps-dcFuseAmps*dcFuseAmps)*Mathf.Max(0,dt));
  dcTime=DcSensorAmps>dcBreakerAmps?dcTime+Mathf.Max(0,dt):0;
  if(fuseHeating>=fuseExcessI2t){FuseBlown=true;Log("FUSE DC PUTUS — isolasi dan hilangkan gangguan sebelum penggantian.");}
  else if(dcTime>=breakerDelaySeconds){DcBreakerTripped=true;Log("DC BREAKER TRIP — arus lebih.");}
 }
 void Dispatch(){var inv=system.inverter;float demand=DemandWatts;foreach(var b in branches){b.Watts=Engaged&&b.closed&&!b.Tripped&&AcPathClosed&&demand>0?inv.OutputWatts*Mathf.Max(0,b.demandWatts)/demand:0;b.Amps=inv.OutputVoltage>0?b.Watts/(inv.OutputVoltage*Mathf.Clamp(inv.powerFactor,.1f,1)):0;}}
 public void Commit(float dt){if(!Engaged){foreach(var b in branches)b.Watts=b.Amps=0;return;}Dispatch();bool changed=false;var inv=system.inverter;bool energized=system.Running&&inv.OutputWatts>.01f;AcSensorAmps=energized?(AcTestActive?Mathf.Max(0,acTestAmps):DeliveredAmps):0;
  acTime=AcSensorAmps>acMainBreakerAmps?acTime+Mathf.Max(0,dt):0;
  if(!AcMainTripped&&acTime>=breakerDelaySeconds){AcMainTripped=true;changed=true;Log("AC MAIN TRIP — distribusi diputus.");}
  foreach(var b in branches){b.tripTime=b.Amps>b.breakerAmps?b.tripTime+Mathf.Max(0,dt):0;if(!b.Tripped&&b.tripTime>=breakerDelaySeconds){b.Tripped=true;changed=true;Log("MCB cabang "+b.label+" TRIP.");}}
  if(changed){inv.RefreshSolarMeasurements();Dispatch();}
  if(system.Running)foreach(var b in branches)b.Kwh+=b.Watts*(double)Mathf.Max(0,dt)/3600000d;
 }
 public void ToggleIsolator(){isolatorClosed=!isolatorClosed;Log("DC isolator "+(isolatorClosed?"TERHUBUNG":"TERBUKA"));system.Evaluate(0);}
 public void InjectDcFault(){DcTestActive=true;Log("UJI sensor DC "+dcTestAmps+" A aktif; bukan arus produksi PV.");}
 public void InjectAcFault(){AcTestActive=true;Log("UJI sensor AC "+acTestAmps+" A aktif; bukan arus beban aktual.");}
 public void InjectSurge(){if(!DcEnergized){Log("Uji surja membutuhkan PV aktif dan isolator tertutup.");return;}SpdHealthy=false;Log("SPD menangani impuls uji; status servis. SPD shunt tidak memutus jalur seri.");}
 public void ClearFaults(){DcTestActive=AcTestActive=false;dcTime=acTime=0;Log("Sinyal gangguan dihapus. Trip tetap terkunci sampai reset.");}
 public void ResetBreakers(){if(OvercurrentTestPending){Log("Reset ditolak: hilangkan sinyal gangguan dahulu.");return;}DcBreakerTripped=AcMainTripped=false;dcTime=acTime=0;foreach(var b in branches){b.Tripped=false;b.tripTime=0;}Log("Breaker di-reset. Fuse putus tetap memerlukan penggantian.");system.Evaluate(0);}
 public void ServiceFuseAndSpd(){if(isolatorClosed||OvercurrentTestPending){Log("Servis ditolak: buka isolator dan hapus gangguan dahulu.");return;}FuseBlown=false;SpdHealthy=true;fuseHeating=0;Log("Fuse dan SPD diservis dalam kondisi isolasi.");system.Evaluate(0);}
 public void ToggleBranch(int index){if(index<0||index>=branches.Length)return;branches[index].closed=!branches[index].closed;Log(branches[index].label+" "+(branches[index].closed?"ON":"OFF"));system.Evaluate(0);}
 public void ResetSession(){
  DcTestActive=AcTestActive=DcBreakerTripped=AcMainTripped=FuseBlown=false;
  SpdHealthy=isolatorClosed=true;
  dcTime=acTime=fuseHeating=DcSensorAmps=AcSensorAmps=0;
  foreach(var b in branches){b.closed=true;b.Tripped=false;b.tripTime=b.Watts=b.Amps=0;}
  ResetEnergy();LastAction="Simulasi direset. Proteksi siap.";
 }
 public void ResetEnergy(){foreach(var b in branches)b.Kwh=0;}
}
}

