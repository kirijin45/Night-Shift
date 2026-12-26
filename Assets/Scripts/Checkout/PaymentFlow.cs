using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 // Phase 1: offered. 2: drawer open or amount confirmed. 3: authorizing.
 // Phase 4: paid. 5: paper printed. 6: the buyer still needs their card.
 bool paying,busy,exitRequested,bankTestDecline;
 string dragging="",over="",payWarning="";
 float warningUntil;
 Vector3 startPoint;
 Transform moving;
 ShopperRig buyer;
 int inputValue=>int.TryParse(owner.digits,out int cents)?cents:0;
 void ResetDish(){
 changeDish.SetParent(station,true);
 changeDish.localPosition=changeTray-Vector3.up*.028f;
 }
 void SetStationIdle(){
 tillDrawer.localPosition=drawerHome;
 ResetDish();
 foreach(var t in new[]{cardMoney,changeStack,receiptSheet})if(t)Destroy(t.gameObject);
 foreach(var outline in outlines.Values)outline.gameObject.SetActive(false);
 foreach(var b in paymentHits.Values)b.enabled=false;
 roll.gameObject.SetActive(false);printText.text="ЧЕК";tillText.text="24 / 7    MARKET";pinText.text="ГОТОВ";offerText.text="ПОКУПАТЕЛЬ";
 }
 void OpenPayment(){
 if(Front==null)return;
 var from=eye.transform.position;var angle=eye.transform.rotation;var zoom=eye.fieldOfView;
 Show("Касса");RefillBelt();paying=true;exitRequested=false;busy=false;dragging=over=payWarning="";moving=null;
 storedEye=eye.transform.localPosition;storedRot=eye.transform.localRotation;storedFov=eye.fieldOfView;
 eye.transform.SetPositionAndRotation(stationOrigin+new Vector3(0,.847f,-.613f),Quaternion.Euler(53,0,0));eye.fieldOfView=54;
 hands.localPosition=Vector3.zero;cargo.gameObject.SetActive(false);SetStationIdle();
 buyer=actors[d.people.IndexOf(owner)].GetComponent<ShopperRig>();
 if(owner.lockedPrice==0)owner.lockedPrice=Total(owner);
 if(owner.linePrices==null||owner.linePrices.Length!=owner.basket.Count)owner.linePrices=owner.basket.ConvertAll(id=>d.price[id]).ToArray();
 if(owner.phase==1&&(owner.trouble==3||owner.trouble==4))owner.card=false;
 SpeakShopper(owner,"pay");
 if(owner.pieces==null||owner.pieces.Length!=10)owner.pieces=new int[10];
 if(!owner.card){
 if(owner.paid<Total(owner)||owner.phase==1)owner.paid=owner.trouble==4?Mathf.Max(100,(Total(owner)-1)/100*100):Tender(Total(owner));
 if(owner.phase==2){
 tillDrawer.localPosition=drawerOut;
 if(owner.change>0&&System.Array.TrueForAll(owner.pieces,n=>n==0)){
 int rest=owner.change;for(int i=9;i>=0;i--){owner.pieces[i]=rest/coins[i];rest%=coins[i];}
 }
 MakeChange();
 }
 }
 if(owner.phase==1||owner.card&&(owner.phase==2||owner.phase==6||owner.phase==3))MakeOffer();
 if(owner.phase==5)MakeSlip();
 if(owner.phase==3)RunPayment(Authorize());
 if(owner.phase==1)RunPayment(ApproachCounter(from,angle,zoom));
 UpdatePOS();
 }
 int Tender(int amount){
 foreach(int i in new[]{500,1000,2000,5000,10000})if(amount<=i)return i;
 return ((amount+999)/1000)*1000;
 }
 System.Collections.IEnumerator ApproachCounter(Vector3 from,Quaternion angle,float zoom){
 var to=eye.transform.position;var rot=eye.transform.rotation;var end=eye.fieldOfView;
 cardMoney.gameObject.SetActive(false);
 yield return Tween(.335f,u=>{
 eye.transform.position=Vector3.Lerp(from,to,u)+Vector3.up*(Mathf.Sin(Mathf.PI*u)*.067f);
 eye.transform.rotation=Quaternion.Slerp(angle,rot,u);
 eye.fieldOfView=Mathf.Lerp(zoom,end,u);
 });
 cardMoney.gameObject.SetActive(true);
 yield return PresentOffer();
 }
 void LeavePayment(){
 paying=false;exitRequested=false;dragging="";moving=null;
 if(buyer)buyer.paymentReach=0;
 SetStationIdle();
 eye.transform.localPosition=storedEye;eye.transform.localRotation=storedRot;eye.fieldOfView=storedFov;
 cargo.gameObject.SetActive(true);hands.localPosition=new(0,-.083f,0);RestPose();
 }
 void ClosePayment(){
 if(busy){exitRequested=true;return;}
 Show("");
 }
 void WarnPayment(string msg,bool error=false){
 if(error)d.errors++;payWarning=msg;warningUntil=Time.unscaledTime+2.6f;
 Tone(error?145:325,.17f,.36f,station.position);
 }
 bool Accepts(string id){
 if(busy||owner==null)return false;
 if(dragging!="")return id==Destination();
 switch(owner.phase){
 case 1:return owner.trouble==3||owner.trouble==4?id=="offer":owner.card?id.StartsWith("key"):id=="offer";
 case 2:return owner.card?id=="offer"||id=="key9":id.StartsWith("cash")||id=="change"&&owner.change>0;
 case 4:return owner.trouble==5?id=="roll":id=="print";
 case 5:return id=="slip";
 case 6:return id=="return";
 default:return false;
 }
 }
 string Destination()=>dragging=="offer"?(owner.card?"reader":"slot"):"offer";
 string FindPayHit(Ray ray){
 float best=4;string result="";
 foreach(var kv in paymentHits)if(Accepts(kv.Key)&&kv.Value.Raycast(ray,out var hit,best)){result=kv.Key;best=hit.distance;}
 return result;
 }
 void UpdatePOS(){
 int sum=Total(owner);
 string due=Money(sum);
 string amount=owner.phase==3?"СВЯЗЬ…":owner.phase>=4?"ОПЛАЧЕНО":owner.phase==2&&!owner.card?"СДАЧА   "+Money(owner.change):"К ОПЛАТЕ";
 tillText.text=amount+"\n"+due;
 pinText.text=owner.card?(owner.phase==3?"БАНК…":owner.phase>=4?"ОДОБРЕНО":owner.phase==2?"КАРТУ":Money(inputValue)):"НАЛИЧНЫЕ";
 roll.gameObject.SetActive(owner.trouble==5&&owner.phase==4);
 printText.text=owner.phase==4&&owner.trouble==5?"БУМАГА":"ЧЕК";
 offerText.text=owner.phase==1||owner.card&&owner.phase==2?"ОПЛАТА":"ПОКУПАТЕЛЬ";
 foreach(var kv in paymentHits)kv.Value.enabled=Accepts(kv.Key);
 foreach(var kv in outlines)kv.Value.gameObject.SetActive(Accepts(kv.Key)&&(kv.Key==over||!kv.Key.StartsWith("cash")));
 Physics.SyncTransforms();
 }
 void OnPayDown(string id,bool undo){
 if(!Accepts(id))return;
 if(id.StartsWith("key")){RunPayment(ButtonPress(int.Parse(id.Substring(3))));return;}
 if(id.StartsWith("cash")){
 int n=int.Parse(id.Substring(4));
 if(undo&&owner.pieces[n]==0){WarnPayment("Этого номинала в сдаче нет");return;}
 if(!undo&&owner.change+coins[n]>owner.paid){WarnPayment("Выбрано больше внесённой суммы");return;}
 RunPayment(MoveCash(n,undo));return;
 }
 if(id=="print"){RunPayment(PrintReceipt());return;}
 if(id=="roll"){RunPayment(NewRoll());return;}
 if(id=="offer"&&(owner.trouble==3||owner.trouble==4)){RunPayment(ReplaceOffer());return;}
 moving=id=="slip"?receiptSheet:id=="change"?changeStack:cardMoney;
 if(!moving)return;
 if(id=="change")changeDish.SetParent(moving,true);
 dragging=id;startPoint=moving.localPosition;warningUntil=0;
 Tone(id=="change"?1280:342,.06f,.2f,station.position);UpdatePOS();
 }
 void OnPayUp(string id){
 if(dragging=="")return;
 string source=dragging;bool correct=id==Destination();dragging="";
 if(!correct){RunPayment(ReturnDrag());return;}
 if(source=="change"&&owner.change!=owner.paid-Total(owner)){
 WarnPayment("Неверная сдача. Проверьте сумму в лотке",true);RunPayment(ReturnDrag());return;
 }
 RunPayment(Handoff(source));
 }
 void MoveDrag(Ray ray){
 var plane=new Plane(Vector3.up,stationOrigin+Vector3.up*.204f);
 if(plane.Raycast(ray,out float dist)){
 var target=ray.GetPoint(dist)-stationOrigin;
 target.x=Mathf.Clamp(target.x,-.582f,.582f);target.z=Mathf.Clamp(target.z,-.37f,.33f);target.y=.204f;
 if(dragging=="slip")target.z+=.118f;
 moving.localPosition=Vector3.Lerp(moving.localPosition,target,1-Mathf.Exp(-Time.unscaledDeltaTime*24));
 moving.localRotation=dragging=="change"?Quaternion.identity:Quaternion.Euler(-7,6,-5);
 }
 }
 void PayTick(){
 if(Front==null||Front!=owner){Show("");return;}
 if(!busy&&owner.anomaly==29&&owner.phase==1){Vanish(owner);return;}
 var ray=eye.ScreenPointToRay(m.position.ReadValue());over=FindPayHit(ray);
 if(!busy&&!testing){
 if(dragging==""){
 if(m.leftButton.wasPressedThisFrame||m.rightButton.wasPressedThisFrame)OnPayDown(over,m.rightButton.wasPressedThisFrame);
 }else{
 MoveDrag(ray);
 if(m.leftButton.wasReleasedThisFrame||!m.leftButton.isPressed||m.rightButton.wasPressedThisFrame)OnPayUp(m.rightButton.wasPressedThisFrame?"":over);
 }
 }
 AnimatePayment();UpdatePOS();
 }
 string PayHint(){
 if(Time.unscaledTime<warningUntil)return payWarning;
 if(dragging!="")return dragging=="offer"?(owner.card?"Приложите карту к верхней части терминала":"Положите деньги в приёмник под дисплеем"):"Передайте в верхний правый лоток покупателя";
 if(owner.phase==1&&owner.trouble==3)return "Поддельная купюра • нажмите на неё, чтобы вернуть";
 if(owner.phase==1&&owner.trouble==4)return "Недостаточно денег • нажмите на оплату для замены";
 if(owner.phase==1)return owner.card?"Введите сумму в центах на терминале справа и нажмите OK":"Перетащите купюру из правого лотка в приёмник по центру";
 if(owner.phase==2){
 if(owner.card)return "Перетащите карту на считыватель терминала • С для сброса";
 if(over.StartsWith("cash"))return currency[int.Parse(over.Substring(4))]+"     ЛКМ добавить   /   ПКМ убрать   •   сдачу передайте из левого лотка";
 return "ЛКМ добавить, ПКМ убрать • перетащите сдачу из левого лотка покупателю";
 }
 if(owner.phase==3)return "Ожидайте подтверждения банка";
 if(owner.phase==6)return "Верните карту с терминала в лоток покупателя";
 if(owner.phase==4)return owner.trouble==5?"Бумага закончилась • установите новый рулон на принтере":"Нажмите зелёную кнопку «ЧЕК» на принтере слева";
 return "Зажмите ЛКМ на чеке и передайте его покупателю справа";
 }
 void PaymentHud(){
 RectFill(22,18,1236,72,"081719ed");RectFill(22,18,5,72,"f5ba56");
 L("К ОПЛАТЕ",42,26,213,14,"b0c6be");L(Money(Total(owner)),40,44,199,26,"ffda85");
 if(owner.card){
 L("БАНКОВСКАЯ КАРТА",228,26,333,14,"b0c6be");L(owner.phase==3?"Запрос в банк":owner.phase>=4?"Оплачено":Money(inputValue),228,46,325,21);
 }else{
 L("ВНЕСЕНО",220,26,172,14,"b0c6be");L(Money(owner.paid),220,46,185,22);
 L("В ЛОТКЕ",394,26,180,14,"b0c6be");L(Money(owner.change),394,46,175,22,"77efba");
 if(d.upgrades[6]||d.difficulty==0){L("СДАЧА",558,26,163,14,"b0c6be");L(Money(owner.paid-Total(owner)),558,46,165,22);}
 }
 L(owner.anomaly==27?"Серия 2049 года":owner.anomaly==28?"«Вчерашнюю смену, пожалуйста»":"«"+lines[owner.type]+"»",735,41,349,17);
 if(!busy&&dragging==""&&owner.phase==1&&B("Отказать",1098,31,141))Refuse(owner);
 RectFill(22,643,1236,58,"081719f0");
 L(PayHint(),40,659,1030,19,Time.unscaledTime<warningUntil?"ffa479":"ffdf99");
 L("Esc   Выйти",1111,662,136,16,"accebf");
 }

}
