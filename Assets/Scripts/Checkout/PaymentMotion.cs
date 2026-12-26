using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 Vector3 contact;
 int activeHand=-1;
 float squeeze;
 bool pressing;
 void RunPayment(System.Collections.IEnumerator task){
 busy=true;UpdatePOS();StartCoroutine(PlayGesture(task));
 }
 System.Collections.IEnumerator PlayGesture(System.Collections.IEnumerator task){
 yield return task;
 activeHand=-1;moving=null;pressing=false;busy=false;
 if(!paying)yield break;
 if(exitRequested)Show("");else UpdatePOS();
 }
 System.Collections.IEnumerator Tween(float duration,System.Action<float> action){
 float elapsed=0;
 while(elapsed<duration){
 float u=elapsed/duration;
 action(u*u*(3-2*u));yield return null;elapsed+=Mathf.Min(duration*.5f,runningRoute?dt:Time.unscaledDeltaTime);
 }
 action(1);
 }
 void Reach(int hand,Vector3 position,float grip,bool point=false){
 activeHand=hand;contact=position;squeeze=grip;pressing=point;
 }
 Vector3 GripOffset(string source)=>source=="change"?new Vector3(-.079f,.007f,-.065f):source=="slip"?new Vector3(-.044f,0,-.183f):new Vector3(.045f,0,-.023f);
 void AnimatePayment(){
 float step=Mathf.Min(Time.unscaledDeltaTime,.07f);
 if(dragging!="")Reach(dragging=="change"||dragging=="slip"?0:1,moving.localPosition+GripOffset(dragging),.62f);
 for(int h=0;h<2;h++){
 int side=h*2-1;
 if(h!=activeHand){
 Pose(h,new Vector3(.33f*side,-.315f,.427f),Quaternion.Euler(64,-side*21,0)*Quaternion.AngleAxis(-side*28,Vector3.up),.41f,step);
 continue;
 }
 float yaw=Mathf.Clamp((contact.x-side*.33f)*54,-58,58);
 Quaternion rotation=Quaternion.Euler(pressing?64:57,yaw,0)*Quaternion.AngleAxis(-side*(pressing?5:31),Vector3.up);
 var point=hands.InverseTransformPoint(stationOrigin+contact);
 var finger=pressing?new Vector3(-.031f*side,.187f,.025f):new Vector3(-.034f*side,.144f,.044f);
 var wrist=point-rotation*finger;
 Pose(h,wrist,rotation,squeeze,step*1.65f);
 float blend=1-Mathf.Exp(-step*46);
 for(int j=0;j<5;j++)for(int a=0;a<3;a++){
 var joint=knuckles[h,j,a];
 var target=pressing&&j==0?Quaternion.Euler(a==0?6:a==1?9:13,0,a==0?4:0):Flex(j,a,j==0?squeeze*.74f:squeeze);
 joint.localRotation=Quaternion.Slerp(joint.localRotation,target,blend);
 }
 var tip=knuckles[h,0,2].TransformPoint(0,.022f,.007f);
 if(pressing)wrists[h].position+=(stationOrigin+contact-tip)*blend;
 }
 }
 System.Collections.IEnumerator Carry(Transform item,int hand,Vector3 to,float duration,float lift,Vector3 offset=default){
 var from=item.localPosition;var angle=item.localRotation;
 yield return Tween(duration,u=>{
 float arc=Mathf.Sin(Mathf.PI*u);
 item.localPosition=Vector3.Lerp(from,to,u)+Vector3.up*(lift*arc);
 item.localRotation=item==changeStack?Quaternion.identity:Quaternion.Slerp(angle,Quaternion.identity,u)*Quaternion.Euler(-10*arc,arc*5,arc*6);
 Reach(hand,item.localPosition+offset,.63f+.08f*arc);
 });
 }
 System.Collections.IEnumerator PresentOffer(){
 Vector3 end=saleTray;var start=end+new Vector3(.217f,.206f,.215f);
 yield return Tween(.52f,u=>{
 buyer.paymentReach=u;cardMoney.localPosition=Vector3.Lerp(start,end,u)+Vector3.up*(Mathf.Sin(Mathf.PI*u)*.035f);
 cardMoney.localRotation=Quaternion.Euler(-16*(1-u),18*(1-u),6*(1-u));
 });
 Tone(277,.09f,.23f,station.position);
 yield return Tween(.23f,u=>buyer.paymentReach=1-u);
 }
 System.Collections.IEnumerator ReplaceOffer(){
 yield return Collect(cardMoney);
 owner.card=true;owner.trouble=0;owner.paid=0;owner.digits="";
 MakeOffer();yield return PresentOffer();
 }
 System.Collections.IEnumerator Collect(Transform item){
 var home=item.localPosition;
 yield return Tween(.22f,t=>buyer.paymentReach=t);
 yield return Tween(.38f,t=>{
 buyer.paymentReach=1-t;item.localPosition=home+new Vector3(.24f,.13f,.24f)*t;
 item.localRotation=Quaternion.Euler(-18*t,10*t,0);
 });
 item.gameObject.SetActive(false);
 }
 System.Collections.IEnumerator ReturnDrag(){
 int hand=startPoint.x<0?0:1;
 yield return Carry(moving,hand,startPoint,.22f,.048f,GripOffset(moving==changeStack?"change":moving==receiptSheet?"slip":"offer"));
 if(moving==changeStack)ResetDish();
 }
 System.Collections.IEnumerator ButtonPress(int i){
 var key=keyFaces[i];var home=key.localPosition;
 yield return Tween(.112f,u=>Reach(1,home+Vector3.up*Mathf.Lerp(.104f,.017f,u),.75f,true));
 Tone(i==11?891:534,.075f,.23f,station.position);
 yield return Tween(.087f,u=>key.localPosition=home-Vector3.up*.005f*Mathf.Sin(u*Mathf.PI));
 key.localPosition=home;
 if(i==9){owner.digits="";owner.phase=1;}
 else if(i==11){
 if(inputValue!=Total(owner)){WarnPayment("Сумма не совпадает. Введите её заново в центах",true);owner.digits="";}
 else{owner.phase=2;warningUntil=0;}
 }else if(owner.digits.Length<8){owner.digits+=keys[i];warningUntil=0;}
 UpdatePOS();
 }
 System.Collections.IEnumerator MoveCash(int n,bool undo){
 var c=owner;var origin=drawerOut+Cell(n);int notes=0;
 for(int i=4;i<10;i++)notes+=c.pieces[i];
 var end=changeTray+StackPoint(n,Mathf.Min(8,(n<4?c.pieces[n]:notes)-(undo?1:0)));
 int hand=n<4?(n<2?0:1):(n<7?0:1);
 var from=undo?end:origin;var to=undo?origin:end;
 yield return Tween(.146f,u=>Reach(hand,from+Vector3.up*(.12f*(1-u)),u*.71f));
 if(undo){c.pieces[n]--;c.change-=coins[n];MakeChange();}
 var piece=MakeCash(n,station);piece.localPosition=from;
 if(n>=4&&!undo)piece.localRotation=Quaternion.Euler(0,90,0);
 Fx(n<4?"coin":"foil",station.position,.44f,3,.94f+.025f*n);
 yield return Carry(piece,hand,to,.287f,.124f);
 Destroy(piece.gameObject);
 if(!undo){c.pieces[n]++;c.change+=coins[n];MakeChange();}
 warningUntil=0;
 }
 System.Collections.IEnumerator Drawer(bool open){
 Fx("drawer",station.position,.62f,3,open?1:.86f);
 var from=tillDrawer.localPosition;
 yield return Tween(.39f,t=>tillDrawer.localPosition=Vector3.Lerp(from,open?drawerOut:drawerHome,t));
 Tone(274,.078f,.37f,station.position);
 }
 System.Collections.IEnumerator Authorize(){
 owner.phase=3;UpdatePOS();activeHand=-1;
 Tone(962,.13f,.35f,station.position);yield return new WaitForSecondsRealtime(1.13f);
 if(testing?bankTestDecline:Random.value<.08f){
 Voice("decline",0,owner.pos+Vector3.up*1.52f,true);Tone(155,.25f,.53f,station.position);WarnPayment("Банк отклонил платёж. Покупатель платит наличными");
 yield return Carry(cardMoney,1,saleTray,.48f,.097f);activeHand=-1;yield return Collect(cardMoney);
 owner.phase=1;owner.card=false;owner.digits="";owner.paid=Tender(Total(owner));
 MakeOffer();yield return PresentOffer();
 }else{
 owner.phase=6;owner.paid=Total(owner);Tone(830,.14f,.38f,station.position);Tone(1174,.17f,.28f,station.position,.11f);
 }
 }
 System.Collections.IEnumerator Handoff(string source){
 var item=moving;
 if(source=="offer"){
 if(owner.card){
 yield return Carry(item,1,reader+Vector3.up*.005f,.23f,.01f,GripOffset(source));
 yield return Authorize();
 }else{
 yield return Carry(item,1,cashSlot,.21f,.02f,GripOffset(source));
 var take=item.localPosition;
 yield return Tween(.19f,t=>{item.localScale=new(1,1,1-t);item.localPosition=take+Vector3.forward*t*.037f;Reach(1,item.localPosition,.56f);});
 item.gameObject.SetActive(false);activeHand=-1;
 owner.phase=owner.paid==Total(owner)?4:2;
 if(owner.phase==2){MakeChange();yield return Drawer(true);}
 }
 yield break;
 }
 bool paper=source=="slip";
 var trayOffset=source=="change"?Vector3.up*.038f:Vector3.zero;
 yield return Carry(item,source=="return"?1:0,saleTray+trayOffset+(paper?Vector3.forward*.126f:Vector3.zero),.24f,.024f,GripOffset(source));
 if(source=="change")changeDish.SetParent(station,true);
 activeHand=-1;Tone(source=="change"?1360:375,.1f,.3f,station.position);
 yield return Collect(item);
 if(source=="change"){
 var home=changeTray-Vector3.up*.028f;
 yield return Carry(changeDish,0,home,.46f,.177f,GripOffset("change"));
 ResetDish();activeHand=-1;
 yield return Drawer(false);
 }
 if(paper){Complete(owner);yield break;}
 owner.phase=4;UpdatePOS();
 }
 System.Collections.IEnumerator NewRoll(){Voice("paper"+Hero,0,null,true);
 yield return Tween(.22f,t=>Reach(0,roll.localPosition+Vector3.up*(.12f*(1-t)),t*.78f));
 yield return Carry(roll,0,printerBase+Vector3.up*.129f,.32f,.082f);
 roll.gameObject.SetActive(false);roll.localPosition=new(-.54f,.205f,.255f);
 Tone(317,.19f,.35f,station.position);owner.trouble=0;
 }
 System.Collections.IEnumerator PrintReceipt(){
 var home=printKey.localPosition;
 yield return Tween(.16f,u=>Reach(0,home+Vector3.up*Mathf.Lerp(.109f,.007f,u),.7f,true));
 yield return Tween(.12f,u=>printKey.localPosition=home-Vector3.up*.004f*Mathf.Sin(u*Mathf.PI));
 activeHand=-1;owner.printedAt=Clock;MakeSlip();
 Fx("print",station.position,.43f);
 yield return Tween(.66f,t=>receiptSheet.localScale=new(1,1,Mathf.Max(.002f,t)));
 owner.phase=5;
 }

}
