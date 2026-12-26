using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 RectTransform display;
 Font officeFont;
 readonly List<UnityEngine.UI.Text> texts=new();
 readonly List<UnityEngine.UI.RawImage> panels=new();
 readonly List<(Rect rect,System.Action run)> actions=new();
 int textUsed,panelUsed,app,catalogStart,mailNo,docNo,orderStart,selectedShot;
 float paintAt;
 Vector2 lastPointer;
 const string mint="61e4bc",amber="ffc071",paper="ecf4f4",dim="9ab6be",baseInk="0a1922",cardInk="142d38",alert="ff826f";
 readonly string[] appNames={"Обзор","Заказ товаров","Цены","Финансы","Продажи","Камеры","Улучшения","Почта","Безопасность","Карта","Архив","Музыка"};
 void BuildDisplay(){
 var obj=new GameObject("M7 / Панель",typeof(RectTransform),typeof(Canvas));obj.layer=28;
 var c=obj.GetComponent<Canvas>();c.renderMode=RenderMode.WorldSpace;c.sortingOrder=3;
 display=obj.GetComponent<RectTransform>();display.sizeDelta=new(1440,810);display.position=panelOrigin;display.localScale=Vector3.one*.00094f;
 officeFont=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");Standby();
 }
 T Element<T>(List<T> pool,int index,float x,float y,float w,float h) where T:UnityEngine.UI.Graphic{
 if(index==pool.Count){
 var o=new GameObject("UI",typeof(RectTransform));o.layer=28;o.transform.SetParent(display,false);var el=o.AddComponent<T>();el.raycastTarget=false;pool.Add(el);
 }
 var g=pool[index];if(!g.gameObject.activeSelf)g.gameObject.SetActive(true);
 var t=g.rectTransform;t.SetAsLastSibling();t.anchorMin=t.anchorMax=t.pivot=Vector2.up;t.anchoredPosition=new(x,-y);t.sizeDelta=new(w,h);return g;
 }
 void BoxUI(float x,float y,float w,float h,string color,Texture tex=null){
 var q=Element(panels,panelUsed++,x,y,w,h);q.texture=tex?tex:Texture2D.whiteTexture;q.color=Hue(color);
 }
 void Txt(string line,float x,float y,float w,int size=26,string color=paper,float height=45,bool bold=false){
 var t=Element(texts,textUsed++,x,y,w,height);t.font=officeFont;t.fontSize=size;t.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;t.alignment=TextAnchor.MiddleLeft;t.color=Hue(color);t.text=line;
 }
 void Btn(string label,float x,float y,float w,float h,System.Action run,bool active=false,int size=25){
 var rect=new Rect(x,y,w,h);actions.Add((rect,run));bool hover=rect.Contains(pointer);
 BoxUI(x,y,w,h,hover?amber:active?mint:"224251");
 Txt(label,x+14,y,w-24,size,hover||active?baseInk:paper,h,active);
 }
 void ClickDisplay(Vector2 p){
 for(int i=actions.Count-1;i>=0;i--)if(actions[i].rect.Contains(p)){var run=actions[i].run;run();paintAt=0;return;}
 }
 void StartPaint(){textUsed=panelUsed=0;actions.Clear();BoxUI(0,0,1440,810,baseInk);}
 void EndPaint(){
 for(int i=textUsed;i<texts.Count;i++)texts[i].gameObject.SetActive(false);
 for(int i=panelUsed;i<panels.Count;i++)panels[i].gameObject.SetActive(false);
 }
 void Standby(){
 StartPaint();BoxUI(0,0,1440,10,mint);
 for(int j=0;j<12;j++)BoxUI(139+j*103,553,76,15,j<5?mint:"23404c");
 Txt("М7   /   МАРКЕТ",135,168,1200,92,paper,138,true);
 Txt("НОЧНАЯ СМЕНА     •     УПРАВЛЕНИЕ МАГАЗИНОМ",144,340,1220,41,mint,79);
 Txt("E     Войти в систему",140,629,1100,40,amber,66);
 EndPaint();
 }
 void Navigate(int n){
 if(n!=app){StopFeed();if(reading)Silence();}
 app=n;paintAt=0;
 if(n==7){mailNo=MailCount-1;ReadAloud("mail"+mailNo,1);OS.read|=1<<mailNo;}
 if(n==10){docNo=System.Array.FindIndex(d.docs,x=>x);if(docNo>=0)ReadAloud("doc"+docNo);}
 if(n==1||n==2)catalogStart=item/6*6;
 if(n==5)Tune(cam);
 if(n==6)notice=0;
 }
 void PageBy(int by){
 if(app==5)Tune((cam+CamCount+by)%CamCount);
 if(app==1||app==2){catalogStart=Mathf.Clamp(catalogStart+6*by,0,108);item=catalogStart;}
 if(app==12)orderStart=Mathf.Clamp(orderStart+6*by,0,Mathf.Max(0,(d.freight.Count-1)/6*6));
 if(app==13)ChooseShot(selectedShot+by);
 paintAt=0;
 }
 void PaintOffice(){
 StartPaint();paintAt=Time.time+.135f;lastPointer=pointer;
 BoxUI(0,0,1440,77,"142e38");BoxUI(0,0,277,77,mint);
 Txt("М7   /   МАРКЕТ",21,13,249,29,baseInk,51,true);
 Txt(app==12?"Накладные":app==13?"Снимки":appNames[app],307,13,500,35,paper,51,true);
 Txt("Смена "+d.night+"     "+Clock+"     "+Money(d.bank),820,15,444,27,amber,48);
 Btn("Выйти",1279,12,135,52,LeaveOffice);
 BoxUI(0,77,277,682,"102530");
 for(int i=0;i<appNames.Length;i++){
 int id=i;int y=87+i*55;
 bool active=app==i||app==12&&i==1||app==13&&i==5;
 Rect rect=new(9,y,258,51);actions.Add((rect,()=>Navigate(id)));
 if(active||rect.Contains(pointer)){BoxUI(9,y,258,51,active?"21564f":"244251");BoxUI(9,y,5,51,mint);}
 Txt(i==0?"•":i.ToString("00"),25,y,44,21,active?mint:dim,51);
 Txt(appNames[i],68,y,194,24,active?mint:paper,51,active);
 if(i==7&&Unread>0)BoxUI(235,y+19,12,12,amber);
 }
 switch(app){
 case 0:Overview();break;
 case 1:case 2:CatalogUI();break;
 case 3:Accounts();break;
 case 4:SalesUI();break;
 case 5:LiveUI();break;
 case 6:ShopUI();break;
 case 7:Mailbox();break;
 case 8:Protection();break;
 case 9:FloorPlan();break;
 case 10:Personnel();break;
 case 11:Tunes();break;
 case 12:Invoices();break;
 case 13:Gallery();break;
 }
 BoxUI(0,759,1440,51,"193541");
 Txt(notice>0?message:d.rule>=0?rules[d.rule]:Front!=null?"Покупатель ждёт у кассы":"ПКМ   Обзор      F   Масштаб      1–9, 0, F12   Приложения      Esc   Встать",23,762,1150,22,notice>0||d.rule>=0||Front!=null?amber:dim);
 Txt(Live(5)?"●  СЕТЬ В НОРМЕ":"●  НЕТ СВЯЗИ",1190,762,247,21,Live(5)?mint:alert);
 EndPaint();
 }
 void NumberBox(int x,int y,int w,string caption,string value,string color=mint){
 BoxUI(x,y,w,122,cardInk);BoxUI(x,y,5,122,color);
 Txt(caption,x+22,y+10,w-32,23,dim);Txt(value,x+22,y+52,w-30,37,color,57,true);
 }
 void Overview(){
 NumberBox(306,104,354,"Выручка за смену",Money(d.revenue));
 NumberBox(678,104,350,"Обслужено",d.served+" / 15",amber);
 NumberBox(1046,104,365,"Чистота",Cleanliness+"%",Cleanliness<70?alert:mint);
 BoxUI(306,249,652,480,cardInk);Txt("НАБЛЮДЕНИЕ",328,260,400,22,dim);
 Picture(327,317,610,343);
 Btn("Камеры   →",327,670,610,47,()=>Navigate(5));
 BoxUI(977,249,434,480,cardInk);
 Txt("СВОДКА",1000,260,361,22,dim);
 int empty=System.Array.FindAll(d.stock,q=>q==0).Length;
 Btn("Пустые секции    "+empty,996,320,394,72,()=>{int i=System.Array.FindIndex(d.stock,q=>q==0);if(i>=0)item=i;Navigate(1);});
 Btn("Активные коробки    "+d.freight.Count,996,401,394,72,()=>Navigate(12));
 Btn("Новые письма    "+Unread,996,482,394,72,()=>Navigate(7));
 Btn("Репутация    "+d.rep+" / 100",996,563,394,72,()=>Navigate(4));
 Txt(Front==null?"У кассы свободно":"В очереди   "+d.people.FindAll(c=>c.stage==2||c.stage==1).Count,1000,657,399,26,amber);
 }

}
