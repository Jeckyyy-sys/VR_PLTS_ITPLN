using UnityEngine;
namespace ITPLN.SolarLearning {
public sealed class SolarIlluminationVisual : MonoBehaviour {
 public SolarSimulationSystem system;
 public Transform panelAnchor;
 public LineRenderer[] sunlightRays;
 public Renderer receivingIndicator;
 MaterialPropertyBlock properties;
 void Awake(){properties=new MaterialPropertyBlock();}
 void Update(){if(!system||!panelAnchor)return;float strength=Mathf.Clamp01(system.panel.Irradiance/1000);var toward=system.sunlight.sun?system.sunlight.sun.transform.forward:Vector3.down;foreach(var ray in sunlightRays){ray.enabled=strength>.01f;if(!ray.enabled)continue;float index=System.Array.IndexOf(sunlightRays,ray)-1;var end=panelAnchor.position+new Vector3(index*.25f,.05f,0);ray.SetPosition(0,end-toward*1.8f);ray.SetPosition(1,end);ray.widthMultiplier=.007f+.015f*strength;}if(receivingIndicator){receivingIndicator.enabled=strength>.01f;properties.SetColor("_BaseColor",Color.Lerp(new Color(.1f,.22f,.25f),new Color(.2f,.9f,1),strength));receivingIndicator.SetPropertyBlock(properties);}}
}
}
