using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
public static class VerifyInteriorWidth7468 {
 public static string Inspect(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();var root=GameObject.Find("PLTS Laboratory Interior").transform;
 Physics.SyncTransforms();var reports=new List<string>();var missing=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Sum(t=>GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject));
 reports.Add("Missing scripts="+missing);reports.Add("Scene dirty="+scene.isDirty);
 var f=root.Find("Interior floor");reports.Add("Room footprint="+f.localScale.x+"x"+f.localScale.z+" floor collider top="+f.GetComponent<Collider>().bounds.max.y);
 foreach(var pair in new[]{new[]{"Right bank - fuel save and multicluster","Controller slotted ducts"},new[]{"Right bank - six Sunny Island inverters","Distribution switches behind covers"},new[]{"Huawei inverter wall assembly","Wall demonstration mounting and accessories"},new[]{"Blue training panel and motor","Trainer projecting lamp holders"}}){var a=GameObject.Find(pair[0]).transform;var b=GameObject.Find(pair[1]).transform;if(Vector3.Distance(a.position,b.position)>.001f||Vector3.Distance(a.lossyScale,b.lossyScale)>.001f)throw new Exception("Companion alignment mismatch "+pair[0]);reports.Add("Aligned="+pair[0]);}
 var samples=new List<Vector3>();for(float z=3.6f;z<=10.4f;z+=.5f)samples.Add(new Vector3(-2.4f,0,z));samples.Add(new Vector3(-7.5f,0,8.0f));samples.Add(new Vector3(-7.5f,0,10.8f));
 foreach(var p in samples){var hits=Physics.OverlapCapsule(p+Vector3.up*.78f,p+Vector3.up*1.9f,.23f,~0,QueryTriggerInteraction.Ignore).Where(c=>c.enabled&&!c.transform.root.name.StartsWith("XR")).ToArray();if(hits.Length>0)reports.Add("CHECK overlap "+p+"="+string.Join(",",hits.Select(c=>c.name)));}
 reports.Add("Aisle/west extension samples="+samples.Count);
 var rs=root.GetComponentsInChildren<Renderer>();int materials=rs.Count(r=>r.sharedMaterials.Any(m=>!m||m.shader.name.Contains("InternalError")));reports.Add("Missing/error materials="+materials);
 var rear=GameObject.Find("Rear battery racks and test bench").GetComponentsInChildren<Renderer>();var bounds=rear[0].bounds;foreach(var r in rear.Skip(1))bounds.Encapsulate(r.bounds);reports.Add("Rear equipment bounds="+bounds.min+" to "+bounds.max);
 var message=string.Join("\n",reports);File.WriteAllText("Screenshots/InteriorReview/WidthCorrected/Validation.txt",message);return message;
 }
}
