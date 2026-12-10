using System;using System.Linq;using System.IO;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using ITPLN.SolarLearning;
public static class MoveProtectionTrainer {
 public static string Run(){if(EditorApplication.isPlaying)throw new Exception("Edit mode required");var s=UnityEngine.Object.FindFirstObjectByType<SolarSimulationSystem>();var root=s.network.transform;var backing=root.Find("Protection trainer backing");var old=backing.position;var target=new Vector3(10.25f,1.45f,5.2f);var turn=Quaternion.Euler(0,90,0)*Quaternion.Inverse(backing.rotation);Func<Vector3,Vector3> map=p=>target+turn*(p-old);
 Directory.CreateDirectory("Backups/SolarLearning");EditorSceneManager.SaveScene(s.gameObject.scene,"Backups/SolarLearning/BeforeRelocation-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity",true);Undo.RegisterFullObjectHierarchyUndo(root.gameObject,"Move protection trainer beside fence");
 foreach(Transform child in root){if(child.GetComponent<EnergyFlowAnimation>()||child.GetComponent<LineRenderer>())continue;child.position=map(child.position);child.rotation=turn*child.rotation;}
 foreach(var flow in root.GetComponentsInChildren<EnergyFlowAnimation>()){
 Vector3[] points;
 if(flow.branchIndex>=0)points=flow.path.Select(p=>map(p.position)).ToArray();
 else if(!flow.alternatingCurrent){var p=flow.path;var dc=map(p[4].position);points=new[]{p[0].position,new Vector3(10.3f,2.8f,7.8f),new Vector3(10.3f,.12f,7.8f),new Vector3(10.3f,.12f,dc.z),dc,new Vector3(10.4f,.09f,dc.z),new Vector3(10.4f,.09f,7.8f),p[7].position,p[8].position};}
 else {var ac=map(flow.path.Last().position);points=new[]{flow.path[0].position,flow.path[1].position,new Vector3(10.45f,.08f,7.6f),new Vector3(10.45f,.08f,ac.z),new Vector3(ac.x,.08f,ac.z),ac};}
 for(int i=0;i<points.Length;i++)flow.path[i].position=points[i];flow.route.SetPositions(points);var jacket=root.Find(flow.name+" cable jacket");if(jacket)jacket.GetComponent<LineRenderer>().SetPositions(points);
 }
 Physics.SyncTransforms();EditorSceneManager.SaveScene(s.gameObject.scene);
 var view=SceneView.lastActiveSceneView;view.Repaint();var c=new GameObject("Relocation preview camera").AddComponent<Camera>();c.transform.SetPositionAndRotation(view.camera.transform.position,view.camera.transform.rotation);c.fieldOfView=view.camera.fieldOfView;var rt=new RenderTexture(1600,1000,24);var prev=RenderTexture.active;try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var tex=new Texture2D(1600,1000,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,1600,1000),0,0);tex.Apply();File.WriteAllBytes("Screenshots/SolarLearning/RelocatedTrainer.png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);}finally{RenderTexture.active=prev;UnityEngine.Object.DestroyImmediate(c.gameObject);UnityEngine.Object.DestroyImmediate(rt);}return "Trainer moved to "+target+", facing into yard. Source endpoints retained, all five cable routes updated. Scene saved.";
 }
}
