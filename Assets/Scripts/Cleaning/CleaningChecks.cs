using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 bool testPress;
 void SelectCheckTool(int n){selected=System.Array.IndexOf(d.bag,n);Joy();}
 System.Collections.IEnumerator CleaningChecks(){
 Begin(true);Show("");spawnIn=8000;
 Require(Cleanliness==80&&dirt.Count==4,"initial cleaning state");
 Teleport(new(-3,.1f,7.88f));d.yaw=0;d.pitch=56;
 SelectCheckTool(1);yield return new WaitForSecondsRealtime(.52f);
 var juice=dirt.Find(o=>o.data.kind==1);
 Require(focus==juice&&touching&&juice.surface.IsCreated(),"mop physical contact and render texture");
 ScreenCapture.CaptureScreenshot("Spill.png");
 yield return new WaitForSecondsRealtime(.24f);
 testPress=true;yield return new WaitForSecondsRealtime(.66f);
 ScreenCapture.CaptureScreenshot("Mopping.png");
 yield return new WaitForSecondsRealtime(.23f);testPress=false;
 Require(juice.Fraction<.99f&&juice.Fraction>.3f&&Wash.wet<1,"partial wipe under head");
 RememberDirt();int left=juice.left;
 d=JsonUtility.FromJson<RunData>(JsonUtility.ToJson(d));ResetWorld();Show("");spawnIn=8000;
 juice=dirt.Find(o=>o.data.kind==1);
 Require(juice.left==left,"save partial dirt mask");
 SelectCheckTool(1);Wash.wet=0;Wash.water=0;
 yield return new WaitForSecondsRealtime(.43f);testPress=true;yield return null;testPress=false;
 Require(juice.left==left,"dirty mop blocks cleaning");Wash.water=10;
 SelectCheckTool(1);Wash.wet=.24f;Rinse();while(freightBusy)yield return null;
 Require(water==9&&Wash.wet==1,"rinse mop in bucket");
 Wash.wet=0;Wash.water=0;
 Teleport(new(-2,.1f,17.99f));d.pitch=30;d.yaw=180;
 yield return new WaitForSecondsRealtime(.38f);
 Require(Physics.Raycast(eye.transform.position,eye.transform.forward,out var tapHit,2.4f,FreightMask)&&tapHit.collider.name.StartsWith("Мойка"),"reachable wash station");
 UseSink();yield return new WaitForSecondsRealtime(1.17f);
 ScreenCapture.CaptureScreenshot("Water.png");while(freightBusy)yield return null;
 Require(water==10&&Wash.wet==1,"change water");
 Teleport(new(5.14f,.1f,1.02f));d.pitch=11;d.yaw=180;SelectCheckTool(2);
 yield return new WaitForSecondsRealtime(.35f);
 var glass=dirt.Find(o=>o.data.kind==6);testPress=true;yield return new WaitForSecondsRealtime(.4f);testPress=false;
 Require(focus==glass&&glass.left==glass.full,"window needs detergent");
 SuggestTool(glass);testPress=true;yield return new WaitForSecondsRealtime(.65f);testPress=false;
 ScreenCapture.CaptureScreenshot("Foam.png");yield return new WaitForSecondsRealtime(.26f);
 Require(Tool==5&&glass.data.soap>0,"spray on window");
 SelectCheckTool(2);testPress=true;yield return new WaitForSecondsRealtime(.7f);testPress=false;
 Require(glass.left<glass.full,"sponge wipes soaped glass");
 ScreenCapture.CaptureScreenshot("Sponge.png");yield return new WaitForSecondsRealtime(.29f);
 for(int i=0;i<9;i++)if(!dirt.Exists(v=>v.data.kind==i))AddSoil(i,spillSites[i]);
 Require(dirt.Count==9,"nine kinds of dirt");
 Teleport(new(-5,.1f,7.56f));d.yaw=0;d.pitch=56;SelectCheckTool(7);
 yield return new WaitForSecondsRealtime(.41f);testPress=true;
 yield return new WaitForSecondsRealtime(.43f);testPress=false;
 var dust=dirt.Find(o=>o.data.kind==3);
 Require(focus==dust&&dust.left<dust.full,"vacuum contact with dust");
 ScreenCapture.CaptureScreenshot("Vacuum.png");yield return new WaitForSecondsRealtime(.23f);
 foreach(var stain in dirt.ToArray()){
 if(stain.Loose)continue;
 int kind=stain.data.kind;
 for(int y=-4;y<=4&&dirt.Contains(stain);y++)
 for(int x=-4;x<=4&&dirt.Contains(stain);x++){
 var point=stain.transform.TransformPoint(x*.092f,y*.092f,0);var axis=stain.transform.right;
 if(kind==6||kind==8)Brush(stain,5,point,axis,.32f);
 Brush(stain,need[kind],point,axis,.32f);
 }
 Require(!dirt.Contains(stain),"clean surface "+kind);
 }
 var shards=dirt.Find(s=>s.data.kind==4);
 Teleport(new(4.6f,.1f,8.95f));d.yaw=0;d.pitch=58;SelectCheckTool(3);
 yield return new WaitForSecondsRealtime(.48f);
 ScreenCapture.CaptureScreenshot("Broom.png");yield return new WaitForSecondsRealtime(.23f);
 testPress=true;yield return null;testPress=false;while(freightBusy)yield return null;
 Require(shards.data.swept&&Wash.waste==0,"sweep glass into pile");
 SelectCheckTool(4);yield return new WaitForSecondsRealtime(.47f);
 Wash.waste=6;testPress=true;yield return null;testPress=false;
 Require(!freightBusy&&dirt.Contains(shards),"full bag blocks collection");
 Wash.waste=0;
 ScreenCapture.CaptureScreenshot("Scoop.png");yield return new WaitForSecondsRealtime(.23f);
 testPress=true;yield return null;testPress=false;while(freightBusy)yield return null;
 Require(!dirt.Contains(shards)&&Wash.waste==1,"scoop shards into sack");
 SelectCheckTool(6);yield return null;
 foreach(var v in dirt.ToArray()){
 StartFreight(Tidy(v,6));while(freightBusy)yield return null;
 }
 Require(Cleanliness==100&&Wash.waste==3&&d.cleaned==9,"clean store and bag contents");
 Teleport(new(12,.1f,3.31f));d.pitch=14;yield return new WaitForSecondsRealtime(.45f);
 Require(Physics.Raycast(eye.transform.position,eye.transform.forward,out var binHit,2.4f,FreightMask)&&binHit.collider.name.StartsWith("Контейнер"),"outdoor waste container");
 DisposeWaste();yield return new WaitForSecondsRealtime(.86f);ScreenCapture.CaptureScreenshot("Disposal.png");while(freightBusy)yield return null;
 Require(Wash.waste==0&&Wash.removed==3,"dispose outside");
 d.elapsed=Wash.next+.05f;yield return null;yield return null;
 Require(dirt.Count==1,"new dirt over time");
 Debug.Log("CLEANING TEST FINISHED");
 }

}
