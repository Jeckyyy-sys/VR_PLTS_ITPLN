using UnityEngine;
namespace ITPLN.SolarLearning {
public sealed class SolarIrradianceController : MonoBehaviour {
 [Range(0,24)] public float hour=9;
 [Min(30)] public float secondsPerDay=180;
 [Range(0,1400)] public float peakIrradiance=1000;
 [Range(0,1)] public float atmosphericTransmission=1;
 [Range(0,1400)] public float manualIrradiance=1000;
 public Light sun;
 Quaternion originalRotation;float originalIntensity;bool captured;
 public float Irradiance {get;private set;}
 void Awake(){CaptureSun();}
 void CaptureSun(){if(sun&&!captured){originalRotation=sun.transform.rotation;originalIntensity=sun.intensity;captured=true;}}
 public void Tick(float dt,bool automatic,bool running){CaptureSun();if(automatic&&running)hour=Mathf.Repeat(hour+24*Mathf.Max(0,dt)/Mathf.Max(30,secondsPerDay),24);float altitude=hour>6&&hour<18?Mathf.Sin((hour-6)/12*Mathf.PI):0;Irradiance=automatic?Mathf.Clamp(peakIrradiance,0,1400)*Mathf.Clamp01(atmosphericTransmission)*altitude:Mathf.Clamp(manualIrradiance,0,1400);if(sun){sun.transform.rotation=Quaternion.Euler(automatic?Mathf.Lerp(-5,90,altitude):55,-35+(hour-12)*7,0);sun.intensity=originalIntensity*Mathf.Clamp01(Irradiance/1000);}}
 public void RestoreSun(){if(sun&&captured){sun.transform.rotation=originalRotation;sun.intensity=originalIntensity;}}
 void OnDisable(){RestoreSun();}
}
}
