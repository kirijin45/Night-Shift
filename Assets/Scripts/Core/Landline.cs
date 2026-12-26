using UnityEngine;
using System.Collections;
public partial class GameManager {
 readonly string[] callsAfterDark={
 "Алло? Скажите, у вас там сейчас дождь? А почему у меня в трубке слышно, как вы дышите?",
 "Девушка с пятой камеры… Попросите её отойти. Я за ней уже час стою.",
 "Я у вас ключи оставил. Под кассой. Нащупали? Это моя рука.",
 "Вы ему не улыбайтесь. Он потом весь вечер будет у вас под дверью.",
 "Не включайте свет. Я почти дошла до выхода. Ещё два шага.",
 "Третий монитор погас? Слава богу. Можно моргнуть.",
 "Илья, ну хватит уже. Я твою подпись узнаю. Дай мне поговорить с тем, кто рядом.",
 "Последний автобус ушёл. А тот, что сейчас подъедет… Не садитесь в него.",
 "Это со склада. Откройте подвал, пожалуйста. Код — ноль, три, три, три.",
 "Вы тоже это слышите? Я остановился… А шаги идут.",
 "Я сейчас у кассы. Я держу трубку в правой руке. А вы тогда где?",
 "Сколько у вас проходов? Посчитайте ещё раз. Только медленно.",
 "Вера? Это я, Лида. У меня получилось дозвониться. Не давай им договор.",
 "Тихо. Сейчас на том конце положат трубку. А я останусь здесь. С вами."
 };
 const int ManagerCall=15;
 Transform receiver,phoneLamp;
 Vector3 hook,viewHome;
 Quaternion hookRot,viewRot;
 LineRenderer wire;
 readonly Vector3[] loops=new Vector3[134];
 AudioSource bell;
 bool lifting,onPhone,oldFlash,oldTool,oldHands;
 float fadeCall,oldFov;
 int caller;
 bool Ringing=>N!=null&&N.ringing!=0;
 IEnumerator LineChecks(){
 testing=true;Begin(false);Show("");spawnIn=8000;d.elapsed=29;
 yield return null;yield return null;
 Require(N.ringing==ManagerCall&&bell.isPlaying,"automatic incoming call");
 ScreenCapture.CaptureScreenshot("Incoming.png");
 yield return new WaitForSecondsRealtime(.32f);
 d.elapsed=N.ringEnd+.01f;CheckLine();
 Require(!Ringing&&!bell.isPlaying&&d.broken==0,"unanswered call expires");
 d.elapsed=337;CheckLine();Require(N.ringing==1,"first night horror call");
 for(int n=0;n<14;n++)Require(russian.Has("nightline"+n)&&callsAfterDark[n].Length>10,"creepy line "+n);
 var before=P;Phone();
 while(lifting&&Vector3.Distance(receiver.position,hook)<.05f)yield return null;
 ScreenCapture.CaptureScreenshot("PickUp.png");
 while(lifting)yield return null;
 Require(onPhone&&!Ringing&&screen=="Телефон"&&talk.clip.name=="nightline0","answered strange call");
 Require(Vector3.Distance(receiver.position,wrists[1].position)<.125f&&Vector3.Distance(hook,receiver.position)>.23f,"receiver in right hand");
 yield return new WaitForSecondsRealtime(.39f);ScreenCapture.CaptureScreenshot("NightCaller.png");
 yield return new WaitForSecondsRealtime(.4f);Show("");
 while(lifting)yield return null;
 Require(Vector3.Distance(P,before)<.05f,"player remains in place");
 Require(!onPhone&&!Speaking&&screen=="","end conversation");
 Require(Vector3.Distance(receiver.position,hook)<.001f,"return handset to cradle");
 d.elapsed=1230;int old=d.broken;Ring(11);Phone();while(lifting)yield return null;
 Require(d.broken==old+1,"forbidden answer after four");Show("");while(lifting)yield return null;
 Begin(true);Show("");d.elapsed=338;CheckLine();Ring(9);Require(!Ringing,"no horror calls in calm mode");
 Debug.Log("LINE TEST FINISHED");
 }
 void BuildLandline(){
 DressModel("PhoneCradle",phonePoint,163);
 hookRot=Quaternion.Euler(0,-17,0);
 hook=phonePoint+hookRot*new Vector3(0,.15f,.091f);
 receiver=Group("Трубка",hook);
 Model("HandsetM7",receiver,Vector3.zero,180);
 phoneLamp=Block("Вызов",phonePoint+hookRot*new Vector3(-.133f,.069f,-.076f),new(.064f,.012f,.02f),"+ff531a").transform;
 wire=Group("Витой шнур",Vector3.zero).gameObject.AddComponent<LineRenderer>();
 wire.useWorldSpace=true;wire.positionCount=loops.Length;wire.widthMultiplier=.006f;wire.sharedMaterial=Paint("18191b");
 bell=Group("Звонок аппарата",phonePoint).gameObject.AddComponent<AudioSource>();
 bell.spatialBlend=.9f;bell.dopplerLevel=0;bell.loop=true;bell.playOnAwake=false;bell.minDistance=3;bell.maxDistance=36;bell.rolloffMode=AudioRolloffMode.Linear;
 bell.clip=BellSound();DockPhone();
 }
 AudioClip BellSound(){
 const int rate=22050;
 var wave=new float[rate*4];var random=new System.Random(35);
 for(int j=0;j<20;j++){
 int start=(int)(rate*((j/10)*.76f+j%10*.048f));
 float f=j%2==0?812:1074;
 for(int k=0;k<rate*.47f;k++){
 float t=k/(float)rate,x=2*Mathf.PI*f*t;
 float metal=Mathf.Sin(x)+.43f*Mathf.Sin(2.061f*x)+.24f*Mathf.Sin(3.43f*x);
 wave[start+k]+=.24f*Mathf.Exp(-16*t)*metal+.065f*Mathf.Exp(-148*t)*((float)random.NextDouble()-.5f);
 }}
 var clip=AudioClip.Create("Механический звонок",wave.Length,1,rate,false);clip.SetData(wave,0);return clip;
 }
 void Cord(){
 Vector3 start=phonePoint+hookRot*new Vector3(.198f,.023f,.02f);
 Vector3 end=receiver.TransformPoint(.178f,0,0);
 Vector3 arc=Vector3.right*.215f-Vector3.up*Mathf.Min(.27f,.096f+.25f*Vector3.Distance(start,end));
 for(int i=0;i<loops.Length;i++){
 float u=i/(loops.Length-1f),a=u*2*Mathf.PI*18;
 Vector3 axis=(end-start+4*(1-2*u)*arc).normalized;
 Vector3 normal=Vector3.Cross(axis,Vector3.forward).normalized;
 loops[i]=Vector3.Lerp(start,end,u)+arc*(4*u*(1-u))+.009f*Mathf.Sin(Mathf.PI*u)*(normal*Mathf.Cos(a)+Vector3.Cross(axis,normal)*Mathf.Sin(a));
 }
 wire.SetPositions(loops);
 }
 void DockPhone(){
 receiver.SetPositionAndRotation(hook,hookRot);Cord();phoneLamp.gameObject.SetActive(false);bell.Stop();
 }
 void Ring(int id){
 if(d.calm||Ringing||lifting||onPhone||d.hidden)return;
 N.ringing=id;N.ringEnd=d.elapsed+ClockSpeed*(id==ManagerCall?17:14);
 }
 void CheckLine(){
 if(d.calm)return;
 if(Ringing){
 if(d.elapsed>=N.ringEnd||d.elapsed>=1440){N.ringing=0;DockPhone();}
 return;
 }
 if(d.hidden||d.inside||d.rule>=0||HasThreat||jump||d.elapsed<28||d.elapsed>=1360||HideWindow)return;
 if(!N.notified){
 N.notified=true;
 if(Story&&S.replies[Ch]==0&&d.elapsed<85){Ring(ManagerCall);return;}
 }
 int stage=N.darkCalls;
 float due=stage==0?332:stage==1?746:1220;
 if(stage>=3||stage==1&&d.night<4||stage==2&&d.night<8||d.elapsed<due||d.elapsed<N.nextRing)return;
 N.darkCalls++;N.nextRing=d.elapsed+260;
 Ring(1+(Ch+stage*5)%14);
 }
 void BellTick(){
 if(!bell||lifting)return;
 if(onPhone){ReceiverPose(1);return;}
 bool audible=Ringing&&screen==""&&!d.calm;
 if(audible){
 bell.volume=vol[3]*(softScare?.26f:.56f)*(BehindWall(phonePoint)?.52f:1);
 if(!bell.isPlaying)bell.Play();
 bool beat=bell.time<.49f||bell.time>.76f&&bell.time<1.26f;
 phoneLamp.gameObject.SetActive(beat);
 receiver.position=hook+Vector3.up*(beat?.002f*Mathf.Abs(Mathf.Sin(Time.unscaledTime*112)):0);
 }else if(bell.isPlaying||phoneLamp.gameObject.activeSelf)DockPhone();
 }
 void Phone(){
 if(lifting||onPhone)return;
 if(heldCase||freightBusy){Say("Сначала поставьте коробку.");return;}
 caller=N.ringing;N.ringing=0;DockPhone();
 StartCoroutine(LiftPhone());
 }
 void Answer(){
 if(caller>0&&caller<=14){
 letter=callsAfterDark[caller-1];
 Show("Телефон");ReadAloud("nightline"+(caller-1),4);
 if(d.elapsed>=1080)Breach();
 else d.fear=Mathf.Min(99,d.fear+3+Pressure*6);
 }else ConnectPhone();
 }
 void ReceiverPose(float t){
 float reach=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.08f,.4f,t));
 float grip=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.37f,.49f,t));
 float lift=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.49f,1,t));
 var cam=eye.transform;
 var near=phonePoint+new Vector3(-.198f,.542f,-.636f);
 var focus=Quaternion.LookRotation(phonePoint+Vector3.up*.123f-near);
 cam.SetPositionAndRotation(Vector3.Lerp(near,near+new Vector3(-.035f,.09f,-.055f),lift),Quaternion.Slerp(focus,Quaternion.Euler(9,14,0),lift));
 eye.fieldOfView=Mathf.Lerp(58,oldFov,lift);
 var useRot=cam.rotation*Quaternion.Euler(-33,-56,-62);
 var pos=Vector3.Lerp(hook,cam.TransformPoint(.207f,-.006f+.003f*Mathf.Sin(Time.unscaledTime*2.7f),.352f),lift)+Vector3.up*(.095f*Mathf.Sin(lift*Mathf.PI));
 var rot=Quaternion.Slerp(hookRot,useRot,lift);
 receiver.SetPositionAndRotation(pos,rot);Cord();
 var palm=rot*Quaternion.Euler(90,0,0);
 Vector3 wrist=pos-palm*new Vector3(0,.095f,.042f)+Vector3.up*((1-grip)*.048f);
 var start=cam.TransformPoint(.29f,-.345f,.35f);
 var orient=Quaternion.Slerp(cam.rotation*Quaternion.Euler(65,-30,0),palm,reach);
 Pose(1,hands.InverseTransformPoint(Vector3.Lerp(start,wrist,reach)),Quaternion.Inverse(hands.rotation)*orient,Mathf.Lerp(.12f,.92f,grip),1);
 Pose(0,new(-.22f,-.45f,.39f),Quaternion.Euler(76,11,0),.19f,1);
 }
 IEnumerator LiftPhone(){
 lifting=true;Silence();Show("Трубка");
 oldFlash=flash.enabled;flash.enabled=false;oldTool=cargo.gameObject.activeSelf;oldHands=hands.gameObject.activeSelf;
 viewHome=eye.transform.localPosition;viewRot=eye.transform.localRotation;oldFov=eye.fieldOfView;
 yield return Tween(.12f,u=>fadeCall=u);
 cargo.gameObject.SetActive(false);hands.gameObject.SetActive(true);hands.localPosition=Vector3.zero;
 ReceiverPose(0);
 yield return Tween(.15f,u=>fadeCall=1-u);
 yield return Tween(.46f,u=>ReceiverPose(u*.49f));
 Fx("drawer",phonePoint,.2f,3,1.63f);
 yield return Tween(.53f,u=>ReceiverPose(.49f+u*.51f));
 lifting=false;onPhone=true;Answer();
 }
 IEnumerator HangUp(string destination){
 lifting=true;onPhone=false;Silence();Show("Трубка");
 yield return Tween(.53f,u=>ReceiverPose(1-u*.51f));
 Fx("drawer",phonePoint,.31f,3,1.42f);
 yield return Tween(.38f,u=>ReceiverPose(.49f*(1-u)));
 yield return Tween(.1f,u=>fadeCall=u);
 DockPhone();eye.transform.localPosition=viewHome;eye.transform.localRotation=viewRot;eye.fieldOfView=oldFov;
 RestPose();hands.gameObject.SetActive(oldHands);cargo.gameObject.SetActive(oldTool);flash.enabled=oldFlash;
 yield return Tween(.13f,u=>fadeCall=1-u);
 lifting=false;Show(destination);
 if(caller>0&&caller<=14&&destination==""){
 if(caller%2==0)ScareSound(13,P-body.transform.forward*1.6f,softScare?.1f:.38f);
 else Fx("feet",P-body.transform.forward*1.6f,softScare?.11f:.46f,3,.73f,.24f);
 }
 caller=0;
 }
}
