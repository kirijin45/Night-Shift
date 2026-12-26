using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 int[] coins={1,5,10,25,100,500,1000,2000,5000,10000};

 void Checkout(){if(!Live(2)){Say("Нет питания кассы");return;}if(Front==null){Say("Очередь пуста");return;}if(carrying>=0){Say("Сначала разгрузите коробку");return;}if(Front.phase==0)OpenLane();else OpenPayment();}
 int Total(CustomerData c){if(c.lockedPrice>0)return c.lockedPrice;int total=0;foreach(int i in c.basket)total+=d.price[i];return total;}
 void Complete(CustomerData c){
 if(c==null||c.stage!=2||c.phase!=5)return;
 int sum=Total(c);LogSale(c,sum);d.bank+=sum;d.revenue+=sum;d.served++;d.total++;d.sales+=c.basket.Count;foreach(int i in c.basket)d.cost+=goods[i].cost;
 if(c.type>=8||c.anomaly==25){Breach();Hunt(c.type==8?1:0,c.pos);}
 c.stage=3;Show("");if(!Speaking){Voice("thanks"+Hero);AppendLine("bye"+c.type,c.type>=8?4:0,c.pos+Vector3.up*1.52f);}RefillBelt();Say((c.card?"Карта  ":"Наличные  ")+Money(sum),1.65f);Tone(980,.19f,.32f,P);
 }

}
