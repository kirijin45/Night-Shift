using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 readonly List<Carton> boxes=new();
 Carton heldCase;
 int manifestPage;
 float doorLift;
 bool freightBusy,unitHeld;
 int Capacity=>d.upgrades[12]?24:12;
 Shipment AddShipment(int sku,int qty,int paid,float eta,int expiry){
 var b=new Shipment{number=++d.shipmentId,sku=sku,count=qty,cost=paid,seconds=eta,expiry=expiry};
 d.freight.Add(b);d.orders[sku]+=qty;return b;
 }
 bool Order(int sku,int qty){
 int cost=6*qty*goods[sku].cost;
 if(qty<1||d.freight.Count+qty>Capacity||d.orders[sku]+6*qty>(d.upgrades[12]?60:12)){Say("Нет места. Сначала разгрузите предыдущие партии.");return false;}
 if(d.bank<cost){Say("Недостаточно денег в бюджете магазина");return false;}
 d.bank-=cost;
 for(int j=0;j<qty;j++)AddShipment(sku,6,cost/qty,30,0);
 Say("Заказ принят • "+qty+" кор. • прибытие через 30 с",6);return true;
 }
 void CancelOrder(Shipment b){
 if(b.Arrived||!d.freight.Remove(b))return;
 d.bank+=b.cost;d.orders[b.sku]-=b.count;Say("Заказ отменён • возвращено "+Money(b.cost));
 }
 void Accept(Shipment b){
 if(!b.Arrived||b.received||b.berth<0)return;
 b.received=true;d.delivered++;d.xp+=4;
 Tone(812,.12f,.29f,P);Say("Принята партия № "+b.number+" • E взять коробку");
 }
 int FreeBerth(){
 for(int i=0;i<4;i++)if(!d.freight.Exists(b=>b.berth==i))return i;
 return -1;
 }
 Vector3 DockPosition(int berth)=>conveyor+new Vector3((berth-1.5f)*.677f,.774f,0);
 void RestoreDeliveries(){
 foreach(var v in boxes)if(v){v.gameObject.SetActive(false);Destroy(v.gameObject);}
 if(handProduct)Destroy(handProduct.gameObject);if(knife)knife.gameObject.SetActive(false);cutting=false;slice=0;
 boxes.Clear();carrying=-1;heldCase=null;unitHeld=false;freightBusy=false;HideGhost();doorLift=0;
 if(d.freight==null)d.freight=new();
 if(d.deliveryVersion==0){
 int[] old=d.orders;d.orders=new int[113];
 for(int id=0;id<113;id++)for(int n=old[id];n>0;n-=6)AddShipment(id,Mathf.Min(6,n),0,0,d.night+goods[id].life);
 d.deliveryVersion=1;
 }
 foreach(var b in d.freight){
 if(!b.Arrived)continue;
 if(b.berth<0&&!b.held&&b.position==Vector3.zero)continue;
 var v=MakeCarton(b);
 if(b.held){heldCase=v;carrying=b.sku;unitHeld=d.unitSelected&&b.open;AttachCase(v);}
 }
 DeliveryTick(0);if(!heldCase)cargo.gameObject.SetActive(true);
 }
 void RememberBoxes(){
 d.unitSelected=unitHeld;
 foreach(var v in boxes){
 if(v.data.held||v.data.berth>=0)continue;
 v.data.position=v.transform.position;v.data.yaw=v.transform.eulerAngles.y;
 }
 }
 void DeliveryTick(float step){
 bool vanHere=false;float soon=float.MaxValue;int arrivals=0;
 foreach(var b in d.freight){
 if(b.seconds>0){
 b.seconds=Mathf.Max(0,b.seconds-step);
 if(b.seconds<=0){Say("Поставка • примите груз на складе слева",6);Tone(510,.23f,.51f,P);Tone(720,.23f,.49f,P,.23f);}
 else{soon=Mathf.Min(soon,b.seconds);continue;}
 }
 if(b.expiry==0)b.expiry=d.night+goods[b.sku].life+(b.sku>=90&&d.upgrades[7]?3:0);
 if(!b.received)arrivals++;
 if(b.held||b.berth<0&&b.position!=Vector3.zero)continue;
 if(b.berth<0){
 b.berth=FreeBerth();if(b.berth<0)continue;
 b.position=DockPosition(b.berth);var view=MakeCarton(b);
 if(step>0)view.transform.position=b.position+Vector3.forward*1.52f;
 }
 if(!b.received)vanHere=true;
 }
 foreach(var v in boxes){
 if(v.data.berth>=0)v.transform.position=Vector3.MoveTowards(v.transform.position,v.data.position,step*1.12f);
 if(!v.data.held&&v.transform.position.y< -13){v.data.position=bench+Vector3.up*.94f;v.rb.position=v.data.position;v.rb.linearVelocity=Vector3.zero;}
 }
 bool visible=vanHere||soon<=6;
 doorLift=Mathf.MoveTowards(doorLift,visible?1:0,step*.65f);
 shutter.position=new(-6,doorLift*2.85f,22.94f);
 van.gameObject.SetActive(visible||doorLift>0);
 van.position=new(-6,0,24.51f+(vanHere?0:soon<=6?soon*1.23f:7*(1-doorLift)));
 dockText.text=arrivals>0?"ГРУЗ   /   "+arrivals:soon<float.MaxValue?Mathf.CeilToInt(soon)+" СЕК":"ПРИЁМКА";
 }
 void Manifest(){manifestPage=0;Show("Поставка");}
 void DeliveryPanel(){
 int last=Mathf.Max(0,(d.freight.Count-1)/5);manifestPage=Mathf.Clamp(manifestPage,0,last);
 L("Коробки   "+d.freight.Count+" / "+Capacity+"       Принято за смену   "+d.delivered+"       Бюджет   "+Money(d.bank),295,136,704,18,"80e9c2");
 if(d.freight.Count==0)L("Нет активных заказов. Выберите товар в каталоге.",300,230,670,22);
 for(int j=0;j<5;j++){
 int n=manifestPage*5+j;if(n>=d.freight.Count)break;
 var b=d.freight[n];float y=186+j*67;
 RectFill(295,y,689,60,"1d3031");
 L("№ "+b.number.ToString("000")+"    "+goods[b.sku].title+"  × "+b.count,306,y+5,446,19);
 string status=!b.Arrived?"В пути • "+Mathf.CeilToInt(b.seconds)+" с":b.held?"В руках":b.berth<0?(b.position==Vector3.zero?"Ожидает места на приёмке":"Разгружено"):b.received?"Заберите с рольганга":"Ожидает приёмки";
 L(status+"    /    "+Money(b.cost),306,y+32,468,16,"afc5be");
 if(!b.Arrived){if(B("Отменить",794,y+8,177)){CancelOrder(b);break;}}
 else if(!b.received&&b.berth>=0&&P.z>16&&P.x<0){if(B("Принять",794,y+8,177))Accept(b);}
 else L("Полка "+(Rack(b.sku)+1),812,y+16,156,17,"ffda8b");
 }
 if(B("‹",296,554,60))manifestPage=Mathf.Max(0,manifestPage-1);
 L((manifestPage+1)+" / "+(last+1),375,563,82);
 if(B("›",453,554,60))manifestPage=Mathf.Min(last,manifestPage+1);
 if(B("Каталог",534,554,202))Show("Заказы");
 if(B("К разгрузке",750,554,233))Show("");
 }

}
