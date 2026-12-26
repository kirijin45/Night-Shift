using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 void CatalogUI(){
 Btn("‹",306,105,56,52,()=>PageBy(-1));Txt((catalogStart+1)+" – "+Mathf.Min(113,catalogStart+6)+"  /  113",384,110,220,24);
 Btn("›",594,105,56,52,()=>PageBy(1));
 Btn("Мало товара",671,105,223,52,()=>{for(int j=1;j<=113;j++){int n=(item+j)%113;if(d.stock[n]<3){item=n;catalogStart=n/6*6;return;}}Say("Дефицита нет");});
 Btn("Накладные   "+d.freight.Count,1139,105,273,52,()=>Navigate(12));
 for(int i=0;i<6&&i+catalogStart<113;i++){
 int id=catalogStart+i;int y=179+i*91;
 Btn((id+1).ToString("000")+"    "+goods[id].title,306,y,485,80,()=>item=id,item==id);
 Txt(d.stock[id]+" / 6",815,y+17,115,26,d.stock[id]<3?amber:mint);
 }
 BoxUI(930,179,482,535,cardInk);
 Txt(goods[item].title,952,190,445,29,paper,67,true);
 Txt(LocationName(item),952,257,442,22,mint);
 Txt("Закупка     "+Money(goods[item].cost)+"\nЦена         "+Money(d.price[item])+"\nНа складе и в пути     "+d.orders[item],952,310,442,26,paper,120);
 if(app==1){
 Btn("6 шт.    /    "+Money(6*goods[item].cost),952,452,436,70,()=>Order(item,1),true);
 Btn("12 шт.   /    "+Money(12*goods[item].cost),952,535,436,70,()=>Order(item,2));
 Btn("Изменить цену",952,617,436,70,()=>Navigate(2));
 }else{
 Btn("− 25 ¢",952,452,210,70,()=>Reprice(-25));Btn("+ 25 ¢",1178,452,210,70,()=>Reprice(25));
 Btn("Вернуть базовую цену",952,535,436,70,()=>Reprice(goods[item].price-d.price[item]));
 Txt(d.price[item]>=goods[item].price*1.66f?"Слишком дорого для клиентов":"Маржа  "+Money(d.price[item]-goods[item].cost),952,625,436,24,amber);
 }
 }
 void Reprice(int by){d.price[item]=Mathf.Clamp(d.price[item]+by,1,999999);Recount(item);Say("Ценник обновлён • "+goods[item].title);}
 void Invoices(){
 orderStart=Mathf.Min(orderStart,Mathf.Max(0,(d.freight.Count-1)/6*6));
 Btn("‹",308,101,60,55,()=>PageBy(-1));Btn("›",383,101,60,55,()=>PageBy(1));
 Txt("Места   "+d.freight.Count+" / "+Capacity,480,108,430,26,mint);Btn("В каталог",1170,101,240,55,()=>Navigate(1));
 if(d.freight.Count==0)Txt("Активных поставок нет",330,295,900,32,dim);
 for(int j=0;j<6&&orderStart+j<d.freight.Count;j++){
 var b=d.freight[orderStart+j];int y=184+91*j;
 BoxUI(305,y,1107,79,cardInk);
 Txt("#"+b.number+"   "+goods[b.sku].title+" × "+b.count,323,y+13,410,23,paper,55);
 Txt(Money(b.cost),757,y+16,164,23,amber);
 Txt(!b.Arrived?Mathf.CeilToInt(b.seconds)+" с":b.received?"Принято":b.berth<0?"В очереди":"На приёмке",925,y+16,204,24,mint);
 if(!b.Arrived)Btn("Отменить",1176,y+11,214,56,()=>CancelOrder(b));
 }}
 void Accounts(){
 NumberBox(307,104,354,"Счёт магазина",Money(d.bank));NumberBox(678,104,350,"Личный счёт",Money(d.wallet),amber);NumberBox(1046,104,365,"Валовая прибыль",Money(d.revenue-d.cost));
 BoxUI(307,249,1104,315,cardInk);
 Txt("Выручка\nСебестоимость проданного\nНаличными\nКартой",338,260,650,29,paper,289);
 Txt(Money(d.revenue)+"\n"+Money(d.cost)+"\n"+Money(OS.cash)+"\n"+Money(OS.card),1028,260,348,29,mint,289);
 Txt("Перевод с личного счёта в бюджет магазина",307,583,1024,24,dim);
 for(int i=0;i<3;i++){int amount=new[]{2500,10000,50000}[i];Btn("Внести   "+Money(amount),307+370*i,647,354,72,()=>{if(d.wallet<amount){Say("Недостаточно денег");return;}d.wallet-=amount;d.bank+=amount;Say("Перевод выполнен");});}
 }
 void SalesUI(){
 NumberBox(307,104,354,"Продано товаров",d.sales.ToString());NumberBox(678,104,350,"Средний чек",Money(d.revenue/Mathf.Max(1,d.served)),amber);NumberBox(1046,104,365,"Репутация",d.rep+" / 100");
 BoxUI(307,249,676,469,cardInk);Txt("ВЫРУЧКА ПО ЧАСАМ",329,265,580,22,dim);
 int max=1;foreach(int v in OS.hourly)max=Mathf.Max(max,v);
 for(int i=0;i<8;i++){
 int x=335+i*80;float h=254f*OS.hourly[i]/max;
 BoxUI(x,631-h,46,h+3,i==Mathf.FloorToInt(d.elapsed/180)?amber:mint);
 Txt(((22+i)%24).ToString("00"),x,643,70,23,dim);Txt(Money(OS.hourly[i]),x-14,580-h,80,OS.hourly[i]>=100000?15:18);
 }
 BoxUI(1003,249,408,469,cardInk);Txt("ЛИДЕРЫ ПРОДАЖ",1025,265,364,22,dim);
 var ids=new List<int>();for(int i=0;i<113;i++)if(OS.counts[i]>0)ids.Add(i);
 ids.Sort((a,b)=>OS.counts[b].CompareTo(OS.counts[a]));
 for(int j=0;j<Mathf.Min(5,ids.Count);j++){int id=ids[j];Btn(goods[id].title+"  × "+OS.counts[id],1021,328+j*74,368,62,()=>{item=id;Navigate(2);},false,22);}
 if(ids.Count==0)Txt("Пока нет данных",1025,379,365,25,dim);
 }
 void ShopUI(){
 Txt("Личный счёт   "+Money(d.wallet),307,103,695,29,amber);Txt("Оплата личными средствами",946,105,464,24,dim);
 for(int j=0;j<15;j++){
 int n=j,x=307+j%3*371,y=171+j/3*111;
 Btn(upgrades[j]+"\n"+(d.upgrades[n]&&n!=0?"Установлено":"$"+prices[n]),x,y,357,97,()=>BuyUpgrade(n),d.upgrades[n]&&n!=0,24);
 }}
 void BuyUpgrade(int n){
 if(d.upgrades[n]&&n!=0)return;
 int cost=prices[n]*100;if(d.wallet<cost){Say("Недостаточно личных средств");return;}
 d.wallet-=cost;d.upgrades[n]=true;ApplyUpgrades();if(n==0)d.battery=100;
 if(n==14)Say("Право собственности оформлено");else Say("Куплено • "+upgrades[n]);
 }
 void LogSale(CustomerData c,int sum){
 if(c.card)OS.card+=sum;else OS.cash+=sum;
 OS.hourly[Mathf.Clamp((int)(d.elapsed/180),0,7)]+=sum;
 foreach(int id in c.basket)OS.counts[id]++;
 }

}
