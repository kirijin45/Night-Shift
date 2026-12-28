using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public partial class GameManager {
 // Footage and the physical actor are separate. A stale feed must never spawn an attack.
 EntityRig recording;
 bool signalPending;
 float previousSample,exposure;
 readonly int[] pathCams={9,6,0,2,1};
 readonly Vector3[] pathMarks={new(15,0,-40),new(-2,0,-9),new(.1f,0,.57f),new(.28f,0,8.2f),new(-5,0,4.52f)};
 int SignalStage=>Mathf.Clamp((d.night-2)/2,0,4);
 int SignalChannel=>pathCams[SignalStage];
 bool SignalLive=>!d.calm&&d.night>=2&&!N.crossed&&!N.waiting&&Live(5);
 bool SignalFrame=>app==5&&SignalLive&&cam==SignalChannel&&!(cam==2&&d.rule==7);
 void SetupSignal(){
  recording=Figure(6,Vector3.zero);
  foreach(var t in recording.GetComponentsInChildren<Transform>(true))t.gameObject.layer=29;
  foreach(var r in recording.GetComponentsInChildren<Renderer>(true))
   r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
  recording.gameObject.SetActive(false);
 }
 void ResetSignal(){
  signalPending=false;exposure=0;previousSample=0;
  if(recording)recording.gameObject.SetActive(false);
 }
 void ExposeSignal(Camera lens){
  signalPending=true;
  var t=recording.transform;
  var walk=Vector3.ProjectOnPlane(lens.transform.position-pathMarks[SignalStage],Vector3.up).normalized;
  t.position=pathMarks[SignalStage]+walk*((d.night%2)*(SignalStage==4?.24f:.64f));
  t.forward=walk;
  recording.target=lens.transform.position;
  recording.aggression=Mathf.Clamp01(exposure*.54f);
  recording.gameObject.SetActive(true);
 }
 void ReadSignal(){
  if(!signalPending)return;
  signalPending=false;
  recording.gameObject.SetActive(false);
  if(!SignalFrame)return;
  if(!N.sighted){
   N.sighted=true;
   LogSecurity(CamLabel(cam)+"   /   Объект не опознан");
   Fx("crackle",panelOrigin,.25f);
  }
  exposure+=Mathf.Clamp(Time.time-previousSample,0,.25f);previousSample=Time.time;
  if(SignalStage!=4||exposure<1.6f)return;
  N.waiting=true;
  LogSecurity("CAM 02   /   Потеря объекта");
  Fx("knock",P-body.transform.forward,softScare?.17f:.49f,3,.65f);
  Tone(96,.23f,.23f,P);
  paintAt=0;
 }
 void Disconnect(){
  if(!stationed)return;
  LeaveOffice();
  if(!N.waiting||d.calm||N.crossed||beast||jump||d.rule>=0||d.inside||d.hidden||
     HideWindow||d.elapsed>=1360||N.forecast>0||effect!=0||d.fear>=96)return;
  // Try the space behind the player, then clear points to either side of it.
  var back=-body.transform.forward;
  for(int i=0;i<7;i++){
   Vector3 dir=Quaternion.Euler(0,((i+1)/2)*(i%2==0?22:-22),0)*back;
   if(!NavMesh.SamplePosition(P+dir*1.92f,out var hit,.72f,NavMesh.AllAreas))continue;
   var delta=hit.position-P;
   if(delta.magnitude<1.35f||Vector3.Dot(delta.normalized,back)<.3f||
      Physics.Linecast(P+Vector3.up*1.34f,hit.position+Vector3.up*1.34f,FreightMask))continue;
   N.crossed=true;N.waiting=false;
   Hunt(6,hit.position);
   d.attack=Gap(16,23);
   flashUntil=Time.time+1.12f;
   Fx("feet",hit.position,.52f,3,.62f,.32f);
   Say("За спиной. Светите прямо в объектив!",3);
   return;
  }
 }
 IEnumerator SignalChecks(){
  testing=true;Begin(false);Show("");spawnIn=8000;d.nextEvent=5000;
  Teleport(new(6,.12f,19.77f));d.yaw=0;d.pitch=6;
  yield return null;yield return null;
  Desktop();closeScreen=true;yield return new WaitForSeconds(.98f);
  Require(!SignalLive,"no signal apparition on first shift");
  for(int i=0;i<5;i++){
   d.night=2+i*2;N.sighted=false;d.elapsed=13;
   NavigateCam(pathCams[i]);
   yield return new WaitForSeconds(.98f);
   Require(readyLens==pathCams[i]&&N.sighted&&anomalyUntil>Time.time&&!beast,"camera route "+i);
   Require(!InPlayerMask()&&!N.waiting,"recorded figure invisible outside CCTV "+i);
   ScreenCapture.CaptureScreenshot("Channel"+i+".png");yield return new WaitForSeconds(.23f);
  }
  yield return new WaitForSeconds(1.34f);
  Require(N.waiting&&!beast&&!recording.gameObject.activeSelf,"signal leaves the screen");
  Disconnect();yield return new WaitForSeconds(.19f);
  Require(N.crossed&&beast&&d.monster==6&&Vector3.Dot(beast.transform.position-P,body.transform.forward)<0,"signal behind player on disconnect");
  d.yaw=180;d.pitch=3;
  yield return new WaitForSeconds(.29f);ScreenCapture.CaptureScreenshot("DeadSignal.png");
  yield return new WaitForSeconds(.2f);flash.enabled=true;
  yield return new WaitForSeconds(.93f);
  Require(!beast&&!SignalLive&&!N.waiting,"signal banished once per shift");
  Clear();flash.enabled=false;Begin(true);Show("");d.night=12;
  Require(!SignalLive,"no signal in calm mode");
  Debug.Log("SIGNAL TEST FINISHED");
 }
 bool InPlayerMask()=> (eye.cullingMask&(1<<recording.gameObject.layer))!=0;
}
