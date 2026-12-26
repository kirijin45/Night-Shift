using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 Transform head,pole,waterDisk;
 bool touching,working;
 Vector3 brushPoint,normal,toolRight;
 float draw,twist,brushTime,fxTime;
 readonly string[] toolModels={"","FlatMop","Scrubber","SweepHead","Scoop","MistBottle","RefuseSack","DustVac","WashPail"};
 void EquipCleaning(){
 int n=d.bag[selected];
 touching=working=false;head=pole=waterDisk=null;draw=twist=0;
 cargo.localPosition=Vector3.zero;cargo.localRotation=Quaternion.identity;
 if(n==0||heldCase)return;
 head=Model(toolModels[n],cargo,Vector3.zero);
 if(n==1||n==3||n==7){
 pole=Model("WashPole",cargo,Vector3.zero);
 if(n==7)Model("DustMotor",pole,new(0,.41f,0));
 if(n==1&&d.upgrades[2]){head.localScale=new(1.33f,1,1.3f);Model("Scrubber",head,new(.11f,.058f,0));}
 }
 if(n==8)waterDisk=Liquid(head);
 if(n==6)head.localScale=Vector3.one*(.46f+.078f*Wash.waste);
 }
 Transform Liquid(Transform t){
 return Block("Вода",new(0,.205f,0),new(.289f,.004f,.289f),water>5?"55b7cd":"855636",false,t,PrimitiveType.Cylinder).transform;
 }
 void Grasp(int side,Vector3 p,float curl=.83f,float twistAngle=64){
 StockPose(side,eye.transform.InverseTransformPoint(p),curl,twistAngle);
 }
 void AnimateTool(){
 if(!head)return;
 if(k.rKey.isPressed&&Tool!=1&&!touching)twist+=dt*114;
 draw=Mathf.MoveTowards(draw,1,dt*4);
 float lower=(1-Mathf.SmoothStep(0,1,draw))*.54f;
 float move=working?Mathf.Sin(brushTime*15):0;
 var cam=eye.transform;
 var right=cam.right;var up=cam.up;
 var focusPos=cam.TransformPoint(.244f,-.243f-lower+.012f*Mathf.Sin(swing),.525f);
 var rot=cam.rotation*Quaternion.Euler(0,twist,0);
 Vector3 grip=focusPos;
 if(pole){
 var pos=touching?brushPoint+normal*.007f:cam.TransformPoint(.09f,-.55f-lower,.989f);
 head.SetPositionAndRotation(pos,touching?Quaternion.LookRotation(Vector3.Cross(toolRight,normal),normal):cam.rotation);
 pole.position=pos+head.up*(Tool==1?.076f:.12f);
 var dir=(focusPos-pole.position).normalized;
 pole.rotation=Quaternion.FromToRotation(Vector3.up,dir);
 float span=Mathf.Clamp(Vector3.Distance(pole.position,focusPos),.54f,1.415f);
 grip=pole.position+dir*span;
 Grasp(-1,pole.position+dir*(span-.317f+.036f*move),.89f,84);
 }else{
 var p=focusPos;
 if(Tool==2||Tool==4){
 if(touching){
 p=brushPoint+normal*.009f;
 rot=Quaternion.LookRotation(Vector3.Cross(toolRight,normal),normal);
 }else rot*=Quaternion.Euler(-22,-15,0);
 head.SetPositionAndRotation(p,rot);
 grip=p+rot*(Tool==2?new Vector3(.026f,.055f,-.024f):new Vector3(0,.092f,-.244f));
 }else{
 if(Tool==5){
 focusPos+=cam.up*.128f-cam.right*.043f;
 if(touching)rot=Quaternion.LookRotation(brushPoint-focusPos,cam.up);
 p=focusPos-rot*Vector3.up*.17f-up*(working?.009f*move:0);
 grip=p+rot*new Vector3(.008f,.165f,0);
 }else{
 p=focusPos-rot*Vector3.up*(Tool==8?.44f:.39f*head.localScale.y);
 rot*=Quaternion.Euler(0,0,Mathf.Sin(swing)*4);
 }
 head.SetPositionAndRotation(p,rot);
 }
 Pose(0,new(-.261f,-.237f-lower,.374f),Quaternion.Euler(85,10,-8),.28f,dt);
 }
 Grasp(1,grip,Tool==5&&working?.98f:.79f,Tool==2?25:68);
 if(Tool==5){
 var index=knuckles[1,0,1];
 index.localRotation=Quaternion.Euler(working?48+move*18:13,0,0);
 }
 }
 void SuggestTool(SoilView s){
 int n=need[s.data.kind];
 if(s.data.swept)n=4;
 if((s.data.kind==6||s.data.kind==8)&&(s.data.soap<=0||Tool==n))n=5;
 int index=System.Array.IndexOf(d.bag,n);
 if(index<0)return;
 selected=index;Joy();
 }
 void Rinse(){
 if(water==0){Say("Вода грязная • смените у мойки на складе");return;}
 if(Wash.wet>.985f){Say("Насадка уже чистая");return;}
 StartFreight(Dip());
 }
 System.Collections.IEnumerator Dip(){
 var cam=eye.transform;
 var pail=Model("WashPail",cam,new(-.072f,-.92f,.728f));Liquid(pail);
 var pad=Model("FlatMop",cam,Vector3.zero);
 var rod=Model("WashPole",cam,Vector3.zero);
 cargo.gameObject.SetActive(false);
 yield return Tween(1.47f,u=>{
 float arc=Mathf.Sin(Mathf.PI*u);
 pail.localPosition=new(-.102f,-.99f+.43f*arc,.76f);
 pail.localRotation=Quaternion.Euler(-18,0,0);
 pad.localPosition=new(.27f-.375f*arc,-.18f-.205f*arc+.034f*Mathf.Sin(u*27),.72f);
 pad.localRotation=Quaternion.Euler(-21,0,65*arc);
 rod.localPosition=pad.localPosition;rod.localRotation=Quaternion.Euler(-39,0,-28);
 Grasp(-1,pail.TransformPoint(-.164f,.309f,0));Grasp(1,rod.TransformPoint(0,.285f,0));
 });
 Destroy(pad.gameObject);Destroy(rod.gameObject);Destroy(pail.gameObject);
 Wash.water=Mathf.Max(0,Wash.water-1);Wash.wet=1;Joy();Rub(1,P);
 Say("Швабра промыта • осталось "+water+" промываний");
 }
 void UseSink(){StartFreight(FillPail());}
 System.Collections.IEnumerator FillPail(){
 var pail=Model("WashPail",null,eye.transform.TransformPoint(0,-.7f,.76f));var fill=Liquid(pail);
 var start=pail.position;var end=sink+new Vector3(0,.88f,.061f);
 var stream=Block("Струя",sink+new Vector3(0,1.22f,.04f),new(.025f,.43f,.025f),"82d9eae2",false);
 cargo.gameObject.SetActive(false);Rub(5,end);
 yield return Tween(2,u=>{
 float a=Mathf.Clamp01(Mathf.Min(u,1-u)*4);
 pail.position=Vector3.Lerp(start,end,a)+Vector3.up*(.15f*Mathf.Sin(a*Mathf.PI));
 pail.rotation=Quaternion.Euler(0,0,-83*Mathf.Clamp01(1-Mathf.Abs(u-.24f)*6));
 stream.SetActive(u>.4f&&u<.76f);
 if(u>.3f){fill.GetComponent<Renderer>().sharedMaterial=Paint("55b7cd");fill.localPosition=Vector3.up*Mathf.Lerp(.04f,.22f,(u-.4f)*3);}
 Grasp(-1,pail.TransformPoint(.17f,.22f,0));Grasp(1,pail.TransformPoint(-.097f,.435f,0));
 });
 Destroy(stream);Destroy(pail.gameObject);Wash.water=10;Wash.wet=1;Joy();Say("Ведро наполнено • насадка чистая");
 }
 void DisposeWaste(){
 if(Wash.waste==0){Say("Пакет пуст");return;}
 StartFreight(ThrowSack());
 }
 System.Collections.IEnumerator ThrowSack(){
 cargo.gameObject.SetActive(false);
 var start=eye.transform.TransformPoint(.19f,-.69f,.59f);
 var bag=Model("RefuseSack",null,start);
 var lid=lids[usedBin];
 var target=new Vector3(12,1.53f,5+usedBin*2);
 yield return Tween(.38f,u=>{lid.localRotation=Quaternion.Euler(104*u,0,0);Grasp(-1,lid.TransformPoint(0,0,-1.51f));Grasp(1,bag.TransformPoint(0,.39f,0));});
 yield return Tween(.92f,u=>{
 bag.position=Vector3.Lerp(start,target,u)+Vector3.up*Mathf.Sin(Mathf.PI*u)*.82f;
 if(u<.61f){Grasp(1,bag.TransformPoint(0,.389f,0));Grasp(-1,bag.TransformPoint(-.14f,.19f,0));}
 });
 yield return Tween(.45f,u=>{bag.position=target-Vector3.up*(1.17f*u*u);lid.localRotation=Quaternion.Euler(104*(1-u*u),0,0);});
 Destroy(bag.gameObject);Wash.removed+=Wash.waste;Wash.waste=0;Joy();Tone(108,.23f,.31f,target);Say("Мусор вынесен • новый пакет");
 }

}
