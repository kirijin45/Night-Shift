using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 Transform[] wrists=new Transform[2];
 Transform[,,] knuckles=new Transform[2,5,3];
 float gesture,torchLift;
 Transform patrolLight;
 void MakeHands(){
 patrolLight=Model("PatrolLight",hands,Vector3.zero);patrolLight.gameObject.SetActive(false);
 for(int h=0;h<2;h++){
 int s=h*2-1;
 var w=wrists[h]=Group("Кисть",Vector3.zero,hands);
 w.localScale=new(s,1,1);
 Model("CashierArm",w,Vector3.zero,0,null,"c68b69");
 if(h==0){
 Model("FieldWatch",w,Vector3.zero);
 watch=Label("22:00",new(0,-.091f,-.0722f),.012f,"7efcd2",0,w);
 watch.transform.localScale=new(-1,1,1);
 }
 for(int j=0;j<5;j++){
 var parent=w;
 for(int a=0;a<3;a++){
 bool thumb=j==4;
 var p=a>0?new Vector3(0,a==1?.035f:.024f,0):thumb?new Vector3(-.038f,.049f,.015f):new Vector3((j-1.5f)*.021f,j==3?.097f:j==1?.11f:.106f,.001f);
 var pivot=knuckles[h,j,a]=Group("Фаланга",p,parent);
 Model(a==0?"FirstJoint":a==1?"MiddleJoint":"Fingertip",pivot,Vector3.zero,0,null,"c68b69");
 if(a==0)pivot.localScale=thumb?new(1.25f,.957f,1.19f):j==3?new(.815f,.793f,.86f):j==1?new(1,1.06f,1):j==2?new(.95f,1.012f,.97f):new(1,.964f,1);
 parent=pivot;
 }
 }
 }
 RestPose();
 }
 // Wrist space is shared by both hands. The fingers extend along +Y and close towards +Z.
 // The left side is reflected by its parent only. Curl is always positive.
 Quaternion Flex(int j,int joint,float curl){
 float c=Mathf.Clamp01(curl);
 if(j==4){
 if(joint==0)return Quaternion.Euler(12+28*c,17+33*c,44-29*c);
 return Quaternion.Euler(6+9*c,0,joint==1?-18-35*c:-7-26*c);
 }
 float bend=joint==0?4+c*(51+3*j)+j*2:joint==1?5+c*(74+j*3)+j:3+42*c+j;
 return Quaternion.Euler(bend,0,joint==0?(1.5f-j)*(4-c*3):0);
 }
 void Pose(int h,Vector3 p,Quaternion rotation,float curl,float dtPose){
 var w=wrists[h];float f=1-Mathf.Exp(-dtPose*18);
 w.localPosition=Vector3.Lerp(w.localPosition,p,f);w.localRotation=Quaternion.Slerp(w.localRotation,rotation,f);
 for(int j=0;j<5;j++)for(int a=0;a<3;a++){
 var t=knuckles[h,j,a];
 t.localRotation=Quaternion.Slerp(t.localRotation,Flex(j,a,curl),f);
 }
 }
 void RestPose(){
 for(int h=0;h<2;h++){int s=h*2-1;Pose(h,new(.224f*s,h==0?-.159f:-.179f,.428f),Quaternion.Euler(82,-s*14,0)*Quaternion.AngleAxis(-s*(h==0?7:16),Vector3.up),.16f,1);}
 }
 void FlashlightPose(){
 if(!patrolLight)return;
 bool draw=flash.enabled&&Tool==0&&!heldCase&&!scanning&&!paying&&!stationed&&!freightBusy&&screen==""&&!finale;
 torchLift=Mathf.MoveTowards(torchLift,draw?1:0,Time.unscaledDeltaTime*4.2f);
 bool shown=(draw||(!flash.enabled&&torchLift>.001f&&Tool==0&&!heldCase&&screen==""&&!stationed&&!freightBusy))&&hands.gameObject.activeInHierarchy;
 patrolLight.gameObject.SetActive(shown);
 if(!shown){flash.transform.localPosition=Vector3.zero;flash.transform.localRotation=Quaternion.identity;return;}
 float u=Mathf.SmoothStep(0,1,torchLift);
 Vector3 grip=new(.179f+.012f*Mathf.Sin(swing*.42f),-.064f-(1-u)*.424f,.486f);
 var aim=Quaternion.LookRotation(new Vector3(0,0,4.7f)-grip,Vector3.up);
 patrolLight.localPosition=grip;patrolLight.localRotation=aim*Quaternion.Euler(90,0,0);
 var wrist=aim*Quaternion.Euler(74,-44,0)*Quaternion.AngleAxis(-44,Vector3.up);
 Pose(1,grip-wrist*new Vector3(-.003f,.103f,.051f),wrist,.86f,Time.unscaledDeltaTime*3);
 flash.transform.SetPositionAndRotation(patrolLight.TransformPoint(0,.137f,0),hands.rotation*aim);
 }
 void AnimateHands(){
 if(heldCase){
 if(cutting)return;
 if(unitHeld)GripPack();else{Support(-1);Support(1);}
 return;
 }
 gesture=Mathf.MoveTowards(gesture,0,dt*3.4f);
 float reach=Mathf.Sin(gesture*Mathf.PI);
 if(Tool>0){AnimateTool();return;}
 for(int h=0;h<2;h++){
 if(h==1&&flash.enabled)continue;
 int s=h*2-1;float wave=Mathf.Sin(swing*.5f)*Mathf.Min(1,velocity.magnitude*.26f)*s;
 var p=new Vector3(.224f*s,(h==0?-.159f:-.179f)+.017f*wave,.428f+.036f*wave);
 var rot=Quaternion.Euler(82+wave*4,-s*14,0)*Quaternion.AngleAxis(-s*((h==0?7:16)+4*wave),Vector3.up);float bend=.16f+wave*.041f;
 if(h==1){p+=new Vector3(-.125f,.1f,.19f)*reach;bend+=reach*.41f;}
 Pose(h,p,rot,bend,dt);
 }
 
 }
 void ScanPose(float step){
 Pose(0,new(-.305f,-.245f,.495f),Quaternion.Euler(81,19,0)*Quaternion.AngleAxis(20,Vector3.up),.18f,step);
 Vector3 pos=new(.309f,-.231f,.497f);float grip=.22f;
 if(picked){
 var local=hands.InverseTransformPoint(picked.transform.position);
 var orientation=Quaternion.Euler(78,-22,0)*Quaternion.AngleAxis(-72,Vector3.up);
 pos=local-orientation*new Vector3(-.012f,.116f,.083f);
 Pose(1,pos,orientation,.53f,step*1.7f);return;
 }
 else if(Time.unscaledTime<beepUntil){pos=hands.InverseTransformPoint(lens+new Vector3(-.154f,.146f,-.104f));grip=.04f;}
 Pose(1,pos,Quaternion.Euler(64,Mathf.Lerp(-34,4,Mathf.InverseLerp(.05f,.85f,pos.x)),0)*Quaternion.AngleAxis(-41,Vector3.up),grip,step);
 }

}
