using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 [System.Serializable] public class StoryData {
 public int chapter,step,earned,relay,trust,incidents,missing=-1,expiry,prior;
 public int[] replies=new int[14];
 public bool[] closed=new bool[14],bonus=new bool[14],secrets=new bool[4];
 public bool begun,mid,failed,signal,taped,identity,freed,route,received,settled,final;
 public int paid;
 }
 StoryData S=>d.story;
 bool Story=>!d.calm&&!d.endless&&d.night>=1&&d.night<=14;
 int Ch=>Mathf.Clamp(d.night-1,0,13);
 bool StoryNight(int n)=>Story&&d.night==n;
 readonly int[] premieres={0,11,0,22,31,1,14,17,36,38,10,39,20,40};
 readonly int[] earliest={0,6,3,4,3,4,3,2,3,3,11,2,7,2,2,2,3,8,2,2,7,4,4,4,4,4,4,4,4,4,4,5,10,5,5,5,9,6,10,12,13};
 readonly string[] tasks={
 "Прочтите правила (Q).|Проведите первую продажу на кассе.",
 "Дождитесь шагов на складе в 22:30.|На компьютере откройте CAM 05 и сохраните снимок.",
 "Проверьте выкладку после 22:30.|Заберите пропажу из журнала на складе (E).",
 "Дождитесь первого странного посетителя.|Откажите улыбающемуся на кассе после 10 секунд улыбки.",
 "Дождитесь аварии на линии.|Верните питание генератором на складе.",
 "Проверьте подставку манекена после 22:30.|Найдите манекен на CAM 03 до истечения времени.",
 "Прочтите журнал в комнате персонала справа.|Сверьте подпись в журнале на складе слева.",
 "Дождитесь крика за витриной.|Отключите «Улица» через щит или компьютер.",
 "Дождитесь звонка об открытом подвале.|В почте отдела кадров сверьте код и спуститесь со склада.",
 "В 22:30 начнётся охота. Приготовьте фонарь.|Избегайте контакта до ухода преследователя.",
 "В 22:30 за вас выйдет другой кассир.|Закройте замок слева от входа, пока двойник в зале.",
 "В 22:30 проходы изменятся.|Пройдите из зала к задней стене склада, затем к входу.",
 "Найдите договор в правом углу подвала.|Включите магнитофон в комнате персонала и позвоните (T).",
 "После 22:30 снимите будущий седан на CAM 07.|Дождитесь машины и дойдите до остановки справа от входа."
 };
 readonly string[] shifts={"8 покупателей","Принять поставку","Выложить 10 товаров","Убрать 3 загрязнения","Выручка $100","5 продаж без ошибок","Полная чистота","Смена без нарушений","Принять две поставки","Выручка $125","Выложить 18 товаров","Убрать 5 загрязнений","10 покупателей","Смена без нарушений"};
 int BonusValue=>Ch switch{0 or 12=>d.served,1 or 8=>d.delivered,2 or 10=>d.restocked,3 or 11=>d.cleaned,4 or 9=>d.revenue/100,5=>d.errors==0?d.served:0,6=>Cleanliness,_=>d.broken==0&&d.elapsed>=1440?1:0};
 readonly int[] targets={8,1,10,3,100,5,100,1,2,125,18,5,10,1};
 int BonusGoal=>targets[Ch];
 void ResetStory(){
 if(d.story==null)d.story=new();
 if(S.chapter!=d.night){
 if(d.horror!=null)d.horror.patrolAt=ClockSpeed*Gap(67,37);
 S.chapter=d.night;S.step=S.earned=S.incidents=0;
 S.begun=S.mid=S.failed=S.signal=S.route=S.received=S.settled=S.final=false;
 S.missing=-1;
 }
 if(keyPiece)keyPiece.gameObject.SetActive(!d.key);
 RefreshRelays();
 }
 void Advance(int n){if(StoryNight(n)&&!S.failed)S.step=Mathf.Max(1,S.step);}
 void Credit(int cents,int xp,string why){
 S.earned+=cents;d.wallet+=cents;d.xp+=xp;
 Tone(793,.18f,.31f,P);Say(why+"  +"+Money(cents)+"  /  +"+xp+" опыта",5);
 }
 void CompleteArc(int n){
 if(!StoryNight(n)||S.failed||S.closed[Ch])return;
 S.closed[Ch]=true;S.step=2;Credit(22500,40,"Задание выполнено");
 }
 void Secret(int i,bool ok,string title){
 if(!ok||S.secrets[i])return;
 S.secrets[i]=true;Credit(35000,75,title);
 }
 void Premiere(){
 S.begun=true;
 if(d.night==3){
 for(int i=0;i<90;i++)if(d.stock[i]>0){S.missing=i;S.expiry=RemoveOldest(i);break;}
 Advance(3);Say(S.missing<0?"В пустой секции лежит накладная. Проверьте склад.":"Исчез товар • "+goods[S.missing].title+". Проверьте журнал на складе.",8);
 }
 if(d.night==12)S.route=false;
 if(d.night==8)d.zones[4]=true;
 if(d.night==4||d.night==12||d.night==14){d.locked=false;d.zones[7]=true;}
 if(d.night==2||d.night==6||d.night==9||d.night==14){d.zones[3]=true;d.zones[5]=true;}
 if(d.night==10)S.prior=d.broken;
 if(premieres[Ch]>0)Disturb(premieres[Ch]);
 else if(d.night==1)Say("У кассы появился список дел. J — открыть задания",6);
 if(d.night is 2 or 4 or 5 or 6 or 8 or 9 or 10 or 11 or 12)Advance(d.night);
 if(d.night==12)N.end=N.start+ClockSpeed*48;
 }
 void StorySolve(int r){
 if(!Story||!S.begun)return;
 int n=r switch{2=>5,7=>6,6=>8,5=>11,_=>0};
 if(n!=0)CompleteArc(n);
 }
 void RecordShot(){
 if(StoryNight(2)&&S.begun&&cam==4)CompleteArc(2);
 if(StoryNight(14)&&effect==40&&cam==6){Advance(14);S.signal=true;}
 }
 void ChapterTick(){
 if(!Story)return;
 if(!S.mid&&d.elapsed>=540){S.mid=true;ScareSound(15,phonePoint,.34f);Voice("mid"+Ch,Ch==13?2:Ch==6||Ch==12?1:0);Say(radioText[Ch],7);}
 if(S.begun&&!S.closed[Ch]&&!S.failed){
 if(StoryNight(9)&&!N.call&&!N.verified&&effect!=36)S.failed=true;
 if(StoryNight(14)&&!S.signal&&effect!=40&&N.forecast==0)S.failed=true;
 if(StoryNight(4)&&!d.people.Exists(c=>c.anomaly==22&&c.stage!=3))S.failed=true;
 }
 if(!S.bonus[Ch]&&BonusValue>=BonusGoal){S.bonus[Ch]=true;Credit(15000,25,"Премия за смену");}
 Secret(0,d.key,"Ключ лесника");Secret(1,Evidence==6,"Полный архив");Secret(2,S.identity,"Настоящее имя");Secret(3,d.source,"Источник найден");
 if(S.closed[Ch]||S.failed)return;
 switch(d.night){
 case 1:if(S.step==1&&d.served>0)CompleteArc(1);break;
 case 7:if(d.docs[0]){Advance(7);if(d.docs[1])CompleteArc(7);}break;
 case 9:if(N.verified&&d.inside)CompleteArc(9);break;
 case 10:if(S.begun&&!beast){if(d.broken==S.prior)CompleteArc(10);else S.failed=true;}break;
 case 12:if(S.begun){
 if(P.z>19&&P.x<0&&!S.route){S.route=true;Say("Пломба сорвана. Вернитесь к входной двери.");}
 if(S.route&&Mathf.Abs(P.x)<2&&Mathf.Abs(P.z)<2)CompleteArc(12);
 else if(effect!=39)S.failed=true;
 }break;
 case 13:if(d.docs[5])Advance(13);if(S.identity)CompleteArc(13);break;
 case 14:if(S.signal&&N.forecast==0&&Vector3.Distance(P,new(15,0,-18))<3)CompleteArc(14);break;
 }
 }
 string Objective=>S.closed[Ch]?"Дело закрыто. Доработайте до 06:00.":S.failed?"Задание сорвано. Смена продолжается.":StoryNight(4)&&Front!=null&&Front.anomaly==22?(Front.wait<10?"Дождитесь улыбки. Осталось "+Mathf.CeilToInt(10-Front.wait)+" с.":"Нажмите R, чтобы отказать."):StoryNight(14)&&S.signal?(N.forecast==0?"Идите к остановке справа от магазина.":"Кадр сохранён. Дождитесь машины.") :StoryNight(9)&&N.verified?"Код проверен. Спуститесь в подвал со склада.":StoryNight(12)&&S.route?"Пломба у вас. Вернитесь к входу.":StoryNight(13)&&S.taped&&d.docs[5]?"Позвоните управляющему до 04:00 (T).":tasks[Ch].Split('|')[Mathf.Min(S.step,1)];
 void StoryHud(){
 if(!Story)return;
 RectFill(26,121,344,86,"081315da");L("J   /   "+titles[Ch],43,129,318,16,"edb669");
 L(Objective,43,154,314,15);
 }

}
