using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEditor;
public static class CheckDoorAfterProportions {
 public static async Task<string> Run(){
 if(!EditorApplication.isPlaying)throw new Exception("Play Mode required");
 var doors=UnityEngine.Object.FindObjectsByType<LaboratorySlidingDoor>(FindObjectsSortMode.None);if(doors.Length!=2)throw new Exception("Expected two sliding doors");
 var start=doors.Select(d=>d.transform.localPosition).ToArray();int frame=Time.frameCount;
 foreach(var d in doors)d.Toggle(null);await Task.Delay(2200);
 for(int i=0;i<doors.Length;i++)if(Vector3.Distance(doors[i].transform.localPosition,start[i]+Vector3.right*doors[i].slideDistance)>.02f)throw new Exception("Door did not reach open position");
 Physics.SyncTransforms();var obstruction=Physics.OverlapCapsule(new Vector3(-2.4f,.8f,3.08f),new Vector3(-2.4f,2.0f,3.08f),.25f,~0,QueryTriggerInteraction.Ignore).Where(c=>!c.transform.root.name.StartsWith("XR")).Select(c=>c.name).ToArray();
 foreach(var d in doors)d.Toggle(null);await Task.Delay(2200);
 for(int i=0;i<doors.Length;i++)if(Vector3.Distance(doors[i].transform.localPosition,start[i])>.02f)throw new Exception("Door did not close");
 if(Time.frameCount<=frame)throw new Exception("Player loop did not advance");
 var msg="Frames "+frame+" -> "+Time.frameCount+". Both sliding leaves opened/closed. Open doorway obstacles="+string.Join(",",obstruction);Debug.Log(msg);System.IO.File.AppendAllText("Screenshots/InteriorReview/WidthCorrected/Validation.txt","\n"+msg);return msg;
 }
}
