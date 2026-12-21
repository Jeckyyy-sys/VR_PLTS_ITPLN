using UnityEngine;
using UnityEngine.UI;
namespace ITPLN.SolarLearning {
/// <summary>Slow educational waveform; not an electrical transient solver or actual PWM time scale.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class InverterWaveformGraphic : MaskableGraphic {
 public SolarSimulationSystem system;
 bool wasLive;
 float nextSample;
 bool Live=>system && system.inverter && (grid ? grid.Running && grid.AcPower>0 :
    system.Running && system.inverter.SolarLearningActive && system.inverter.OutputWatts>0);
 void LateUpdate(){
  bool active=Live;
  if(active==wasLive&&(!active||Time.time<nextSample))return;
  wasLive=active;
  nextSample=Time.time+1f/36;
  SetVerticesDirty();
 }
 void Segment(VertexHelper vh,Vector2 a,Vector2 b,Color c){var v=(b-a).normalized;var n=new Vector2(-v.y,v.x)*1.2f;int k=vh.currentVertCount;vh.AddVert(a-n,c,Vector2.zero);vh.AddVert(a+n,c,Vector2.zero);vh.AddVert(b+n,c,Vector2.zero);vh.AddVert(b-n,c,Vector2.zero);vh.AddTriangle(k,k+1,k+2);vh.AddTriangle(k,k+2,k+3);}
 public OnGridSimulation grid;
 public bool showDc;
 protected override void OnPopulateMesh(VertexHelper vh){
  vh.Clear();
  if(!system||!system.inverter)return;
  bool active=Live;
  var r=rectTransform.rect;
  float phase=Time.time*2;
  float scale=showDc?.66f:1f;
  if(showDc){
   float y=r.yMin+r.height*(active?.91f:.78f);
   Segment(vh,new Vector2(r.xMin,y),new Vector2(r.xMax,y),VrPresentation.Dc);
  }
  Vector2 lastA=default,lastB=default;
  for(int i=0;i<=240;i++){
   float t=i/240f;
   float sine=active?Mathf.Sin(t*Mathf.PI*4-phase):0;
   float carrier=2*Mathf.PingPong(t*32,1)-1;
   float pwm=active?(sine>carrier?1:-1):0;
   var a=new Vector2(r.xMin+t*r.width,r.yMin+r.height*scale*(.72f+pwm*.18f));
   var b=new Vector2(a.x,r.yMin+r.height*scale*(.22f+sine*.17f));
   if(i>0){
    Segment(vh,lastA,a,new Color(.86f,.76f,1));
    Segment(vh,lastB,b,VrPresentation.Ac);
   }
   lastA=a;lastB=b;
  }
 }
}
}
