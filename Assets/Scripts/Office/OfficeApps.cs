using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 readonly string[] subjects={"Начало смены","Переадресовано","Без темы","Не отвечай","Договор № 14"};
 readonly string[] senders={"Управляющий","Техподдержка","Неизвестный","Илья Ветров","Отдел кадров"};
 readonly string[] mailText={
 "Проверьте кассу и поставки до полуночи.\n\nЗа чистый зал положена премия. В конце смены оставьте ключи в ящике.",
 "Сигнал опять пропадает. Подвал отключили от сети в прошлом году.\n\nПочему с девятой камеры до сих пор идут кадры?",
 "Снято в 03:33. В подвале никого не было.",
 "Это Илья. Если слышишь мой голос в трубке после четырёх, положи её.\n\nЯ не могу звонить из комнаты, в которой меня больше нет.",
 "Код управляющего 3314. Код 0333 недействителен.\n\nВаша подпись уже стоит на последней странице."};
 readonly string[] tracks={"Ночная трасса","Последний автобус","За рассветом"};
 int MailCount=>d.calm?1:N.call||N.verified||N.asked?5:d.night>=9?5:d.night>=4?4:d.night>=2?3:d.elapsed>=80?2:1;
 int Unread{get{int n=0;for(int j=0;j<MailCount;j++)if((OS.read&(1<<j))==0)n++;return n;}}
 void Incoming(){
 if(OS.announced>=MailCount)return;
 OS.announced=MailCount;if(OS.announced>1){Tone(683,.13f,.19f,P);Tone(912,.15f,.18f,P,.12f);Say("Новое письмо • "+senders[MailCount-1]);}
 }
 void Mailbox(){
 for(int i=0;i<MailCount;i++){
 int id=i;Btn(((OS.read&(1<<i))==0?"• ":"")+senders[i]+"\n"+subjects[i],305,107+i*120,360,107,()=>{mailNo=id;ReadAloud("mail"+id,1);OS.read|=1<<id;StopFeed();},i==mailNo,23);
 }
 BoxUI(683,107,729,615,cardInk);
 Txt(subjects[mailNo],712,125,662,36,paper,67,true);
 Txt("От   /   "+senders[mailNo],712,199,661,23,mint);
 Txt(mailText[mailNo],712,255,655,26,paper,mailNo==2?72:365);
 if(mailNo==4&&N.call)Btn("Сверить код звонка",724,613,518,64,VerifyCall,true);
 if(mailNo==2){
 if(photoTex)BoxUI(712,333,647,364,"ffffff",photoTex);
 else Txt(BadSignal?"Нет связи с архивом":"Получение фотографии…",719,451,642,27,amber);
 }
 }
 void Protection(){
 Btn(d.locked?"Открыть вход":"Закрыть вход",306,103,361,72,()=>{LockDoor();LogSecurity(d.locked?"Вход закрыт":"Вход открыт");},d.locked);
 Btn(OS.sensor?"Детектор включён":"Детектор выключен",682,103,353,72,()=>OS.sensor=!OS.sensor,OS.sensor);
 Btn("Камеры   →",1050,103,362,72,()=>Navigate(5));
 Txt("ЛИНИИ ПИТАНИЯ",308,192,687,23,dim);
 for(int j=0;j<8;j++){
 int n=j;
 Btn(circuits[j]+(Live(j)?"   ВКЛ":"   ВЫКЛ"),306+j%2*315,257+j/2*91,301,75,()=>{
 if(n==3){Say("Эту линию можно отключить только у щитка");return;}
 d.zones[n]=!d.zones[n];if(n==4&&!Live(4))Solve(6);LogSecurity(circuits[n]+(Live(n)?" • вкл":" • выкл"));},Live(j),23);
 }
 BoxUI(945,206,468,513,cardInk);Txt("ЖУРНАЛ СОБЫТИЙ",968,221,410,22,mint);
 for(int i=0;i<Mathf.Min(9,OS.log.Count);i++)Txt(OS.log[i],966,280+i*45,436,21);
 Txt("Топливо   "+d.fuel+"%      •      Резерв   "+(d.upgrades[9]?"Авто":"Ручной"),311,650,610,24,dim);
 }
 void FloorPlan(){
 BoxUI(307,104,1106,625,cardInk);
 Btn("Склад    05",332,126,500,105,()=>NavigateCam(4));
 Btn("Персонал    06",854,126,535,105,()=>NavigateCam(5));
 Btn("Холодильники    04",332,246,1057,68,()=>NavigateCam(3));
 for(int i=0;i<10;i++){
 int n=i,sum=0;for(int j=0;j<9;j++)sum+=d.stock[i*9+j];
 Btn("№ "+(i+1).ToString("00")+"    "+sum+" шт.",332+214*(i%5),424-92*(i/5),199,76,()=>{item=n*9;Navigate(1);},false,22);
 }
 Btn("Касса   02",332,518,335,74,()=>NavigateCam(1));
 Btn("Вход   01",682,518,343,74,()=>NavigateCam(0));
 Btn("Зал   03",1040,518,348,74,()=>NavigateCam(2));
 Btn("Парковка   07",332,611,249,84,()=>NavigateCam(6),false,22);
 Btn("Задний вход   08",595,611,272,84,()=>NavigateCam(7),false,22);
 Btn("Подвал   09",880,611,242,84,()=>NavigateCam(8),false,22);
 Btn("Лес   10",1136,611,252,84,()=>NavigateCam(9),false,22);
 }
 void NavigateCam(int n){Navigate(5);Tune(n);}
 void Personnel(){
 Txt("ЛИЧНОЕ ДЕЛО   /   014",315,110,650,23,dim);
 Txt("Илья Ветров",315,172,651,41,paper,64,true);
 Txt("Сотрудник ночной смены    •    "+Evidence+" из 6 документов",315,251,1012,25,amber);
 for(int i=0;i<6;i++){
 int id=i;Btn((i+1).ToString("00")+"     "+(d.docs[i]?"Документ":"Не найден"),310,318+67*i,334,57,()=>{if(d.docs[id]){docNo=id;ReadAloud("doc"+id);}else Say("Найдите запись в игровом мире");},docNo==i);
 }
 BoxUI(663,318,749,390,cardInk);
 Txt(docNo<0?"Здесь появятся найденные в магазине и за его пределами записи.":docs[docNo],698,342,675,31,paper,320);
 }
 void Tunes(){
 BoxUI(307,105,1104,620,cardInk);
 for(int i=0;i<3;i++){int id=i;Btn("0"+(i+1)+"    "+tracks[i],335,136+i*99,520,82,()=>{OS.track=id;if(!d.radio)Radio();},OS.track==i);}
 for(int j=0;j<18;j++){float h=d.radio?50+145*Mathf.Abs(Mathf.Sin(Time.time*(2+j%3)+j*3.41f)):7;BoxUI(915+j*25,390-h,16,h,j%5==0?amber:mint);}
 Btn(d.radio?"Остановить":"Включить",335,476,520,76,Radio,true);
 Btn("–",918,476,85,76,()=>OS.volume=Mathf.Max(0,OS.volume-.1f));
 Txt(Mathf.RoundToInt(OS.volume*100)+"%",1083,491,172,33);
 Btn("+",1264,476,85,76,()=>OS.volume=Mathf.Min(1,OS.volume+.1f));
 Txt("Пробел    Воспроизведение и остановка",340,616,940,23,dim);
 }

}
