using UnityEngine;
using UnityEngine.UI;
namespace ITPLN.SolarLearning {
/// <summary>Slow educational waveform; not an electrical transient solver or actual PWM time scale.</summary>
[RequireComponent(typeof(CanvasRenderer))]
public sealed class InverterWaveformGraphic : MaskableGraphic {
 public SolarSimulationSystem system;
 void Update(){SetVerticesDirty();}
 void Segment(VertexHelper vh,Vector2 a,Vector2 b,Color c){var v=(b-a).normalized;var n=new Vector2(-v.y,v.x)*1.2f;int k=vh.currentVertCount;vh.AddVert(a-n,c,Vector2.zero);vh.AddVert(a+n,c,Vector2.zero);vh.AddVert(b+n,c,Vector2.zero);vh.AddVert(b-n,c,Vector2.zero);vh.AddTriangle(k,k+1,k+2);vh.AddTriangle(k,k+2,k+3);}
 protected override void OnPopulateMesh(VertexHelper vh){vh.Clear();if(!system||!system.inverter)return;var r=rectTransform.rect;bool active=system.inverter.OutputWatts>.01f;float phase=system.ElapsedSeconds*.7f;Vector2 lastA=Vector2.zero,lastB=Vector2.zero;for(int i=0;i<=240;i++){float t=i/240f;float sine=active?Mathf.Sin(t*Mathf.PI*4-phase):0;float carrier=2*Mathf.PingPong(t*32,1)-1;float pwm=active?(sine>carrier?1:-1):0;var a=new Vector2(r.xMin+t*r.width,r.yMin+r.height*.72f+pwm*r.height*.18f);var b=new Vector2(r.xMin+t*r.width,r.yMin+r.height*.22f+sine*r.height*.17f);if(i>0){Segment(vh,lastA,a,new Color(1,.64f,.2f));Segment(vh,lastB,b,new Color(.2f,.85f,1));}lastA=a;lastB=b;}}
}
}
