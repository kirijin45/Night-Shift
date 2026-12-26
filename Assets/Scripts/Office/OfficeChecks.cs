using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 void PcTestClick(float x,float y){
 PaintOffice();
 var world=display.TransformPoint(new Vector3(x-720,405-y,0));
 var screenPos=eye.WorldToScreenPoint(world);
 RectTransformUtility.ScreenPointToLocalPointInRectangle(display,screenPos,eye,out var local);
 ClickDisplay(new Vector2(local.x+720,405-local.y));pressMouse=1;
 }
 System.Collections.IEnumerator OfficeChecks(){
 testing=true;Begin(true);Show("");spawnIn=8000;
 Teleport(new(6,.12f,19.77f));d.yaw=0;d.pitch=9;
 yield return new WaitForSecondsRealtime(.42f);
 ScreenCapture.CaptureScreenshot("Workstation.png");yield return new WaitForSecondsRealtime(.28f);
 Require(Physics.Raycast(eye.transform.position,eye.transform.forward,out var hit,3.2f,FreightMask)&&hit.collider.GetComponent<IInteractable>()!=null,"monitor reachable");
 d.zones[3]=false;Desktop();Require(!stationed,"no terminal without power");d.zones[3]=true;
 Desktop();yield return new WaitForSecondsRealtime(1.38f);
 Require(stationed&&readyLens==0&&display.GetComponent<Canvas>().renderMode==RenderMode.WorldSpace,"desktop live preview");
 ScreenCapture.CaptureScreenshot("Desktop.png");yield return new WaitForSecondsRealtime(.26f);
 KeyFeedback(3);
 for(int frame=0;frame<100&&pressKey>.5f;frame++)yield return null;
 Require(Mathf.Approximately(pressKey,.5f),"keyboard press reaches contact frame");
 Require(Vector3.Distance(knuckles[0,0,2].TransformPoint(0,.023f,0),keycaps[3].position)<.042f,"finger contact with key");
 Require(Vector3.Distance(knuckles[1,0,2].TransformPoint(0,.023f,0),buttonL.position)<.026f,"mouse hand alignment");
 ScreenCapture.CaptureScreenshot("Typing.png");yield return new WaitForSecondsRealtime(.27f);
 closeScreen=true;yield return new WaitForSecondsRealtime(.42f);
 Require(eye.fieldOfView<=36&&monitorZoom==1,"screen magnification");
 int bank=d.bank;item=0;
 PcTestClick(122,168);Require(app==1,"catalog via screen ray");
 yield return new WaitForSecondsRealtime(.22f);ScreenCapture.CaptureScreenshot("CatalogPC.png");yield return new WaitForSecondsRealtime(.25f);
 PcTestClick(1111,482);Require(d.orders[0]==6&&d.bank==bank-6*goods[0].cost,"supplier through office");
 PcTestClick(1271,130);PcTestClick(1212,230);Require(d.bank==bank&&d.freight.Count==0,"invoice cancel");
 PcTestClick(132,219);var price=d.price[0];PcTestClick(1264,474);Require(d.price[0]==price+25,"terminal price updates");
 d.wallet=50000;PcTestClick(123,278);PcTestClick(425,677);Require(d.wallet==47500&&d.bank==bank+2500,"office transfer");
 var shopper=new CustomerData{card=true,phase=5,stage=2};shopper.basket.Add(0);Complete(shopper);
 Require(OS.counts[0]==1&&OS.card==d.revenue&&OS.hourly[0]==d.revenue,"sale ledger");
 Desktop();yield return new WaitForSecondsRealtime(.69f);
 closeScreen=true;PcTestClick(118,331);Require(app==4,"sales analytics");
 yield return new WaitForSecondsRealtime(.46f);ScreenCapture.CaptureScreenshot("SalesPC.png");yield return new WaitForSecondsRealtime(.19f);
 PcTestClick(118,440);PcTestClick(785,318);Require(d.upgrades[4]&&CamCount==11,"upgrade extra camera");
 PcTestClick(118,383);Require(app==5,"open video console");
 for(int n=0;n<CamCount;n++){
 Tune(n);yield return new WaitForSecondsRealtime(.51f);
 Require(readyLens==n&&System.Array.FindAll(lenses,c=>c.enabled).Length<=1,"single feed "+n);
 }
 Tune(0);
 var visitor=new CustomerData{type=6,stage=1,pos=new(0,0,1.14f),patience=180};
 d.people.Add(visitor);Spawn(visitor);yield return new WaitForSecondsRealtime(.69f);
 Require(alarmUntil>Time.time&&OS.log.Count>0,"moving visitor detected");
 Tune(1);yield return new WaitForSecondsRealtime(.53f);
 ScreenCapture.CaptureScreenshot("Surveillance.png");yield return new WaitForSecondsRealtime(.22f);
 PcTestClick(655,616);PcTestClick(823,616);Require(zoomLevel==1&&nightVision,"zoom night mode");
 yield return new WaitForSecondsRealtime(.37f);PcTestClick(1044,612);PcTestClick(1234,616);
 Require(shotTex&&OS.shots.Count==1&&shotTex.width==960,"photo gallery");
 PcTestClick(119,550);Require(app==8,"security app");
 PcTestClick(788,465);Require(!Live(5),"disconnect camera line");
 NavigateCam(2);yield return new WaitForSecondsRealtime(.43f);
 Require(BadSignal&&readyLens<0&&pending<0,"video disabled on signal loss");
 d.zones[5]=true;d.night=2;d.calm=false;d.nextEvent=2000;
 Navigate(7);yield return new WaitForSecondsRealtime(.8f);
 Require(photoTex&&OS.photo!=null&&mailNo==2,"unknown photo from camera");
 ScreenCapture.CaptureScreenshot("Mail.png");yield return new WaitForSecondsRealtime(.28f);
 closeScreen=true;NavigateCam(8);yield return new WaitForSecondsRealtime(.63f);
 Require(anomalyUntil>Time.time&&(eye.cullingMask&(1<<29))==0,"camera only anomaly");
 ScreenCapture.CaptureScreenshot("NightCam.png");yield return new WaitForSecondsRealtime(.21f);
 Require(OS.log.Count>0&&d.awards[25],"camera evidence recorded");
 Navigate(9);PcTestClick(471,173);Require(app==5&&cam==4,"map to warehouse feed");
 d.docs[2]=true;Navigate(10);Require(docNo==2,"archive document");
 Navigate(11);PcTestClick(444,282);Require(d.radio&&OS.track==1,"music station");
 var saved=JsonUtility.FromJson<RunData>(JsonUtility.ToJson(d));
 Require(saved.office.shots.Count==1&&saved.office.photo.Length>0&&saved.office.card==OS.card,"office save and restore");
 d.zones[3]=false;yield return null;yield return null;Require(!stationed&&pending<0&&!watcher.gameObject.activeSelf&&System.Array.TrueForAll(lenses,c=>!c.enabled),"stop video on exit");
 Debug.Log("OFFICE TEST FINISHED");
 }

}
