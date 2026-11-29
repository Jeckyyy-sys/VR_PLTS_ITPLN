using System;using System.Linq;using System.IO;using UnityEngine;using UnityEditor;using UnityEditor.SceneManagement;
public static class RepairInteriorClashes7468 {
 static Transform root; static Material white,metal,dark,glass,frost,wood;
 static void Off(GameObject g){Undo.RecordObject(g,"Retain replaced detail");g.SetActive(false);}
 static void Move(Transform t,Vector3 p){Undo.RecordObject(t,"Separate interior objects");t.position=p;}
 static GameObject Box(string n,Vector3 p,Vector3 size,Material m,Transform parent=null,bool collide=false){var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=n;g.transform.SetParent(parent?parent:root,false);g.transform.localPosition=p;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=m;if(!collide)UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>());return g;}
 static void Wire(string n,Vector3[] p,float width,Material mat,Transform parent){var g=new GameObject(n);g.transform.SetParent(parent,false);var l=g.AddComponent<LineRenderer>();l.useWorldSpace=false;l.positionCount=p.Length;l.SetPositions(p);l.widthMultiplier=width;l.numCornerVertices=5;l.numCapVertices=4;l.sharedMaterial=mat;}
 static void Shift(string n,Vector3 offset){var t=GameObject.Find(n).transform;Move(t,t.position+offset);}
 public static string Build(){
 var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(scene.name!="ITPLNCampusPLTS"||EditorApplication.isPlaying)throw new Exception("Campus Edit Mode required");if(GameObject.Find("Interior clash repair IMG7468"))throw new Exception("Repair already applied");
 string backup="Backups/InteriorProportions7468/BeforeClashRepair-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity";if(!EditorSceneManager.SaveScene(scene,backup,true))throw new Exception("Backup failed");
 var interior=GameObject.Find("PLTS Laboratory Interior").transform;root=new GameObject("Interior clash repair IMG7468").transform;root.SetParent(interior,false);Undo.RegisterCreatedObjectUndo(root.gameObject,"Repair interior clashes");
 string f="Assets/PLTS/InteriorReferenceCorrection/";white=AssetDatabase.LoadAssetAtPath<Material>(f+"Warm equipment white.mat");metal=AssetDatabase.LoadAssetAtPath<Material>(f+"Satin aluminium.mat");dark=AssetDatabase.LoadAssetAtPath<Material>(f+"Graphite.mat");glass=AssetDatabase.LoadAssetAtPath<Material>(f+"Clear equipment cover.mat");frost=AssetDatabase.LoadAssetAtPath<Material>(f+"Office frosted film.mat");wood=AssetDatabase.LoadAssetAtPath<Material>(f+"Warm timber.mat");
 Move(GameObject.Find("Left safety storage beside demonstration").transform,new Vector3(-7.75f,.47f,3.55f));
 Shift("Huawei inverter wall assembly",new Vector3(0,0,.2f));Shift("Wall demonstration mounting and accessories",new Vector3(0,0,.2f));
 Move(GameObject.Find("Entrance bin").transform,new Vector3(.20f,.47f,3.65f));
 foreach(string n in new[]{"Right bank - fuel save and multicluster","Controller slotted ducts"})Shift(n,new Vector3(0,0,-.06f));
 foreach(string n in new[]{"Right bank - six Sunny Island inverters","Distribution switches behind covers"})Shift(n,new Vector3(0,0,.06f));
 // Remove outside architectural leftovers that protrude into the expanded room.
 var room=new Bounds(new Vector3(-3,2.4f,8.1f),new Vector3(9.9f,4,9.9f));
 var renderers=UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None);
 foreach(var r in renderers.Where(r=>r.enabled&&!r.transform.IsChildOf(interior)&&r.bounds.Intersects(room)))
 {
  if(r.name=="Facade Vertical Fin"&&r.bounds.min.y<4.7f){var t=r.transform;float top=r.bounds.max.y;Undo.RecordObject(t,"Trim facade fin above lab ceiling");t.position=new Vector3(t.position.x,(top+4.7f)/2,t.position.z);t.localScale=new Vector3(t.localScale.x,top-4.7f,t.localScale.z);}
  else if(r.name.StartsWith("Side Window"))Off(r.gameObject);
 }
 // Keep canopy termination outside the inside face of the front wall.
 foreach(var t in GameObject.Find("Laboratory Video Details").GetComponentsInChildren<Transform>().Where(t=>t.name=="Roof corrugation"||t.name=="Sloping corrugated canopy"))Move(t,t.position+Vector3.back*.16f);
 // Office frame rebuilt as one coherent set of bays with a proper clear doorway.
 foreach(var t in interior.Cast<Transform>().Where(t=>t.name=="Office frosted partition"||t.name.StartsWith("Partition ")).ToArray())Off(t.gameObject);
 var office=GameObject.Find("Office glazing detail").transform;
 foreach(Transform t in office)if(!t.name.StartsWith("Office TV")&&t.name!="TV power cable")Off(t.gameObject);
 foreach(Transform t in GameObject.Find("Interior reference finishing").transform)if(t.name.StartsWith("Office extended"))Off(t.gameObject);
 foreach(Transform t in GameObject.Find("Office end partition and access").transform)Off(t.gameObject);
 const float side=-5.25f,front=7.7f,rear=12.0f,wall=-7.94f;
 for(int bay=0;bay<4;bay++){
  float z=front+(bay+.5f)*(rear-front)/4, span=(rear-front)/4;
  Box("Office side frosted bay "+bay,new Vector3(side,1.15f,z),new Vector3(.035f,1.3f,span-.055f),frost,null,true);
  Box("Office side clear bay "+bay,new Vector3(side,2.5f,z),new Vector3(.022f,1.35f,span-.055f),glass,null,true);
 }
 for(int i=0;i<=4;i++)Box("Office side upright",new Vector3(side,1.87f,front+i*(rear-front)/4),new Vector3(.06f,2.84f,.055f),white);
 foreach(float y in new[]{.48f,1.82f,3.23f})Box("Office continuous side rail",new Vector3(side,y,(front+rear)/2),new Vector3(.065f,.055f,rear-front),white);
 const float hinge=-6.20f;
 foreach(float x in new[]{wall,hinge,side})Box("Office entrance jamb",new Vector3(x,1.87f,front),new Vector3(.055f,2.84f,.07f),white);
 Box("Office front fixed frosted pane",new Vector3((wall+hinge)/2,1.15f,front),new Vector3(hinge-wall-.055f,1.3f,.035f),frost,null,true);
 Box("Office front fixed clear pane",new Vector3((wall+hinge)/2,2.5f,front),new Vector3(hinge-wall-.055f,1.35f,.022f),glass,null,true);
 foreach(float y in new[]{.48f,1.82f})Box("Office fixed return rail",new Vector3((wall+hinge)/2,y,front),new Vector3(hinge-wall,.055f,.065f),white);
 Box("Office entrance lintel",new Vector3((wall+side)/2,3.26f,front),new Vector3(side-wall,.10f,.09f),white);
 var door=new GameObject("Office open glass leaf repaired").transform;door.SetParent(root,false);door.position=new Vector3(hinge,.50f,front);door.rotation=Quaternion.Euler(0,-65,0);
 foreach(float x in new[]{0,.89f})Box("Office door stile",new Vector3(x,1.35f,0),new Vector3(.045f,2.7f,.055f),white,door);
 foreach(float y in new[]{.025f,1.32f,2.675f})Box("Office door rail",new Vector3(.445f,y,0),new Vector3(.89f,.05f,.055f),white,door);
 Box("Office door frosted glass",new Vector3(.445f,.675f,0),new Vector3(.84f,1.25f,.025f),frost,door,true);
 Box("Office door clear glass",new Vector3(.445f,2.0f,0),new Vector3(.84f,1.30f,.02f),glass,door,true);
 Box("Office door handle",new Vector3(.78f,1.28f,-.065f),new Vector3(.025f,.2f,.035f),dark,door);
 Box("Office full timber floor",new Vector3((wall+side)/2,.485f,(front+rear)/2),new Vector3(side-wall,.02f,rear-front),wood);
 // Close rear of the office; this avoids disconnected transparent panels at the short end.
 foreach(float x in new[]{wall,side})Box("Office rear jamb",new Vector3(x,1.87f,rear),new Vector3(.055f,2.84f,.06f),white);
 Box("Office rear frosted pane",new Vector3((wall+side)/2,1.15f,rear),new Vector3(side-wall-.055f,1.3f,.035f),frost,null,true);
 Box("Office rear clear pane",new Vector3((wall+side)/2,2.5f,rear),new Vector3(side-wall-.055f,1.35f,.022f),glass,null,true);
 foreach(float y in new[]{.48f,1.82f,3.23f})Box("Office rear rail",new Vector3((wall+side)/2,y,rear),new Vector3(side-wall,.055f,.065f),white);
 Shift("Wood desk",new Vector3(0,0,.25f));
 Move(GameObject.Find("Leaning demonstration PV samples").transform,new Vector3(-7.0f,.48f,7.45f));
 // Samples now lean against the fixed return, clear of the actual door swing.
 var samples=GameObject.Find("Leaning demonstration PV samples").transform;Undo.RecordObject(samples,"Lean samples against partition");samples.rotation=Quaternion.Euler(4,0,0);
 // Remove superseded accessories occupying the exact same hooks and lower rails.
 var huawei=GameObject.Find("Huawei inverter wall assembly").transform;
 foreach(var t in huawei.Cast<Transform>().Where(t=>new[]{"PV connector accessory","Connector silver end","Accessory cable sample","Coiled sample cable","Mounting rail sample"}.Contains(t.name)).ToArray())Off(t.gameObject);
 var mount=GameObject.Find("Wall demonstration mounting and accessories").transform;
 foreach(var t in mount.Cast<Transform>().Where(t=>t.name.StartsWith("MC4")||t.name=="Connector collar"||t.name=="Aluminium accessory rail"||t.name=="Rail hollow channel"||t.name=="Rail clamp"||t.name=="Clamp bolt").ToArray())Off(t.gameObject);
 foreach(var t in mount.Cast<Transform>().Where(t=>t.name=="Overhead demonstration PV module"||t.name=="PV wall bracket")){Undo.RecordObject(t,"Clear overhead module from storage cabinet");t.localPosition+=Vector3.right*.30f;}
 var accessories=new GameObject("Separated accessory samples").transform;accessories.SetParent(mount,false);
 for(int i=0;i<3;i++){
  float x=-1.97f+i*.28f;Box("Top clamp",new Vector3(x,1.62f,-.10f),new Vector3(.10f,.035f,.065f),metal,accessories);Box("Clamp bolt",new Vector3(x,1.67f,-.10f),new Vector3(.018f,.08f,.025f),metal,accessories);
  Box("MC4 connector sample",new Vector3(x,1.13f,-.10f),new Vector3(.045f,.15f,.045f),dark,accessories);
  Wire("Hanging accessory lead",new[]{new Vector3(x,1.45f,-.09f),new Vector3(x+.025f,1.3f,-.10f),new Vector3(x,1.20f,-.10f)},.012f,dark,accessories);
 }
 foreach(float x in new[]{-1.94f,-1.50f}){Box("Hollow rail sample",new Vector3(x,.75f,-.105f),new Vector3(.27f,.07f,.07f),metal,accessories);Box("Rail channel opening",new Vector3(x,.755f,-.143f),new Vector3(.23f,.027f,.004f),dark,accessories);}
 var coil=new Vector3[33];for(int i=0;i<33;i++){float a=i*Mathf.PI*2/32;coil[i]=new Vector3(-1.47f+Mathf.Cos(a)*.11f,1.43f+Mathf.Sin(a)*.11f,-.13f);}Wire("Coiled accessory sample",coil,.016f,dark,accessories);
 // Eliminate the doubled placeholder breakers inside the transparent disconnect boxes.
 var yellow=GameObject.Find("Right bank - six Sunny Island inverters").transform;
 foreach(var t in yellow.Cast<Transform>().Where(t=>t.name.StartsWith("Breaker ")).ToArray())Off(t.gameObject);
 // Raise charger onto the support above the battery lids and terminate final interconnects.
 var battery=GameObject.Find("Rear battery racks and test bench").transform;
 var charger=new GameObject("Charger assembly clearance").transform;charger.SetParent(battery,false);
 foreach(var t in battery.Cast<Transform>().Where(t=>t.name=="Red battery charger"||t.name=="Charger face"||t.name=="Charger handle"||t.name.StartsWith("Analog ")||t.name=="Scale graduation").Where(t=>t.localPosition.x<.6f).ToArray())Undo.SetTransformParent(t,charger,"Group charger fittings");
 charger.localPosition+=Vector3.up*.04f;
 foreach(var wire in battery.GetComponentsInChildren<LineRenderer>().Where(l=>l.name=="Battery interconnect")){
  var start=wire.GetPosition(0);if(start.x>.6f||start.x>-1.55f&&start.x<-1.4f)Off(wire.gameObject);
 }
 // Preserve the rear table and batteries as separate physical footprints with space from inverter feet.
 foreach(var t in battery.Cast<Transform>().Where(t=>t.localPosition.x>1.0f).ToArray()){Undo.RecordObject(t,"Rear bench side clearance");t.localPosition+=Vector3.left*.12f;}
 AssetDatabase.SaveAssets();EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
 return "Repaired safety cabinet, trainer/bin, facade intrusions, office frame/door, accessory duplicates, distribution breaker duplicates and rear bench clearance. Backup="+backup;
 }
}

