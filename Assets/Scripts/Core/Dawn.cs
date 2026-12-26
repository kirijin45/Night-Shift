using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 Transform finale,bus;
 readonly List<Transform> travellers=new();
 float curtain;
 void RemoveDawn(){
 if(finale){finale.gameObject.SetActive(false);Destroy(finale.gameObject);}
 travellers.Clear();bus=null;eye.clearFlags=CameraClearFlags.Skybox;eye.backgroundColor=Hue("142334");
 }
 void DawnPassenger(int kind,Vector3 start){
 var actor=Person(kind,start);
 actor.SetParent(finale,true);actor.GetComponent<ShopperRig>().basket.gameObject.SetActive(false);
 travellers.Add(actor);
 }
 void StageDawn(){
 RemoveDawn();
 curtain=Time.unscaledTime;finale=Group("Последний рейс",Vector3.zero);
 if(d.ending!=1)RenderSettings.ambientLight=Hue("aca195");
 hands.gameObject.SetActive(false);flash.enabled=false;body.enabled=false;
 foreach(var a in actors)if(a)a.gameObject.SetActive(false);
 if(beast)beast.gameObject.SetActive(false);
 var dawnLight=Group("Рассвет",Vector3.zero,finale).gameObject.AddComponent<Light>();
 dawnLight.type=LightType.Directional;dawnLight.color=Hue(d.ending==1?"ea5744":"ffd1a0");
 dawnLight.intensity=d.ending==1?.34f:1.55f;dawnLight.transform.rotation=Quaternion.Euler(23,31,0);
 if(d.ending==1){
 DawnPassenger(2,new(0,0,-6));
 var post=Group("Объявление",new(2.6f,1.52f,-.21f),finale);
 Block("Лист",Vector3.zero,new(.93f,1.2f,.01f),"efdcad",false,post);
 Block("Полоса",new(0,.35f,-.012f),new(.91f,.22f,.01f),"93382a",false,post);
 Label("24 / 7   MARKET",new(0,.35f,-.03f),.088f,"fff5df",0,post);
 Label("ТРЕБУЕТСЯ",new(0,.078f,-.03f),.11f,"221d1d",0,post);
 Label("КАССИР",new(0,-.077f,-.03f),.128f,"221d1d",0,post);
 Label("22:00 — 06:00",new(0,-.374f,-.03f),.082f,"73352b",0,post);
 }else if(d.ending==3){
 for(int i=0;i<3;i++)DawnPassenger(1+i,new(0,0,-4-i*2.7f));
 }else{
 bus=Group("Рейс 312",new(15,0,-23),finale);
 Block("Кузов",new(0,1.65f,0),new(9.4f,2.52f,2.38f),"e3d4b5",false,bus);
 Block("Ливрея",new(0,.83f,0),new(9.43f,.64f,2.42f),"197475",false,bus);
 Block("Скат",new(0,2.96f,0),new(9.27f,.15f,2.26f),"718683",false,bus);
 for(int j=0;j<8;j++){
 float x=j*1.14f-4;
 Block("Рама",new(x,2.12f,1.204f),new(1.09f,1.16f,.04f),"293134",false,bus);
 Block("Стекло",new(x,2.12f,1.23f),new(.989f,1.06f,.031f),j==0||j==7?"+ffba65":"375558",false,bus);
 Block("Форточка",new(x,2.39f,1.25f),new(1.03f,.043f,.02f),"141d20",false,bus);
 }
 for(int j=0;j<2;j++){
 float x=j==0?-2.96f:3.26f;
 foreach(float side in new[]{-1f,1f}){
 var wheel=Block("Колесо",new(x,.54f,side*1.11f),new(1.08f,.22f,1.08f),"161b20",false,bus,PrimitiveType.Cylinder);
 wheel.transform.localEulerAngles=new(90,0,0);
 var cap=Block("Диск",new(x,.54f,side*1.343f),new(.56f,.034f,.56f),"a6a296",false,bus,PrimitiveType.Cylinder);
 cap.transform.localEulerAngles=new(90,0,0);
 }
 Block("Дверь",new(-1.9f+j*.52f,1.48f,1.267f),new(.49f,2.1f,.048f),"12232d",false,bus);
 Block("Стекло",new(-1.9f+j*.52f,1.84f,1.299f),new(.397f,1.176f,.024f),"+e5ac65",false,bus);
 }
 Label("312    /    ГОРОД",new(.82f,1.323f,1.273f),.157f,"183433",180,bus);
 if(d.ending==2||d.ending==4)DawnPassenger(3,new(11.62f,0,-14));
 if(d.ending==4){DawnPassenger(1,new(12.54f,0,-13));DawnPassenger(2,new(13.45f,0,-12));DawnPassenger(4,new(14.55f,0,-13));}
 }
 }
 void DawnView(){
 if(!finale)return;eye.clearFlags=CameraClearFlags.SolidColor;
 float t=Time.unscaledTime-curtain,u=Mathf.SmoothStep(0,1,t/11);
 RenderSettings.fogDensity=.019f;eye.fieldOfView=53;
 eye.backgroundColor=Hue(d.ending==1?"202530":"c99379");
 if(bus){
 bus.position=new(15+Mathf.Pow(1-Mathf.Clamp01(t/4),2)*18,0,-23);
 eye.transform.position=Vector3.Lerp(new(10.8f,2.3f,-10.6f),new(11.5f,1.72f,-13.1f),u);
 eye.transform.LookAt(new Vector3(10.8f,1.48f,-21));
 }else if(d.ending==1){
 eye.transform.position=Vector3.Lerp(new(2.33f,1.45f,-4.41f),new(2,1.51f,-2.16f),u);
 eye.transform.LookAt(new Vector3(3.43f,1.5f,0));
 }else{
 eye.transform.position=Vector3.Lerp(new(-3,1.4f,-15),new(-2,1.7f,-10),u);
 eye.transform.LookAt(new Vector3(3,2,0));
 }
 for(int j=0;j<travellers.Count;j++){
 var walker=travellers[j];var rig=walker.GetComponent<ShopperRig>();
 if(t<.58f*j||(bus&&t<1.8f))continue;
 Vector3 goal=bus?new(13.35f,0,-21.5f):new(0,0,-.9f-j*1.44f);
 Vector3 dir=goal-walker.position;
 if(dir.sqrMagnitude>.0001f)walker.forward=dir.normalized;
 walker.position=Vector3.MoveTowards(walker.position,goal,Time.unscaledDeltaTime*1.23f);
 if(bus&&dir.sqrMagnitude<.07f)walker.gameObject.SetActive(false);
 float step=Mathf.Sin(t*7-j)*Mathf.Clamp01(dir.magnitude*3);
 for(int s=0;s<2;s++){
 float q=step*(s==0?1:-1);
 rig.leg[s].localRotation=Quaternion.Euler(q*23,0,0);rig.knee[s].localRotation=Quaternion.Euler(Mathf.Max(0,q)*32,0,0);
 rig.arm[s].localRotation=Quaternion.Euler(-q*18,0,s==0?-6:6);
 }
 }
 }
 void Credits(){
 int i=d.ending;
 RectFill(0,0,1280,48,"030809");RectFill(0,630,1280,90,"030809");
 RectFill(687,48,593,582,"081417ef");RectFill(687,48,593,4,"df753e");
 L("М7    /    28 ОКТЯБРЯ 1998      •      06:01",727,90,515,16,"8ad6be");
 L(ends[i],724,136,522,35,i==1?"f38561":"f6c875");
 L(after[i],727,225,506,22);
 L("Задания  "+System.Array.FindAll(S.closed,x=>x).Length+"/14     •     Улики  "+Evidence+"/6     •     "+Money(d.wallet),727,503,517,17,"8ce9c7");
 L(i==4?"История завершена. Отдельная игра доступна из меню.":"Открыта бесконечная смена. Прогресс магазина сохранён.",727,553,506,17);
 if(i!=4&&B("Продолжить магазин",702,652,264))Next();
 if(B("Главное меню",986,652,250))Show("Ночная смена");
 }

}
