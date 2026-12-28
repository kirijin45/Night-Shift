using UnityEngine;
using System.Collections;

public partial class GameManager {
 // Collision stays on the closed furniture. Only the viewpoint enters the cavity,
 // keeping the exit capsule on walkable ground even when another actor comes close.
 readonly Vector3[] coverDoors={new(-6.48f,0,2.52f),new(1,0,20.87f),new(-13.25f,0,21.49f)};
 readonly Vector3[] coverEyes={new(-6.48f,.54f,3.55f),new(1,1.52f,21.78f),new(-14.11f,1.52f,21.49f)};
 readonly float[] coverFacing={0,180,90};
 readonly Transform[] lockerHinges=new Transform[3];
 int ShelterId;
 Vector3 ShelterDoor=>coverDoors[ShelterId];
 Vector3 entryEye;
 Quaternion entryRot;
 float coverTime,peekYaw,peekPitch;

 void BuildTillCover(){
 Block("Каркас",new(-4.49f,.5f,3.55f),new(2.98f,1,.85f),"264e54");
 Block("Каркас",new(-6.966f,.5f,3.55f),new(.068f,1,.85f),"264e54");
 Block("Каркас",new(-6.48f,.893f,3.55f),new(.94f,.204f,.85f),"1e393c");
 Block("Каркас",new(-6.48f,.135f,3.947f),new(.94f,.27f,.052f),"1e393c");
 Block("Кант",new(-6.48f,.283f,3.947f),new(.94f,.026f,.055f),"718683");
 Block("Решётка",new(-6.48f,.718f,3.947f),new(.94f,.15f,.052f),"264e54");
 for(int i=0;i<5;i++)Block("Паз",new(-6.89f+i*.205f,.47f,3.947f),new(.015f,.35f,.036f),"314345");
 Block("Резиновый коврик",new(-6.48f,.012f,3.55f),new(.87f,.024f,.78f),"171d20");
 for(int i=0;i<11;i++)Block("Ребро",new(-6.48f,.024f,3.21f+.067f*i),new(.79f,.009f,.009f),"3b4544");
 Block("Предохранитель",new(-6.48f,.848f,3.115f),new(.91f,.055f,.029f),"af6037");
 for(int s=-1;s<2;s+=2)Block("Заклёпка",new(-6.48f+s*.4f,.848f,3.095f),new(.02f,.02f,.018f),"b7ada0");
 Prop("Под кассу",-6.48f,.495f,3.094f,.965f,.99f,.052f,"101518",()=>HideIn(0)).GetComponent<Renderer>().enabled=false;
 }
 void BuildLocker(int id){
 bool west=id==2;
 float w=west?1.47f:1,depth=west?.95f:1,h=west?2.26f:2.4f;
 var p=west?new Vector3(-14.34f,0,21.49f):new Vector3(1,0,22);
 Prop("Спрятаться в шкафу",p.x,h*.5f,p.z,west?depth:w,h,west?w:depth,"263d41",()=>HideIn(id)).GetComponent<Renderer>().enabled=false;
 var cabinet=Group("Шкафчик",p);
 cabinet.localEulerAngles=new(0,west?-90:0,0);
 string enamel=west?"405c58":"465d6e";
 void Part(string name,Vector3 c,Vector3 size,string color,Transform root=null){
 var piece=Block(name,c,size,color,false,root?root:cabinet);
 if(name is "Дверца" or "Край" or "Петля" or "Ручка")
 piece.GetComponent<Renderer>().sharedMaterial=Daylight("Metal",color,size.x,size.y);
 }
 Part("Стенка",new(0,h*.5f,depth*.5f-.02f),new(w,h,.04f),"172023");
 for(int s=-1;s<2;s+=2){
 Part("Рама",new(s*(w-.05f)*.5f,h*.5f,0),new(.05f,h,depth),"1e3238");
 Part("Полка",new(0,h*.5f+s*(h-.08f)*.5f,0),new(w,.08f,depth),"1e3238");
 }
 var hinge=lockerHinges[id]=Group("Петля",new(-w*.5f+.026f,0,-depth*.5f+.013f),cabinet);
 float span=w-.052f,mid=span*.5f;
 Part("Дверца",new(mid,.72f,0),new(span,1.28f,.028f),enamel,hinge);
 Part("Дверца",new(mid,(1.68f+h-.08f)*.5f,0),new(span,h-1.76f,.028f),enamel,hinge);
 for(int s=-1;s<2;s+=2){
 float strip=(span-.684f)*.5f;
 Part("Край",new(mid+s*(.342f+strip*.5f),1.52f,0),new(strip,.321f,.028f),enamel,hinge);
 Part("Петля",new(-.01f,1.13f+s*.68f,-.024f),new(.033f,.15f,.042f),"848680",hinge);
 Part("Упор",new(span-.086f,1.09f+s*.086f,-.039f),new(.035f,.023f,.066f),"b0ada1",hinge);
 }
 for(int i=-2;i<=2;i++){
 float y=1.52f+i*.08f;
 Part("Жалюзи",new(mid,y,0),new(.69f,.013f,.04f),"263839",hinge);
 Part("Кромка",new(mid,y+.006f,.018f),new(.69f,.003f,.006f),"788478",hinge);
 }
 Part("Ручка",new(span-.086f,1.09f,-.069f),new(.035f,.19f,.032f),"988e7c",hinge);
 Part("Табличка",new(mid,1.95f,-.018f),new(.27f,.119f,.012f),"c9b895",hinge);
 Label(west?"07":"03",new(mid,1.95f,-.026f),.078f,"17282a",0,hinge);
 }

 int NearestCover(Vector3 p){
 int index=0;
 for(int i=1;i<coverDoors.Length;i++)if((p-coverDoors[i]).sqrMagnitude<(p-coverDoors[index]).sqrMagnitude)index=i;
 return index;
 }
 void ResetShelter(Vector3 p){
 foreach(var hinge in lockerHinges)if(hinge)hinge.localRotation=Quaternion.identity;
 if(!d.hidden)return;
 // Also supports old saves where hiding only stored a flag.
 ShelterId=NearestCover(p);
 d.hidden=(p-ShelterDoor).sqrMagnitude<13;
 coverTime=1;peekYaw=peekPitch=0;
 }
 void Hide(){
 if(!d.hidden){HideIn(NearestCover(P));return;}
 d.hidden=false;
 if(lockerHinges[ShelterId])lockerHinges[ShelterId].localRotation=Quaternion.identity;
 Fx(ShelterId==0?"feet":"drawer",ShelterDoor+Vector3.up,.24f,3,.91f);
 hands.gameObject.SetActive(true);
 eye.transform.localPosition=Vector3.up*(body.height-.16f);
 eye.transform.localRotation=Quaternion.Euler(d.pitch,0,0);
 eye.fieldOfView=fov;
 hint="";
 }
 void HideIn(int id){
 if(d.hidden||heldCase||freightBusy||d.inside)return;
 if((coverDoors[id]-P).sqrMagnitude>8||id==0&&P.z>3.18f){
 Say(id==0?"Подойдите со стороны кассира":"Подойдите ближе к шкафчику",2);return;
 }
 NoteHiding(P);
 ShelterId=id;d.hidden=true;d.position=P;
 peekYaw=peekPitch=coverTime=0;
 entryEye=eye.transform.position;entryRot=eye.transform.rotation;
 vertical=0;velocity=Vector3.zero;working=false;touching=false;gesture=0;
 flash.enabled=false;hands.gameObject.SetActive(false);
 Fx(id==0?"feet":"creak",ShelterDoor+Vector3.up,.18f,3,1.32f);
 if(id!=0)Fx("drawer",ShelterDoor+Vector3.up,.18f,3,.83f,.47f);
 hint="E   Выйти из укрытия";
 }
 void ShelterView(){
 coverTime=Mathf.Min(1,coverTime+dt/.55f);
 float u=Mathf.SmoothStep(0,1,coverTime);
 Vector2 delta=testing?Vector2.zero:m.delta.ReadValue()*sensitivity;
 peekYaw=Mathf.Clamp(peekYaw+delta.x,-38,38);
 peekPitch=Mathf.Clamp(peekPitch-delta.y,-19,19);
 stamina=Mathf.Min(100,stamina+dt*8);
 hands.gameObject.SetActive(false);flash.enabled=false;
 if(lockerHinges[ShelterId])lockerHinges[ShelterId].localRotation=Quaternion.Euler(0,86*Mathf.Sin(coverTime*Mathf.PI),0);
 float breath=Mathf.Sin(Time.time*(2.5f+d.fear*.026f))*.004f;
 Vector3 inside=coverEyes[ShelterId]+Vector3.up*(breath+(ShelterId==0?0:.027f));
 var look=Quaternion.Euler(peekPitch,coverFacing[ShelterId]+peekYaw,0);
 eye.transform.SetPositionAndRotation(Vector3.Lerp(entryEye,inside,u),Quaternion.Slerp(entryRot,look,u));
 eye.fieldOfView=Mathf.Lerp(fov,Mathf.Clamp(fov,58,74),u);
 }
 IEnumerator ShelterChecks(){
 testing=true;Begin(true);Show("");spawnIn=8000;
 string[] shots={"TillCover","StaffCover","StockCover"};
 for(int i=0;i<3;i++){
 Teleport(coverDoors[i]+Vector3.up*.1f);d.yaw=i==2?-90:0;d.pitch=i==0?61:0;
 yield return null;yield return null;
 flash.enabled=true;
 Require(i!=0||AimingUnderTill(),"till shelter selectable during service");
 HideIn(i);yield return new WaitForSeconds(.71f);
 Require(d.hidden&&!flash.enabled&&!hands.gameObject.activeSelf&&Vector3.Distance(eye.transform.position,coverEyes[i])<.05f,"view inside "+shots[i]);
 Require(Vector3.Angle(eye.transform.forward,Quaternion.Euler(0,coverFacing[i],0)*Vector3.forward)<1,"sightline "+shots[i]);
 ScreenCapture.CaptureScreenshot(shots[i]+".png");yield return new WaitForSeconds(.22f);
 Hide();yield return null;
 Require(!d.hidden&&hands.gameObject.activeSelf&&Vector3.Distance(P,coverDoors[i])<.3f,"return from "+shots[i]);
 }
 Debug.Log("SHELTER TEST FINISHED");
 }
}
