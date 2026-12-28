using UnityEngine;
using UnityEngine.AI;
using System.Collections;
public partial class GameManager {
 const float ClockSpeed=4;
 float Pressure=>Story?Ch/13f:.65f;
 float Gap(float easy,float hard)=>Mathf.Lerp(easy,hard,Pressure)*(1.12f-.12f*d.difficulty);
 bool HideWindow=>!StoryNight(1)&&d.elapsed>=920&&d.elapsed<=1160;
 bool BriefingSafe=>Story&&!S.failed&&!S.closed[Ch]&&d.elapsed<350;
 void Recovery(float seconds){
 float until=d.elapsed+ClockSpeed*seconds;
 N.patrolAt=Mathf.Max(N.patrolAt,until);
 d.nextEvent=Mathf.Max(d.nextEvent,until);
 }
 bool express=true,fastSale,softScare;
 float jumpTime,toolUntil,flashUntil;
 EntityRig jump;
 Light jumpLight;
 bool AtLane=>P.x>-7.55f&&P.x< -2.63f&&P.z>.7f&&P.z<3.19f&&!d.inside&&!heldCase;
 bool HasThreat=>beast&&d.monster is 0 or 1 or 5 or 6;
 void DisplayMode(bool full){
 var r=Screen.currentResolution;
 Screen.SetResolution(full?r.width:Mathf.Min(r.width,1280),full?r.height:Mathf.Min(r.height,720),full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
 if(!testing){PlayerPrefs.SetInt("borderless",full?1:0);PlayerPrefs.Save();}
 }
 IEnumerator PaceCheck(){
 testing=true;Begin(false);Show("");spawnIn=8000;
 foreach(float end in new[]{16f,23f}){
 Vector3 from=new(-12.5f,1.67f,19.5f);
 Require(Physics.Linecast(from,new Vector3(-12.5f,1.67f,end+(end<19?-1:1)),out var boundary,FreightMask)&&boundary.collider.name=="Стена","storage wall "+end);
 }
 var path=new NavMeshPath();
 Require(NavMesh.CalculatePath(new(-6,0,19),new(-12.65f,0,21.4f),NavMesh.AllAreas,path)&&path.status==NavMeshPathStatus.PathComplete,"storage wing accessible");
 DisplayMode(true);yield return new WaitForSecondsRealtime(.55f);Require(Screen.fullScreen,"borderless");
 DisplayMode(false);yield return new WaitForSecondsRealtime(.55f);Require(!Screen.fullScreen,"windowed");
 bool oldSoft=softScare;softScare=false;
 Require(1440/ClockSpeed==360,"six minute shift");
 var c=new CustomerData{stage=2,pos=new(-5,0,4.36f),patience=120};
 c.basket.Add(0);c.basket.Add(8);d.people.Add(c);Spawn(c);
 yield return null;
 int before=d.bank,amount=Total(c);
 yield return ServeNow(c);
 Require(d.served==1&&d.bank==before+amount&&!fastSale,"express payment once");
 Complete(c);Require(d.served==1,"duplicate sale prevented");
 S.begun=true;N.patrolAt=0;d.elapsed=205;Patrol();
 Require(beast&&d.monster==0,"early pursuit");
 Clear();JumpAt(1);yield return new WaitForSeconds(.23f);
 Require(jump!=null,"close scare");ScreenCapture.CaptureScreenshot("Jump.png");
 yield return new WaitForSeconds(.67f);Require(!jump,"scare cleanup");
 softScare=true;JumpAt(0);Require(!jump,"reduced scare");
 softScare=oldSoft;Begin(true);Show("");Patrol();Require(!beast,"calm mode protection");
 Debug.Log("PACE TEST FINISHED");
 }
 void PaceKeys(){
 if(k==null)return;
 if(k.f11Key.wasPressedThisFrame||(k.enterKey.wasPressedThisFrame&&(k.leftAltKey.isPressed||k.rightAltKey.isPressed)))DisplayMode(!Screen.fullScreen);
 }
 void PaceSettings(){
 if(B(Screen.fullScreen?"В окно   F11":"На весь экран   F11",300,579,214,36))DisplayMode(!Screen.fullScreen);
 if(B(express?"Касса: быстрая":"Касса: вручную",524,579,214,36)){express=!express;PlayerPrefs.SetInt("quick",express?1:0);PlayerPrefs.Save();}
 if(B(softScare?"Скримеры: тихие":"Скримеры: обычные",748,579,214,36)){softScare=!softScare;PlayerPrefs.SetInt("soft",softScare?1:0);PlayerPrefs.Save();}
 }
 bool AimingUnderTill()=>Physics.Raycast(eye.transform.position,eye.transform.forward,out var hit,3.2f,FreightMask)&&hit.collider.name=="Под кассу";
 bool TillKeys(){
 if(!AtLane||Front==null||AimingUnderTill()||AimingPhone())return false;
 if(StoryNight(4)&&Front.anomaly==22&&!S.closed[Ch]&&(k.rKey.wasPressedThisFrame||k.eKey.wasPressedThisFrame)&&Front.wait<10){
 Say("Подождите ещё "+Mathf.CeilToInt(10-Front.wait)+" с, затем нажмите R.",2);return true;
 }
 if(k.rKey.wasPressedThisFrame){Refuse(Front);return true;}
 if(!k.eKey.wasPressedThisFrame)return false;
 if(Front.basket.Count==0){Say("Он пришёл с пустыми руками. Нажмите R.");return true;}
 if(!Live(2)){Say("На кассе нет света");return true;}
 if(!express||k.leftShiftKey.isPressed||Front.phase!=0){Checkout();return true;}
 StartCoroutine(ServeNow(Front));return true;
 }
 IEnumerator ServeNow(CustomerData sale){
 if(fastSale||sale==null||sale!=Front||sale.phase!=0||!Live(2))yield break;
 fastSale=true;RefillBelt();cargo.gameObject.SetActive(false);
 int sum=Total(sale);
 foreach(var unit in belt){
 if(unit.read)continue;
 Vector3 start=unit.transform.position;
 picked=unit;
 yield return Tween(.32f,u=>{
 var a=Vector3.Lerp(start,lens+Vector3.up*.121f,u);
 var b=Vector3.Lerp(lens+Vector3.up*.121f,unit.packed,u);
 unit.transform.position=Vector3.Lerp(a,b,u)+Vector3.up*(Mathf.Sin(u*Mathf.PI)*.057f);
 unit.transform.localRotation=Quaternion.Euler(-90*Mathf.Sin(u*Mathf.PI),0,0);
 ScanPose(.05f);
 });
 picked=null;unit.read=true;sale.scanned++;RefreshDisplay();Tone(1180,.074f,.35f,lens);
 }
 sale.lockedPrice=sum;sale.paid=sale.card?sum:Tender(sum);sale.change=sale.paid-sum;
 sale.phase=5;sale.printedAt=Clock;
 totalScreen.text=sale.card?"КАРТА":"СДАЧА "+Money(sale.change);
 Tone(sale.card?890:460,.13f,.36f,lens);
 yield return new WaitForSeconds(.23f);
 cargo.gameObject.SetActive(true);RestPose();fastSale=false;
 if(sale==Front)Complete(sale);
 }
 void Patrol(){
 if(d.calm||d.hidden||d.inside||d.rule>=0||beast||effect!=0||jump||d.elapsed<N.patrolAt||d.elapsed>1380)return;
 if(HideWindow||stationed||BriefingSafe&&d.night>1||d.blackout)return;
 if(Story&&!S.begun)return;
 Vector3 point=P-body.transform.forward*9;
 if(!NavMesh.SamplePosition(point,out var near,4,NavMesh.AllAreas)||Vector3.Distance(P,near.position)<5)point=new(0,0,9);
 else point=near.position;
 if(Vector3.Distance(P,point)<5)point=new(0,0,1.3f);
 var route=new NavMeshPath();
 if(!NavMesh.CalculatePath(point,P,NavMesh.AllAreas,route)||route.status!=NavMeshPathStatus.PathComplete){N.patrolAt=d.elapsed+15;return;}
 int kind=N.patrolCount++%2;
 N.patrolAt=d.elapsed+ClockSpeed*(Gap(130,46)+Random.Range(-4f,4f));
 Hunt(kind,point);d.attack=Gap(12,22);flashUntil=Time.time+1.35f;
 ScareSound(11,point,.58f);
 Say(kind==0?"Свети ему в лицо!":"Не отводи от него взгляд.",3);
 }
 void JumpAt(int kind){
 if(d.calm||jump||softScare){if(!d.calm)ScareSound(15,P,.25f);return;}
 jump=Figure(kind,P);jump.still=true;jumpTime=Time.time;
 jumpLight=Group("Отблеск",Vector3.zero,eye.transform).gameObject.AddComponent<Light>();jumpLight.range=1.6f;jumpLight.color=Hue("ff6c48");jumpLight.intensity=.48f;

 ScareSound(17,P,.76f);Tone(63,.46f,.48f,P);
 }
 void JumpTick(){
 if(!jump)return;
 float age=Time.time-jumpTime;
 if(age>.72f||screen!=""||d.calm){EndJump();return;}
 float u=Mathf.SmoothStep(0,1,age/.19f);
 var t=jump.transform;
 t.localRotation=Quaternion.Euler(6,180,13*Mathf.Sin(age*32));
 t.localPosition=Vector3.zero;
 Vector3 goal=new(.014f*Mathf.Sin(age*67),.008f*Mathf.Sin(age*52),Mathf.Lerp(.91f,.297f,u));
 t.position+=eye.transform.TransformPoint(goal)-jump.face.position;
 jumpLight.intensity=.149f+.11f*Mathf.Sin(age*31);
 if(jump.smile)jump.smile.localScale=new(1,.95f+.22f*u+.04f*Mathf.Sin(age*36),1);
 }
 void EndJump(){if(jumpLight)Destroy(jumpLight.gameObject);if(jump){jump.gameObject.SetActive(false);Destroy(jump.gameObject);}jump=null;}
}
