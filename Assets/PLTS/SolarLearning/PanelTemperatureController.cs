using UnityEngine;
namespace ITPLN.SolarLearning {
public sealed class PanelTemperatureController : MonoBehaviour {
 [Header("Thermal assumptions; replace with measured/verified NOCT")]
 [Range(-20,50)] public float ambientCelsius=28;
 [Range(30,65)] public float noctCelsius=45;
 [Min(.1f)] public float thermalTimeConstantSeconds=12;
 [Range(-20,100)] public float manualCelsius=25;
 public float Temperature {get;private set;}=25;
 public static float Equilibrium(float ambient,float noct,float irradiance)=>Mathf.Clamp(ambient+(noct-20)*Mathf.Clamp(irradiance,0,1400)/800f,-20,100);
 public void Tick(float dt,bool automatic,float irradiance){if(!automatic){Temperature=Mathf.Clamp(manualCelsius,-20,100);return;}Temperature=Mathf.Lerp(Temperature,Equilibrium(ambientCelsius,noctCelsius,irradiance),1-Mathf.Exp(-Mathf.Max(0,dt)/Mathf.Max(.1f,thermalTimeConstantSeconds)));}
 public void ResetTemperature(){Temperature=25;manualCelsius=25;}
}
}
