using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 System.Collections.IEnumerator HorrorChecks(){
 testing=true;Begin(false);Show("");spawnIn=8000;d.nextEvent=3400;d.night=12;d.midnight=true;
 Teleport(new(-5,.1f,2.14f));d.yaw=0;d.pitch=6;
 var visitor=new CustomerData{type=2,stage=2,pos=new(-5,0,4.36f),patience=220};visitor.basket.Add(0);d.people.Add(visitor);Spawn(visitor);
 for(int i=1;i<=40;i++){
 Clear();d.rule=-1;d.blackout=false;N.slam=false;d.fear=0;d.locked=false;
 Disturb(i);yield return null;yield return null;
 bool ok=effect==i&&N.found[i]&&N.history[0]==i;
 if(i>=11&&i<=20)ok&=HorrorClip(i)&&HorrorClip(i).length>.5f;
 if(i>=21&&i<=30)ok&=d.people.Exists(p=>p.anomaly==i);
 switch(i){
 case 1:ok&=beast&&d.monster==3&&!staticDoll.gameObject.activeSelf;break;
 case 2:ok&=N.fall>=0&&scenery.GetComponentInChildren<Rigidbody>();break;
 case 3:ok&=mirrorVisitor.gameObject.activeSelf&&(eye.cullingMask&(1<<27))==0;
 yield return new WaitForSecondsRealtime(.29f);ScreenCapture.CaptureScreenshot("Mirror.png");break;
 case 4:ok&=shadow&&shadow.GetComponent<EntityRig>().still;break;
 case 5:ok&=!actors[0].GetComponentInChildren<Renderer>().enabled;break;
 case 6:ok&=coolerDoor[N.affectedRack].localRotation!=Quaternion.identity;break;
 case 7:ok&=N.trail>0;break;
 case 8:ok&=warning.text.Contains("НЕ");break;
 case 9:N.start=d.elapsed-4;ok&=Clock!="";break;
 case 10:ok&=d.monster==4&&d.rule==5;break;
 case 25:ok&=actors[actors.Count-1].gameObject.layer==26;break;
 case 31:ok&=!Live(0)&&d.rule==2;Power();break;
 case 32:N.start=d.elapsed-5.5f;EffectTick();ok&=d.monster==5;break;
 case 33:ok&=shutter&&HorrorClip(33);break;
 case 34:ok&=lights[1].color.g<.2f;break;
 case 35:ok&=car&&car.gameObject.layer!=29;break;
 case 36:ok&=N.call;VerifyCall();break;
 case 37:ok&=N.slam&&storageDoor.gameObject.activeSelf;
 Teleport(new(-6,.1f,15.54f));EffectTick();ok&=storageDoor.gameObject.activeSelf;
 Teleport(new(-5,.1f,2.14f));break;
 case 38:ok&=beast!=null;break;
 case 39:ok&=scenery.GetComponentsInChildren<NavMeshObstacle>().Length==3;break;
 case 40:ok&=car.gameObject.layer==29&&N.forecast==35;N.echoAt=d.elapsed;Haunt();ok&=effect==35&&car.gameObject.layer!=29;break;
 }
 Require(ok,"incident "+i+" "+anomalyNames[i]);
 yield return null;
 }
 CancelEffect();Clear();Require(!N.slam&&effect==0&&!mirrorVisitor.gameObject.activeSelf&&actors[0].GetComponentInChildren<Renderer>().enabled,"revert transient effects");
 Begin(false);Show("");spawnIn=5000;d.nextEvent=5000;
 Teleport(new(.1f,.1f,4.44f));d.pitch=6;d.yaw=0;
 for(int n=0;n<6;n++){
 d.pitch=n==5?26:n==2?-11:4;notice=0;d.fear=0;Hunt(n,new(.1f,0,6.83f));
 hunter.aggression=1;N.phase=12;if(n==5){N.phase=1;d.zones[0]=false;flash.enabled=true;}
 yield return new WaitForSecondsRealtime(.36f);
 Require(beast&&hunter.kind==n&&beast.isOnNavMesh,"rig "+n);
 ScreenCapture.CaptureScreenshot("Entity"+n+".png");yield return new WaitForSecondsRealtime(.21f);
 if(n==3){Require(beast&&beast.isStopped,"mannequin freezes in sight");d.yaw=175;yield return new WaitForSecondsRealtime(.25f);Require(beast&&!beast.isStopped,"mannequin moves out of view");d.yaw=0;}
 if(n==0){flash.enabled=true;yield return new WaitForSecondsRealtime(.18f);Require(!beast,"faceless repelled by torch");flash.enabled=false;}
 Clear();d.zones[0]=true;
 }
 flash.enabled=false;
 Begin(false);Show("");spawnIn=8000;d.nextEvent=5000;
 Teleport(new(6,.12f,19.77f));d.yaw=0;d.pitch=9;
 Disturb(1);Desktop();yield return new WaitForSecondsRealtime(1.38f);
 Navigate(5);Tune(2);yield return new WaitForSecondsRealtime(1.15f);
 ScreenCapture.CaptureScreenshot("FeedDoll.png");yield return new WaitForSecondsRealtime(.22f);
 Require(readyLens==2&&d.rule==-1&&!beast,"CAM 03 sees actual mannequin");
 LeaveOffice();CancelEffect();Clear();
 Disturb(21);var mimic=actors[0].GetComponent<ShopperRig>();yield return null;
 Require(!mimic.bare.gameObject.activeSelf,"faceless disguise");
 d.people[0].stage=1;yield return null;yield return null;
 Require(mimic.bare.gameObject.activeSelf,"faceless reveal");
 Refuse(d.people[0]);Require(d.people[0].stage==3,"refusal sends visitor away");
 Disturb(36);int prior=d.broken;Descend();Require(!d.inside&&d.broken==prior+1&&d.monster==0,"impostor trap");
 Clear();CancelEffect();
 Begin(false);Show("");spawnIn=8000;d.nextEvent=5000;
 Disturb(34);Teleport(new(0,.1f,4));d.yaw=0;d.pitch=3;
 yield return new WaitForSecondsRealtime(.47f);ScreenCapture.CaptureScreenshot("RedShift.png");
 yield return new WaitForSecondsRealtime(.26f);CancelEffect();
 var saved=JsonUtility.FromJson<RunData>(JsonUtility.ToJson(d));Require(saved.horror.found[34],"saved phenomenon history");
 Begin(true);Show("");Disturb(38);Require(!beast&&effect==0,"no anomalies in calm mode");
 Debug.Log("HORROR TEST FINISHED");
 }

}
