using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {

 public GameObject register;
 int level=1,wage;bool free;
 string[] ends={"Свобода","Новый сотрудник","Управляющий","Моя собственность","Разорванный цикл"};
 int Evidence=>System.Array.FindAll(d.docs,b=>b).Length;
 readonly List<int> dayOrder=new();
 int dayCost;
 bool requestStock;
 void PlanStock(){
 dayOrder.Clear();dayCost=0;requestStock=false;
 if(!Story||d.night>=14)return;
 int remaining=0;
 for(int i=0;i<678;i++)if(d.facingExpiry[i]>d.night+1+(i/6>=90&&!Live(1)?1:0))remaining++;
 if(remaining>=65)return;
 for(int j=0;j<90&&remaining<80;j++){
 int sku=(d.night*13+j*31)%90;
 if(d.orders[sku]>0||d.stock[sku]>0||goods[sku].cost+dayCost>d.bank-5000)continue;
 dayOrder.Add(sku);dayCost+=goods[sku].cost;remaining++;
 }
 requestStock=dayOrder.Count>0;
 }
 void FillDayOrder(){
 if(requestStock&&dayCost<=d.bank)foreach(int id in dayOrder){
 int gap=FirstGap(id);if(gap<0||d.orders[id]>0)continue;
 d.facingExpiry[Slot(id,gap)]=d.night+goods[id].life;d.bank-=goods[id].cost;
 }
 dayOrder.Clear();requestStock=false;dayCost=0;
 }
 string nightCheckpoint;
 void RememberStart(){
 nightCheckpoint=Story&&!S.settled?JsonUtility.ToJson(d):null;
 }
 void Retry(){
 if(!Story||!S.settled||string.IsNullOrEmpty(nightCheckpoint))return;
 d=JsonUtility.FromJson<RunData>(nightCheckpoint);
 ResetWorld();Save();Show(d.elapsed>0?"":"Инструктаж");
 }
 void Finish(){
 if(S.settled)return;
 if(stationed)LeaveOffice();ChapterTick();
 int profit=d.revenue-d.cost;
 wage=(int)((68000+Mathf.Max(0,profit)/5+(d.served>=15?18000:0)+(Cleanliness==100?12000:0)+(d.broken==0?10000:0))*(d.difficulty==0?1.5f:d.difficulty==2?.75f:1));
 if(d.upgrades[13])wage+=d.sales*175;d.wallet+=wage;d.xp+=d.served*3+d.events*10+d.cleaned*2;
 d.rep=Mathf.Clamp(d.rep+(Cleanliness-80)/4-d.errors,0,100);
 PlanStock();Awards();S.paid=wage;S.settled=true;Show("Итоги");if(StoryNight(14))Save();
 }
 void Next(){
 if(StoryNight(14)){proposed=-1;Show("Выбор");return;}
 OS.cash=OS.card=0;System.Array.Clear(OS.counts,0,113);System.Array.Clear(OS.hourly,0,8);
 d.horror=new NightState{name=N.name,found=N.found,history=N.history,last=N.last,older=N.older};
 foreach(var customer in d.people)if(customer.stage<3)RefundStock(customer);
 d.battery=Mathf.Max(d.battery,45);d.fear=Mathf.Max(0,d.fear-45);stamina=100;
 RememberBoxes();RememberDirt();Wash.next=68;d.delivered=0;d.night++;d.elapsed=0;d.nextEvent=90;d.weatherAt=310;d.weather=Random.Range(0,6);
 d.served=d.sales=d.cost=d.revenue=d.errors=d.broken=d.events=d.restocked=d.cleaned=0;
 d.hidden=d.inside=d.locked=d.midnight=d.blackout=false;d.rule=d.monster=-1;d.people.Clear();d.position=new(-5,.1f,2);d.pitch=d.yaw=0;
 RotateStock();FillDayOrder();
 ResetWorld();RememberStart();Save();Show("Инструктаж");
 }
  string[] medals={"Первая смена","Идеальный кассир","Чистюля","Богач","Электрик","Смотритель","Без паники","Тайная цепь","Свидетель","Последняя смена","Новый владелец","Первые сто","Торговец","Полный зал","Ключник","Архивист","Радиолюбитель","Без нарушений","Товаровед","Уборщик","Бригадир","Полночь","Постоянный клиент","Выручка","Бережливый","Камера","В подземелье","Хозяин склада","На связи","Ночь без страха"};
 void Awards(){if(testing)return;
 bool[] ok={true,d.total>=50&&d.errors==0,Cleanliness==100,d.wallet>=1000000,d.awards[4],d.events>=1,d.fear<20,d.source,d.events>=5,d.night>=14,d.upgrades[14],d.total>=100,d.sales>=30,d.served>=15,d.key,Evidence==6,d.radio,d.broken==0,d.restocked>=50,d.cleaned>=5,d.xp>=500,d.elapsed>=360,d.total>=20,d.revenue>=50000,d.battery>=90,d.awards[25],d.inside,d.upgrades[12],d.phone,d.calm};
 for(int i=0;i<30;i++)if(ok[i]){d.awards[i]=true;PlayerPrefs.SetInt("medal"+i,1);}PlayerPrefs.Save();
 }
 void Start(){
 #if !UNITY_EDITOR
 if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-nightRun")>=0)StartCoroutine(RouteRun());else if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-nightTest")>=0)StartCoroutine(CheckPlayer());else DisplayMode(PlayerPrefs.GetInt("borderless",1)==1);
 #endif
 }
 System.Collections.IEnumerator CheckPlayer(){
 Application.runInBackground=true;for(int frame=0;frame<50;frame++)yield return null;yield return new WaitForSecondsRealtime(2);ScreenCapture.CaptureScreenshot("Title.png");
 yield return new WaitForSecondsRealtime(1);yield return SignalChecks();yield return ShelterChecks();yield return PursuitChecks();yield return LineChecks();yield return PaceCheck();Show("Пауза");yield return null;ScreenCapture.CaptureScreenshot("PauseMenu.png");yield return new WaitForSecondsRealtime(.42f);yield return VisualChecks();yield return SoundChecks();yield return CampaignChecks();yield return HorrorChecks();yield return OfficeChecks();Smoke();
 yield return new WaitForSecondsRealtime(2);ScreenCapture.CaptureScreenshot("Inside.png");
 yield return new WaitForSecondsRealtime(1);Teleport(new(0,.1f,4));d.yaw=0;
 yield return new WaitForSecondsRealtime(1);ScreenCapture.CaptureScreenshot("Aisles.png");
 yield return ScannerCheck();yield return DeliveryChecks();yield return CleaningChecks();Application.Quit();
 }
 public void Smoke(){
 testing=true;Begin(false);Show("");Debug.Log("MODEL size "+goods[0].size);
 for(int i=0;i<19;i++){var path=new NavMeshPath();if(!NavMesh.CalculatePath(new(0,.1f,-6),shelves[i]-Vector3.forward*1.12f,NavMesh.AllAreas,path)||path.status!=NavMeshPathStatus.PathComplete)Debug.LogError("Route failed "+i);}
 var json=JsonUtility.ToJson(d);Debug.Assert(JsonUtility.FromJson<RunData>(json).stock.Length==113);
 var c=new CustomerData{stage=2,phase=5,pos=new(-5,0,4.36f),patience=120};c.basket.Add(0);d.people.Add(c);Spawn(c);Complete(c);
 Debug.Assert(d.served==1&&d.revenue==goods[0].price);Hunt(0,new(1,0,5));Clear();Debug.Log("SMOKE READY");
 }

}
