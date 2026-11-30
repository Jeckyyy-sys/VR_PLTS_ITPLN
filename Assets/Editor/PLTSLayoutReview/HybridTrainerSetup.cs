using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public static class HybridTrainerSetup
{
    static Transform root, added;
    static Material dark, white, yellow;
    static HybridTrainerSimulation sim;
    static Material Mat(string name,Color color) {
        string path="Assets/PLTS/HybridTrainer/"+name+".mat";
        var m=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!m) {m=new Material(Shader.Find("Universal Render Pipeline/Lit"));m.color=color;m.EnableKeyword("_EMISSION");AssetDatabase.CreateAsset(m,path);}return m;
    }
    static Transform Shape(string name,Transform parent,Vector3 pos,Vector3 size,Material mat,PrimitiveType type=PrimitiveType.Cube) {
        var g=GameObject.CreatePrimitive(type);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=size;
        Object.DestroyImmediate(g.GetComponent<Collider>());g.GetComponent<Renderer>().sharedMaterial=mat;return g.transform;
    }
    static Transform Group(string name,Vector3 p) {var g=new GameObject(name);g.transform.SetParent(added,false);g.transform.localPosition=p;return g.transform;}
    static TMP_Text Text(string name,string text,Transform parent,Vector3 pos,float width,float height,float font) {
        var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=pos;
        var t=g.AddComponent<TextMeshPro>();t.text=text;t.fontSize=font*.1f;t.color=Color.white;t.alignment=TextAlignmentOptions.Center;t.textWrappingMode=TextWrappingModes.Normal;
        t.rectTransform.sizeDelta=new Vector2(width,height);return t;
    }
    static void Control(Transform proxy,int action,Vector3 size,Transform visual=null,bool push=false) {
        var box=proxy.gameObject.AddComponent<BoxCollider>();box.size=size;
        var xr=proxy.gameObject.AddComponent<XRSimpleInteractable>();xr.colliders.Add(box);
        var b=proxy.gameObject.AddComponent<HybridTrainerControl>();b.trainer=sim;b.action=action;b.pushVisual=push?visual:null;
    }
    static Transform Find(string name) => root.GetComponentsInChildren<Transform>(true).First(t=>t.name==name);
    static Transform ExistingControl(string name,int action,bool push) {
        var v=Find(name);var proxy=Group("Interaction - "+name,v.localPosition+new Vector3(0,0,-.025f));
        Control(proxy,action,new Vector3(.04f,.045f,.04f),v,push);return v;
    }
    public static string Build() {
        if(Application.isPlaying) throw new System.Exception("Exit Play Mode first.");
        root=GameObject.Find("Blue training panel and motor").transform;
        if(root.GetComponent<HybridTrainerSimulation>()) return "Trainer already configured";
        var scene=root.gameObject.scene;
        EditorSceneManager.SaveScene(scene,"Backups/LayoutReview-20261123/BeforeHybridTrainer-"+System.DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity",true);
        Undo.RegisterFullObjectHierarchyUndo(root.gameObject,"Make hybrid trainer interactive");
        sim=root.gameObject.AddComponent<HybridTrainerSimulation>();
        var g=new GameObject("Hybrid trainer interactive additions");g.transform.SetParent(root,false);added=g.transform;
        Undo.RegisterCreatedObjectUndo(g,"Add trainer controls");
        dark=Mat("Trainer controls charcoal",new Color(.035f,.045f,.05f));white=Mat("Trainer lamp ivory",new Color(.95f,.9f,.7f));yellow=Mat("Trainer pointer amber",new Color(1,.65f,.05f));
        ExistingControl("ON red pushbutton",3,true);ExistingControl("START green pushbutton",2,true);
        sim.lampHandle=ExistingControl("Output rocker",4,false);
        sim.runIndicator=Find("Green indicator").GetComponent<Renderer>();sim.warningIndicator=Find("STOP yellow switch").GetComponent<Renderer>();
        var w=Group("Wind ON OFF",new Vector3(-.405f,2.135f,-.205f));
        sim.windHandle=Shape("Wind selector",w,Vector3.zero,new Vector3(.015f,.045f,.025f),dark);Control(w,0,new Vector3(.055f,.055f,.045f));
        var s=Group("Solar ON OFF",new Vector3(-.365f,2.005f,-.205f));
        sim.solarHandle=Shape("Solar rocker",s,Vector3.zero,new Vector3(.028f,.05f,.025f),dark);Control(s,1,new Vector3(.055f,.075f,.045f));
        sim.needles=new Transform[13];
        for(int i=0;i<13;i++) {
            var meter=Find("Analog meter "+(i+1));
            var pivot=Group("Live meter needle "+(i+1),meter.localPosition+new Vector3(0,-.028f,-.025f));
            Shape("Needle",pivot,new Vector3(0,.022f,0),new Vector3(.0025f,.044f,.002f),dark);sim.needles[i]=pivot;
        }
        // Additional controls are labelled virtual, leaving uncertain photographic sockets untouched.
        Shape("Learning readout backing",added,new Vector3(0,1.38f,-.145f),new Vector3(.91f,.36f,.015f),dark);
        sim.display=Text("Live trainer readout","SIMULASI PEMBELAJARAN",added,new Vector3(0,1.385f,-.159f),.86f,.33f,3.2f);
        var knob=Group("Virtual dummy load selector",new Vector3(.37f,1.13f,-.23f));
        sim.loadHandle=Shape("Load pointer",knob,Vector3.zero,new Vector3(.018f,.048f,.025f),yellow);Control(knob,5,new Vector3(.075f,.07f,.05f));
        Text("Virtual load label","BEBAN UJI",added,new Vector3(.37f,1.19f,-.265f),.17f,.05f,1.8f);
        string[] names={"ANGIN %","CAHAYA %","+1 MENIT","RESET"};
        for(int i=0;i<4;i++) {
            var b=Group(names[i],new Vector3(-.36f+i*.17f,1.13f,-.215f));
            var visual=Shape(names[i]+" button",b,Vector3.zero,new Vector3(.15f,.06f,.025f),dark);
            Text("Label",names[i],b,new Vector3(0,0,-.016f),.145f,.055f,1.8f);Control(b,i+6,new Vector3(.155f,.065f,.045f),visual,true);
        }
        var light=Shape("Virtual output lamp",added,new Vector3(.47f,2.48f,-.17f),Vector3.one*.075f,white,PrimitiveType.Sphere);sim.lamp=light.GetComponent<Renderer>();
        sim.lampLight=light.gameObject.AddComponent<Light>();sim.lampLight.range=.65f;sim.lampLight.intensity=.3f;sim.lampLight.color=new Color(1,.85f,.5f);sim.lampLight.enabled=false;
        var shaft=Group("Generator demonstration shaft",new Vector3(-.57f,.42f,-.05f));sim.shaft=shaft;
        var axle=Shape("Shaft",shaft,Vector3.zero,new Vector3(.065f,.06f,.065f),dark,PrimitiveType.Cylinder);axle.localRotation=Quaternion.Euler(0,0,90);
        Shape("Rotation marker",shaft,new Vector3(-.065f,.035f,0),new Vector3(.01f,.06f,.018f),yellow);
        Text("Trainer use instructions","SIMULASI: pilih ANGIN / SURYA, tekan START hijau.\nSakelar hitam: lampu | Merah: STOP\nBEBAN UJI: 0-4 | Angka ilustratif",added,new Vector3(0,.91f,-.4f),1.18f,.17f,1.8f);
        sim.Recalculate();EditorUtility.SetDirty(sim);EditorSceneManager.MarkSceneDirty(scene);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene);
        return "Configured hybrid trainer: 10 XR controls, 13 live needles, status, lamp and shaft.";
    }
}
