using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 // All station coordinates are in metres, relative to the centre of the register.
 readonly Vector3 stationOrigin=new(-6.326f,1.043f,3.54f);
 readonly Vector3 saleTray=new(.465f,.028f,.249f),changeTray=new(-.469f,.028f,-.187f);
 readonly Vector3 pinBase=new(.465f,0,-.077f),printerBase=new(-.47f,0,.209f);
 readonly Vector3 cashSlot=new(0,.14f,.053f),reader=new(.465f,.092f,.075f);
 readonly Vector3 drawerHome=new(0,.02f,.171f),drawerOut=new(0,.02f,-.176f);
 Transform changeDish,station,tillDrawer,cardMoney,changeStack,receiptSheet,customerTray,insertLight,printKey,roll;
 Transform[] keyFaces=new Transform[12];
 TextMesh tillText,pinText,printText,offerText;
 readonly string[] currency={"1¢","5¢","10¢","25¢","$1","$5","$10","$20","$50","$100"};
 readonly string[] pigments={"985430","707779","546575","b38832","447864","8e567e","a8682f","49795c","9a4849","466f98"};
 readonly int[] keys={1,2,3,4,5,6,7,8,9,-1,0,-2};
 readonly Dictionary<string,BoxCollider> paymentHits=new();
 readonly Dictionary<string,Transform> outlines=new();
 TextMesh Flat(string text,Transform parent,Vector3 pos,float size,string ink="fff6df"){
 var label=Label(text,pos,size,ink,0,parent);label.transform.localEulerAngles=new(90,0,0);return label;
 }
 void HitZone(string id,Transform parent,Vector3 at,float width,float depth,bool frame=true){
 var g=Group(id,at,parent);var b=g.gameObject.AddComponent<BoxCollider>();g.gameObject.layer=2;
 b.size=new(width,.012f,depth);b.isTrigger=true;paymentHits.Add(id,b);
 if(!frame)return;
 var border=Group("Контур",Vector3.up*.009f,g);outlines.Add(id,border);
 for(int s=-1;s<=1;s+=2){
 Block("Край",new(s*width*.5f,0,0),new(.003f,.001f,depth),"+e5ab4c",false,border);
 Block("Край",new(0,0,s*depth*.5f),new(width,.001f,.003f),"+e5ab4c",false,border);
 }
 border.gameObject.SetActive(false);
 }
 void AssemblePOS(){
 station=Group("Кассовый узел",stationOrigin);
 Block("Столешница",new(0,-.01f,0),new(1.301f,.02f,.815f),"32464a",false,station);
 Model("TillHousing",station,new(0,0,.17f));
 tillDrawer=Group("Выдвижная кассета",drawerHome,station);
 var drawerMesh=Model("TillDrawer",tillDrawer,Vector3.zero);
 drawerMesh.localScale=Vector3.Scale(drawerMesh.localScale,new Vector3(-1,1,1));
 tillText=Flat("24 / 7   MARKET",station,new(0,.158f,.222f),.036f,"83ffcc");
 insertLight=Block("Приёмник купюр",cashSlot,new(.28f,.002f,.006f),"+ffbb4a",false,station).transform;
 HitZone("slot",station,cashSlot,.337f,.085f);
 Flat("ВЗНОС",station,new(-.213f,.131f,.052f),.014f);
 for(int i=0;i<10;i++){
 var p=Cell(i);HitZone("cash"+i,tillDrawer,p,i<4?.117f:.078f,i<4?.109f:.142f);
 if(i>=4){
 var note=MakeCash(i,tillDrawer);note.localPosition=p-Vector3.up*.019f;note.localEulerAngles=new(0,90,0);note.localScale=Vector3.one*.91f;
 }
 var tag=new Vector3(p.x,i<4?.094f:.074f,i<4?-.155f:-.018f);
 Block("Плашка",tag,new(i<4?.113f:.079f,.005f,.031f),"112329",false,tillDrawer);
 Flat(currency[i],tillDrawer,tag+Vector3.up*.004f,.021f,"fff5bd");
 }
 Model("PosBase",station,pinBase);
 pinText=Flat("ГОТОВ",station,pinBase+new Vector3(0,.088f,.071f),.024f,"87ffce");
 for(int i=0;i<12;i++){
 var p=pinBase+new Vector3((i%3-1)*.067f,.08f,-.018f-.048f*(i/3));
 var top=keyFaces[i]=Group("Кнопка",p,station);
 Model("KeyCap",top,Vector3.zero,0,i==9?"b03732":i==11?"148964":"435861");
 Flat(i==9?"С":i==11?"OK":keys[i].ToString(),top,new(0,.017f,0),.023f);
 HitZone("key"+i,station,p+Vector3.up*.018f,.061f,.044f,false);
 }
 HitZone("reader",station,reader,.215f,.09f);
 Model("ReceiptUnit",station,printerBase);
 printKey=Group("Подача бумаги",printerBase+new Vector3(0,.138f,-.058f),station);
 Block("Печать",Vector3.zero,new(.174f,.011f,.051f),"267966",false,printKey);
 printText=Flat("ЧЕК",printKey,new(0,.007f,0),.024f);
 HitZone("print",station,printKey.localPosition+Vector3.up*.008f,.196f,.072f);
 roll=Model("PaperRoll",station,new(-.54f,.205f,.255f));roll.localRotation=Quaternion.Euler(0,0,-90)*roll.localRotation;roll.gameObject.SetActive(false);
 HitZone("roll",station,new(-.47f,.25f,.255f),.174f,.107f);
 customerTray=Model("PayTray",station,saleTray-Vector3.up*.028f,0,"1b6359");
 changeDish=Model("PayTray",station,changeTray-Vector3.up*.028f,0,"275b61");
 Flat("СДАЧА",station,changeTray+new Vector3(0,-.026f,-.126f),.022f,"ffd396");
 offerText=Flat("ПОКУПАТЕЛЬ",station,saleTray+new Vector3(0,-.026f,.12f),.019f,"f2d19a");
 HitZone("offer",station,saleTray+Vector3.up*.012f,.254f,.202f);
 HitZone("change",station,changeTray+Vector3.up*.024f,.245f,.19f);
 HitZone("slip",station,printerBase+new Vector3(0,.153f,-.163f),.186f,.257f);
 HitZone("return",station,reader+Vector3.up*.006f,.194f,.116f);
 SetStationIdle();
 }
 Vector3 Cell(int i)=>i<4?new((i-1.5f)*.135f,.059f,-.078f):new((i-6.5f)*.09f,.062f,.064f);
 Transform MakeCash(int i,Transform parent){
 var root=Group(currency[i],Vector3.zero,parent);
 Model(i<4?"Coin"+i:"TenderNote",root,Vector3.zero,0,pigments[i]);
 Flat(currency[i],root,new(0,i<4?.0066f:.0033f,0),i<4?.011f:.019f,i<4?"fff6c1":"173327");
 if(i>=4)for(int s=-1;s<=1;s+=2)Flat(currency[i],root,new(s*.052f,.0031f,0),.009f);
 return root;
 }
 Transform MakeCard(){
 var t=Group("Банковская карта",Vector3.zero,station);
 var plastic=Model("DebitCard",t,Vector3.zero,0,"155d7d");
 plastic.localScale=Vector3.Scale(plastic.localScale,new Vector3(-1,1,1));
 Flat("NORTH    /    DEBIT",t,new(.011f,.006f,.016f),.011f);
 Flat("••••   2470",t,new(-.024f,.006f,-.026f),.014f);
 return t;
 }
 Vector3 StackPoint(int i,int number){
 if(i>=4)return new(.002f*(number%4),.0035f*number,.032f);
 return new((i-1.5f)*.052f,.0062f*Mathf.Min(number,8),-.049f);
 }
 void MakeChange(){
 if(changeStack)Destroy(changeStack.gameObject);
 changeStack=Group("К выдаче",changeTray,station);
 int notes=0;
 for(int i=0;i<10;i++){
 for(int j=0;j<Mathf.Min(9,owner.pieces[i]);j++){
 var t=MakeCash(i,changeStack);
 t.localPosition=StackPoint(i,i<4?j:notes++);
 if(i>=4)t.localEulerAngles=new(0,notes%3*3,0);
 }
 }
 }
 void MakeOffer(){
 if(cardMoney)Destroy(cardMoney.gameObject);
 if(owner.card){cardMoney=MakeCard();cardMoney.localPosition=owner.phase==1||owner.phase==2?saleTray:reader+Vector3.up*.005f;return;}
 cardMoney=Group("Оплата наличными",saleTray,station);
 if(owner.anomaly==27)Flat("2049",cardMoney,new(.036f,.013f,0),.017f,"ffd585");
 int amount=owner.paid,n=0;
 for(int i=9;i>=4;i--)while(amount>=coins[i]&&n<12){
 var note=MakeCash(i,cardMoney);note.localPosition=new(.002f*n,.0037f*n,.003f*n);note.localEulerAngles=new(0,-8+n*4,0);amount-=coins[i];n++;
 }
 }
 void MakeSlip(){
 if(receiptSheet)Destroy(receiptSheet.gameObject);
 receiptSheet=Group("Чек",printerBase+new Vector3(0,.159f,-.016f),station);
 Block("Термобумага",new(0,0,-.128f),new(.169f,.0015f,.256f),"c4b998",false,receiptSheet);
 Flat("24 / 7   MARKET",receiptSheet,new(0,.0013f,-.022f),.018f,"15282a");
 Flat("№ "+(d.served+1)+"     "+owner.printedAt,receiptSheet,new(0,.0013f,-.044f),.012f,"374140");
 int row=0;
 foreach(int id in owner.basket){
 string name=goods[id].title;if(name.Length>10)name=name.Substring(0,9)+"…";
 Flat(name+"  "+Money(owner.linePrices[row]),receiptSheet,new(0,.0014f,-.069f-.021f*row++),.0105f,"1f2c2d");
 }
 Flat("ИТОГ   "+Money(Total(owner)),receiptSheet,new(0,.0013f,-.15f),.016f,"162624");
 Flat(owner.card?"КАРТА   •   2470":"СДАЧА   "+Money(owner.change),receiptSheet,new(0,.0013f,-.176f),.011f,"263132");
 for(int j=0;j<34;j++)if(j%7!=2)Block("Штрих",new(-.064f+j*.0038f,.0014f,-.207f),new(.001f*(1+j%3),.0004f,.02f),"283339",false,receiptSheet);
 Flat("СПАСИБО!",receiptSheet,new(0,.0014f,-.236f),.013f,"234438");
 }

}
