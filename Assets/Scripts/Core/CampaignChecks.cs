using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 System.Collections.IEnumerator CampaignChecks(){
 testing=true;free=false;Begin(false);
 int startingMoney=d.wallet;
 Finish();Retry();Require(!S.settled&&d.wallet==startingMoney&&d.elapsed==0&&StoryNight(1),"retry rolls back wage");
 float previous=1000;
 for(int n=1;n<=14;n++){
 d.night=n;float gap=Gap(130,46);
 Require(gap<previous&&gap>=46,"patrol interval "+n);previous=gap;
 }
 d.night=9;Disturb(36);Require(N.end==d.deadline&&N.end-d.elapsed>=260,"verification lasts full minute");
 Begin(false);
 d.night=14;Disturb(40);Require(N.echoAt-d.elapsed>=38*ClockSpeed,"future camera grace");
 Begin(false);
 d.fear=60;d.battery=1;Next();Require(d.battery>=45&&d.fear==15,"overnight recovery");
 Begin(false);
 for(int i=0;i<113;i++)EmptyShelf(i);
 int balance=d.bank;Finish();int orderPrice=dayCost;
 Require(requestStock&&orderPrice>0&&d.bank==balance,"dawn quote before charge");
 Next();Require(d.bank==balance-orderPrice&&Pick()>=0&&d.restocked==0,"day stock billed once");
 Begin(false);for(int i=0;i<113;i++)EmptyShelf(i);
 Finish();requestStock=false;Next();Require(Pick()<0&&d.bank==balance,"declined day order");
 Begin(false);
 d.story=null;ResetStory();Require(S!=null&&S.chapter==1,"legacy slot migration");
 for(int n=1;n<14;n++){d.night=n;bool valid=true;for(int roll=0;roll<100&&n>1;roll++)valid&=earliest[ChooseEvent()]<=n;Require(valid,"premiere gate "+n);}
 d.night=1;
 d.wallet=1500000;BuyUpgrade(14);Require(d.upgrades[14]&&d.wallet==0&&!S.final,"purchase waits for dawn");
 Begin(false);
 Require(studio.ContainsKey("DutyBook")&&studio.ContainsKey("RelayKey")&&studio.ContainsKey("RelayPanel")&&studio.ContainsKey("VoiceDeck"),"four campaign models");
 for(int n=1;n<=14;n++){
 Require(StoryNight(n)&&!S.begun&&S.step==0,"chapter reset "+n);
 Show("");spawnIn=8000;d.elapsed=91;Haunt();
 Require(S.begun&&(premieres[Ch]==0||effect==premieres[Ch]),"premiere "+n);
 if(n==13){ReadNote(5);Tape();}
 ConnectPhone();Reply(n%2+1);Reply(2);
 Require(S.replies[Ch]==n%2+1,"one answer "+n);
 if(n==13){yield return null;ScreenCapture.CaptureScreenshot("Call13.png");yield return new WaitForSecondsRealtime(.32f);}
 Show("");
 switch(n){
 case 1:Advance(1);d.served++;break;
 case 2:cam=4;RecordShot();break;
 case 3:ReadNote(1);Require(S.missing==-1,"restored stock");break;
 case 4:var c=d.people.Find(a=>a.anomaly==22);if(c!=null){c.wait=11;Refuse(c);}break;
 case 5:Power();break;
 case 6:Solve(7);break;
 case 7:ReadNote(0);ReadNote(1);break;
 case 8:d.zones[4]=false;Solve(6);break;
 case 9:VerifyCall();Descend();ReadNote(4);break;
 case 10:Clear();break;
 case 11:LockDoor();break;
 case 12:Teleport(new(-6,.1f,20));ChapterTick();Teleport(new(0,.1f,1));break;
 case 14:cam=6;RecordShot();d.elapsed=N.echoAt;Haunt();Teleport(new(15,.1f,-18));break;
 }
 ChapterTick();
 Require(S.closed[Ch],"quest "+n);
 int money=d.wallet;CompleteArc(n);Require(money==d.wallet,"reward once "+n);
 if(n==7){Show("Задания");yield return null;ScreenCapture.CaptureScreenshot("Tasks.png");yield return new WaitForSecondsRealtime(.28f);}
 if(n==14){
 Require(!Eligible(0)&&!Eligible(4)&&Eligible(2),"locked routes before evidence");
 ReadNote(2);ReadNote(3);d.key=true;ThrowRelay(0);Require(S.relay==0,"wrong switch");
 ThrowRelay(2);ThrowRelay(0);ThrowRelay(1);Require(d.source&&!Eligible(4),"source still needs names");ReleaseNames();Require(S.freed,"relay release");
 d.wallet=1600000;
 }
 d.elapsed=1440;Finish();money=d.wallet;Finish();Require(d.wallet==money,"one wage "+n);
 d=JsonUtility.FromJson<RunData>(JsonUtility.ToJson(d));Require(S.closed[Ch]&&S.settled&&S.replies[Ch]>0,"serialized night "+n);
 Next();yield return null;
 }
 Require(screen=="Выбор"&&Evidence==6&&S.relay==3,"dawn checkpoint");
 ScreenCapture.CaptureScreenshot("Routes.png");yield return new WaitForSecondsRealtime(.35f);
 string checkpoint=JsonUtility.ToJson(d);
 for(int i=0;i<5;i++){
 d=JsonUtility.FromJson<RunData>(checkpoint);int money=d.wallet;
 End(i);Require(S.final&&d.endless&&d.ending==i&&screen=="Финал"&&d.wallet==money-(i==3?1500000:0),"ending "+i+" "+ends[i]);
 yield return new WaitForSecondsRealtime(4.5f);Require(finale&&((i==1||i==3)?!bus:bus!=null),"staged ending "+i);ScreenCapture.CaptureScreenshot("Ending"+i+".png");yield return new WaitForSecondsRealtime(.24f);
 }
 d=JsonUtility.FromJson<RunData>(checkpoint);d.wallet=0;
 Require(!Eligible(3),"no ownership without funds");d.upgrades[14]=true;End(3);Next();
 Require(d.endless&&d.upgrades[14]&&d.night==15&&!Story&&!S.final,"persist ownership into endless");
 Begin(true);Require(!Story,"peaceful campaign bypass");
 Debug.Log("CAMPAIGN TEST FINISHED");
 }

}
