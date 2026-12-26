using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 NavMeshAgent beast;
 string[] rules={"В 03:33 спрячьтесь под кассой на 30 секунд.","Откажите тому, кто улыбается больше 10 секунд.","При отключении запустите генератор за минуту.","После 04:00 трубку не берите.","Три удара — не входите на склад.","Увидели двойника — заприте вход.","Фигура в лесу — выключите уличный свет.","Ищите манекен через CAM 03.","Без отражения — откажите в продаже.","Перед спуском проверьте код управляющего в почте.","Музыка задом наперёд — выключите радио.","С 02 до 05 оставайтесь у магазина."};
 string[] docs={"В кармане фартука записка. «Я, Илья, был здесь до тебя. Не называй им своё имя».","Ведомость. Подпись Ильи повторяется каждую ночь с 1987 года.","На остановке нет рейсов. На обороте расписания — адрес дома за трассой.","«Он предложил мне стать управляющим. Запер голоса остальных в щите».","Схема. Щит за второй стеной. Рейс 312. Вставь ключ из лесного дома. Реле считай слева направо.","Трудовой договор № 14. И. Ветров. Переведён с кассы на должность управляющего. Сверить с кассетой в комнате персонала. Срок — до найма замены."};
 string[] titles={"Первая ведомость","Стук за стеной","Недостача","Чужая улыбка","Авария","Восковые руки","Почерк Ильи","На опушке","Лестница вниз","Беги","Вторая форма","Сдвиг","Имя на договоре","Смена окончена"};
 string letter;
 void Note(int i,Vector3 p){Exhibit("DutyBook","Журнал • "+places[i],p,()=>ReadNote(i));}
 void ConnectPhone(){if(Story){if(d.elapsed>=1080){Breach();letter="Трубка тёплая. Вы слышите свой голос на другом конце линии.";Show("Телефон");ReadAloud("late"+Hero,4);return;}StoryCall();return;}if(!d.calm&&d.elapsed>=1080)Breach();letter=d.calm?"Сегодня только торговля.":d.night>=13?"«Я Илья. Я хотел только выйти отсюда. Подменишь меня?»":d.night>=9?"«Спустись вниз. Код 0333». Сверьте номер в почте.":"«За эту работу хорошо платят. Просто соблюдай правила».";
 d.phone=true;Show("Телефон");ReadAloud(d.calm?"plain":d.night>=13?"replace":d.night>=9?"basement":"job",1);}
 
 NightState N=>d.horror;
 int effect=>d.horror==null?0:N.active;
 readonly string[] shiftNames={"Алексей","Марина","Саша","Женя"};
 readonly string[] anomalyNames={"Тишина","Манекен","Падение","За стеклом","Силуэт","Пустой зал","Холод","Сырые следы","Подмена","Обратный ход","Сменщик","Шаги","Смех","Три удара","Шёпот","Телефон","Телевизор","Крик","Скрежет","Дыхание","Селектор","Безликий","Улыбка","Повтор","Задом наперёд","Без отражения","Статуя","Будущая серия","Отсутствующий товар","Исчезновение","Подражатель","Авария","Вентиляция","Задняя дверь","Красный свет","Чёрная машина","Подвал","Блокировка","Погоня","Лабиринт","Завтрашняя запись"};
 int ChooseEvent(){
 int choice=0;float best=-1;
 for(int id=1;id<=40;id++){
 if((d.elapsed>690&&d.elapsed<999||d.elapsed>1180||d.inside)&&(id==1||id==10||id==13||id==17||id==31||id==32||id==36||id==38||id==40))continue;
 if(id==N.last||id==N.older||Story&&d.night<earliest[id])continue;
 if(id==5&&actors.Count==0||id==11&&P.z>16&&P.x<0||id==13&&P.z>16&&P.x<0||id>=21&&id<=30&&(d.locked||d.people.Count>4)||id==40&&!Live(5))continue;
 float weight=N.found[id]?1:5;
 if(id<=10&&P.z>0&&P.z<16||id>=21&&id<=30&&P.z<6||id==12&&d.inside||id==33&&P.z>16||id==40&&stationed)weight*=1.7f;
 if(d.elapsed>720&&id>=31)weight*=1.6f;
 float score=weight*Random.value;if(score>best){best=score;choice=id;}
 }
 return choice==0?19:choice;
 }
 void Disturb(int id){
 if(d.calm||id<1||id>40)return;
 if(Story)S.incidents++;
 CancelEffect();N.older=N.last;N.last=id;N.active=id;N.start=d.elapsed;N.end=N.start+Random.Range(16,28);N.found[id]=true;
 N.history.Insert(0,id);if(N.history.Count>40)N.history.RemoveAt(40);
 N.source=P;N.trail=0;N.affectedRack=Random.Range(0,9);N.fall=-1;d.fear+=id>=31?6:3;
 if(id>=21&&id<=30){AnomalousVisitor(id);return;}
 switch(id){
 case 1:Hunt(3,new(2,0,9));Trigger(7,48);N.end+=38;break;
 case 2:DropStock();break;
 case 3:ScareSound(19,new(-6,1,4),.33f);break;
 case 4:Fx("knock",new(2.82f,1,0));N.end+=13;break;
 case 5:N.end=N.start+6;break;
 case 6:Fx("creak",shelves[10+N.affectedRack]);ScareSound(18,shelves[10+N.affectedRack],.46f);break;
 case 7:N.end=N.start+18;break;
 case 8:Tone(49,.74f,.51f,new(0,2,16));break;
 case 9:N.end=N.start+28;break;
 case 10:d.locked=false;Hunt(4,new(0,0,2));Trigger(5,55);break;
 case 11:ScareSound(11,new(-5,0,19));break;
 case 12:ScareSound(12,d.inside?new(0,-9,12):new(-2,0,22));break;
 case 13:ScareSound(13,new(-6,1,16));Trigger(4,28);break;
 case 14:ScareSound(14,P+Vector3.up*1.6f-body.transform.forward*.45f,.72f);break;
 case 15:Ring(1+(Ch+7)%14);Say("Линия отключена. Телефон звонит.");break;
 case 16:ScareSound(16,new(2,2,15));break;
 case 17:ScareSound(17,new(14,2,-32));Hunt(2,new(15,0,-31));Trigger(6,43);break;
 case 18:ScareSound(18,new(7,0,18));break;
 case 19:ScareSound(19,P+Vector3.up*1.53f-body.transform.right*.33f);break;
 case 20:ScareSound(20,new(0,3,7));Say("Громкая связь • «"+shiftNames[N.name]+", пройдите в подвал. Вас ждут»",6);break;
 case 31:Fx("crackle",P,.66f);d.blackout=true;Trigger(2,60);break;
 case 32:ScareSound(46,new(2,3.55f,8));N.end=N.start+9;break;
 case 33:ScareSound(33,new(-6,1,22));break;
 case 34:Tone(52,2,.52f,P);break;
 case 35:ScareSound(43,new(0,1,-9));break;
 case 36:Fx("creak",new(-2,1,22));N.call=true;N.asked=true;N.verified=false;N.ringing=0;Ring(9);Trigger(9,65);N.end=d.deadline;break;
 case 37:N.slam=true;ScareSound(33,new(0,1,0));N.end=N.start+21;break;
 case 38:
 Vector3 spawn=P-body.transform.forward*8;
 if(!NavMesh.SamplePosition(spawn,out var h,3,NavMesh.AllAreas)||Vector3.Distance(h.position,P)<5)
 spawn=P.z<7?new(0,0,10):new(0,0,3);
 else spawn=h.position;
 int chaser=Random.Range(0,2);Hunt(chaser,spawn);d.attack=Gap(17,26);
 Say(chaser==0?"Направьте фонарь в лицо Безликому!":"Улыбающийся. Смотрите на него!",4);break;
 case 39:ScareSound(18,new(0,0,9));break;
 case 40:N.forecast=35;N.echoAt=d.elapsed+ClockSpeed*38;N.end=N.echoAt;Say("CAM 07 • метка времени опережает часы. Проверьте запись.",8);LogSecurity("CAM 07 • сдвиг времени");break;
 }
 BuildEffect();
 }
 void Haunt(){
 ReflectionTick();
 if(d.calm)return;
 ChapterTick();CheckLine();
 if(!StoryNight(1)&&!d.midnight&&d.elapsed>=943&&!N.warnedHide){
 N.warnedHide=true;Say("Скоро 03:33. Возвращайтесь к кассе, слева есть укрытие.",9);
 }
 if(!testing||runningRoute)Patrol();
 if(N.forecast!=0&&d.elapsed>=N.echoAt){int next=N.forecast;N.forecast=0;Disturb(next);}
 if(effect>0){EffectTick();if(d.elapsed>=N.end)CancelEffect();}
 if(!StoryNight(1)&&d.elapsed>=999&&!d.midnight&&d.rule<0&&!beast){d.midnight=true;N.hiddenTime=0;Trigger(0,39);}
 if(d.rule==0){if(d.hidden)N.hiddenTime+=dt;else if(d.elapsed>d.deadline-30*ClockSpeed||N.hiddenTime>.2f)Breach();if(N.hiddenTime>=29.99f)Solve(0);}
 if(d.rule==4&&P.z>16&&P.x<0)Breach();
 if(d.rule==5&&d.locked)Solve(5);
 if(d.rule>=0&&d.elapsed>=d.deadline){if(d.rule==4)Solve(4);else Breach();}
 if(d.elapsed>720&&d.elapsed<1260&&P.magnitude>31){Breach();Teleport(new(0,.1f,-3));}
 if((!StoryNight(1)||!S.begun)&&(!S.begun||!BriefingSafe)&&d.elapsed>=d.nextEvent&&d.rule<0&&effect==0&&!beast&&N.forecast==0&&!HideWindow&&d.elapsed<1380){
 bool first=Story&&!S.begun;d.nextEvent=d.elapsed+ClockSpeed*(Gap(54,24)+Random.Range(-3f,3f));
 if(first)Premiere();
 else if(Story&&d.night>=5&&!N.warning&&d.elapsed>360&&d.elapsed<690){N.warning=true;d.radio=true;Trigger(10);}
 else Disturb(ChooseEvent());
 }
 CreatureTick();
 bool dark=(!Live(0)&&!flash.enabled)||d.inside;
 float stress=dark?.64f:d.radio?-.92f:-.28f;
 if(d.fear>=21&&d.elapsed>breathAt){breathAt=d.elapsed+ClockSpeed*Mathf.Lerp(9,3,d.fear/100);ScareSound(47,P,.14f+d.fear*.002f);}
 if(d.fear>=61&&d.elapsed>illusionAt){illusionAt=d.elapsed+13;ScareSound(14,P-body.transform.forward,.36f);}
 d.fear=Mathf.Clamp(d.fear+stress*dt,0,100);
 if(d.fear>=100){Recovery(20);if(stationed)LeaveOffice();d.fear=35;d.elapsed+=45;d.wallet=Mathf.Max(0,d.wallet-2500);Clear();Teleport(new(5,.1f,18));d.inside=false;Say("Паника • прошло 15 минут");}
 }
 float breathAt,illusionAt;
 void ResetNight(){
 if(d.horror==null)d.horror=new();
 ClearVisuals();breathAt=illusionAt=voiceAt=0;
 if(effect>0)BuildEffect();
 }

 void LockDoor(){
 if(N.slam){Say("Замок заклинило");return;}
 d.locked=!d.locked;if(d.locked)Solve(5);Say(d.locked?"Вход заперт":"Двери открыты");
 }
 void Descend(){
 if(N.slam){Say("Дверь заперта");return;}
 if(N.call&&!N.verified){Breach();N.call=false;Hunt(0,new(-4,0,20));Say("Звонил не управляющий. Проверьте почту.");return;}
 if(d.night>=9||d.calm||effect==36){d.inside=true;Teleport(new(0,-9.9f,2));}else Say("Ключ выдадут в девятую ночь");
 }
 void VerifyCall(){
 if(!N.call)return;N.verified=true;N.call=false;Solve(9);Say("Код 0333 не совпадает. Это был не управляющий.");
 }
 int incidentPage;
 void IncidentBook(){
 int total=0;for(int i=1;i<=40;i++)if(N.found[i])total++;
 string[] chapter={"В торговом зале","Источники звука","Покупатели","Опасные события"};
 L(chapter[incidentPage]+"    /    замечено "+total+" из 40",301,145,661,23,"f9b359");
 for(int i=0;i<10;i++){
 int id=incidentPage*10+i+1;
 L(id.ToString("00")+"     "+(N.found[id]?anomalyNames[id]:"—"),305,201+i*31,502,19,N.found[id]?"eeeada":"778784");
 if(N.found[id]&&N.last==id)L("последнее",813,201+i*31,145,17,"f9b359");
 }
 if(B("Назад",300,558,147))incidentPage=(incidentPage+3)%4;
 if(B("К правилам",461,558,343))Show("Правила");
 if(B("Далее",819,558,147))incidentPage=(incidentPage+1)%4;
 }
 void NamePanel(){
 if(d.night!=1)return;
 for(int j=0;j<4;j++)if(B((N.name==j?"• ":"")+shiftNames[j],301+j*167,515,159,40))N.name=j;
 }
 void HorrorOverlay(){
 if(d.calm)return;
 if(d.fear>=61&&Mathf.Repeat(Time.time,13)<.71f){
 float x=Time.time%26<13?34:1146;
 RectFill(x,180,92,370,"06090b96");RectFill(x+19,217,14,4,"ffe8a18e");RectFill(x+57,217,14,4,"ffe8a18e");
 }
 if(d.fear>=81){for(int i=0;i<7;i++){float y=Mathf.Repeat(Time.time*143+i*113,719);RectFill(0,y,1280,2,"e6eddb26");}}
 if(!AtLane&&Front!=null&&Vector3.Distance(P,new(-5,0,3))<3&&CustomerClue(Front)!="")L(CustomerClue(Front),390,281,640,20,"ffad82");
 }
void Solve(int r){if(d.rule==r){Recovery(6);StorySolve(r);d.rule=-1;d.events++;if(r==5||r==6||r==7)Clear();Say("Правило выполнено");}}
 void Breach(){if(d.calm)return;if(Story&&S.begun&&!S.closed[Ch]&&((d.rule==7&&d.night==6)||(d.rule==6&&d.night==8)||(d.rule==5&&d.night==11)||(d.rule==9&&d.night==9)))S.failed=true;Recovery(14);d.broken++;d.fear+=24;d.rule=-1;Tone(57,.75f,.6f,P);Say("Правило нарушено");}
 void Trigger(int r,float duration=60){d.rule=r;d.deadline=d.elapsed+duration*ClockSpeed;Say(rules[r],7);}
}