using System.Linq;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;using TMPro;using ITPLN.SolarLearning;
public static class RefineElectricalNetwork {
 public static string Run(){var s=Object.FindFirstObjectByType<SolarSimulationSystem>();var r=s.network.transform;foreach(var t in r.GetComponentsInChildren<TextMeshPro>()){t.fontSize=.28f;t.enableAutoSizing=true;t.fontSizeMin=.1f;t.fontSizeMax=.35f;t.textWrappingMode=TextWrappingModes.Normal;}
 var ui=s.GetComponentInChildren<ElectricalNetworkUI>();ui.GetComponent<SolarMonitoringUI>().modeLabel.rectTransform.sizeDelta=new Vector2(600,30);ui.GetComponent<SolarMonitoringUI>().modeLabel.rectTransform.anchoredPosition=new Vector2(328,-75);
 var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/PLTS/SolarLearning/Protection/Trainer metal.mat");
 for(int i=0;i<5;i++){float x=10.15f+i*.47f;var g=GameObject.CreatePrimitive(i==0?PrimitiveType.Cylinder:PrimitiveType.Cube);g.name=i==0?"Cartridge fuse body":"Protection device handle "+i;g.transform.SetParent(r);g.transform.position=new Vector3(x,2.05f,.14f);g.transform.localScale=i==0?new Vector3(.06f,.07f,.06f):new Vector3(.08f,.10f,.06f);g.GetComponent<Renderer>().sharedMaterial=material;}
 // Persistent cable jackets remain visible when pulses stop.
 foreach(var flow in r.GetComponentsInChildren<EnergyFlowAnimation>()){var g=new GameObject(flow.name+" cable jacket");g.transform.SetParent(r);var l=g.AddComponent<LineRenderer>();l.sharedMaterial=material;l.positionCount=flow.path.Length;l.SetPositions(flow.path.Select(p=>p.position).ToArray());l.widthMultiplier=.009f;l.numCornerVertices=4;}
 EditorSceneManager.SaveScene(s.gameObject.scene);return "Readable equipment labels, device handles, fixed cable jackets and non-overlapping navigation saved.";}
}
