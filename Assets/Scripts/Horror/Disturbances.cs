using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {


 Transform scenery,poster,tv,ventCover,hatch,mirrorVisitor;
 Transform staticDoll,shadow,car,cart,wetTrail,shaft,storageDoor,stockDoor;
 TextMesh warning,tvLine,wallClock;
 Camera mirrorEye;
 RenderTexture reflection;
 Material mirrorMat;
 float mirrorAt;
 bool MirrorScene=>effect==3;
 void InitEffects(){
 scenery=Group("Ночные события",Vector3.zero);
 poster=Group("Реклама",new(2.44f,2.95f,15.77f));
 Block("Плакат",Vector3.zero,new(2.54f,1.08f,.04f),"aa3429",false,poster);
 warning=Label("ОТКРЫТО 24 / 7",new(0,0,-.04f),.21f,"ffdb98",0,poster);
 Block("Часы",new(-4.3f,2.96f,15.77f),new(1.33f,.56f,.095f),"15262a");
 wallClock=Label("22:00",new(-4.3f,2.96f,15.7f),.32f,"ffb067");
 tv=Group("Телевизор",new(-1.88f,2.91f,15.69f));
 Block("Корпус",Vector3.zero,new(1.98f,1.03f,.32f),"161f24",false,tv);
 Block("Экран",new(0,0,-.169f),new(1.844f,.915f,.025f),"0b1115",false,tv);
 tvLine=Label("",new(0,0,-.21f),.141f,"f1e5d1",0,tv);
 ventCover=Model("Grate",null,new(2,3.737f,8));
 for(int i=0;i<5;i++)Block("Воздуховод",new(2,3.67f,9.5f+i*1.72f),new(.62f,.22f,1.712f),"536067");
 hatch=Group("Дверь подвала",new(-2.55f,0,22.58f));
 Block("Полотно",new(.75f,1.2f,0),new(1.52f,2.42f,.072f),"5b3e31",false,hatch);
 for(int i=0;i<7;i++)Block("Ребро",new(.131f+i*.197f,1.2f,-.044f),new(.017f,2.36f,.023f),"403027",false,hatch);
 Block("Ручка",new(1.34f,1.13f,-.12f),new(.06f,.34f,.08f),"dcac68",false,hatch);
 storageDoor=Gate(-6);stockDoor=Gate(6);
 staticDoll=Figure(3,new(-9.31f,.01f,9.44f)).transform;
 staticDoll.GetComponent<EntityRig>().still=true;staticDoll.localEulerAngles=new(0,124,0);
 Block("Подставка",new(-9.31f,.036f,9.44f),new(.686f,.069f,.686f),"253137");
 }
 Transform Gate(float x){
 var t=Group("Аварийная решётка",new(x,0,16));
 for(int i=0;i<10;i++)Block("Ламель",new(0,.122f+i*.245f,0),new(2.39f,.232f,.09f),"3b555a",false,t);
 var b=t.gameObject.AddComponent<BoxCollider>();b.size=new(2.38f,2.45f,.13f);b.center=Vector3.up*1.22f;
 var cut=t.gameObject.AddComponent<NavMeshObstacle>();cut.carving=true;cut.center=b.center;cut.size=b.size;
 t.gameObject.SetActive(false);return t;
 }
 void MakeMirror(){
 eye.cullingMask&=~(1<<27);
 mirrorEye=Group("Отражение",new(-5,1.55f,3.701f)).gameObject.AddComponent<Camera>();
 mirrorEye.enabled=false;mirrorEye.fieldOfView=58;mirrorEye.farClipPlane=18;mirrorEye.nearClipPlane=.115f;
 mirrorEye.cullingMask&=~((1<<26)|(1<<29)|(1<<28));
 reflection=new RenderTexture(512,320,16);mirrorEye.targetTexture=reflection;
 var frame=Group("Обзорное зеркало",new(-6.48f,1.916f,3.768f));
 Block("Окантовка",Vector3.zero,new(.931f,.608f,.056f),"202a34",false,frame);
 Block("Стойка",new(0,-.482f,0),new(.046f,.89f,.045f),"253539",false,frame);
 var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.GetComponent<Collider>().enabled=false;
 q.transform.SetParent(frame,false);q.transform.localPosition=Vector3.back*.035f;q.transform.localScale=new(.874f,.554f,1);
 mirrorMat=new Material(Resources.Load<Shader>("CounterMirror"));mirrorMat.mainTexture=reflection;q.GetComponent<Renderer>().sharedMaterial=mirrorMat;
 Label("ЗЕРКАЛО",new(0,-.347f,-.04f),.073f,"fff0bc",0,frame);
 mirrorVisitor=Figure(2,new(-3.74f,0,5.82f)).transform;
 mirrorVisitor.forward=new Vector3(-1.26f,0,-2.12f);
 mirrorVisitor.GetComponent<EntityRig>().target=mirrorEye.transform.position;
 LayerTree(mirrorVisitor,27);mirrorVisitor.gameObject.SetActive(false);
 foreach(var lens in lenses)lens.cullingMask&=~(1<<27);
 }
 void LayerTree(Transform t,int layer){foreach(var child in t.GetComponentsInChildren<Transform>(true))child.gameObject.layer=layer;}
 void ReflectionTick(){
 wallClock.text=Clock;
 mirrorEye.enabled=Time.time>=mirrorAt&&(P-new Vector3(-5,0,3)).sqrMagnitude<72;
 if(mirrorEye.enabled)mirrorAt=Time.time+.083f;
 }
 void DropStock(){
 int id=Pick();if(id<0)return;
 float best=float.MaxValue;
 for(int i=0;i<113;i++){
 if(d.stock[i]==0||Rack(i)>=10)continue;
 Vector3 p=packs[i,0].transform.position;
 float score=Vector3.Distance(P,p)+(Watching(p+Vector3.back*.23f)?0:7)-p.y*.48f;
 if(score<best){best=score;id=i;}
 }
 N.fall=id;N.source=packs[id,Oldest(id)].transform.position;RemoveOldest(id);
 }
 void ClearVisuals(){
 foreach(Transform t in scenery){t.gameObject.SetActive(false);Destroy(t.gameObject);}
 if(mirrorVisitor)mirrorVisitor.gameObject.SetActive(false);
 if(staticDoll)staticDoll.gameObject.SetActive(true);
 warning.text="ОТКРЫТО 24 / 7";tvLine.text="";
 poster.GetChild(0).GetComponent<Renderer>().sharedMaterial=Paint("aa3429");
 tv.GetChild(1).GetComponent<Renderer>().sharedMaterial=Paint("0b1115");
 storageDoor.gameObject.SetActive(false);stockDoor.gameObject.SetActive(false);
 ventCover.localRotation=Quaternion.identity;hatch.localRotation=Quaternion.identity;
 foreach(var a in actors)if(a)foreach(var r in a.GetComponentsInChildren<Renderer>(true))r.enabled=true;
 foreach(var l in lights)if(l&&l!=moon)l.color=lightDefaults[l];
 if(shutter)shutter.localRotation=Quaternion.identity;
 }
 void CancelEffect(){
 if(effect<=0)return;
 ClearVisuals();if(effect==37)N.slam=false;if(effect==36)N.call=false;N.active=0;
 }
 void BuildEffect(){
 switch(effect){
 case 1:staticDoll.gameObject.SetActive(false);break;
 case 2:
 if(N.fall>=0){
 var pack=Pack(N.fall,N.source+Vector3.back*.24f);Dress(pack,N.fall);pack.transform.SetParent(scenery,true);
 var col=pack.AddComponent<BoxCollider>();col.size=goods[N.fall].size;col.center=Vector3.up*col.size.y*.5f;
 var rb=pack.AddComponent<Rigidbody>();rb.linearVelocity=new(.24f,.27f,-1.65f);rb.angularVelocity=new(4,1,1);rb.collisionDetectionMode=CollisionDetectionMode.ContinuousDynamic;
 Tone(136,.19f,.42f,pack.transform.position,.46f);
 }break;
 case 3:mirrorVisitor.gameObject.SetActive(true);break;
 case 4:shadow=Figure(2,new(2.82f,0,-1.07f)).transform;shadow.SetParent(scenery,true);shadow.GetComponent<EntityRig>().still=true;break;
 case 5:foreach(var a in actors)if(a)foreach(var r in a.GetComponentsInChildren<Renderer>())r.enabled=false;break;
 case 7:wetTrail=Group("Влага",Vector3.zero,scenery);N.trail=0;break;
 case 8:
 poster.GetChild(0).GetComponent<Renderer>().sharedMaterial=Paint("101115");
 warning.text="СМЕНА НЕ КОНЧИТСЯ";
 for(int i=-1;i<=1;i+=2){Block("Взгляд",new(i*.32f,.298f,-.049f),new(.234f,.114f,.02f),"+e5b469",false,posterImage());
 Block("Зрачок",new(i*.32f,.298f,-.062f),new(.059f,.11f,.02f),"050409",false,posterImage());}break;
 case 16:tv.GetChild(1).GetComponent<Renderer>().sharedMaterial=Paint("+596e65");break;
 case 18:cart=Group("Стул",new(4.5f,0,18.42f),scenery);Block("Сиденье",new(0,.52f,0),new(.5f,.069f,.5f),"882d24",false,cart);
 Block("Спинка",new(0,.84f,.22f),new(.49f,.65f,.059f),"882d24",false,cart);
 for(int i=0;i<4;i++)Block("Нога",new(i%2*.42f-.21f,.252f,i/2*.42f-.21f),new(.045f,.51f,.045f),"758080",false,cart);break;
 case 32:if(d.monster==5)break;shaft=Figure(5,new(2,3.97f,12)).transform;shaft.SetParent(scenery,true);shaft.localEulerAngles=new(0,180,180);break;
 case 34:foreach(var l in lights)if(l!=moon)l.color=Hue("ff1912");break;
 case 35:case 40:
 car=Motor(0,new(3,0,-19),0);car.SetParent(scenery,true);if(effect==40)LayerTree(car,29);break;
 case 39:
 for(int i=0;i<3;i++){
 var p=new Vector3(-5.41f+i*4,.99f,i==1?10:8.42f);
 if(Vector3.Distance(P,p)<2)p.x+=1.36f;
 var t=Block("Ложный проход",p,new(.53f,1.98f,3.65f),"315358",false,scenery);
 t.GetComponent<Collider>().enabled=true;
 var cut=t.AddComponent<NavMeshObstacle>();cut.size=Vector3.one;cut.carving=true;
 for(int j=0;j<4;j++)Block("Полка",new(0,j*.244f-.39f,0),new(1.64f,.035f,.99f),"beb59a",false,t.transform);
 for(int j=0;j<18;j++)Block("Запас",new(j%2==0?.64f:-.64f,-.306f+j/6*.24f,-.366f+j%6*.14f),new(.183f,.135f,.079f),"8e3f36",false,t.transform);
 }break;
 }
 }
 Transform posterImage()=>Group("Печать",poster.position,scenery);
 void EffectTick(){
 float t=d.elapsed-N.start;
 switch(effect){
 case 7:
 if(N.trail<9&&t>N.trail*.59f){
 int i=N.trail++;var p=new Vector3(.136f*(i%2*2-1),.012f,.51f+i*.503f);
 var mark=Group("Мокрый след",p,wetTrail);mark.localEulerAngles=new(0,i%2==0?-9:9,0);
 for(int j=0;j<6;j++)Block("Протектор",new(0,0,.038f*j),new(.105f,.006f,.029f),"3a555eaf",false,mark);
 Tone(109,.14f,.38f,p);
 }break;
 case 16:tvLine.text=Mathf.Sin(t*13)>.75f?"▥ ▥ ▥ ▥ ▥":"ЭФИР    /    "+Clock+"\nМЫ ЗАКРЫТЫ";break;
 case 18:cart.position=new(4.5f+Mathf.SmoothStep(0,1.6f,t/3),0,18.42f);break;
 case 32:
 ventCover.localRotation=Quaternion.Euler(Mathf.SmoothStep(0,87,(t-2)/2),0,0);
 if(shaft){
 float drop=Mathf.Clamp01((t-4.25f)/1.05f);
 shaft.localRotation=Quaternion.Euler(0,180,180*Mathf.SmoothStep(1,0,drop));
 shaft.position=new(2,3.97f-Mathf.SmoothStep(0,.69f,(t-3)/1.25f)-3.28f*drop*drop,Mathf.Lerp(12,8,t/2.5f));
 shaft.GetComponent<EntityRig>().climbing=true;shaft.GetComponent<EntityRig>().target=P;
 if(t>5.3f){shaft.gameObject.SetActive(false);shaft=null;Hunt(5,new(2,0,8));N.noiseAt=P;N.noise=d.elapsed+2;}}
 break;
 case 33:shutter.localRotation=Quaternion.Euler(0,0,t<5?Mathf.Sin(t*48)*1.14f:0);break;
 case 35:case 40:car.position=new(3,0,Mathf.SmoothStep(-19,-8,(effect==40?t%9:t)/5));break;
 case 36:hatch.localRotation=Quaternion.Euler(0,Mathf.SmoothStep(0,94,t/3),0);break;
 case 37:
 foreach(var door in new[]{storageDoor,stockDoor})if(!door.gameObject.activeSelf&&(Mathf.Abs(P.z-16)>.57f||Mathf.Abs(P.x-door.position.x)>1.65f))door.gameObject.SetActive(true);break;
 }
 }
}