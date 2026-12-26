using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 readonly string[] entityNames={"Безликий","Улыбающийся","Наблюдатель","Манекен","Двойник","Шахтник"};
 EntityRig hunter;Transform phantomPack;
 float voiceAt;
 EntityRig Figure(int n,Vector3 position){
 var root=Group(entityNames[n],position);var rig=root.gameObject.AddComponent<EntityRig>();
 rig.kind=n;rig.target=eye?eye.transform.position:Vector3.zero;
 rig.torso=Group("Грудная клетка",new(0,.91f,0),root);
 Model("NightCoat"+n,rig.torso,Vector3.zero);
 rig.face=Group("Череп",new(0,.658f,.012f),rig.torso);
 Model("NightFace"+n,rig.face,Vector3.zero);
 if(n==1)rig.smile=Model("Rictus",rig.face,Vector3.zero);
 string arm=n==3?"Ceramic":n==5?"Chitin":"Shadow";
 for(int i=0;i<2;i++){
 int s=i*2-1;
 var hip=rig.legs[i]=Group("Таз",new(.094f*s,.878f,0),root);
 var knee=rig.knees[i]=Group("Колено",new(0,-.41f,0),hip);
 var shoulder=rig.arms[i]=Group("Плечо",new(.212f*s,.413f,0),rig.torso);
 var elbow=rig.fore[i]=Group("Локоть",new(0,-.307f,0),shoulder);
 if(n==3||n==5){
 Model(arm+"A",hip,Vector3.zero).localScale=new(1.09f,1.31f,1.1f);
 Model(arm+"A",knee,Vector3.zero).localScale=new(1,1.23f,1);
 Block("Ступня",new(0,-.397f,.032f),new(.118f,.137f,.231f),n==3?"dbceb8":"2c242a",false,knee,PrimitiveType.Sphere);
 }else{Model("Thigh",hip,Vector3.zero);Model("Calf",knee,Vector3.zero);}
 if(n==4){
 Model("Upper",shoulder,Vector3.zero,0,"204649");Model("Lower",elbow,Vector3.zero,0,"204649");
 if(i==0)Model("Watch",elbow,new(0,-.135f,0));
 }else{
 Model(arm+"A",shoulder,Vector3.zero);Model(arm+"B",elbow,Vector3.zero);
 if(n==2||n==5)elbow.localScale=new(1,1.31f,1);
 }
 }
 root.localScale=n==0?new(1.09f,1.31f,1.08f):n==2?new(1.23f,1.56f,1.21f):n==1?new(.946f,1.109f,1):Vector3.one;
 return rig;
 }
 void Hunt(int kind,Vector3 pos){
 if(d.calm)return;
 if(runningRoute&&kind is 0 or 1 or 5)routeHunts++;
 if(beast){beast.gameObject.SetActive(false);Destroy(beast.gameObject);}
 if(NavMesh.SamplePosition(pos,out var sample,3,NavMesh.AllAreas))pos=sample.position;
 else if(NavMesh.SamplePosition(P,out sample,4,NavMesh.AllAreas))pos=sample.position;
 hunter=Figure(kind,pos);
 beast=hunter.agent=hunter.gameObject.AddComponent<NavMeshAgent>();
 beast.radius=.257f;beast.height=kind==5?1:1.75f;beast.angularSpeed=265;beast.stoppingDistance=.32f;beast.updateRotation=false;
 d.monster=kind;d.lastMonster=pos;d.attack=kind==4?65:52;N.phase=0;N.step=0;voiceAt=0;
 FacePlayer(hunter.transform);
 if(kind!=4)Voice(new[]{"faceless","smile","forest","doll","","vent"}[kind],4,pos+Vector3.up,true);
 }
 void FacePlayer(Transform t){
 var dir=Vector3.ProjectOnPlane(P-t.position,Vector3.up);if(dir.sqrMagnitude>.001f)t.forward=dir;
 }
 void Clear(){
 if(d.monster==3){if(effect!=37)N.slam=false;if(staticDoll)staticDoll.gameObject.SetActive(true);}
 if(beast){if(HasThreat)Recovery(Gap(14,7));beast.gameObject.SetActive(false);Destroy(beast.gameObject);}
 beast=null;hunter=null;d.monster=-1;d.attack=0;
 }
 bool Watching(Vector3 p){
 var v=eye.WorldToViewportPoint(p);return v.z>.01f&&v.x>.02f&&v.x<.98f&&v.y>.01f&&v.y<.99f&&!Physics.Linecast(eye.transform.position,p,FreightMask);
 }
 void CreatureTick(){
 if(!beast)return;
 int kind=d.monster;N.phase+=dt;d.attack-=dt;
 Vector3 here=d.lastMonster=beast.transform.position;
 float dist=(here-P).magnitude;
 bool seen=Watching(here+Vector3.up*(kind==5?.81f:1.53f));
 hunter.target=eye.transform.position;hunter.aggression=Mathf.Clamp01(N.phase/10);
 bool stop=d.hidden||d.inside!=(here.y< -4);
 float speed=1.62f;Vector3 goal=P;bool harmful=true;
 if(d.elapsed>=voiceAt){voiceAt=d.elapsed+ClockSpeed*Random.Range(3.2f,6.1f);ScareSound(41+kind,here,.59f);}
 if(!stop&&dist<8)d.fear+=dt*(seen?2.16f:1.45f);
 switch(kind){
 case 0:
 speed=N.phase<1.6f?.55f:Mathf.Min(4.36f,2.77f+N.phase*.24f);
 if(seen&&flash.enabled&&dist<11&&Vector3.Dot(eye.transform.forward,(here+Vector3.up*1.41f-eye.transform.position).normalized)>.91f){Clear();d.events++;Say("Безликий отступил от света");return;}
 break;
 case 1:
 stop|=seen;speed=N.phase<1.45f?.46f:4.08f;break;
 case 2:
 harmful=false;speed=.64f;goal=new(-4,0,-1.62f);
 if(!Live(4)){Solve(6);Clear();return;}
 if(dist<26)FacePlayer(beast.transform);
 if(N.phase>42||Vector3.Distance(here,goal)<1.2f){Breach();Clear();d.blackout=true;Trigger(2);return;}break;
 case 3:
 harmful=false;stop|=seen;hunter.still=seen;
 goal=N.phase<21?new(2,0,8.6f):new(0,0,.62f);speed=3.1f;
 if(N.phase>21&&Vector3.Distance(here,goal)<1)N.slam=true;
 break;
 case 4:
 harmful=false;if(d.locked){Solve(5);Clear();return;}
 goal=N.phase<17?new(-4.65f,0,2.52f):N.phase<31?new(-2,0,14):new(-2.2f,0,21.94f);
 speed=2.32f;hunter.work=N.phase<17&&(goal-here).magnitude<.8f;
 if(hunter.work&&!phantomPack){
 var pack=Pack(0,Vector3.zero);Dress(pack,0);
 phantomPack=pack.transform;phantomPack.SetParent(hunter.fore[1],false);
 phantomPack.localPosition=new(0,-.36f,.07f);phantomPack.localEulerAngles=new(90,0,90);
 }
 if(phantomPack)phantomPack.gameObject.SetActive(hunter.work);
 if(hunter.work&&N.step==0){N.step=1;Tone(1140,.13f,.61f,here);Say("Касса сканирует товар без вас");}
 if(N.phase>24&&N.step<2){N.step=2;Voice("double"+Hero,4,here);Say("Ваш голос у склада • «Сюда. Спускайся за мной»",6);}
 break;
 case 5:
 bool loud=velocity.magnitude>1.92f||working||m.leftButton.isPressed||d.radio;
 if(loud){N.noiseAt=d.radio?new(5,0,20):P;N.noise=d.elapsed+5;}
 if(d.elapsed<N.noise){goal=N.noiseAt;speed=3.37f;}
 else{speed=.92f;goal=new(Mathf.Sin(N.phase*.29f)*6,0,8.4f);}
 if(seen&&flash.enabled)stop=true;
 if(Live(0)&&N.phase>12&&!loud){Clear();d.events++;Say("Вентиляция стихла");return;}
 break;
 }
 if(beast.isOnNavMesh){
 beast.speed=Mathf.Min(5.35f,speed*(.86f+.15f*d.difficulty)*(d.upgrades[11]?.79f:1)*(harmful?Mathf.Lerp(.76f,1.12f,Pressure):1));beast.isStopped=stop;
 if(!stop){Walk(beast,goal);if(kind!=2&&beast.desiredVelocity.sqrMagnitude>.04f)beast.transform.forward=beast.desiredVelocity.normalized;}
 }
 if(harmful&&dist<1.17f&&!d.hidden&&!stop&&!Physics.Linecast(here+Vector3.up*.71f,P+Vector3.up*.71f,FreightMask)){if(stationed)LeaveOffice();JumpAt(kind);Breach();d.fear+=Mathf.Lerp(14,34,Pressure);Clear();}
 else if(d.attack<=0){if(d.rule==5||d.rule==7)Breach();else d.events++;Clear();}
 }

}
