using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Proportions estimated from IMG_7468.MOV. Keep physical equipment scale and doorway anchors.
public static class CorrectInteriorWidth7468
{
    const string Name="Interior width and depth matched IMG7468";
    const string AssetsFolder="Assets/PLTS/InteriorProportions7468";
    static Transform result;
    static void Set(Transform t,Vector3 p,Vector3 scale){Undo.RecordObject(t,"Correct laboratory proportions");t.position=p;t.localScale=scale;}
    static void Shift(string n,Vector3 delta){var g=GameObject.Find(n);if(!g)throw new Exception("Missing assembly: "+n);Set(g.transform,g.transform.position+delta,g.transform.localScale);}
    static void Off(GameObject g){Undo.RecordObject(g,"Retain superseded room geometry");g.SetActive(false);}
    static GameObject Box(string n,Vector3 p,Vector3 size,Material mat,bool collider=true)
    {
        var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(result,false);g.transform.position=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;
        if(!collider)UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());return g;
    }
    static float OfficeZ(float z){return 7.4f+(z-7.8f)*(4.6f/6.33f);}
    static void OfficeSide(Transform t)
    {
        var pos=t.position;pos.x-=.6f;pos.z=OfficeZ(pos.z);var scale=t.localScale;
        // Panes and horizontal rails fill revised spans. Upright cross sections remain unchanged.
        if(t.name.Contains("pane")||t.name.Contains("partition")||t.name.Contains("rail"))scale.z*=4.6f/6.33f;
        Set(t,pos,scale);
    }
    public static string Build()
    {
        var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        if(scene.path!="Assets/Scenes/ITPLNCampusPLTS.unity"||EditorApplication.isPlaying)throw new Exception("Campus Edit Mode required");
        if(GameObject.Find(Name))throw new Exception("Width correction already applied");
        var interior=GameObject.Find("PLTS Laboratory Interior").transform;
        var floor=interior.Find("Interior floor");if(Mathf.Abs(floor.localScale.x-9)>.01f||Mathf.Abs(floor.localScale.z-12.6f)>.01f)throw new Exception("Unexpected room baseline; inspect before changing");
        Directory.CreateDirectory("Backups/InteriorProportions7468");string backup="Backups/InteriorProportions7468/BeforeWidthCorrection-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity";
        if(!EditorSceneManager.SaveScene(scene,backup,true))throw new Exception("Backup failed");
        if(!AssetDatabase.IsValidFolder(AssetsFolder))AssetDatabase.CreateFolder("Assets/PLTS","InteriorProportions7468");
        // Record protected roots and every descendant, including interactive door geometry.
        var protectedRoots=new[]{"Laboratory sliding entrance","PLTS Learning Station","XR Origin (XR Rig)","OffGridCabinet","Battery Cabinet Case"};
        var protectedTransforms=protectedRoots.Select(n=>GameObject.Find(n)).Where(g=>g).SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).Distinct().ToDictionary(t=>t,t=>t.localToWorldMatrix);
        int undo=Undo.GetCurrentGroup();Undo.SetCurrentGroupName("Match room width and depth to IMG7468");
        result=new GameObject(Name).transform;result.SetParent(interior,false);Undo.RegisterCreatedObjectUndo(result.gameObject,"Correct room proportions");
        Set(floor,new Vector3(-3,.35f,8.1f),new Vector3(10.2f,.2f,10.2f));
        var floorCollision=floor.GetComponent<BoxCollider>(); Undo.RecordObject(floorCollision,"Match ceramic surface height"); floorCollision.size=new Vector3(1,1.2f,1);
        var ceiling=interior.Find("Ceiling");Set(ceiling,new Vector3(-3,ceiling.position.y,8.1f),new Vector3(10.2f,ceiling.localScale.y,10.2f));
        var west=interior.Find("West wall");Set(west,new Vector3(-8.04f,2.52f,8.1f),new Vector3(.15f,4.14f,10.2f));
        var north=interior.Find("North wall");Set(north,new Vector3(-3,2.52f,13.14f),new Vector3(10.2f,4.14f,.15f));
        var south=interior.Find("South wall");Set(south,new Vector3(-5.785f,2.52f,3.06f),new Vector3(4.63f,4.14f,.15f));
        var east=interior.Find("East wall after doorway");Set(east,new Vector3(2.04f,2.52f,10.2f),new Vector3(.15f,4.14f,5.88f));
        var tileMaterial=interior.GetComponentsInChildren<Renderer>().First(r=>r.name=="Ceramic tile").sharedMaterial;
        foreach(var tile in interior.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Ceramic tile").ToArray())Off(tile.gameObject);
        for(int x=0;x<17;x++)for(int z=0;z<17;z++)Box("Resized room ceramic tile",new Vector3(-7.8f+x*.6f,.46f,3.3f+z*.6f),new Vector3(.592f,.018f,.592f),tileMaterial,false);
        // Complete assemblies move as rigid units; proportions, switches and wiring stay intact.
        foreach(string n in new[]{"Huawei inverter wall assembly","Wall demonstration mounting and accessories","Wall split AC","AC outlet","Left safety storage beside demonstration"})Shift(n,new Vector3(-1.2f,0,0));
        Shift("Front left whiteboard and safety cabinet",new Vector3(-.6f,0,0));
        foreach(string n in new[]{"Right bank - fuel save and multicluster","Controller slotted ducts"})Shift(n,new Vector3(0,0,-.3f));
        foreach(string n in new[]{"Right bank - six Sunny Island inverters","Distribution switches behind covers"})Shift(n,new Vector3(0,0,-.6f));
        Shift("Rear battery racks and test bench",new Vector3(0,0,-2.4f));
        Shift("Rear doorway window and reference notices",new Vector3(0,0,-2.4f));
        Shift("Wood desk",new Vector3(-.9f,0,-.6f));
        Shift("Leaning demonstration PV samples",new Vector3(-1.0f,0,-.4f));
        foreach(Transform t in interior)
        {
            if(t.name=="Office frosted partition"||t.name.StartsWith("Partition "))OfficeSide(t);
        }
        var glazing=GameObject.Find("Office glazing detail").transform;
        foreach(Transform t in glazing)
        {
            var line=t.GetComponent<LineRenderer>();
            if(line){Undo.RecordObject(line,"Keep TV wiring aligned");var pts=new Vector3[line.positionCount];line.GetPositions(pts);for(int i=0;i<pts.Length;i++){pts[i].x-=1.2f;pts[i].z=OfficeZ(pts[i].z);}line.SetPositions(pts);}
            else if(t.name.StartsWith("Office TV"))Set(t,new Vector3(t.position.x-1.2f,t.position.y,OfficeZ(t.position.z)),t.localScale);
            else OfficeSide(t);
        }
        var finish=GameObject.Find("Interior reference finishing").transform;
        foreach(Transform t in finish)if(t.name.StartsWith("Office extended"))OfficeSide(t);
        var front=GameObject.Find("Office end partition and access").transform;
        foreach(Transform t in front)
        {
            if(t.name=="Office timber floor")Set(t,new Vector3(-6.65f,.485f,9.7f),new Vector3(2.72f,.02f,4.6f));
            else if(t.name=="Office front frosted return"||t.name=="Office front clear return")Set(t,t.position+new Vector3(-.9f,0,-.4f),t.localScale+new Vector3(.6f,0,0));
            else if(t.name=="Office front header")Set(t,t.position+new Vector3(-.9f,0,-.4f),t.localScale+new Vector3(.6f,0,0));
            else {float dx=t.name=="Office front jamb"&&t.position.x<-6?-1.2f:-.6f;Set(t,t.position+new Vector3(dx,0,-.4f),t.localScale);}
        }
        // Crop spare curtain folds at the new rear wall. No scaled equipment or curtains.
        var curtainExtension=GameObject.Find("Right curtain extension").transform;
        foreach(Transform t in curtainExtension)if(t.position.z>13.03f)Off(t.gameObject);
        var fixtures=interior.Cast<Transform>().Where(t=>t.name=="Ceiling light fixture").OrderBy(t=>t.position.z).ToArray();
        var lights=interior.Cast<Transform>().Where(t=>t.name=="Interior soft light").OrderBy(t=>t.position.z).ToArray();
        for(int i=0;i<fixtures.Length;i++){float z=5.1f+i*2.8f;Set(fixtures[i],new Vector3(-2.8f,fixtures[i].position.y,z),fixtures[i].localScale);if(i<lights.Length)Set(lights[i],new Vector3(-2.8f,lights[i].position.y,z),lights[i].localScale);}
        // Widen the annex roof without changing the PV yard or the approved entry.
        var roof=GameObject.Find("Curved hall roof");if(roof){var filter=roof.GetComponent<MeshFilter>();var mesh=UnityEngine.Object.Instantiate(filter.sharedMesh);mesh.name="Annex roof over wider interior";var vertices=mesh.vertices;for(int i=0;i<vertices.Length;i++)vertices[i].x=2.2f+(vertices[i].x-2.2f)*(10.45f/9.25f);mesh.vertices=vertices;mesh.RecalculateBounds();mesh.RecalculateNormals();AssetDatabase.CreateAsset(mesh,AssetsFolder+"/Extended annex roof.asset");Undo.RecordObject(filter,"Fit annex roof");filter.sharedMesh=mesh;var mc=roof.GetComponent<MeshCollider>();if(mc){Undo.RecordObject(mc,"Fit roof collision");mc.sharedMesh=mesh;}}
        // The original tower is a solid proxy cube. Cut only the overlap at room level.
        var tower=GameObject.Find("Main Tower");if(!tower)throw new Exception("Tower proxy missing");
        var towerRenderer=tower.GetComponent<Renderer>();var mat=towerRenderer.sharedMaterial;
        Undo.RecordObject(towerRenderer,"Open tower overlap at room level");towerRenderer.enabled=false;
        foreach(var c in tower.GetComponents<Collider>()){Undo.RecordObject(c,"Open tower collision overlap");c.enabled=false;}
        Box("Tower preserved upper volume",new Vector3(-16,22.35f,15),new Vector3(18,35.3f,16),mat);
        Box("Tower preserved lower west volume",new Vector3(-16.59f,2.35f,15),new Vector3(16.82f,4.7f,16),mat);
        Box("Tower preserved lower rear volume",new Vector3(-7.59f,2.35f,18.15f),new Vector3(1.18f,4.7f,9.7f),mat);
        var all=scene.GetRootGameObjects().SelectMany(g=>g.GetComponentsInChildren<Transform>(true)).ToArray();
        foreach(var t in all.Where(t=>t.gameObject.activeInHierarchy&&t.name.StartsWith("Side Window")&&t.position.y<4.6f&&t.position.z<13.3f))Off(t.gameObject);
        var plinth=GameObject.Find("Ground Floor Plinth");if(plinth)Set(plinth.transform,new Vector3(-16.59f,plinth.transform.position.y,plinth.transform.position.z),new Vector3(16.82f,plinth.transform.localScale.y,plinth.transform.localScale.z));
        var shifted=protectedTransforms.Where(p=>p.Key.localToWorldMatrix!=p.Value).Select(p=>p.Key.name).ToArray();if(shifted.Length>0)throw new Exception("Protected anchor moved: "+string.Join(",",shifted));
        AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);Undo.CollapseUndoOperations(undo);
        File.WriteAllText("Docs/InteriorProportions-IMG7468.txt","Reference IMG_7468.MOV, entry at 00:03 and rear at 06:10. Visual proportion estimate, not surveyed dimensions.\nRoom footprint changed 9 x 12.6 to 10.2 x 10.2 Unity metres. Main office side run reduced approximately 6.33 to 4.6 m; partition moved 0.6 m west.\nEquipment assemblies retain their scales. Door, XR rig, exterior learning-station/panel group and cabinets retained. Roof western edge extended and solid tower proxy notched only at room overlap.\nBackup: "+backup+"\n");
        return "Saved 10.2 x 10.2 room, shorter office, wider central aisle. Protected transforms="+protectedTransforms.Count+". Backup="+backup;
    }
}

