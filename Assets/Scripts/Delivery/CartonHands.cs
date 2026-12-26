using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 const int FreightMask=Physics.DefaultRaycastLayers & ~(1<<3);
 Transform handProduct;
 float slice,inspectYaw;
 readonly Vector3 CarryPos=new(0,-.469f,.744f);
 readonly Vector3 SidePos=new(-.242f,-.5f,.729f);
 readonly Vector3 GripPos=new(.187f,-.206f,.52f);
 readonly Quaternion BoxTilt=Quaternion.Euler(-18,0,0);
 bool cutting;
 Shipment Parcel=>heldCase.data;
 void AttachCase(Carton v){
 v.data.held=true;v.data.berth=-1;v.PhysicsMode(false);
 v.transform.SetParent(eye.transform,false);v.transform.localPosition=unitHeld?SidePos:CarryPos;
 v.transform.localRotation=BoxTilt;
 cargo.gameObject.SetActive(false);slice=inspectYaw=0;cutting=false;
 if(unitHeld){MakeHeldUnit();handProduct.localPosition=GripPos;handProduct.localRotation=Quaternion.identity;}
 }
 void StartFreight(System.Collections.IEnumerator task){
 if(freightBusy)return;
 freightBusy=true;hint="";HideGhost();Time.timeScale=0;StartCoroutine(PlayFreight(task));
 }
 System.Collections.IEnumerator PlayFreight(System.Collections.IEnumerator task){
 try{yield return task;}
 finally{freightBusy=false;if(screen=="")Time.timeScale=1;}
 }
 void StockPose(int side,Vector3 tip,float grip,float twist=55){
 var rot=Quaternion.Euler(72,Mathf.Clamp((tip.x-side*.239f)*62,-42,42),0)*Quaternion.AngleAxis(-side*twist,Vector3.up);
 var point=hands.InverseTransformPoint(eye.transform.TransformPoint(tip));
 Pose((side+1)/2,point-rot*new Vector3(-.009f*side,.124f,.043f),rot,grip,Mathf.Min(.08f,Time.unscaledDeltaTime)*1.5f);
 }
 void Support(int side){
 var tip=heldCase.transform.TransformPoint(side*.238f,.132f,-.073f);
 StockPose(side,eye.transform.InverseTransformPoint(tip),.77f,78);
 }
 void TakeCase(Carton v){
 if(heldCase||!v.data.received||freightBusy)return;
 heldCase=v;carrying=v.data.sku;unitHeld=false;v.data.held=true;v.data.berth=-1;v.PhysicsMode(false);
 cargo.gameObject.SetActive(false);slice=inspectYaw=0;
 StartFreight(LiftCarton(v));
 }
 System.Collections.IEnumerator LiftCarton(Carton v){
 var t=v.transform;t.SetParent(eye.transform,true);var from=t.localPosition;var rot=t.localRotation;
 yield return Tween(.18f,u=>{Support(-1);Support(1);});
 Tone(145,.146f,.32f,P);
 yield return Tween(.48f,u=>{
 t.localPosition=Vector3.Lerp(from,CarryPos,u)+Vector3.up*.085f*Mathf.Sin(u*Mathf.PI);
 t.localRotation=Quaternion.Slerp(rot,BoxTilt,u);Support(-1);Support(1);
 });
 AttachCase(v);
 Say(Parcel.open?"E • взять упаковку     V • быстрая выкладка":"Удерживайте ЛКМ, чтобы разрезать ленту",3);
 }
 void CutTape(float delta){
 if(!knife)knife=Model("SafetyKnife",eye.transform,Vector3.zero);
 cutting=true;knife.gameObject.SetActive(true);slice=Mathf.Clamp01(slice+delta);
 heldCase.transform.localPosition=Vector3.Lerp(CarryPos,new Vector3(0,-.418f,.748f),Mathf.Clamp01(slice*5));
 heldCase.transform.localRotation=Quaternion.Euler(-30,0,0);
 var tip=heldCase.transform.TransformPoint(Mathf.Lerp(-.225f,.225f,slice),.372f,0);
 knife.position=tip+eye.transform.right*.113f+eye.transform.up*.012f;
 knife.rotation=eye.transform.rotation*Quaternion.Euler(-18,180,-14);
 var strip=heldCase.tape;
 if(slice<=delta)Tone(282,.38f,.37f,P);
 strip.localScale=new(Mathf.Max(.001f,1-slice)*tapeScale.x,tapeScale.y,tapeScale.z);
 strip.localPosition=new(slice*.229f,.36f,0);
 StockPose(1,eye.transform.InverseTransformPoint(knife.position),.88f,35);Support(-1);
 if(slice>=1)StartFreight(Unseal());
 }
 Vector3 tapeScale;
 System.Collections.IEnumerator Unseal(){
 cutting=false;knife.gameObject.SetActive(false);heldCase.tape.gameObject.SetActive(false);
 Tone(219,.165f,.37f,P);Tone(177,.145f,.35f,P,.42f);
 yield return Tween(.98f,u=>{
 heldCase.Fold(u);
 for(int j=0;j<2;j++){
 int n=u<.53f?j*2:j*2+1;
 var flap=heldCase.lid[n];
 var tip=flap.TransformPoint(u<.53f?-.11f:0,0,u<.53f?.123f:.083f);
 StockPose(j==0?-1:1,eye.transform.InverseTransformPoint(tip),.29f,32);
 }
 });
 Parcel.open=true;heldCase.Fold(1);slice=0;
 yield return Tween(.27f,u=>{heldCase.transform.localPosition=Vector3.Lerp(new(0,-.418f,.748f),CarryPos,u);
 heldCase.transform.localRotation=Quaternion.Lerp(Quaternion.Euler(-30,0,0),BoxTilt,u);Support(-1);Support(1);});
 Say("Коробка открыта • E взять товар • G поставить",3);
 }
 void MakeHeldUnit(){
 var current=heldCase.contents[Parcel.count-1];
 handProduct=Pack(carrying,Vector3.zero).transform;Dress(handProduct.gameObject,carrying);
 handProduct.SetParent(eye.transform,false);handProduct.SetPositionAndRotation(current.position,current.rotation);
 current.gameObject.SetActive(false);inspectYaw=0;
 }
 void GripPack(){
 var tip=handProduct.position+eye.transform.right*.037f+eye.transform.up*(goods[carrying].size.y*.41f)-eye.transform.forward*.018f;
 StockPose(1,eye.transform.InverseTransformPoint(tip),.68f,69);Support(-1);
 }
 System.Collections.IEnumerator Extract(){
 MakeHeldUnit();unitHeld=true;
 var from=handProduct.localPosition;var rot=handProduct.localRotation;
 yield return Tween(.18f,t=>GripPack());Fx("foil",P,.36f);
 yield return Tween(.44f,u=>{
 heldCase.transform.localPosition=Vector3.Lerp(CarryPos,SidePos,u);
 handProduct.localPosition=Vector3.Lerp(from,GripPos,u)+Vector3.up*Mathf.Sin(u*Mathf.PI)*.179f;
 handProduct.localRotation=Quaternion.Slerp(rot,Quaternion.identity,u);GripPack();
 });
 }
 System.Collections.IEnumerator PutBack(){
 var start=handProduct.localPosition;var rot=handProduct.localRotation;
 var dest=heldCase.contents[Parcel.count-1];
 yield return Tween(.42f,u=>{
 heldCase.transform.localPosition=Vector3.Lerp(SidePos,CarryPos,u);
 handProduct.localPosition=Vector3.Lerp(start,eye.transform.InverseTransformPoint(dest.position),u)+Vector3.up*Mathf.Sin(u*Mathf.PI)*.18f;
 handProduct.localRotation=Quaternion.Lerp(rot,BoxTilt,u);GripPack();
 });
 dest.gameObject.SetActive(true);Destroy(handProduct.gameObject);unitHeld=false;
 }
 void SetDown(){
 if(unitHeld){StartFreight(PutBack());return;}
 var dir=body.transform.forward;
 var probe=P+Vector3.up*1.55f+dir*.94f;
 if(Physics.Raycast(eye.transform.position,eye.transform.forward,out var surface,1.8f,FreightMask)&&surface.normal.y>.95f)probe=surface.point+Vector3.up*.2f;
 if(!Physics.Raycast(probe,Vector3.down,out var hit,2.1f,FreightMask)||hit.normal.y<.96f||hit.collider.GetComponent<Carton>()||hit.collider.name=="Реестр поставок"){Say("Нужна свободная ровная поверхность");return;}
 var p=hit.point+Vector3.up*.015f;
 if(hit.collider.name=="Упаковочный стол"){p.z=bench.z;p.x=Mathf.Clamp(p.x,bench.x-.65f,bench.x+.65f);}
 if(Vector3.ProjectOnPlane(p-P,Vector3.up).magnitude<.62f||Physics.CheckBox(p+Vector3.up*.19f,new(.255f,.175f,.19f),body.transform.rotation,FreightMask,QueryTriggerInteraction.Ignore)||Physics.Linecast(eye.transform.position,p+Vector3.up*.25f,FreightMask)){Say("Нет места • отойдите от препятствия");return;}
 StartFreight(LowerBox(p));
 }
 System.Collections.IEnumerator LowerBox(Vector3 position){
 var v=heldCase;var t=v.transform;t.SetParent(null,true);
 var from=t.position;var rot=t.rotation;
 yield return Tween(.45f,u=>{
 t.position=Vector3.Lerp(from,position,u)+Vector3.up*.071f*Mathf.Sin(u*Mathf.PI);
 t.rotation=Quaternion.Slerp(rot,body.transform.rotation,u);Support(-1);Support(1);
 });
 Parcel.held=false;Parcel.position=t.position;Parcel.yaw=t.eulerAngles.y;
 v.PhysicsMode(true);Tone(123,.17f,.36f,P);FreeHands();
 }
 void FreeHands(){
 heldCase=null;carrying=-1;unitHeld=false;slice=0;cutting=false;HideGhost();Joy();
 }

}
