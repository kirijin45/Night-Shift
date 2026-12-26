using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 System.Collections.IEnumerator UntilIdle(){
 float elapsed=0;
 while(busy&&elapsed<6){yield return null;elapsed+=Mathf.Min(Time.unscaledDeltaTime,.1f);}
 Require(!busy,"gesture ended");yield return null;
 }
 Ray AimAt(string id){
 var p=eye.WorldToScreenPoint(paymentHits[id].transform.position);
 Require(p.x>0&&p.x<Screen.width&&p.y>Screen.height*.11f&&p.y<Screen.height*.87f,"onscreen "+id);
 return eye.ScreenPointToRay(p);
 }
 System.Collections.IEnumerator HitTest(string id,string dest="",bool undo=false,string capture=""){
 yield return UntilIdle();
 var found=FindPayHit(AimAt(id));Require(id==found,"ray "+id);
 OnPayDown(found,undo);
 if(dest!=""){
 var ray=AimAt(dest);float begin=Time.unscaledTime;
 var start=paymentHits[id].transform.position;var end=paymentHits[dest].transform.position;
 while(Time.unscaledTime-begin<.38f&&dragging!=""){
 float u=(Time.unscaledTime-begin)/.38f;
 MoveDrag(eye.ScreenPointToRay(eye.WorldToScreenPoint(Vector3.Lerp(start,end,u))));
 yield return null;
 }
 if(capture!=""){
 ScreenCapture.CaptureScreenshot(capture+".png");
 yield return null;
 }
 string target=FindPayHit(ray);Require(target==dest,"drop "+dest);
 OnPayUp(target);
 }
 yield return UntilIdle();
 }
 System.Collections.IEnumerator TestAmount(int amount){
 foreach(char digit in amount.ToString())yield return HitTest("key"+System.Array.IndexOf(keys,digit-'0'));
 yield return HitTest("key11");
 }
 System.Collections.IEnumerator PaymentChecks(CustomerData guest){
 yield return new WaitForSecondsRealtime(1.83f);yield return UntilIdle();
 int before=d.bank,customers=d.served;
 Require(paying&&guest.phase==1,"payment open");
 ScreenCapture.CaptureScreenshot("Payment.png");
 yield return TestAmount(9);Require(guest.phase==1&&guest.digits=="","wrong card total");
 yield return TestAmount(Total(guest));Require(guest.phase==2,"terminal amount");
 yield return HitTest("offer","reader",false,"TapCard");
 Require(guest.phase==6&&d.bank==before,"authorization only");
 yield return HitTest("return","offer");Require(guest.phase==4,"return card");
 yield return HitTest("print");Require(guest.phase==5&&d.bank==before,"printed not booked");
 ScreenCapture.CaptureScreenshot("Receipt.png");
 yield return HitTest("slip","offer",false,"GiveReceipt");
 Require(d.served==customers+1&&d.bank==before+Total(guest),"card posted");
 Complete(guest);Require(d.served==customers+1,"no duplicate");
 var c=new CustomerData{type=2,pos=new(-5,0,4.4f),stage=2,phase=1,scanned=3,patience=180,card=true};
 c.basket.AddRange(new[]{0,62,90});d.people.Insert(0,c);var a=Agent(2,c.pos);actors.Insert(0,a);a.transform.forward=Vector3.back;
 RefillBelt();OpenPayment();bankTestDecline=true;
 yield return TestAmount(Total(c));yield return HitTest("offer","reader");bankTestDecline=false;
 Require(c.phase==1&&!c.card&&c.paid==2000,"declined to cash");
 yield return HitTest("offer","slot");
 Require(c.phase==2,"drawer open");
 yield return HitTest("cash4");
 OnPayDown("change",false);OnPayUp("");yield return UntilIdle();
 Require(c.change==100&&changeDish.parent==station,"missed drop");
 yield return HitTest("change","offer");Require(c.phase==2&&c.change==100,"wrong change returned");
 yield return HitTest("cash4","",true);Require(c.change==0,"undo note");
 yield return HitTest("cash4");yield return HitTest("cash4");yield return HitTest("cash3");
 ClosePayment();OpenPayment();yield return UntilIdle();
 Require(c.change==225&&c.pieces[4]==2&&c.pieces[3]==1,"resume drawer");
 var snapshot=JsonUtility.FromJson<CustomerData>(JsonUtility.ToJson(c));
 Require(snapshot.pieces[4]==2&&snapshot.pieces[3]==1&&snapshot.lockedPrice==1719,"drawer JSON");
 yield return HitTest("cash3");yield return HitTest("cash3");yield return HitTest("cash1");yield return HitTest("cash0");
 Require(c.change==281,"exact change");
 yield return new WaitForSecondsRealtime(.32f);ScreenCapture.CaptureScreenshot("CashDrawer.png");
 yield return HitTest("change","offer",false,"GiveChange");Require(c.phase==4,"cash settled");
 c.trouble=5;UpdatePOS();yield return HitTest("roll");Require(c.trouble==0,"replace roll");
 yield return HitTest("print");yield return HitTest("slip","offer");
 Require(d.bank==before+Total(c)+Total(guest)&&d.served==customers+2,"cash posted");
 Debug.Log("POS TEST FINISHED");
 }

}
