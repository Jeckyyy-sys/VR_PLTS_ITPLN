using System;
using System.Linq;
using System.IO;
using UnityEngine;
using UnityEditor;
public static class InteriorProportionReview {
 public static string Inspect(){
 var root=GameObject.Find("PLTS Laboratory Interior").transform;
 var ts=root.GetComponentsInChildren<Transform>().Where(t=>t==root||t.parent==root||t.childCount>15&&t.parent&&t.parent.parent==root).Where(t=>t.name!="Ceramic tile"&&t.name!="Curtain vertical fold"&&t.name!="Interior window"&&t.name!="Dark curtain heading");
 var lines=ts.Select(t=> {var rs=t.GetComponentsInChildren<Renderer>();var b=new Bounds(t.position,Vector3.zero);if(rs.Length>0){b=rs[0].bounds;foreach(var r in rs.Skip(1))b.Encapsulate(r.bounds);}return t.name+" pos="+t.position+" scale="+t.lossyScale+" bounds="+b.min+" to="+b.max;}).ToArray();
 Directory.CreateDirectory("work");File.WriteAllLines("work/InteriorCurrentBounds.txt",lines);return string.Join("\n",lines.Where(l=>l.Contains("bank")||l.Contains("desk")||l.Contains("wall")||l.Contains("floor")||l.Contains("Ceiling")));
 }
 public static string Capture(string stage){
 string dir="Screenshots/InteriorReview/"+stage;Directory.CreateDirectory(dir);
 var g=new GameObject("Temporary proportion review camera");g.hideFlags=HideFlags.HideAndDontSave;var c=g.AddComponent<Camera>();c.fieldOfView=58;c.nearClipPlane=.045f;c.farClipPlane=100;
 var rt=new RenderTexture(1600,900,24);var prev=RenderTexture.active;
 try{c.targetTexture=rt;var pos=new[]{new Vector3(-2.4f,2.03f,3.8f),new Vector3(-2.7f,2.03f,7f),new Vector3(-2.8f,2.03f,11.8f)};var tar=new[]{new Vector3(-2.4f,2.03f,13f),new Vector3(.8f,1.85f,8.7f),new Vector3(-2.4f,2.03f,3.1f)};
 for(int i=0;i<pos.Length;i++){g.transform.position=pos[i];g.transform.LookAt(tar[i]);c.Render();c.Render();RenderTexture.active=rt;var tex=new Texture2D(1600,900,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1600,900),0,0);tex.Apply();File.WriteAllBytes(dir+"/View"+i+".png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}
 }finally{RenderTexture.active=prev;c.targetTexture=null;UnityEngine.Object.DestroyImmediate(g);UnityEngine.Object.DestroyImmediate(rt);}return dir;
 }
}
