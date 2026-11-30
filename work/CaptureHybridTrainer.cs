var root=GameObject.Find("Blue training panel and motor").transform;
var go=new GameObject("Temporary hybrid review camera");var c=go.AddComponent<Camera>();c.fieldOfView=48;c.nearClipPlane=.03f;c.farClipPlane=30;
var rt=new RenderTexture(1100,1400,24);var prev=RenderTexture.active;
try {
 c.targetTexture=rt;go.transform.position=root.TransformPoint(new Vector3(-.1f,1.55f,-2.8f));go.transform.LookAt(root.TransformPoint(new Vector3(0,1.4f,0)));
 c.Render();RenderTexture.active=rt;var tex=new Texture2D(1100,1400,TextureFormat.RGB24,false);
 try {tex.ReadPixels(new Rect(0,0,1100,1400),0,0);tex.Apply();System.IO.Directory.CreateDirectory("Screenshots/HybridTrainer");System.IO.File.WriteAllBytes("Screenshots/HybridTrainer/Interactive.png",tex.EncodeToPNG());}finally{UnityEngine.Object.DestroyImmediate(tex);}
}finally {RenderTexture.active=prev;c.targetTexture=null;UnityEngine.Object.DestroyImmediate(go);UnityEngine.Object.DestroyImmediate(rt);}
return "Captured";
