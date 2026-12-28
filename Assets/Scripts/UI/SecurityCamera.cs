using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using UnityEngine.AI;
public partial class GameManager {


 RenderTexture rt,raw;
 Camera[] lenses=new Camera[11];
 Material filterCam;
 Transform watcher;
 int cam,zoomLevel,pending=-1,readyLens=-1;
 bool nightVision,frameAnomaly;
 float nextFrame,signalTime,alarmUntil,anomalyUntil;
 Texture2D photoTex,shotTex;
 int CamCount=>d.upgrades[4]?11:10;
 string[] cams={"Главный вход","Касса","Торговый зал","Холодильники","Склад","Комната персонала","Парковка","Задний вход","Подвал","Лес","Западный ряд"};
 Vector3[] mounts={new(3,3.2f,4),new(-8,3.2f,1),new(2,3.33f,12.4f),new(-4,3.06f,12.65f),new(-9,3.2f,22),new(9,3.22f,22),new(-8,3.14f,-2),new(-8,3.23f,28),new(-5,-7.51f,1),new(14,3,-31),new(-9,3,14)};
 Vector3[] aims={new(0,1,0),new(-5,1,4),new(1,.9f,8),new(1,1,15),new(-4,1,18),new(6,1,19),new(0,1,-11),new(-6,1,23),new(0,-9,5),new(16,1,-44),new(-4,1,7)};
 string CamLabel(int n)=>"CAM "+(n+1).ToString("00");
 string Stamp=>new System.DateTime(1998,10,14,22,0,0).AddDays(d.night-1).AddMinutes((effect==40&&cam==6?N.echoAt+Mathf.Repeat(d.elapsed-N.start,9):d.elapsed)/3).ToString("dd.MM.yyyy   HH:mm");
 bool BadSignal=>!Live(5)||(!d.calm&&d.night>=2&&Mathf.Repeat(d.elapsed+cam*13,87)>83.8f);
 bool GhostFrame=>!d.calm&&(cam==8&&d.night>=2);
 void SetupCams(){
 rt=new RenderTexture(960,540,0);raw=new RenderTexture(960,540,24);rt.Create();raw.Create();
 filterCam=new Material(Resources.Load<Shader>("Surveillance"));
 eye.cullingMask&=~(1<<29);
 for(int i=0;i<11;i++){
 var t=Group(CamLabel(i),mounts[i]);t.LookAt(aims[i]);
 var c=lenses[i]=t.gameObject.AddComponent<Camera>();c.enabled=false;c.targetTexture=raw;c.fieldOfView=71;c.nearClipPlane=.065f;c.farClipPlane=85;
 c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=Hue("142334");c.cullingMask&=~(1<<28);
 var shell=Model("Surveillance",t,new(0,0,-.224f));if(i==10)shell.gameObject.SetActive(false);
 }
 watcher=Person(9,new(0,-10,5));
 var apparition=watcher.GetComponent<ShopperRig>();
 apparition.basket.gameObject.SetActive(false);
 apparition.face.localRotation=Quaternion.Euler(6,0,23);
 foreach(int side in new[]{-1,1}){
 Block("Глаз",new(.037f*side,.019f,.103f),new(.028f,.012f,.02f),"+e5ffc5",false,apparition.face,PrimitiveType.Sphere);
 }
 watcher.localScale=new(.87f,1.19f,.88f);
 foreach(var t in watcher.GetComponentsInChildren<Transform>(true))t.gameObject.layer=29;
 watcher.gameObject.SetActive(false);SetupSignal();ResetTerminal();
 }
 void LogSecurity(string msg){
 OS.log.Insert(0,Clock+"   "+msg);if(OS.log.Count>12)OS.log.RemoveAt(12);
 }
 void ResetTerminal(){
 if(d.office==null)d.office=new();
 if(photoTex)Destroy(photoTex);if(shotTex)Destroy(shotTex);photoTex=shotTex=null;
 if(!string.IsNullOrEmpty(OS.photo)){photoTex=new Texture2D(2,2);photoTex.LoadImage(System.Convert.FromBase64String(OS.photo));}
 if(lenses[10])lenses[10].transform.GetChild(0).gameObject.SetActive(d.upgrades[4]);
 if(display)display.gameObject.SetActive(Live(3));
 }
 void StopFeed(){
 ResetSignal();
 if(pending>=0)lenses[pending].enabled=false;
 if(watcher)watcher.gameObject.SetActive(false);
 readyLens=pending=-1;nextFrame=signalTime=alarmUntil=anomalyUntil=0;
 }
 void Tune(int i){
 StopFeed();cam=Mathf.Clamp(i,0,CamCount-1);signalTime=Time.time+.17f;paintAt=0;
 }
 bool InView(Camera lens,Vector3 p){
 Vector3 v=lens.WorldToViewportPoint(p);
 return v.z>0&&v.z<70&&v.x>.01f&&v.x<.99f&&v.y>.01f&&v.y<.99f&&!Physics.Linecast(lens.transform.position,p,FreightMask);
 }
 void CameraTick(){
 bool attachment=app==7&&mailNo==2&&!photoTex;
 if(app!=5&&app!=0&&!attachment){if(pending>=0)StopFeed();return;}
 if(attachment&&cam!=8)Tune(8);
 if(BadSignal||Time.time<signalTime){
 if(pending>=0||readyLens>=0){StopFeed();paintAt=0;}
 return;
 }
 if(pending>=0){
 lenses[pending].enabled=false;watcher.gameObject.SetActive(false);
 filterCam.SetFloat("_Night",nightVision||attachment?1:0);
 filterCam.SetFloat("_Noise",attachment?.38f:frameAnomaly?.23f:!d.calm&&d.weather==2?.18f:.025f);
 filterCam.SetFloat("_Tick",Time.frameCount);Graphics.Blit(raw,rt,filterCam);
 readyLens=pending;pending=-1;ReadSignal();
 if(frameAnomaly&&!attachment){
 if(anomalyUntil<Time.time)LogSecurity(CamLabel(cam)+" • силуэт");
 anomalyUntil=Time.time+1.4f;d.awards[25]=true;
 if(cam==2&&d.rule==7){nextFrame=Time.time+1.65f;Solve(7);}
 }
 if(attachment){photoTex=ReadFrame();OS.photo=System.Convert.ToBase64String(photoTex.EncodeToJPG(82));readyLens=-1;paintAt=0;return;}
 }
 if(Time.time<nextFrame)return;
 nextFrame=Time.time+(app==0?.25f:.1f);
 Camera lens=lenses[cam];if(cam==2)lens.transform.LookAt(d.rule==7&&beast?beast.transform.position+Vector3.up*1.35f:aims[2]);lens.fieldOfView=zoomLevel==0?71:zoomLevel==1?43:24;
 frameAnomaly=GhostFrame||attachment;
 if(SignalFrame){ExposeSignal(lens);frameAnomaly=true;}
 else if(frameAnomaly){
 var pos=new Vector3(0,-9.99f,5);
 watcher.GetComponent<ShopperRig>().face.localRotation=Quaternion.Euler(-9,Mathf.Sin(Time.time*.7f)*8,21+Mathf.Sin(Time.time)*5);
 watcher.position=pos;watcher.forward=Vector3.ProjectOnPlane(lens.transform.position-pos,Vector3.up).normalized;
 watcher.gameObject.SetActive(true);
 }
 bool motion=beast&&InView(lens,beast.transform.position+Vector3.up);
 if(motion&&cam==2&&d.rule==7&&d.monster==3)frameAnomaly=true;
 if(motion)d.awards[25]=true;
 if(OS.sensor&&!attachment){
 foreach(var a in actors)if(a&&a.velocity.sqrMagnitude>.015f&&InView(lens,a.transform.position+Vector3.up)){motion=true;break;}
 if(motion||frameAnomaly){
 if(alarmUntil<Time.time){LogSecurity(CamLabel(cam)+" • движение");Tone(754,.076f,.18f,P);}
 alarmUntil=Time.time+1.2f;
 }}
 lens.enabled=true;pending=cam;
 }
 Texture2D ReadFrame(){
 var prev=RenderTexture.active;RenderTexture.active=rt;
 try{var t=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);t.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);t.Apply();return t;}
 finally{RenderTexture.active=prev;}
 }
 void Snap(){
 if(readyLens!=cam||BadSignal){Say("Нет изображения");return;}
 var t=ReadFrame();
 try{
 var name="M7_"+(cam+1).ToString("00")+"_"+System.DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".png";
 var path=System.IO.Path.Combine(testing?Application.dataPath:Application.persistentDataPath,testing?"TestCamera.png":name);
 System.IO.File.WriteAllBytes(path,t.EncodeToPNG());OS.shots.Insert(0,testing?"TestCamera.png":name);
 RecordShot();LogSecurity(CamLabel(cam)+" • снимок");Say("Снимок сохранён • "+CamLabel(cam));}
 catch(System.IO.IOException){Say("Не удалось записать снимок");}
 catch(System.UnauthorizedAccessException){Say("Папка снимков недоступна");}
 finally{Destroy(t);}
 }
 void ChooseShot(int index){
 if(shotTex)Destroy(shotTex);shotTex=null;
 if(OS.shots.Count==0)return;
 selectedShot=Mathf.Clamp(index,0,OS.shots.Count-1);
 var name=System.IO.Path.GetFileName(OS.shots[selectedShot]);
 if(!name.EndsWith(".png")||!(name.StartsWith("M7_")||testing&&name=="TestCamera.png"))return;
 var p=System.IO.Path.Combine(testing?Application.dataPath:Application.persistentDataPath,name);
 if(!System.IO.File.Exists(p))return;
 try{shotTex=new Texture2D(2,2);shotTex.LoadImage(System.IO.File.ReadAllBytes(p));}catch(System.IO.IOException){Say("Ошибка чтения снимка");}
 }
 void Picture(int x,int y,int w,int h){
 bool signal=readyLens==cam&&!BadSignal;
 BoxUI(x,y,w,h,signal?"ffffff":"060f16",signal?rt:null);
 if(!signal)Txt(BadSignal?"НЕТ СИГНАЛА":"ПОДКЛЮЧЕНИЕ…",x+w/2-132,y+h/2-22,315,26,amber);
 BoxUI(x,y,w,42,"06141bcc");Txt(CamLabel(cam)+"   /   "+cams[cam],x+13,y,w-245,21,paper);
 Txt(Stamp,x+w-230,y,224,20,mint);
 if(signal&&effect==40&&cam==6){BoxUI(x+10,y+h-52,380,43,"90291e");Txt("ЗАПИСЬ   /   + "+Mathf.CeilToInt(N.echoAt-d.elapsed)+" с",x+22,y+h-52,344,21);}
 else if(signal&&(alarmUntil>Time.time||anomalyUntil>Time.time)){
 BoxUI(x+10,y+h-52,213,43,"90291e");Txt(anomalyUntil>Time.time?"!   АНОМАЛИЯ":"●   ДВИЖЕНИЕ",x+22,y+h-52,206,21);}
 }
 void LiveUI(){
 for(int i=0;i<CamCount;i++){int n=i;Btn((i+1).ToString("00")+"   "+cams[i],301,99+54*i,254,48,()=>Tune(n),cam==i,20);}
 if(SignalLive)BoxUI(539,118+54*SignalChannel,9,9,"ff733e");
 Picture(573,99,839,472);
 Btn("Зум   ×"+(zoomLevel+1),573,589,187,59,()=>zoomLevel=(zoomLevel+1)%3);
 Btn("Ночь",771,589,158,59,()=>nightVision=!nightVision,nightVision);
 Btn("Снимок",940,589,211,59,Snap);
 Btn("Галерея   "+OS.shots.Count,1163,589,249,59,()=>{ChooseShot(0);Navigate(13);});
 Txt(N.waiting?"CAM 02    /    Источник сигнала за пределами кадра":SignalLive&&!N.sighted?"Движение    /    "+CamLabel(SignalChannel)+"     "+cams[SignalChannel]:"←   →   Канал      Пробел   Сохранить кадр",578,674,824,23,N.waiting?amber:dim);
 }
 void Gallery(){
 if(shotTex)BoxUI(356,102,1008,567,"ffffff",shotTex);else Txt("Снимок недоступен",540,315,738,32,dim);
 Btn("‹",357,680,68,57,()=>PageBy(-1));Btn("›",438,680,68,57,()=>PageBy(1));
 Txt(OS.shots.Count==0?"Нет кадров":(selectedShot+1)+" / "+OS.shots.Count+"     "+OS.shots[selectedShot],529,684,620,20);
 Btn("К камерам",1152,680,211,57,()=>Navigate(5));
 }
}