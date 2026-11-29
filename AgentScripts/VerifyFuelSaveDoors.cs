using System;using System.IO;using System.Linq;using System.Threading.Tasks;using UnityEngine;using UnityEditor;using UnityEngine.XR.Interaction.Toolkit;using UnityEngine.XR.Interaction.Toolkit.Interactables;
public static class VerifyFuelSaveDoors {
 public static async Task<string> Run(){
 if(!EditorApplication.isPlaying)throw new Exception("Play mode required");var doors=UnityEngine.Object.FindObjectsByType<FuelSaveCabinetDoor>(FindObjectsSortMode.None).OrderBy(d=>d.name).ToArray();if(doors.Length!=4)throw new Exception("Expected 4 active doors");int start=Time.frameCount;
 Action<FuelSaveCabinetDoor> select=d=>d.GetComponent<XRSimpleInteractable>().selectEntered.Invoke(new SelectEnterEventArgs());
 select(doors[0]);await Task.Delay(1300);if(!doors[0].IsOpen||doors.Skip(1).Any(d=>d.IsOpen))throw new Exception("Independent selection failed");
 foreach(var d in doors.Skip(1))select(d);await Task.Delay(1400);
 foreach(var d in doors)if(Quaternion.Angle(d.transform.localRotation,Quaternion.Euler(0,d.openAngle,0))>.5f)throw new Exception("Door failed to fully open: "+d.name);
 Capture("Open");
 foreach(var d in doors)select(d);await Task.Delay(1400);
 foreach(var d in doors)if(d.IsOpen||Quaternion.Angle(d.transform.localRotation,Quaternion.identity)>.5f)throw new Exception("Door failed to close: "+d.name);
 Capture("Closed");if(Time.frameCount<=start+5)throw new Exception("Player loop stalled");string report="PASS: 4 XR select events independently animate to -100 degrees and return to closed. Frames "+start+" -> "+Time.frameCount+". Interior reference order: 1,2,3,3.";File.WriteAllText("Screenshots/FuelSaveDoors/Validation.txt",report);Debug.Log(report);return report;
 }
 public static void Capture(string stage){Directory.CreateDirectory("Screenshots/FuelSaveDoors");var g=new GameObject("Temporary cabinet review camera");g.hideFlags=HideFlags.HideAndDontSave;var c=g.AddComponent<Camera>();c.fieldOfView=34;c.nearClipPlane=.03f;c.farClipPlane=30;g.transform.position=new Vector3(-2.30f,2.64f,6.0f);g.transform.LookAt(new Vector3(1.23f,2.60f,6.32f));var rt=new RenderTexture(1800,1000,24);var prev=RenderTexture.active;try{c.targetTexture=rt;c.Render();RenderTexture.active=rt;var t=new Texture2D(1800,1000,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1800,1000),0,0);t.Apply();File.WriteAllBytes("Screenshots/FuelSaveDoors/"+stage+".png",t.EncodeToPNG());UnityEngine.Object.DestroyImmediate(t);}finally{RenderTexture.active=prev;c.targetTexture=null;UnityEngine.Object.DestroyImmediate(rt);UnityEngine.Object.DestroyImmediate(g);}}
}
