using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 string[] upgrades={"Батарейки","Фонарь","Швабра","Сканер","Камера","Датчик","Касса","Холодильник","Жалюзи","Генератор","Сигнализация","Двери","Склад","Магазин","Право собственности"};
 int[] prices={25,150,180,250,300,400,500,700,900,1200,1500,2000,3000,5000,15000};
 int swap=-1;
 void Business(){
 switch(screen){
 case "Поставка":DeliveryPanel();break;
 case "Архив":for(int i=0;i<6;i++)if(d.docs[i]){if(B("Документ 0"+(i+1),310,160+i*66,639)){letter=docs[i];Show("Документ");ReadAloud("doc"+i);}}else L("Не найдено",310,171+i*66,650);break;
 case "Инвентарь":
 for(int i=0;i<17;i++)if(B((i==swap?"› ":"")+(d.bag[i]==0?"—":toolsNames[d.bag[i]]),300+i%5*135,168+i/5*75,126,60)){
 if(swap<0)swap=i;else{(d.bag[i],d.bag[swap])=(d.bag[swap],d.bag[i]);swap=-1;Joy();}}
 L("Выберите два слота для обмена. Первые 9 ячеек — быстрый доступ.\nВода "+water+"/10    •    Ключ "+(d.key?"есть":"нет")+"    •    Документы "+Evidence+"/6",300,501,685,18);break;
 case "Электросеть":
 for(int i=0;i<8;i++)if(B(circuits[i]+(Live(i)?"   ВКЛ":"   ВЫКЛ"),300+i%2*341,175+i/2*80)){
 d.zones[i]=!d.zones[i];if(i==4&&!d.zones[4])Solve(6);}
 L("Топливо "+d.fuel+"%    •    "+(d.blackout?"Авария. Запустите генератор на складе.":"Сеть в норме"),300,530,682);break;
 case "Улучшения":
 for(int i=0;i<15;i++)if(B(upgrades[i]+(d.upgrades[i]?"  ✓":"  $"+prices[i]),295+i%3*230,155+i/3*73,222,60)&&(!d.upgrades[i]||i==0)){
 BuyUpgrade(i);
 }
 L("Личный счёт  "+Money(d.wallet),300,555,620);break;
 case "Финансы":case "Продажи":
 L("Бюджет    "+Money(d.bank)+"\nЛичный счёт    "+Money(d.wallet)+"\nПродано    "+d.sales+"    •    Клиенты    "+d.served+"\nВыручка    "+Money(d.revenue)+"\nПрибыль    "+Money(d.revenue-d.cost)+"\nРепутация    "+d.rep,300,176,664,24);
 if(B("Вложить $100",300,520)&&d.wallet>=10000){d.wallet-=10000;d.bank+=10000;}break;
 default:
 if(B("−10",300,160,61))item=(item+103)%113;
 if(B("‹",369,160,45))item=(item+112)%113;
 if(B("›",858,160,45))item=(item+1)%113;
 if(B("+10",911,160,63))item=(item+10)%113;
 L($"{item+1:000}   /   "+goods[item].title,428,161,426,23,"ffd485");
 L(goods[item].description+"     № "+(Rack(item)+1)+"\nНа полке "+d.stock[item]+"    •    Поставка "+d.orders[item]+"    •    Годен до смены "+(d.stock[item]==0?"—":d.expires[item].ToString())+"\nЗакупка "+Money(goods[item].cost)+"     Цена "+Money(d.price[item])+"\nБюджет "+Money(d.bank),300,234,673,21);
 int previousPrice=d.price[item];
 if(B("− 25 ¢",300,384,145))d.price[item]=Mathf.Max(1,d.price[item]-25);
 if(B("+ 25 ¢",455,384,145))d.price[item]+=25;
 if(previousPrice!=d.price[item])Recount(item);
 if(B("Заказать 6 шт.  •  "+Money(6*goods[item].cost),615,384,358)){
 Order(item,1);}
 if(B("Заказать 12 шт.  •  "+Money(12*goods[item].cost),300,450,303))Order(item,2);
 if(B("Накладные   /   "+d.freight.Count,615,450,358))Manifest();
 if(B("Следующая пустая полка",300,513,303)){for(int n=1;n<=113;n++)if(d.stock[(item+n)%113]==0){item=(item+n)%113;break;}}
 L("Доставка 30 с   •   "+LocationName(item),614,524,385,15,"8fe7c8");
 if(B("Готово",300,572,675))Show("");
 break;
 }
 }

}
