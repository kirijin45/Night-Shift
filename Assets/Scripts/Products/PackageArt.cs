using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 Material labelStock;
 readonly Dictionary<int,Mesh> wraps=new();
 Mesh Wrapper(int id){
 if(wraps.TryGetValue(id,out var mesh))return mesh;
 Vector3 size=goods[id].size;
 bool round=id<6||id>=10&&id<18||id>=40&&id<56||id==83||id==85||id>=90&&id<94;
 bool neck=round&&(id<6||id>=50&&id<56||id>=83);
 var vertices=new List<Vector3>();var uv=new List<Vector2>();var ix=new List<int>();
 void Strip(float x,float z,float u){
 int first=vertices.Count;
 float left=(id%16+.048f+.904f*u)/16;
 vertices.Add(new(x,.067f*size.y,z));vertices.Add(new(x,(neck?.748f:.928f)*size.y,z));
 uv.Add(new(left,1-(id/16+.975f)/8));uv.Add(new(left,1-(id/16+.025f)/8));
 if(first==0)return;
 ix.AddRange(new[]{first-2,first-1,first,first,first-1,first+1});
 }
 // Imported 24-sided bottles have vertices at half-segment angles.
 float gap=round?.00163f:.00082f;
 float width=size.x*.5f+gap,depth=size.z*.5f+gap;
 if(round){
 for(int i=-12;i<=12;i++){
 float a=(i+.5f)*Mathf.PI/12;Strip(Mathf.Sin(a)*width,-Mathf.Cos(a)*depth,Mathf.Clamp01(.5f+(i+.5f)/10f));
 }
 }else{
 Strip(-width,depth,0);Strip(-width,-depth,0);Strip(-width+.001f,-depth,0);
 Strip(width-.001f,-depth,1);Strip(width,-depth,1);Strip(width,depth,1);
 }
 mesh=new Mesh{name="Этикетка "+goods[id].title};mesh.SetVertices(vertices);mesh.SetUVs(0,uv);mesh.SetTriangles(ix,0);mesh.RecalculateNormals();
 wraps[id]=mesh;return mesh;
 }
 void Dress(GameObject pack,int id){
 if(!labelStock){
 labelStock=new Material(surface);labelStock.SetTexture("_BaseMap",Resources.Load<Texture2D>("Merch"));
 labelStock.color=Color.white;labelStock.SetFloat("_Smoothness",.34f);labelStock.enableInstancing=true;
 }
 var panel=Group("Марка",Vector3.zero,pack.transform);
 panel.localScale=Vector3.one/pack.transform.localScale.x;
 panel.gameObject.AddComponent<MeshFilter>().sharedMesh=Wrapper(id);
 var r=panel.gameObject.AddComponent<MeshRenderer>();r.sharedMaterial=labelStock;
 r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 }

}
