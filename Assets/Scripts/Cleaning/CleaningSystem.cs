using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {


 readonly List<SoilView> dirt=new();
 readonly string[] soilName={"Следы обуви","Разлитый сок","Мусор","Пыль","Осколки","Испорченный фрукт","Грязное стекло","Паутина","Тёмный след"};
 readonly int[] need={1,1,6,7,3,6,2,7,1};
 readonly string[] tintSoil={"503524cf","ad461adb","","806448aa","","","635b47bf","d5e1d6d5","261428ee"};
 readonly Vector3 sink=new(-2,0,17);
 readonly Vector3[] spillSites={new(1,.01f,3),new(-3,.01f,9),new(2,.01f,5),new(-5,.01f,8.7f),new(4.6f,.01f,10),new(-3,.01f,13.7f),new(5.14f,1.51f,.044f),new(-8.6f,1.94f,.044f),new(0,.01f,10)};
 JanitorData Wash=>d.janitor;
 int water=>Mathf.CeilToInt(Wash.water);
 int Cleanliness{get{float loss=0;foreach(var s in dirt)loss+=s.Fraction*5;return Mathf.Clamp(100-Mathf.CeilToInt(loss),0,100);}}
 int Tool=>cargo&&cargo.gameObject.activeSelf&&!heldCase?d.bag[selected]:0;
 SoilView focus,guide;
 void WashStation(){
 Model("UtilitySink",null,sink,180);
 var tap=Prop("Мойка • сменить воду",-2,.69f,17,1.19f,1.38f,.68f,"203739",UseSink);
 tap.GetComponent<Renderer>().enabled=false;
 Label("МОЙКА   /   E",new(-2,1.93f,16.13f),.126f,"fff0bc",180);
 Prop("Батарейки • $25",-3.03f,.64f,17,.59f,1.28f,.62f,"285856",()=>{if(d.bank>=2500){d.bank-=2500;d.battery=100;Say("Заряд 100%");}else Say("Недостаточно денег");});
 Label("25 $",new(-3.03f,1.03f,17.32f),.11f,"ffdc75",180);
 }
 void RememberDirt(){foreach(var s in dirt)if(s.pixels!=null)s.data.mask=System.Convert.ToBase64String(s.pixels);}
 void RefreshDirt(){
 foreach(var v in dirt)if(v)Destroy(v.gameObject);
 dirt.Clear();focus=guide=null;
 if(d.janitor==null)d.janitor=new();
 foreach(var s in Wash.stains)CreateSoil(s);
 foreach(var p in d.spills)Spill(p);d.spills.Clear();
 }
 void Spill(Vector3 p){
 if(Mathf.Abs(p.x)>9.4f||p.z<.7f||p.z>22||p.y< -1)return;
 AddSoil(d.monster>=0||effect==7?8:Random.value<.52f?0:1,new(p.x,.011f,p.z));
 }
 bool AddSoil(int kind,Vector3 point){
 if(dirt.Count>=22||dirt.Exists(s=>(s.data.point-point).sqrMagnitude<.46f))return false;
 var stain=new SoilData{kind=kind,point=point};Wash.stains.Add(stain);CreateSoil(stain);return true;
 }
 void CreateSoil(SoilData data){
 var s=Group(soilName[data.kind],data.point).gameObject.AddComponent<SoilView>();s.data=data;dirt.Add(s);
 if(!s.Loose)s.transform.rotation=Quaternion.Euler(s.Wall?new Vector3(0,180,0):new Vector3(90,0,0));
 else{
 for(int i=0;i<(data.kind==5?1:6);i++){
 var offset=new Vector3(Mathf.Sin(i*2.7f),0,Mathf.Cos(i*2.7f))*(i==0?0:data.swept?.055f:.19f+i*.02f);
 Model(data.kind==2?"WastePaper":data.kind==4?"GlassChip":"RottenFruit",s.transform,offset,i*77);
 }}
 s.Build(tintSoil[data.kind]);
 }
 void CleaningTick(){
 if(d.elapsed>=Wash.next){
 Wash.next=d.elapsed+ClockSpeed*Random.Range(38,63);
 int n=Random.Range(0,9);
 for(int j=0;j<9;j++){
 int type=(n+j)%9;if(type==8&&(d.calm||d.night<2))continue;
 if(AddSoil(type,spillSites[type])){if(type==4)Tone(1450,.24f,.28f,spillSites[type]);break;}
 }}
 if(!stationed&&k.hKey.wasPressedThisFrame){
 int n=dirt.IndexOf(guide)+1;guide=n<dirt.Count?dirt[n]:null;
 if(!guide)Say(dirt.Count==0?"Магазин чист":"Указатель выключен");
 }
 }
 string Advice(SoilView s){
 if(s.data.swept)return "Совок";
 if(s.data.kind==4)return s.data.swept?"Совок":"Веник → совок";
 if(s.data.kind==6||s.data.kind==8)return "Спрей → "+toolsNames[need[s.data.kind]];
 return toolsNames[need[s.data.kind]];
 }
 void CleanHud(){
 if(heldCase||scanning||paying)return;
 if(guide){
 Vector3 v=eye.WorldToScreenPoint(guide.transform.position);
 float x=v.z<0?(v.x<Screen.width*.5f?1150:130):Mathf.Clamp(v.x/Screen.width*1280,130,1150);
 float y=v.z<0?293:Mathf.Clamp(720-v.y/Screen.height*720,223,476);
 if(focus!=guide){
 RectFill(x-120,y-31,240,59,"0a1e21ea");
 L(soilName[guide.data.kind]+"   "+Vector3.Distance(P,guide.transform.position).ToString("F1")+" м",x-109,y-27,224,16,"ffda87");
 L(Advice(guide),x-109,y-3,225,15,"8fe7ce");
 }}
 if(Tool==0&&!focus)return;
 RectFill(22,504,350,137,"09191dee");
 L(Tool==0?"Руки":toolsNames[Tool]+(Tool==1&&d.upgrades[2]?"  PRO":""),38,511,310,21,"ffda87");
 L("Вода  "+water+"/10     Пакет  "+Wash.waste+"/6",38,543,320,17);
 L(Tool==1?"Насадка  "+Mathf.CeilToInt(Wash.wet*100)+"%     R  промыть":Tool==8?"ЛКМ  промыть швабру":Tool==6?"E  у контейнера снаружи":"1–9  инструменты     X  убрать",38,571,329,16,"9be1dd");
 L("H  найти грязь      B  нужный инструмент",38,604,335,15);
 if(focus){
 RectFill(399,34,482,77,"0a171aea");L(soilName[focus.data.kind]+"    /    "+Advice(focus),410,39,467,18);
 L(hint,410,73,464,17,"ffda87");
 RectFill(399,107,482*(1-focus.Fraction),4,"53e8bd");
 }
 }
 void CompleteClean(SoilView s){
 d.cleaned++;Wash.stains.Remove(s.data);dirt.Remove(s);
 if(guide==s)guide=null;if(focus==s)focus=null;
 Destroy(s.gameObject);Tone(641,.12f,.18f,P);Say("Убрано • "+soilName[s.data.kind]+"    Чистота "+Cleanliness+"%",2);
 }
}