using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 void Require(bool ok,string reason){if(!ok)Debug.LogError("CHECK FAILED "+reason);else Debug.Log("CHECK PASS "+reason);}
 System.Collections.IEnumerator ScannerCheck(){
 yield return new WaitForSecondsRealtime(.8f);
 var guest=new CustomerData{type=7,pos=new(-5,0,4.4f),stage=2,patience=180,card=true};
 guest.basket.AddRange(new[]{0,62,90});d.people.Insert(0,guest);var person=Agent(7,guest.pos);actors.Insert(0,person);person.transform.forward=Vector3.back;
 Teleport(new(-5,.14f,2.52f));d.yaw=0;d.pitch=5;RefillBelt();
 yield return new WaitForSecondsRealtime(1.9f);ScreenCapture.CaptureScreenshot("Visitor.png");
 yield return new WaitForSecondsRealtime(.65f);OpenLane();
 yield return new WaitForSecondsRealtime(.9f);ScreenCapture.CaptureScreenshot("Checkout.png");
 yield return new WaitForSecondsRealtime(.6f);
 foreach(var box in belt){
 var ray=eye.ScreenPointToRay(eye.WorldToScreenPoint(box.transform.position));
 Require(ItemAt(ray)==box,"cursor "+box.slot);
 }
 var x=belt[2];PickUp(x);
 var centre=DragPoint(eye.ScreenPointToRay(eye.WorldToScreenPoint(lens)));
 Require(Vector3.Distance(centre,new Vector3(lens.x,1.214f,lens.z))<.001f,"drag projection");
 x.transform.position=centre;TestRead(.4f);Require(guest.scanned==0,"orientation");
 x.transform.rotation=Quaternion.Euler(-90,0,0);x.transform.position=centre+Vector3.right*.45f;TestRead(.4f);Require(guest.scanned==0,"position");
 x.transform.position=centre;ScanPose(1);ScreenCapture.CaptureScreenshot("Grip.png");TestRead(.4f);
 Require(guest.scanned==1&&guest.basket[0]==90,"scan");PickUp(x);Require(!picked,"duplicate");
 yield return new WaitForSecondsRealtime(.7f);
 foreach(var prod in belt)if(!prod.read){PickUp(prod);prod.transform.SetPositionAndRotation(centre,Quaternion.Euler(-90,0,0));TestRead(.4f);}
 Require(guest.phase==1&&guest.scanned==3&&Subtotal()==Total(guest),"total");
 yield return PaymentChecks(guest);
 Debug.Log("CHECKOUT TEST FINISHED");
 yield return new WaitForSecondsRealtime(.8f);Show("");Teleport(new(4,.13f,1.8f));d.yaw=44;d.pitch=8;yield return new WaitForSecondsRealtime(1);ScreenCapture.CaptureScreenshot("Bakery.png");
 yield return new WaitForSecondsRealtime(1);
 }

}
