using System;using System.Linq;using System.IO;using System.Collections.Generic;using UnityEngine;using UnityEditor;
public static class AuditInteriorClashes {
 static string Path(Transform t){return t.parent?Path(t.parent)+"/"+t.name:t.name;}
 public static string Inspect(){
 var root=GameObject.Find("PLTS Laboratory Interior").transform;var room=new Bounds(new Vector3(-3,2.3f,8.1f),new Vector3(9.8f,3.5f,9.8f));
 var outside=UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None).Where(r=>r.enabled&&!r.transform.IsChildOf(root)&&r.bounds.Intersects(room)).Select(r=>Path(r.transform)+" "+r.bounds.min+" -> "+r.bounds.max).ToArray();File.WriteAllLines("work/InteriorForeignGeometry.txt",outside);
 var names=new[]{"Huawei inverter wall assembly","Wall demonstration mounting and accessories","Left safety storage beside demonstration","Front left whiteboard and safety cabinet","Leaning demonstration PV samples","Wood desk","Blue training panel and motor","Trainer projecting lamp holders","Entrance bin","Entrance wall display","Right bank - fuel save and multicluster","Right bank - six Sunny Island inverters","Rear battery racks and test bench"};
 var groups=names.Select(n=>GameObject.Find(n)).Where(g=>g).ToArray();var reports=new List<string>();
 foreach(var g in groups){var rr=g.GetComponentsInChildren<Renderer>();if(rr.Length==0)continue;var b=rr[0].bounds;foreach(var r in rr.Skip(1))b.Encapsulate(r.bounds);reports.Add(g.name+"="+b.min+" -> "+b.max);}
 for(int a=0;a<groups.Length;a++)for(int b=a+1;b<groups.Length;b++){
 if(groups[a].name.Contains("mounting")||groups[b].name.Contains("mounting")||groups[a].name.Contains("lamp holders")||groups[b].name.Contains("lamp holders"))continue;
 var hits=new List<string>();foreach(var ra in groups[a].GetComponentsInChildren<MeshRenderer>())foreach(var rb in groups[b].GetComponentsInChildren<MeshRenderer>()){
 var lo=Vector3.Max(ra.bounds.min,rb.bounds.min);var hi=Vector3.Min(ra.bounds.max,rb.bounds.max);var d=hi-lo;if(d.x>.008f&&d.y>.008f&&d.z>.008f)hits.Add(ra.name+" / "+rb.name+" penetration="+d);
 }if(hits.Count>0)reports.Add("CROSS "+groups[a].name+" <> "+groups[b].name+" count="+hits.Count+"\n"+string.Join("\n",hits.Take(18)));
 }
 File.WriteAllLines("work/InteriorAssemblyClashes.txt",reports);return "Foreign renderers="+outside.Length+"\n"+string.Join("\n",reports.Where(r=>r.StartsWith("CROSS")));
 }
 public static string Capture(string stage){
 string dir="Screenshots/InteriorReview/"+stage;Directory.CreateDirectory(dir);var g=new GameObject("Temporary detail inspection");g.hideFlags=HideFlags.HideAndDontSave;var cam=g.AddComponent<Camera>();cam.fieldOfView=66;cam.nearClipPlane=.035f;cam.farClipPlane=80;var rt=new RenderTexture(1400,900,24);var old=RenderTexture.active;
 var pos=new[]{new Vector3(-1.8f,2.1f,6.8f),new Vector3(-1.5f,2.1f,10.1f),new Vector3(-4.8f,2.1f,5.4f),new Vector3(-6.6f,2.0f,10.8f),new Vector3(-2.1f,2.0f,9.4f),new Vector3(-3.9f,2.1f,5.8f)};
 var tar=new[]{new Vector3(1.3f,1.8f,6.8f),new Vector3(1.3f,1.9f,10.1f),new Vector3(-7.8f,1.9f,5.4f),new Vector3(-6.1f,1.7f,7.5f),new Vector3(-1.8f,1.6f,12.1f),new Vector3(-5.6f,1.8f,7.5f)};
 try{cam.targetTexture=rt;for(int i=0;i<pos.Length;i++){g.transform.position=pos[i];g.transform.LookAt(tar[i]);cam.Render();cam.Render();RenderTexture.active=rt;var tex=new Texture2D(1400,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1400,900),0,0);tex.Apply();File.WriteAllBytes(dir+"/Detail"+i+".png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}}
 finally{RenderTexture.active=old;cam.targetTexture=null;UnityEngine.Object.DestroyImmediate(g);UnityEngine.Object.DestroyImmediate(rt);}return dir;
 }
}
