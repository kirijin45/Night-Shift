using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public partial class GameManager {
 sealed class PursuitMemory {
  public Vector3 last,probe;
  public float lost,beam,stepAt,windup,grace,atDoor;
  public bool started,checking,wasHidden;
  public int sweep;
 }
 PursuitMemory trail;

 // Samples are in real seconds, independent of the accelerated shop clock.
 bool HunterSees(int kind,Vector3 here,float dist){
  if(kind==5||d.hidden||d.inside!=(here.y< -4))return false;
  float range=flash.enabled?22:!Live(0)?6:body.height<1.3f?8:15;
  if(dist>range+Pressure*2)return false;
  Vector3 facing=beast.transform.forward;
  if(dist>2.6f&&Vector3.Dot(facing,(P-here).normalized)<(flash.enabled?-.2f:.28f))return false;
  return !Physics.Linecast(here+Vector3.up*1.52f,P+Vector3.up*(body.height-.19f),FreightMask);
 }
 bool HunterHears(int kind,Vector3 here,float dist){
  if(d.hidden||d.inside!=(here.y< -4))return false;
  // Crouching is silent. The crawling creature cannot see, but hears ordinary walking across the hall.
  float noise=working?13:velocity.sqrMagnitude>16?15:velocity.sqrMagnitude>3.64f?5:0;
  if(kind==5)noise*=1.75f;
  if(noise==0||dist>noise)return false;
  return dist<noise*.55f||!Physics.Linecast(here+Vector3.up*.83f,P+Vector3.up*.83f,FreightMask);
 }
 void RememberTrail(Vector3 point){
  trail.started=true;trail.last=trail.probe=point;
  trail.sweep=0;trail.lost=0;
 }
 // Record an observed entry before Hide changes the camera, feet or flashlight.
 void NoteHiding(Vector3 entry){
  if(!HasThreat)return;
  Vector3 here=beast.transform.position;
  float dist=Vector3.Distance(here,entry);
  if(!HunterSees(d.monster,here,dist)&&!HunterHears(d.monster,here,dist)&&
      !(trail.started&&trail.lost<.65f&&Vector3.Distance(trail.last,entry)<1.9f))return;
  RememberTrail(entry);
  trail.checking=true;trail.atDoor=0;
 }
 void SweepTrail(Vector3 here){
  // Check alternately left and right around the last clue. Never use the player's current location.
  if(trail.lost<1.2f||trail.sweep>=3)return;
  if((trail.probe-here).sqrMagnitude>1.3f&&trail.lost<3.7f+trail.sweep*1.8f)return;
  Vector3 side=beast.transform.right*(trail.sweep%2==0?1:-1);
  Vector3 target=trail.last+side*(2.5f+.75f*trail.sweep)+beast.transform.forward;
  if(NavMesh.SamplePosition(target,out var nav,1.8f,NavMesh.AllAreas))trail.probe=nav.position;
  trail.sweep++;
 }
 void InspectDoor(Vector3 here,ref bool stop){
  if(Vector3.Distance(here,trail.last)>1.55f)return;
  stop=true;
  if(trail.atDoor==0){
   Fx("knock",trail.last+Vector3.up,softScare?.26f:.71f,3,.72f);
   if(d.fear<91)d.fear=Mathf.Min(91,d.fear+3+5*Pressure);
   Say(ShelterId==0?"Он у кассы. Тише.":"Не выходите. Он у дверцы.",2);
  }
  trail.atDoor+=dt;
  hunter.inspect=Mathf.SmoothStep(0,1,Mathf.Min(trail.atDoor,2.6f+Pressure*1.5f-trail.atDoor)*2.5f);
  hunter.target=trail.last+Vector3.up*.65f;
  Vector3 turn=Vector3.ProjectOnPlane(trail.last-here,Vector3.up);
  if(turn.sqrMagnitude>.04f)beast.transform.rotation=Quaternion.RotateTowards(beast.transform.rotation,Quaternion.LookRotation(turn),230*dt);
  if(trail.atDoor<2.6f+Pressure*1.5f)return;
  trail.checking=false;
  trail.lost=2;
  trail.probe=here-beast.transform.forward*4;
  if(NavMesh.SamplePosition(trail.probe,out var nav,2,NavMesh.AllAreas))trail.probe=nav.position;
 }
 bool TrackPlayer(int kind,Vector3 here,float dist,bool seen,ref Vector3 goal,ref float speed,ref bool stop){
  hunter.inspect=0;
  bool exposed=!d.hidden&&!stop;
  bool lit=exposed&&seen&&flash.enabled&&dist<11&&
      Vector3.Dot(eye.transform.forward,(here+Vector3.up*(kind==5?.81f:1.41f)-eye.transform.position).normalized)>.91f;
  trail.beam=lit?trail.beam+dt:0;
  if(lit&&(kind==0||kind==6&&trail.beam>=.6f)){
   if(kind==6)Fx("crackle",here,.45f);
   Clear();d.events++;Say(kind==0?"Безликий отступил от света":"Помехи стихли.");return false;
  }
  if(trail.wasHidden&&!d.hidden){trail.checking=false;trail.grace=1.55f;}
  if(trail.checking&&d.hidden&&!trail.wasHidden)RememberTrail(ShelterDoor);
  trail.wasHidden=d.hidden;
  trail.grace=Mathf.Max(0,trail.grace-dt);
  bool eyes=HunterSees(kind,here,dist),ears=HunterHears(kind,here,dist);
  if(eyes||ears)RememberTrail(P);
  else if(kind==5&&d.radio&&!stop&&!trail.checking)RememberTrail(new(5,0,20));
  else if(kind==5&&d.elapsed<N.noise&&!stop&&!d.hidden)RememberTrail(N.noiseAt);
  else{
   // Follow the initial disturbance only once. If a target is already concealed, look along the aisle instead.
   if(!trail.started)RememberTrail(exposed&&kind!=5?P:here+beast.transform.forward*3);
   trail.lost+=dt;
   if(!trail.checking)SweepTrail(here);
  }
  if(kind==5&&Live(0)&&N.phase>12&&!ears&&!d.radio){Clear();d.events++;Say("Вентиляция стихла");return false;}
  if(trail.lost>Mathf.Lerp(7.5f,11.5f,Pressure)){
   Clear();d.events++;if(d.hidden)Say("Шагов больше не слышно.");return false;
  }
  goal=trail.probe;
  hunter.target=eyes?eye.transform.position:goal+Vector3.up;
  if((kind==6&&N.phase<2.7f)||(kind==1&&seen&&!d.hidden)||(kind==5&&lit))stop=true;
  if(trail.checking&&d.hidden)InspectDoor(here,ref stop);
  if(kind==1)hunter.still=seen&&!d.hidden;
  float rush=kind==1?4.08f:kind==5?3.37f:kind==6?4.53f:Mathf.Min(4.36f,2.77f+N.phase*.24f);
  speed=N.phase<1.45f?.48f:trail.lost>1.4f&&!trail.checking?1.57f:rush;
  if(!stop&&N.phase>=trail.stepAt&&beast.velocity.sqrMagnitude>.18f){
   trail.stepAt=N.phase+Mathf.Clamp(.95f/beast.velocity.magnitude,.28f,.68f);
   Fx("feet",here,softScare?.18f:.39f,3,kind==5?1.28f:kind==6?.58f:.79f);
  }
  return true;
 }
 bool CanStrike(Vector3 here,float dist,bool stop){
  // A corner cannot trigger a hit. Turning to face a Smiler cancels the lunge.
  if(stop||d.hidden||trail.grace>0||N.phase<1.45f||dist>1.17f||
     Physics.Linecast(here+Vector3.up*.71f,P+Vector3.up*.71f,FreightMask)){
   hunter.lunge=0;trail.windup=0;return false;
  }
  if(trail.windup==0)Fx("creak",here,softScare?.18f:.45f,3,1.7f);
  trail.windup+=dt;
  hunter.lunge=Mathf.Clamp01(trail.windup/Mathf.Lerp(.51f,.31f,Pressure));
  hunter.aggression=1;
  return trail.windup>=Mathf.Lerp(.51f,.31f,Pressure);
 }

 IEnumerator PursuitChecks(){
  testing=true;Begin(false);Show("");spawnIn=8000;d.nextEvent=5000;
  Teleport(new(.1f,.1f,4.44f));d.yaw=0;d.pitch=6;
  yield return null;
  Hunt(1,new(.1f,0,6.83f));
  yield return new WaitForSeconds(.23f);
  Require(beast&&beast.isStopped&&hunter.still,"smiler freezes under direct gaze");
  d.yaw=180;yield return new WaitForSeconds(.24f);
  Require(beast&&!beast.isStopped&&!hunter.still,"smiler resumes pursuit");
  Clear();d.yaw=0;
  Hunt(5,new(.1f,0,6.83f));Vector3 h=beast.transform.position;
  velocity=Vector3.forward*1.7f;
  Require(!HunterHears(5,h,2.4f)&&!HunterSees(5,h,2.4f),"blind crawler ignores crouching");
  velocity=Vector3.forward*5;
  Require(HunterHears(5,h,2.4f),"running attracts crawler");
  velocity=Vector3.zero;d.radio=true;yield return null;yield return null;
  Require(trail.last==new Vector3(5,0,20),"radio lures crawler");
  d.radio=false;trail.lost=12;yield return null;yield return null;
  Require(!beast,"lost trail ends search");
  Hunt(6,new(.1f,0,6.83f));yield return new WaitForSeconds(.17f);
  Require(HasThreat&&beast.isStopped,"CCTV predator grants reaction time");
  flash.enabled=true;yield return new WaitForSeconds(.27f);
  Require(beast&&trail.beam>0,"brief flash leaves CCTV predator alive");
  flash.enabled=false;yield return null;yield return null;
  Require(trail.beam==0,"interrupted beam loses charge");
  flash.enabled=true;yield return new WaitForSeconds(.82f);
  Require(!beast,"sustained light drives CCTV predator away");
  Clear();flash.enabled=false;
  Teleport(coverDoors[1]+Vector3.up*.08f);d.yaw=0;d.pitch=0;
  yield return null;
  Hunt(0,coverDoors[1]+Vector3.back*1.14f);
  int broken=d.broken;
  HideIn(1);yield return new WaitForSeconds(.85f);
  Require(d.hidden&&beast&&trail.checking&&trail.atDoor>0&&hunter.inspect>0&&beast.isStopped,"observed entry triggers locker inspection");
  Require(d.broken==broken&&trail.windup==0,"inspector cannot hit through closed locker");
  ScreenCapture.CaptureScreenshot("Inspection.png");
  yield return new WaitForSeconds(.18f);
  Hide();yield return null;yield return null;
  Require(trail.grace>0&&!trail.checking,"reaction time after emerging");
  Clear();Debug.Log("PURSUIT TEST FINISHED");
 }
}
