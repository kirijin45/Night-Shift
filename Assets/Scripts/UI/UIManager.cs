using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 string[] levels={"Лёгкая","Обычная","Сложная"};
 void RectFill(float x,float y,float w,float h,string hex){GUI.color=Hue(hex);GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;}
 void L(string s,float x,float y,float w,int size=20,string hex="f4f3e7"){
 var style=new GUIStyle(GUI.skin.label){fontSize=size,alignment=TextAnchor.UpperLeft,wordWrap=true,richText=false};style.normal.textColor=Hue(hex);
 GUI.Label(new Rect(x,y,w,Mathf.Max(42,700-y)),s,style);
 }
 bool B(string s,float x,float y,float w=320,float h=44){
 var rect=new Rect(x,y,w,h);bool hover=rect.Contains(Event.current.mousePosition);
 RectFill(x,y,w,h,hover?"efa571":"202b2fee");RectFill(x,y+h-1,w,1,hover?"ffca96":"57656590");if(hover)RectFill(x,y,3,h,"ffe1ad");
 var style=new GUIStyle(GUI.skin.label){fontSize=s.Length>22?16:19,alignment=TextAnchor.MiddleCenter};
 style.normal.textColor=Hue(hover?"112126":"f5f2e7");GUI.Label(rect,s,style);return GUI.Button(rect,"",GUIStyle.none);
 }
 void OnGUI(){if(stillView||runningRoute)return;
 GUI.matrix=Matrix4x4.Scale(new Vector3(Screen.width/1280f,Screen.height/720f,1));
 if(screen=="Ночная смена"){Menu();return;}if(screen=="Финал"){Credits();return;}
 if(stationed)return;
 if(screen==""){Hud();return;}
 if(screen=="Трубка"){if(fadeCall>0)RectFill(0,0,1280,720,"020305"+Mathf.RoundToInt(fadeCall*255).ToString("x2"));return;}
 if(screen=="На линии"||screen=="Телефон"){Conversation();return;}
 if(scanning){ScanHud();return;}
 if(paying){PaymentHud();return;}
 RectFill(0,0,1280,720,"02060b88");RectFill(258,62,764,586,"0c1719fa");RectFill(258,62,764,4,"d74832");
 L(screen.ToUpper(),295,83,670,29,"ffcf70");
 if(screen!="Итоги"&&screen!="Повтор смены"&&screen!="Выбор"&&screen!="Финал"&&B("×",946,80,48,40))Show(screen=="Авторы"||screen=="Настройки"||screen=="Достижения"?back:"");
 Panel();
 if(notice>0)L(message,300,657,950,19,"ffcf70");
 }
 void CenterLine(string s,float y,int size,string color){
 var style=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontSize=size,wordWrap=true};
 var r=new Rect(230,y,820,54);
 style.normal.textColor=Color.black;GUI.Label(new Rect(r.x+1,r.y+2,r.width,r.height),s,style);
 style.normal.textColor=Hue(color);GUI.Label(r,s,style);
 }
 bool Link(string s,int y,bool primary=false){
 var rect=new Rect(61,y,348,45);bool over=rect.Contains(Event.current.mousePosition);
 var style=new GUIStyle(GUI.skin.label){fontSize=primary?28:21,alignment=TextAnchor.MiddleLeft};
 style.normal.textColor=Hue(over?"ffac77":primary?"fff3dd":"c8c6bf");
 if(over||primary){RectFill(49,y+7,332,36,over?"f5904426":"ce613522");RectFill(48,y+7,3,36,"f07847");}
 GUI.Label(rect,s,style);return GUI.Button(rect,"",GUIStyle.none);
 }
 void Menu(){
 for(int i=0;i<80;i++){GUI.color=new Color(.018f,.024f,.029f,.96f*(1-Mathf.SmoothStep(0,1,(i-17)/61f)));GUI.DrawTexture(new Rect(i*10,0,10,720),Texture2D.whiteTexture);}
 GUI.color=Color.white;
 GUI.DrawTexture(new Rect(39,30,313,261),titleArt,ScaleMode.StretchToFill);
 back=screen;free=false;
 int y=277;
 if(Exists){if(Link("Продолжить",y,true))Begin(false,true);y+=52;}
 if(Link("Новая игра",y,!Exists))Begin(false);
 if(Link("Спокойная смена",y+50))Begin(true);
 if(Link("Настройки",y+96))Show("Настройки");
 if(Link("Достижения",y+142))Show("Достижения");
 if(Link("Выход",y+188))Application.Quit();
 if(PlayerPrefs.GetInt("endless")==1&&Link("Без конца",y+234)){free=true;Begin(false);}
 if(B("Слот "+slot,62,626,94,34))slot=slot%3+1;
 if(B(levels[level],163,626,164,34))level=(level+1)%3;
 if(B("Авторы",335,626,101,34))Show("Авторы");
 }
 void Hud(){
 if(jump){RectFill(0,0,1280,720,"73000036");return;}
 if(fastSale){CenterLine(totalScreen.text,595,22,"fbebcd");return;}
 RectFill(26,22,126,60,"081014b5");RectFill(26,22,3,60,"e57843");L(Clock,43,21,105,28);
 L("НОЧЬ   "+d.night.ToString("00"),44,54,107,14,"f9b37e");
 if(flash.enabled||d.battery<20)L("Фонарь  "+(int)d.battery+"%",1110,29,157,16,"fff0c9");
 if(d.fear>=60)L("Страх  "+(int)d.fear+"%",1110,56,157,16,"f7896e");
 if(Ringing&&!d.hidden&&!HasThreat){RectFill(924,102,326,43,"081014dc");RectFill(924,102,3,43,phoneLamp.gameObject.activeSelf?"ff8648":"985940");L(d.elapsed>=1080?"После 04:00 трубку не берите":heldCase?"Звонок у кассы":"Звонок у кассы       T    Ответить",941,111,303,17,"ffdfaf");}
 if(!d.hidden)RectFill(638,358,4,4,hint==""?"ffffff88":"ffdc9c");
 if(AtLane&&Front!=null&&!d.hidden&&!AimingUnderTill()&&!AimingPhone()){
 string clue=CustomerClue(Front);
 CenterLine(express&&Front.phase==0?"E   Обслужить        R   Отказать        Shift + E   Вручную":"E   Касса       R   Отказать",581,18,"fff0cd");
 if(clue!="")CenterLine(clue,538,18,"ff936e");
 }else if(!focus&&hint!="")CenterLine(hint.Replace(" • ","   "),d.hidden?627:heldCase?638:HasThreat?594:397,18,"ffe6ba");
 if(notice>0)CenterLine(message.Replace(" • ","   "),76,19,"f6ebd9");
 if(d.rule>=0)CenterLine(rules[d.rule]+"   "+Mathf.Max(0,Mathf.CeilToInt((d.deadline-d.elapsed)/ClockSpeed))+" с",128,19,"ffa58a");
 if(!heldCase&&toolUntil>Time.time)CenterLine(toolsNames[d.bag[selected]],636,18,"fff5df");
 if(stamina<92){RectFill(35,671,146,3,"0a0a0ad4");RectFill(35,671,stamina*1.46f,3,"ebcd96");}
 FreightHud();CleanHud();HorrorOverlay();
 if(!d.hidden&&Story&&!S.closed[Ch]&&!heldCase&&!focus&&!HasThreat&&d.rule<0&&notice<=0){
 RectFill(26,91,28,26,"e5c193");L("J",34,92,21,16,"152225");
 var shadow=new GUIStyle(GUI.skin.label){fontSize=16,wordWrap=true};
 shadow.normal.textColor=Color.black;GUI.Label(new Rect(65,93,305,85),Objective,shadow);
 L(Objective,64,92,305,16,"ffeacc");
 }
 }
 void Panel(){
 switch(screen){
 case "Инструктаж":
 L("Смена "+d.night+"     /     "+(d.calm?"Спокойная смена":d.endless?"Свободная смена":titles[Ch]),300,155,696,28);
 L(d.calm?"В этой смене нет аномалий. Развивайте магазин в своём темпе.":Story&&d.night>1?tasks[Ch].Replace("|"," ")+"   J — задания и улики. T — разговор с управляющим.":"Вам срочно нужны деньги. Управляющий обещал щедрую оплату за ночь у трассы. О прошлом кассире он молчит.",300,218,650,21);
 L("22:00 — 06:00      6 минут\n\n"+(express?"E    Обслужить у кассы       Shift + E    Вручную":"E    Открыть кассу")+"       R    Отказать\n\nF    Фонарь        Q    Правила        J    Задания        T    Телефон\n\nTab    Инвентарь        M    Карта        P    Заказы        H    Уборка",300,300,670,18);
 NamePanel();if(B("Начать смену",300,568,665))Show("");break;
 case "Пауза":
 back=screen;
 L("НОЧЬ    "+d.night.ToString("00"),302,166,154,16,"ffb67e");
 L(Clock,300,188,166,36);
 RectFill(303,249,139,1,"708484");
 L("Покупатели\n"+d.served+"\n\nВыручка\n"+Money(d.revenue),302,272,168,18,"b6cfcb");
 L("Фонарь\n"+(int)d.battery+"%",302,421,152,18,"b6cfcb");
 if(B("Вернуться",494,167,458))Show("");if(B("Сохранить    /    Слот "+slot,494,223,458))Save();
 if(B("Настройки",494,279,458))Show("Настройки");if(B("Достижения",494,335,458))Show("Достижения");
 if(B("Сохранить и выйти в меню",494,391,458)){Save();Show("Ночная смена");}
 if(B("В меню без сохранения",494,447,458))Show("Ночная смена");
 RectFill(302,519,652,1,"435354");L(Story?Objective:"Спокойной смены.",302,538,652,19,"f6debb");break;
 
 case "Правила":for(int i=0;i<12;i++)L((i+1)+".  "+rules[i],295,141+i*34,703,18,i==d.rule?"ff9955":"eeeada");
 if(B(Speaking&&reading?"Остановить":"Прочитать вслух",300,562,300))ReadRules();
 if(!d.calm&&B("Журнал происшествий",612,562,355)){incidentPage=0;Show("Журнал");}break;
 case "Журнал":IncidentBook();break;
 case "Настройки":SettingsPanel();break;
 case "Авторы":L("NIGHT SHIFT   /   Ночная смена\n\nРазработка и модели   •   Codex\nТехническое задание   •   автор проекта\nUnity 6    /    Blender 5.3",310,194,648,23);break;
 case "Достижения":for(int i=0;i<30;i++)L($"{i+1:00}  "+medals[i],291+i/10*240,151+i%10*44,237,17,PlayerPrefs.GetInt("medal"+i)>0?"ffd079":"879a94");break;
 
 case "Документ":case "Почта":L(letter,305,205,650,26);break;
 case "Карта":
 L("СЕВЕР      /      служебные помещения",300,145,680,17,"8ce7bb");
 RectFill(300,186,320,91,"614432");RectFill(636,186,340,91,"254446");
 L("СКЛАД   /   ПРИЁМКА\nМойка   Щиток   ↓ Подвал",314,201,316);L("ПЕРСОНАЛ\nКомпьютер    /    Радио",656,201,310);
 L("                 Холодильники    11 — 19",353,284,635);
 for(int i=0;i<10;i++){RectFill(306+i%5*137,401-i/5*69,110,46,"344549");L((i+1).ToString("00"),345+i%5*137,410-i/5*69,100);}
 L("КАССА                         ВХОД                    КОФЕ",308,462,678);
 L("Урны за правой стеной    •    Парковка    /    Трасса М7",303,539,683,18);
 if(!d.inside)RectFill(640+P.x*32,510-P.z*14,12,12,"ffae33");break;
 case "Итоги":L("Поставки    "+d.delivered+"     Выложено    "+d.restocked+"     Убрано    "+d.cleaned+"\nПокупатели    "+d.served+"       Продано товаров    "+d.sales+"\nВыручка    "+Money(d.revenue)+"       Прибыль    "+Money(d.revenue-d.cost)+"\nОшибки    "+d.errors+"       Чистота    "+Cleanliness+"%\nАномалии    "+(Story?S.incidents:d.events)+"       Нарушения    "+d.broken+"\nРепутация    "+d.rep+"       Опыт    "+d.xp+"\n\nЗарплата    "+Money(wage),300,175,685,24);if(Story)L((S.closed[Ch]?"Задание выполнено":"Задание не выполнено")+"   •   Бонусы уже начислены   "+Money(S.earned),300,476,677,18,"82d6bb");if(dayOrder.Count>0&&B((requestStock?"[x]":"[ ]")+"  Пополнить полки днём    "+dayOrder.Count+" шт. за "+Money(dayCost)+" из кассы",300,505,668,34))requestStock=!requestStock;
 if(Story&&!S.closed[Ch]&&nightCheckpoint!=null){
 if(B("Повторить смену",300,547,325))Show("Повтор смены");
 else if(B("Продолжить",638,547,330))Next();
 }else if(B("Далее",300,547,668))Next();break;
 case "Повтор смены":
 L("Вернуться к началу смены или к моменту загрузки? Результаты этой попытки и полученная за неё зарплата будут отменены.",300,199,653,22);
 if(B("Вернуться к итогам",300,547,325))Show("Итоги");
 else if(B("Повторить",638,547,330))Retry();break;
 case "Выбор":Routes(true);break;
 case "Развязки":Routes(false);break;
 
 case "Реле":RelayPanel();break;
 
 case "Задания":TasksPanel();break;
 case "Смены":ShiftLog();break;
 default:Business();break;
 }
 }
 void SettingsPanel(){
 PaceSettings();
 string[] names={"Чувствительность","Угол обзора","Покачивание","Музыка","Окружение","Диалоги","Эффекты"};
 float[] values={sensitivity/.4f,(fov-55)/55,bob,vol[0],vol[1],vol[2],vol[3]};
 for(int i=0;i<7;i++){L(names[i],310,151+i*51,240);values[i]=GUI.HorizontalSlider(new Rect(568,160+i*51,360,34),values[i],i==0?.04f:0,1);}
 sensitivity=values[0]*.4f;fov=55+values[1]*55;bob=values[2];for(int i=0;i<4;i++)vol[i]=values[i+3];
 for(int n=0;n<4;n++){
 if(B(new[]{"Радио","Дождь","Речь","Касса"}[n],300+n*168,495,158,35)){
 if(n==2)ReadAloud("job",1);
 else{var preview=PlayAt(score.Get(n==0?"station0":n==1?"rain":"drawer"),P,.66f,n,1,0,0);if(preview&&n<2)preview.SetScheduledEndTime(AudioSettings.dspTime+3);}
 }}
 if(B("Графика • "+QualitySettings.names[QualitySettings.GetQualityLevel()],300,539,320,34))QualitySettings.SetQualityLevel((QualitySettings.GetQualityLevel()+1)%QualitySettings.names.Length);
 if(B("Сохранить",642,539,320,34)){OptionsSave();Show(back);}
 }

}
