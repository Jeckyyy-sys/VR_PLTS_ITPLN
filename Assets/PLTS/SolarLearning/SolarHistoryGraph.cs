using UnityEngine;
using UnityEngine.UI;
namespace ITPLN.SolarLearning {
[RequireComponent(typeof(CanvasRenderer))]
public sealed class SolarHistoryGraph : MaskableGraphic {
 [Min(1)] public float maximum=1000;
 public float minimum;
 public Color gridColor=new Color(.22f,.31f,.40f,1);
 public int Count {get;private set;}
 readonly float[] values=new float[150];int cursor;
 public void Push(float value){values[cursor]=value;cursor=(cursor+1)%values.Length;Count=Mathf.Min(Count+1,values.Length);SetVerticesDirty();}
 public void ClearHistory(){Count=cursor=0;SetVerticesDirty();}
 void Line(VertexHelper vh,Vector2 a,Vector2 b,float width,Color c){var d=b-a;if(d.sqrMagnitude<.001f)return;var n=new Vector2(-d.y,d.x).normalized*width/2;int i=vh.currentVertCount;vh.AddVert(a-n,c,Vector2.zero);vh.AddVert(a+n,c,Vector2.zero);vh.AddVert(b+n,c,Vector2.zero);vh.AddVert(b-n,c,Vector2.zero);vh.AddTriangle(i,i+1,i+2);vh.AddTriangle(i,i+2,i+3);}
 protected override void OnPopulateMesh(VertexHelper vh){vh.Clear();Rect r=rectTransform.rect;for(int i=0;i<5;i++){float y=r.yMin+r.height*i/4;Line(vh,new Vector2(r.xMin,y),new Vector2(r.xMax,y),1,gridColor);}for(int i=0;i<6;i++){float x=r.xMin+r.width*i/5;Line(vh,new Vector2(x,r.yMin),new Vector2(x,r.yMax),1,gridColor);}for(int i=1;i<Count;i++){int start=Count==values.Length?cursor:0;float a=values[(start+i-1)%values.Length],b=values[(start+i)%values.Length];Line(vh,new Vector2(r.xMin+(i-1)*r.width/(values.Length-1),r.yMin+Mathf.InverseLerp(minimum,maximum,a)*r.height),new Vector2(r.xMin+i*r.width/(values.Length-1),r.yMin+Mathf.InverseLerp(minimum,maximum,b)*r.height),2.8f,color);}}
}
}
