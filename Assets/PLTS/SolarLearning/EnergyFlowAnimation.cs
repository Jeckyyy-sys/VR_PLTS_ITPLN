using UnityEngine;
namespace ITPLN.SolarLearning {
public sealed class EnergyFlowAnimation : MonoBehaviour {
 public SolarSimulationSystem system; public OnGridSimulation onGrid; public int onGridChannel;
 public Transform[] path;
 public Transform[] particles;
 public bool alternatingCurrent; public int branchIndex=-1;
 public LineRenderer route;
 public float metresPerSecond=1.5f;
 float previousStrength=-1;
 bool wasActive;
 float progress;float[] lengths;float total;
 void TintFlow(){
  var tint=(onGrid?onGridChannel==0:!alternatingCurrent&&branchIndex<0)?VrPresentation.Dc:VrPresentation.Ac;
  var props=new MaterialPropertyBlock();
  void Tint(Renderer r){
   if(!r)return;
   r.GetPropertyBlock(props);
   props.SetColor("_BaseColor",tint);
   props.SetColor("_Color",tint);
   r.SetPropertyBlock(props);
  }
  if(route){route.startColor=route.endColor=Color.white;Tint(route);}
  foreach(var marker in particles)if(marker)Tint(marker.GetComponent<Renderer>());
 }
 void Start(){if(path==null||path.Length<2||System.Array.Exists(path,t=>!t)||particles==null){if(route)route.enabled=false;enabled=false;return;}TintFlow();lengths=new float[Mathf.Max(0,path.Length-1)];for(int i=0;i<lengths.Length;i++){lengths[i]=Vector3.Distance(path[i].position,path[i+1].position);total+=lengths[i];}if(route){route.positionCount=path.Length;for(int i=0;i<path.Length;i++)route.SetPosition(i,path[i].position);}}
 // Same direction convention on physical routes and the dashboard.
 public static float GridFlow(OnGridSimulation grid,int channel){
  if(!grid || !grid.Running)return 0;
  return channel switch {
   0=>grid.DcPower,1=>grid.AcPower,2=>grid.LocalSolarWatts,
   3=>grid.ExportWatts,4=>grid.ImportWatts,_=>0
  };
 }
 void LateUpdate(){
  if(!system||!system.panel||!system.inverter||(onGrid&&!onGrid.array)||total<=0){
   if(route)route.enabled=false;
   previousStrength=-1;
   if(particles!=null)foreach(var marker in particles)if(marker)marker.gameObject.SetActive(false);
   return;
  }
  float watts=alternatingCurrent?system.inverter.OutputWatts:system.inverter.SolarInputWatts;
  if(branchIndex>=0){
   var branches=system.network?system.network.branches:null;
   watts=branches!=null&&branchIndex<branches.Length?branches[branchIndex]?.Watts??0:0;
  }
  if(onGrid)watts=GridFlow(onGrid,onGridChannel);
  float strength=Mathf.Clamp01(watts/Mathf.Max(1,onGrid?onGrid.array.NominalWatts:system.panel.NominalWatts));
  bool active=(onGrid?onGrid.Running:system.Running)&&watts>0;
  if(!active && !wasActive && previousStrength>=0)return;
  bool changed=wasActive!=active||previousStrength!=strength;
  wasActive=active;
  previousStrength=strength;
  if(changed&&route){route.enabled=active;route.widthMultiplier=.008f+.016f*strength;}
  int visible=active?Mathf.CeilToInt(particles.Length*strength):0;
  if(active)progress=Mathf.Repeat(progress+Time.deltaTime*metresPerSecond*Mathf.Lerp(.15f,1,strength),total);
  for(int i=0;i<particles.Length;i++){
   var p=particles[i];if(!p)continue;
   if(changed){
    if(p.gameObject.activeSelf!=(i<visible))p.gameObject.SetActive(i<visible);
    if(i<visible)p.localScale=Vector3.one*Mathf.Lerp(.022f,.055f,strength);
   }
   if(i>=visible)continue;
   float d=Mathf.Repeat(progress+i*total/particles.Length,total);
   int seg=0;
   while(seg<lengths.Length-1&&d>lengths[seg])d-=lengths[seg++];
   p.position=Vector3.Lerp(path[seg].position,path[seg+1].position,d/Mathf.Max(.001f,lengths[seg]));
  }
 }
}
}

