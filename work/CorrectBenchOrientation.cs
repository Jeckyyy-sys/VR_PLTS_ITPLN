var s=UnityEngine.SceneManagement.SceneManager.GetActiveScene();if(UnityEditor.EditorApplication.isPlaying||s.name!="ITPLNCampusPLTS")throw new Exception("Campus edit mode required");if(GameObject.Find("Lengthwise right-wall test bench"))throw new Exception("Already applied");var backup="Backups/LayoutReview-20261123/BeforeLengthwiseBench-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+".unity";if(!UnityEditor.SceneManagement.EditorSceneManager.SaveScene(s,backup,true))throw new Exception("Backup failed");
var rack=GameObject.Find("Rear battery racks and test bench").transform;var top=rack.Find("Test bench wooden top");var root=GameObject.Find("Rear reference correction November29").transform;var bench=new GameObject("Lengthwise right-wall test bench").transform;bench.SetParent(root,false);bench.position=new Vector3(top.position.x,rack.position.y,top.position.z);UnityEditor.Undo.RegisterCreatedObjectUndo(bench.gameObject,"Lengthwise bench");
var parts=rack.Cast<Transform>().Where(t=>t.name=="Test bench wooden top"||t.name=="Test bench leg"||t.name=="Bench lower shelf"||t.name=="Yellow bench unit"||t.name.StartsWith("Bench unit")||t.name=="Unit carry handle"||t.name=="Bench ventilation slot"||((t.name.StartsWith("Analog")||t.name=="Scale graduation")&&t.localPosition.x>.9f)).ToArray();
foreach(var t in parts)UnityEditor.Undo.SetTransformParent(t,bench,"Keep apparatus with bench");
foreach(Transform t in bench){UnityEditor.Undo.RecordObject(t,"Set longitudinal bench dimensions");var p=t.localPosition;var scale=t.localScale;
 if(t.name=="Test bench wooden top"){scale.x=1.85f;scale.z=.72f;t.localScale=scale;}
 else if(t.name=="Bench lower shelf"){scale.x=1.8f;scale.z=.69f;t.localScale=scale;}
 else if(t.name=="Test bench leg"){p.x=p.x<0?-.86f:.86f;p.z=p.z<0?-.30f:.30f;t.localPosition=p;}
 else {p.x+=p.x<0?-.15f:.15f;t.localPosition=p;}
}
bench.position=new Vector3(.5f,rack.position.y,11.9f);bench.rotation=Quaternion.Euler(0,90,0);
var wall=GameObject.Find("Rear wall right of opening").transform;var bank=GameObject.Find("Right bank - six Sunny Island inverters").transform;var old=bank.position;var target=old;target.z=wall.position.z-.2f-3.25f*bank.lossyScale.x/2;UnityEditor.Undo.RecordObject(bank,"Extend inverter bank to rear corner");bank.position=target;var detail=GameObject.Find("Distribution switches behind covers").transform;UnityEditor.Undo.RecordObject(detail,"Keep distribution detail aligned");detail.position+=target-old;
// Rectify the photographed frames in texture coordinates using a subdivided projective mapping.
void Rectify(string name,Vector2 p0,Vector2 p1,Vector2 p2,Vector2 p3){var go=GameObject.Find(name);var mf=go.GetComponent<MeshFilter>();var bounds=mf.sharedMesh.bounds;float w=bounds.size.x,hgt=bounds.size.y;
 float dx1=p1.x-p2.x,dx2=p3.x-p2.x,dx3=p0.x-p1.x+p2.x-p3.x,dy1=p1.y-p2.y,dy2=p3.y-p2.y,dy3=p0.y-p1.y+p2.y-p3.y;
 float det=dx1*dy2-dx2*dy1;float g=(dx3*dy2-dx2*dy3)/det,h=(dx1*dy3-dx3*dy1)/det;float a=p1.x-p0.x+g*p1.x,b=p3.x-p0.x+h*p3.x,d=p1.y-p0.y+g*p1.y,e=p3.y-p0.y+h*p3.y;
 const int n=16;var v=new Vector3[(n+1)*(n+1)];var uv=new Vector2[v.Length];var tris=new System.Collections.Generic.List<int>();for(int y=0;y<=n;y++)for(int x=0;x<=n;x++){float u=x/(float)n,t=y/(float)n;int i=y*(n+1)+x;float den=g*u+h*t+1;v[i]=new Vector3((u-.5f)*w,(.5f-t)*hgt,0);uv[i]=new Vector2((a*u+b*t+p0.x)/den/1280f,1-(d*u+e*t+p0.y)/den/720f);if(x<n&&y<n){tris.AddRange(new[]{i,i+1,i+n+2,i,i+n+2,i+n+1});}}
 var mesh=new Mesh{name=name+" rectified"};mesh.vertices=v;mesh.uv=uv;mesh.triangles=tris.ToArray();mesh.RecalculateNormals();mesh.RecalculateBounds();UnityEditor.AssetDatabase.CreateAsset(mesh,"Assets/PLTS/InteriorReferenceCorrection/"+name+" rectified.asset");UnityEditor.Undo.RecordObject(mf,"Straighten photographed frame");mf.sharedMesh=mesh;UnityEditor.Undo.RecordObject(go.transform,"Level frame");go.transform.rotation=Quaternion.identity;
}
Rectify("Rear vision and mission notice",new Vector2(79,18),new Vector2(413,41),new Vector2(395,258),new Vector2(47,237));
Rectify("Faculty notice",new Vector2(426,115),new Vector2(640,132),new Vector2(632,275),new Vector2(414,259));
Rectify("Electrical programme notice",new Vector2(662,133),new Vector2(860,148),new Vector2(860,290),new Vector2(652,276));
Rectify("Quality policy notice",new Vector2(882,19),new Vector2(1078,31),new Vector2(1094,317),new Vector2(886,311));
UnityEditor.AssetDatabase.SaveAssets();UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(s);UnityEditor.SceneManagement.EditorSceneManager.SaveScene(s);return backup+"; bench faces left into room, bank rear edge="+(bank.position.z+3.25f*bank.lossyScale.x/2);
