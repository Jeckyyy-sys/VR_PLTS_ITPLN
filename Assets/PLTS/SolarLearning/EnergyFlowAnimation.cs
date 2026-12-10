using UnityEngine;
namespace ITPLN.SolarLearning {
public sealed class EnergyFlowAnimation : MonoBehaviour {
 public SolarSimulationSystem system; public OnGridSimulation onGrid; public int onGridChannel;
 public Transform[] path;
 public Transform[] particles;
 public bool alternatingCurrent; public int branchIndex=-1;
 public LineRenderer route;
 public float metresPerSecond=1.5f;
 float progress;float[] lengths;float total;
 void Start(){lengths=new float[Mathf.Max(0,path.Length-1)];for(int i=0;i<lengths.Length;i++){lengths[i]=Vector3.Distance(path[i].position,path[i+1].position);total+=lengths[i];}if(route){route.positionCount=path.Length;for(int i=0;i<path.Length;i++)route.SetPosition(i,path[i].position);}}
 void Update(){if(!system||path==null||path.Length<2||total<=0)return;float watts=alternatingCurrent?system.inverter.OutputWatts:system.inverter.SolarInputWatts;if(branchIndex>=0&&system.network&&branchIndex<system.network.branches.Length)watts=system.network.branches[branchIndex].Watts;if(onGrid)watts=onGridChannel==0?onGrid.DcPower:onGridChannel==1?onGrid.AcPower:onGridChannel==2?onGrid.LocalSolarWatts:onGridChannel==3?onGrid.ExportWatts:onGrid.ImportWatts;float strength=Mathf.Clamp01(watts/Mathf.Max(1,onGrid?onGrid.array.NominalWatts:system.panel.NominalWatts));bool active=(onGrid?onGrid.Running:system.Running)&&watts>.01f;progress+=Time.deltaTime*metresPerSecond*Mathf.Lerp(.15f,1,strength);if(route){route.enabled=active;route.widthMultiplier=.008f+.016f*strength;}for(int i=0;i<particles.Length;i++){var p=particles[i];if(!p)continue;p.gameObject.SetActive(active&&i<Mathf.CeilToInt(particles.Length*strength));if(!p.gameObject.activeSelf)continue;float d=Mathf.Repeat(progress+i*total/particles.Length,total);int seg=0;while(seg<lengths.Length-1&&d>lengths[seg])d-=lengths[seg++];p.position=Vector3.Lerp(path[seg].position,path[seg+1].position,d/Mathf.Max(.001f,lengths[seg]));p.localScale=Vector3.one*Mathf.Lerp(.022f,.055f,strength);}}
}
}

