using UnityEngine;
namespace ITPLN.SolarLearning {
/// <summary>Quasi-static MPP model. Irradiance is on the panel plane, not a light's Unity intensity.</summary>
public sealed class SolarPanelSimulation : MonoBehaviour {
 [Header("Panel label: Jinko JKM545M-72HL4-V")]
 [Min(1)] public float ratedPanelWatts=545f;
 [Min(1)] public float referenceMppVoltage=40.8f;
 [Min(1)] public int seriesPanels=1, parallelStrings=1;
 [Header("Editable simulation assumptions (not verified datasheet values)")]
 [Tooltip("Fraction per degree C: -0.004 = -0.4%/C.")]
 [Range(-.01f,0)] public float powerTemperatureCoefficient=-.004f;
 [Range(0,1)] public float dcDerating=1;
 public bool temperatureCoefficientIsAssumed=true;
 public float Irradiance {get;private set;}
 public float CellTemperature {get;private set;}
 public float PowerWatts {get;private set;}
 public float Voltage {get;private set;}
 public float Current {get;private set;}
 public float NominalWatts=>Mathf.Max(1,ratedPanelWatts)*Mathf.Max(1,seriesPanels)*Mathf.Max(1,parallelStrings);
 public static float PowerAt(float stc,float g,float cell,float gamma,float derating=1){
  if(float.IsNaN(g)||float.IsNaN(cell)||float.IsInfinity(g)||float.IsInfinity(cell))return 0;
  return Mathf.Max(0,stc)*Mathf.Clamp(g,0,1400)/1000f*Mathf.Max(0,1+Mathf.Clamp(gamma,-.01f,0)*(Mathf.Clamp(cell,-20,100)-25))*Mathf.Clamp01(derating);
 }
 public void Evaluate(float irradiance,float temperature){Irradiance=Mathf.Clamp(irradiance,0,1400);CellTemperature=Mathf.Clamp(temperature,-20,100);PowerWatts=PowerAt(NominalWatts,Irradiance,CellTemperature,powerTemperatureCoefficient,dcDerating);
  // Vmp is held at its label value: no unsupported diode/voltage-temperature curve is invented.
  Voltage=PowerWatts>.001f?Mathf.Max(1,referenceMppVoltage)*Mathf.Max(1,seriesPanels):0;Current=Voltage>0?PowerWatts/Voltage:0;
 }
}
}
