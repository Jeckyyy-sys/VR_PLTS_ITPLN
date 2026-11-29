using System;
using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Video;
public static class InspectInteriorVideo {
 public static async Task<string> Extract(){
  Directory.CreateDirectory("Screenshots/InteriorReference");
  var g=new GameObject("Temporary local video inspection");g.hideFlags=HideFlags.HideAndDontSave;
  var vp=g.AddComponent<VideoPlayer>();vp.playOnAwake=false;vp.audioOutputMode=VideoAudioOutputMode.None;vp.url="C:/Users/Jeckyyyy/Downloads/IMG_7468.MOV";vp.renderMode=VideoRenderMode.RenderTexture;
  string err=null;vp.errorReceived+=(p,e)=>err=e;vp.Prepare();var started=DateTime.UtcNow;
  try {
   while(!vp.isPrepared && err==null && (DateTime.UtcNow-started).TotalSeconds<25)await Task.Delay(100);
   if(!vp.isPrepared)throw new Exception("Video prepare failed: "+err);
   var metadata="Duration="+vp.length+" size="+vp.width+"x"+vp.height+" fps="+vp.frameRate;
   File.WriteAllText("Screenshots/InteriorReference/Metadata.txt",metadata);
   int width=1280,height=(int)(1280f*vp.height/vp.width);var rt=new RenderTexture(width,height,0);vp.targetTexture=rt;vp.sendFrameReadyEvents=true;
   bool frame=false;vp.frameReady+=(p,f)=>frame=true;
   for(int i=0;i<10;i++){
    double time=2+(vp.length-5)*i/9;frame=false;vp.time=time;vp.Play();started=DateTime.UtcNow;
    while(!frame&&(DateTime.UtcNow-started).TotalSeconds<5)await Task.Delay(80);
    vp.Pause();await Task.Delay(100);
    var previous=RenderTexture.active;RenderTexture.active=rt;var tex=new Texture2D(width,height,TextureFormat.RGB24,false);tex.ReadPixels(new Rect(0,0,width,height),0,0);tex.Apply();
    File.WriteAllBytes("Screenshots/InteriorReference/Frame"+i+".png",tex.EncodeToPNG());UnityEngine.Object.DestroyImmediate(tex);RenderTexture.active=previous;
   }
   vp.targetTexture=null;UnityEngine.Object.DestroyImmediate(rt);return metadata;
  } finally {UnityEngine.Object.DestroyImmediate(g);}
 }
}
