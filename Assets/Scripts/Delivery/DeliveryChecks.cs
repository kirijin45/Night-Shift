using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 System.Collections.IEnumerator DeliveryChecks(){
 Begin(true);Show("");spawnIn=8000;
 int cash=d.bank;d.bank=0;
 Require(!Order(0,1)&&d.freight.Count==0,"reject unfunded shipment");
 d.bank=cash;
 Require(Order(0,1)&&d.bank==cash-6*goods[0].cost,"supplier invoice");
 CancelOrder(d.freight[0]);
 Require(d.orders[0]==0&&d.bank==cash,"cancel in transit");
 Order(0,1);var b=d.freight[0];
 for(int i=1;i<=4;i++)Order(i,1);
 Teleport(new(-6,.08f,19.65f));d.yaw=0;d.pitch=9;
 DeliveryTick(26);
 Require(!b.Arrived&&boxes.Count==0,"transit delay");
 yield return new WaitForSeconds(6);
 ScreenCapture.CaptureScreenshot("Delivery.png");yield return new WaitForSecondsRealtime(.32f);
 Require(boxes.Count==4&&d.freight[4].berth==-1,"dock queue");
 if(boxes.Count!=4)yield break;
 Teleport(b.position+new Vector3(0,-.674f,-1.23f));d.pitch=31;
 yield return new WaitForSecondsRealtime(.42f);
 bool found=Physics.Raycast(eye.transform.position,eye.transform.forward,out var dockHit,3.2f,FreightMask)&&dockHit.collider.GetComponent<Carton>()==boxes[0];
 Require(found,"interact with carton on conveyor");
 if(found){var target=dockHit.collider.GetComponent<IInteractable>();target.Use();target.Use();}
 else{Accept(b);TakeCase(boxes[0]);}
 while(freightBusy)yield return null;
 yield return null;
 Require(heldCase&&d.delivered==1&&d.freight[4].berth==0,"receive and release berth");
 Teleport(bench+new Vector3(0,.1f,-1.03f));d.pitch=36;
 yield return new WaitForSecondsRealtime(.32f);
 SetDown();while(freightBusy)yield return null;
 yield return new WaitForSecondsRealtime(.35f);
 Require(!heldCase&&Mathf.Abs(b.position.y-.92f)<.08f,"place case on table");
 if(!heldCase)TakeCase(boxes.Find(v=>v.data==b));
 while(freightBusy)yield return null;
 tapeScale=heldCase.tape.localScale;
 while(slice<1&&!freightBusy){
 CutTape(.025f);
 if(slice>=.52f&&slice<.545f)ScreenCapture.CaptureScreenshot("Unpacking.png");
 yield return null;
 }
 while(freightBusy)yield return null;
 Require(Parcel.open&&!heldCase.tape.gameObject.activeSelf,"tape and flaps");
 Teleport(new(-8.52f,.1f,5.25f));d.yaw=0;d.pitch=41;
 yield return new WaitForSecondsRealtime(.48f);
 ScreenCapture.CaptureScreenshot("Opened.png");yield return new WaitForSecondsRealtime(.32f);
 AimRack();
 Require(targetProduct==0&&targetGap==5,"raycast sixth facing "+targetProduct+"/"+targetGap);
 StartFreight(Extract());while(freightBusy)yield return null;
 yield return new WaitForSecondsRealtime(.47f);
 ScreenCapture.CaptureScreenshot("Placement.png");yield return new WaitForSecondsRealtime(.32f);
 Require(unitHeld&&CanStock(0,5)&&!CanStock(0,0)&&!CanStock(1,5),"item and facing validation");
 d.yaw=-12;
 yield return new WaitForSecondsRealtime(.38f);
 Require(targetProduct==0&&!FreeFacing(0,targetGap)&&ghost&&ghost.gameObject.activeSelf,"occupied slot preview");
 ScreenCapture.CaptureScreenshot("Occupied.png");yield return new WaitForSecondsRealtime(.2f);d.yaw=0;
 SetDown();while(freightBusy)yield return null;
 Require(!unitHeld&&Parcel.count==6,"return held unit");
 StartFreight(StockSequence(5,false));while(freightBusy)yield return null;
 Require(d.stock[0]==5&&FirstGap(0)==4&&d.orders[0]==5,"noncontiguous facing");
 StartFreight(StockSequence(4,true));while(freightBusy)yield return null;
 Require(d.stock[0]==6&&Parcel.count==4&&FirstGap(0)<0,"fill respects capacity");
 StartFreight(Extract());while(freightBusy)yield return null;
 RememberBoxes();d=JsonUtility.FromJson<RunData>(JsonUtility.ToJson(d));ResetWorld();Show("");spawnIn=8000;
 yield return null;
 Require(unitHeld&&handProduct&&Parcel.count==4&&d.orders[0]==4,"reload partial carton with unit in hand");
 d.facingExpiry[2]=2;Recount(0);
 var c=new CustomerData{type=7,pos=ShelfApproach(0),goal=0,budget=3000,patience=120};
 d.people.Add(c);Spawn(c);
 for(int n=0;n<60&&c.basket.Count==0;n++)yield return null;
 Require(c.basket.Contains(0)&&c.lotDates[0]==2&&FreeFacing(0,2),"shopper takes oldest unit");
 c.stage=3;
 EmptyShelf(0);StartFreight(StockSequence(0,true));while(freightBusy)yield return null;
 Require(!heldCase&&d.orders[0]==0&&d.stock[0]==4&&d.restocked==6,"empty carton removed");
 d.people.Clear();ResetWorld();Show("");spawnIn=8000;yield return null;
 Teleport(new(-7.42f,.1f,5.06f));d.yaw=-57;d.pitch=23;
 var shopper=new CustomerData{type=7,pos=ShelfApproach(0),goal=0,budget=3000,patience=120};
 d.people.Add(shopper);Spawn(shopper);var display=actors[actors.Count-1].GetComponent<ShopperRig>();
 yield return new WaitForSecondsRealtime(.54f);
 ScreenCapture.CaptureScreenshot("Shopping.png");
 Require(display&&display.picking,"customer reaches for product");
 Require(display&&display.leg[0].localPosition.y<.76f&&display.knee[0].TransformPoint(0,-.41f,0).y<.24f,"squat with feet near floor");
 yield return new WaitForSecondsRealtime(.88f);
 Require(display&&display.basket.childCount>0,"product transferred to basket");
 ScreenCapture.CaptureScreenshot("Basket.png");yield return new WaitForSecondsRealtime(.17f);
 d.facingExpiry[0]=1;RotateStock();Recount(0);
 Require(d.stock[0]==3,"selective expiry");
 Begin(true);Show("");spawnIn=8000;
 Order(90,1);DeliveryTick(31);Accept(d.freight[0]);TakeCase(boxes[0]);
 while(freightBusy)yield return null;
 Parcel.open=true;heldCase.Fold(1);d.zones[1]=false;
 Require(!CanStock(90,4),"cold chain blocked without power");
 d.zones[1]=true;Require(CanStock(90,4),"cold chain restored");
 Teleport(shelves[10]+new Vector3(.315f,.1f,-1.81f));d.pitch=40;d.yaw=0;
 yield return new WaitForSecondsRealtime(.87f);
 Require(targetProduct==90&&Quaternion.Angle(coolerDoor[0].localRotation,Quaternion.identity)>80,"open refrigerated section");
 var all=true;
 for(int id=0;id<113;id++){
 var p=packs[id,0].transform.position;
 all&=FacingProduct(Rack(id),p)==id&&PointedSlot(id,p.x)==0&&PointedSlot(id,packs[id,5].transform.position.x)==5;
 }
 Require(all,"113 sections and facing boundaries");
 Begin(true);d.deliveryVersion=0;d.facingExpiry=null;d.orders[3]=9;
 ResetWorld();Show("");spawnIn=8000;
 Require(d.freight.Count==2&&d.freight[1].count==3&&d.orders[3]==9&&d.stock[3]==4,"legacy stock migration");
 Manifest();yield return new WaitForSecondsRealtime(.38f);ScreenCapture.CaptureScreenshot("Manifest.png");
 yield return new WaitForSecondsRealtime(.42f);Show("Цены");item=0;
 yield return new WaitForSecondsRealtime(.38f);ScreenCapture.CaptureScreenshot("Order.png");
 yield return new WaitForSecondsRealtime(.42f);
 Debug.Log("DELIVERY TEST FINISHED");
 }

}
