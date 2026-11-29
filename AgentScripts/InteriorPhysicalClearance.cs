using System;using System.Linq;using System.IO;using System.Collections.Generic;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;
public static class InteriorPhysicalClearance {
 public static string Finish(){
 var s=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(s.name!="ITPLNCampusPLTS"||EditorApplication.isPlaying)throw new Exception("Wrong scene/mode");
 var pv=GameObject.Find("Overhead demonstration PV module").transform;Undo.RecordObject(pv,"Clear module rear from plaster");pv.localPosition+=Vector3.back*.10f;
 var b=GameObject.Find("Rear battery racks and test bench").transform;
 foreach(Transform t in b){var p=t.localPosition;var scale=t.localScale;
 if(t.name=="Test bench wooden top"){p.x=1.61f;scale.x=1.15f;}
 else if(t.name=="Bench lower shelf"){p.x=1.61f;scale.x=1.12f;}
 else if(t.name=="Test bench leg")p.x=p.x<1.5f?1.09f:2.13f;
 else if(p.x>.95f && (t.name.StartsWith("Yellow bench")||t.name.StartsWith("Bench unit")||t.name.StartsWith("Analog ")||t.name=="Scale graduation"||t.name=="Unit carry handle"||t.name=="Bench ventilation slot"))p.x+=p.x<1.535f?.09f:.06f;
 else continue;Undo.RecordObject(t,"Set separate bench footprint");t.localPosition=p;t.localScale=scale;
 }
 EditorSceneManager.SaveScene(s);return "Panel clear of wall; rear bench fitted between rack and inverter";
 }
 public static string Audit(){
 var root=GameObject.Find("PLTS Laboratory Interior").transform;
 string[] bodies={"Huawei rounded inverter","Accessories perforated plate","Isolator enclosure","Communications enclosure","ACDB distribution enclosure","White electrical storage cabinet","Fire extinguisher wall cabinet","PV aluminium backing","Wall split AC","Fuel Save Controller enclosure","Sunny Island Multicluster enclosure","Blue inverter housing","Sunny Island metal body","Deep cycle battery","Yellow bench unit","Red battery charger","Grey bin body","Trainer blue cabinet","Green motor housing","Black auxiliary equipment","Test bench wooden top","Battery rack upright","West wall","North wall","South wall","Office door frosted glass","Office door clear glass"};
 var rs=root.GetComponentsInChildren<MeshRenderer>().Where(r=>bodies.Contains(r.name)).ToArray();var temp=new GameObject("Temporary equipment OBB checks");temp.hideFlags=HideFlags.HideAndDontSave;
 var shapes=new List<(MeshRenderer renderer,BoxCollider box)>();var results=new List<string>();
 try{
 foreach(var r in rs){var mesh=r.GetComponent<MeshFilter>().sharedMesh;var go=new GameObject(r.name);go.hideFlags=HideFlags.HideAndDontSave;go.transform.SetParent(temp.transform);go.transform.SetPositionAndRotation(r.transform.position,r.transform.rotation);go.transform.localScale=r.transform.lossyScale;var c=go.AddComponent<BoxCollider>();c.center=mesh.bounds.center;c.size=mesh.bounds.size;shapes.Add((r,c));}
 for(int a=0;a<shapes.Count;a++)for(int b=a+1;b<shapes.Count;b++){
 var aa=shapes[a];var bb=shapes[b];if(!aa.renderer.bounds.Intersects(bb.renderer.bounds))continue;
 if(Physics.ComputePenetration(aa.box,aa.box.transform.position,aa.box.transform.rotation,bb.box,bb.box.transform.position,bb.box.transform.rotation,out var direction,out var distance)&&distance>.006f)results.Add(aa.renderer.name+" <> "+bb.renderer.name+" depth="+distance.ToString("F3"));
 }
 }finally{UnityEngine.Object.DestroyImmediate(temp);}
 string msg="Checked "+rs.Length+" primary equipment/structure bounds. Penetrations >6 mm="+results.Count+"\n"+string.Join("\n",results);File.WriteAllText("work/InteriorPhysicalClearance.txt",msg);return msg;
 }
}
