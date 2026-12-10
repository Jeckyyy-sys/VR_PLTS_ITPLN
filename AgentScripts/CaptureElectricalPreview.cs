using System.IO;using System.Threading.Tasks;using UnityEngine;using ITPLN.SolarLearning;
public static class CaptureElectricalPreview {
 public static async Task<string> Run(){var s=UnityEngine.Object.FindFirstObjectByType<SolarSimulationSystem>();s.ResetSimulation();s.SetManual();s.StartSimulation();var ui=s.GetComponentInChildren<ElectricalNetworkUI>();ui.page.SetActive(true);await Task.Delay(1000);Directory.CreateDirectory("Screenshots/SolarLearning");var g=new GameObject("Temporary preview camera");var c=g.AddComponent<Camera>();c.fieldOfView=40;c.nearClipPlane=.03f;c.farClipPlane=100;var rt=new RenderTexture(1800,1400,24);var old=RenderTexture.active;
 try{c.targetTexture=rt;for(int i=0;i<2;i++){g.transform.position=i==0?s.monitoring.transform.position-s.monitoring.transform.forward*3.6f:new Vector3(11.1f,1.5f,-3.1f);g.transform.LookAt(i==0?s.monitoring.transform.position:new Vector3(11.1f,1.5f,.4f));c.fieldOfView=i==0?40:55;c.Render();RenderTexture.active=rt;var t=new Texture2D(1800,1400,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,1800,1400),0,0);t.Apply();File.WriteAllBytes("Screenshots/SolarLearning/"+(i==0?"NetworkDashboard":"NetworkRack")+".png",t.EncodeToPNG());UnityEngine.Object.Destroy(t);}}
 finally{RenderTexture.active=old;c.targetTexture=null;UnityEngine.Object.Destroy(rt);UnityEngine.Object.Destroy(g);}s.StopSimulation();return "Captured real running automatic model and existing inverter energy path; stopped afterwards.";}
}


