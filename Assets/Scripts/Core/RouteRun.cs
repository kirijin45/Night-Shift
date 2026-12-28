using UnityEngine;
using UnityEngine.AI;
using System.Collections;

// Automated Windows playthrough. Shares the simulation and interaction handlers.
// No player saves, forced quest flags, inventory grants or clock skips.
public partial class GameManager {
 bool runningRoute,routeActive;
 float routeClosed,routeNext,routePeak;
 int routeHunts,routeFailures,routeFrameCount;
 string routeAction;
 NavMeshPath routePath;
 IEnumerator RouteRun(){
 routePath=new NavMeshPath();testing=runningRoute=true;Application.runInBackground=true;
 QualitySettings.vSyncCount=0;Application.targetFrameRate=-1;
 Time.captureFramerate=8;Time.fixedDeltaTime=.04f;eye.enabled=false;AudioListener.volume=0;
 bool hard=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-nightHard")>=0;
 Random.InitState(hard?7357:2417);free=false;level=hard?2:1;Begin(false);
 Debug.Log("RUN difficulty "+level);
 for(int n=1;n<=14;n++){
 Show("");eye.transform.localPosition=Vector3.up*1.64f;routeActive=true;routeHunts=routeFrameCount=0;routeClosed=routePeak=routeNext=0;
 Debug.Log("RUN start "+n);
 while(!S.settled&&routeFrameCount<60000){
 Time.captureFramerate=8;
 if(routeFrameCount>5&&dt<.08f)Time.timeScale=Mathf.Clamp(.125f/Mathf.Max(.0005f,Time.unscaledDeltaTime),1,100);
 yield return null;routeFrameCount++;
 }
 routeActive=false;
 Debug.Log($"RUN night={n} goal={S.closed[Ch]} seconds={routeClosed:F1} sales={d.served} revenue={d.revenue/100} order={dayOrder.Count} incidents={S.incidents} hunts={routeHunts} violations={d.broken} peak={routePeak:F1} elapsed={d.elapsed:F1} last={routeAction} at={P}");
 if(!S.closed[Ch]||!S.settled||d.served==0)routeFailures++;
 if(!S.settled)break;
 Next();yield return null;
 }
 if(screen=="Выбор"&&Eligible(2))End(2);
 Debug.Log($"RUN FINISHED missed={routeFailures} ending={d.ending} total={d.total}");
 Application.Quit();
 }
 bool Approach(string action,Vector3 dest,float radius=.55f){
 routeAction=action;
 if(Vector3.Distance(P,dest)<radius)return true;
 if(!NavMesh.CalculatePath(P,dest,NavMesh.AllAreas,routePath)||routePath.corners.Length<2)return false;
 Vector3 delta=Vector3.ProjectOnPlane(routePath.corners[1]-P,Vector3.up);
 if(delta.magnitude<.15f&&routePath.corners.Length>2)delta=Vector3.ProjectOnPlane(routePath.corners[2]-P,Vector3.up);
 if(delta.sqrMagnitude>.0001f)body.transform.forward=delta.normalized;
 velocity=delta.normalized*3.2f;
 body.Move(Vector3.ClampMagnitude(delta,dt*3.2f)+Vector3.down*dt);
 d.position=P;return false;
 }
 void RouteFrame(){
 if(!routeActive||fastSale)return;
 JumpTick();if(screen!="")return;
 float step=dt;notice-=step;d.elapsed+=step*ClockSpeed;Incoming();DeliveryTick(step);CleaningTick();
 if(stationed)CameraTick();
 if(d.elapsed>=routeNext)RouteAction();
 if(fastSale)return;
 Traffic();Haunt();RefillBelt();UpdateLights();
 if(mirrorEye)mirrorEye.enabled=false;if(puddleCam)puddleCam.enabled=false;
 routePeak=Mathf.Max(routePeak,d.fear);
 if(S.closed[Ch]&&routeClosed==0)routeClosed=d.elapsed/ClockSpeed;
 if(routeFrameCount%400==0)Debug.Log($"RUN tick {d.night} {Clock} dt={dt:F3} pos={P} action={routeAction} goal={S.closed[Ch]} rule={d.rule} monster={d.monster} sales={d.served} queue={actors.Count}");
 if(d.elapsed>=1440)Finish();
 }
 void RouteAction(){
 velocity=Vector3.zero;
 if(HasThreat&&!d.hidden){
 if(stationed)LeaveOffice();
 routeAction="watch";
 if(N.phase<1.1f)return;
 eye.transform.LookAt(beast.transform.position+Vector3.up*1.41f);
 flash.enabled=(d.monster==0||d.monster==6)&&d.battery>0;
 if(flash.enabled)d.battery=Mathf.Max(0,d.battery-dt*(d.difficulty+1)*.08f);
 return;
 }
 flash.enabled=false;eye.transform.localRotation=Quaternion.identity;
 if(d.hidden){if(d.rule!=0)Hide();return;}
 if(d.rule==0||!d.midnight&&d.elapsed>950&&d.night>1&&d.rule<0){
 if(stationed)LeaveOffice();
 if(Approach("hide",new(-6.48f,0,2.2f))&&d.rule==0)Hide();
 return;
 }
 if(d.inside){
 if(d.night==13&&!d.docs[5]){
 if(Approach("contract",new(3,-10,16.9f))){ReadNote(5);Show("");}
 }else if(Approach("up",new(0,-10,2)))GameObject.Find("Подняться").GetComponent<IInteractable>().Use();
 return;
 }
 if(d.rule==10){if(Approach("radio",new(5,0,19.5f)))Radio();return;}
 if(d.blackout){if(Approach("power",new(-2,0,19.6f)))Power();return;}
 if(d.rule==6){if(Approach("street",new(-8.55f,0,18)))d.zones[4]=false;return;}
 if(d.rule==5||d.locked){if(Approach("lock",new(-1.7f,0,1.3f)))LockDoor();return;}
 if(d.rule==7||N.call||S.begun&&!S.failed&&!S.closed[Ch]&&(d.night==2||d.night==14&&!S.signal)){
 if(!stationed){
 if(Approach("desk",new(6,0,19.62f))){OpenOffice();routeNext=d.elapsed+6;}
 return;
 }
 if(N.call){Navigate(7);VerifyCall();LeaveOffice();return;}
 int channel=d.rule==7?2:d.night==14?6:4;
 if(app!=5||cam!=channel)NavigateCam(channel);
 else if(channel!=2&&readyLens==channel&&!BadSignal){Snap();LeaveOffice();}
 return;
 }
 if(stationed)LeaveOffice();
 if(!S.closed[Ch]&&!S.failed){
 if(d.night==1&&S.step==0){Show("Правила");Advance(1);Show("");return;}
 if(d.night==7&&!d.docs[0]){if(Approach("staff",new(7.7f,0,18.75f))){ReadNote(0);Show("");}return;}
 if(d.night==7&&!d.docs[1]||d.night==3&&S.begun){if(Approach("log",new(-8,0,18.8f))){ReadNote(1);Show("");}return;}
 if(d.night==9&&N.verified||d.night==13&&!d.docs[5]){if(Approach("cellar",new(-2,0,21.98f)))Descend();return;}
 if(d.night==12&&S.begun){if(S.route)Approach("entry",new(0,0,1));else Approach("seal",new(-6,0,20));return;}
 if(d.night==13&&d.docs[5]){if(Approach("tape",new(3,0,19.44f))){Tape();Show("");ConnectPhone();Reply(1);Show("");}return;}
 if(d.night==14&&S.signal){Approach("bus",new(14,0,-17));return;}
 }
 if(!Approach("register",new(-5,0,2))||Front==null||!AtLane)return;
 if(Front.type==8&&Front.wait<10.5f)return;
 if(Front.type>=8||Front.anomaly==25||Front.anomaly==28)Refuse(Front);
 else StartCoroutine(ServeNow(Front));
 }
}
