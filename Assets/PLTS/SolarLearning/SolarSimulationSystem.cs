using UnityEngine;
namespace ITPLN.SolarLearning {
[DefaultExecutionOrder(-100)]
public sealed class SolarSimulationSystem : MonoBehaviour {
 public SolarPanelSimulation panel;
 public SolarIrradianceController sunlight;
 public PanelTemperatureController temperature;
 public global::InverterSimulation inverter;
 public SolarMonitoringUI monitoring;
 public OnGridSimulation onGrid; public ElectricalNetworkSimulation network; public bool automatic;
 public bool Running {get;private set;}
 public double DeliveredEnergyKwh {get;private set;}
 public float ElapsedSeconds {get;private set;}
 void Start(){Evaluate(0);}
 void Update(){Evaluate(Time.deltaTime);}
 public void Evaluate(float dt){dt=float.IsFinite(dt)?Mathf.Max(0,dt):0;if(!panel||!sunlight||!temperature||!inverter)return;sunlight.Tick(dt,automatic,Running||(onGrid&&onGrid.Running));temperature.Tick((Running||(onGrid&&onGrid.Running))?dt:0,automatic,sunlight.Irradiance);panel.Evaluate(sunlight.Irradiance,temperature.Temperature);if(network)network.Prepare(Running?dt:0);if(inverter.SolarLearningActive)inverter.RefreshSolarMeasurements();if(network)network.Commit(Running?dt:0);if(Running){ElapsedSeconds+=Mathf.Max(0,dt);DeliveredEnergyKwh+=inverter.OutputWatts*(double)Mathf.Max(0,dt)/3600000d;inverter.SetSessionEnergy(DeliveredEnergyKwh);}}
 public void StartSimulation(){if(!inverter||!panel||!sunlight||!temperature)return;if(onGrid&&onGrid.Running)onGrid.StopSystem();Running=true;Evaluate(0);inverter.BeginSolarLearning(panel);Evaluate(0);Debug.Log("[SolarLearning] Start: PV switch and AC OUT enabled; battery contribution excluded from this PV exercise.");}
 public void StopSimulation(){Running=false;if(inverter)inverter.StopSolarLearning();Evaluate(0);Debug.Log("[SolarLearning] Stop: AC delivery disabled.");}
 public void ResetSimulation(){StopSimulation();if(onGrid)onGrid.ResetSession();if(network)network.ResetSession();if(inverter)inverter.ResetSolarMeter();if(!sunlight||!temperature)return;automatic=false;sunlight.hour=9;sunlight.manualIrradiance=1000;temperature.ResetTemperature();DeliveredEnergyKwh=0;ElapsedSeconds=0;Evaluate(0);if(onGrid)onGrid.Evaluate(0);if(monitoring)monitoring.ClearHistory();Debug.Log("[SolarLearning] Reset to manual 1000 W/m2, 25 C; stopped.");}
 public void SetAutomatic(){automatic=true;Evaluate(0);}
 public void SetManual(){automatic=false;Evaluate(0);}
 public void ReturnToLegacy(){StopSimulation();if(inverter)inverter.ReturnToLegacyControl();Debug.Log("[SolarLearning] Original inverter switch/power state restored.");}
 public void SetIrradiance(float value){sunlight.manualIrradiance=value;Evaluate(0);}
 public void SetTemperature(float value){temperature.manualCelsius=value;Evaluate(0);}
 void OnDisable(){Running=false;if(inverter&&inverter.SolarLearningActive)inverter.StopSolarLearning();if(sunlight)sunlight.RestoreSun();}
}
}

