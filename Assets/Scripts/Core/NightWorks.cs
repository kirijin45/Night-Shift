using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {
 readonly List<(Material mat,int power,float intensity)> displays=new();
 Material windowSign;
 Texture2D openArt,closedArt,titleArt;
 Transform hourNeedle,minuteNeedle;
 readonly Vector3 phonePoint=new(-2.688f,1.116f,3.54f);
 GameObject registerPhone;
 Texture2D PrintArt(string name)=>Resources.Load<Texture2D>("Wayfinding/"+name);
 Material Placard(string name,Vector3 position,float w,float h,int zone,float intensity=1,float turn=0){
 var quad=GameObject.CreatePrimitive(PrimitiveType.Quad);quad.name=name;
 quad.GetComponent<Collider>().enabled=false;
 var t=quad.transform;t.position=position;t.localEulerAngles=new(0,turn,0);t.localScale=new(w,h,1);
 var m=new Material(Resources.Load<Shader>("Marquee"));m.mainTexture=PrintArt(name);
 var r=quad.GetComponent<MeshRenderer>();r.sharedMaterial=m;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 m.SetFloat("_Power",intensity);displays.Add((m,zone,intensity));return m;
 }

 void RoomDetails(){
 titleArt=PrintArt("TitleInk");
 Placard("Mile",new(0,4.35f,-2.278f),8.56f,1.218f,4,1.28f).SetFloat("_Chase",1);
 openArt=PrintArt("Open0");closedArt=PrintArt("Open1");
 windowSign=Placard("Open0",new(5.33f,2.52f,-.161f),1.96f,.71f,4,1.32f);
 for(int j=0;j<3;j++)Placard("Bay"+j,new(-6+j*6,2.98f,5.193f),2.48f,.415f,0,.93f);
 for(int s=-1;s<2;s+=2){
 Placard(s<0?"Bay3":"Bay4",new(s*6,2.99f,15.804f),2.46f,.502f,3);
 Placard(s<0?"Side0":"Side1",new(6.96f*s,4.36f,-2.31f),4.21f,.76f,4,.86f);
 }
 Placard("Bay5",new(-6,3.376f,22.882f),3.24f,.59f,3);
 DressModel("TeaShelf",new(8.42f,1.394f,22.59f));
 DressModel("NoticeRail",new(6.75f,2.29f,22.69f));
 DressModel("BreakLamp",new(9.26f,0,20.72f));
 Lamp(new(8.99f,1.21f,20.73f),"ffb66d",2.05f,3.83f,3);
 Lamp(new(8.32f,2.42f,22.04f),"ffdc98",1.17f,2.8f,3);
 Block("Рама",new(9.831f,1.998f,18.99f),new(.084f,1.53f,1.145f),"654832");
 Placard("North",new(9.78f,1.998f,18.99f),1.081f,1.45f,3,.44f,90);
 DressModel("ClockSteel",new(5.48f,2.876f,22.807f));
 hourNeedle=Group("Часы",new(5.48f,2.876f,22.703f));
 minuteNeedle=Group("Минуты",new(5.48f,2.876f,22.697f));
 Block("Часовая стрелка",new(0,.073f,0),new(.023f,.174f,.004f),"17202b",false,hourNeedle);
 Block("Минутная стрелка",new(0,.104f,0),new(.013f,.234f,.004f),"8f2117",false,minuteNeedle);
 DressModel("FuseTools",new(-3.12f,.914f,18.98f));
 DressModel("SwitchBank",new(-.26f,1.14f,20.8f),-90);
 Placard("Danger",new(-.49f,2.55f,20.8f),1.28f,.36f,3,.55f,90);
 Lamp(new(-1.3f,2.45f,20.23f),"8ddadb",3.9f,4.2f,3);
 Lamp(new(-3.37f,2.39f,21.92f),"ff9741",2.14f,3,3);
 DressModel("HandTruck",new(-9.45f,0,19.74f),105);
 Block("Тележка",new(-9.39f,.64f,19.74f),new(.47f,1.28f,.58f),"273646",true).GetComponent<Renderer>().enabled=false;
 Block("Торшер",new(9.26f,.82f,20.72f),new(.33f,1.64f,.33f),"273646",true).GetComponent<Renderer>().enabled=false;
 Lamp(new(-2.66f,1.73f,3.39f),"ffc490",.51f,1.52f,2);
 GroundShade(new(-9.45f,0,19.74f),.85f,.91f);
 GroundShade(new(-2,0,21),2.6f,1.92f);
 Lamp(new(-12.98f,2.56f,21.21f),"a6d9fc",2.51f,3.77f,3);
 for(int i=0;i<5;i++){
 Block("Разметка",new(-12.4f,.006f,16.75f+i*.91f),new(.059f,.008f,.65f),"d3a542");
 }
 Placard("Bay5",new(-14.86f,2.63f,19.65f),2.58f,.49f,3,.54f,-90);
 DressModel("NoticeRail",new(-12.44f,1.326f,16.28f),0);
 Block("Полка телефона",phonePoint-Vector3.up*.113f,new(.61f,.09f,.76f),"37494a",true);
 Block("Опора",phonePoint-Vector3.up*.64f,new(.385f,.957f,.532f),"243335",true);
 registerPhone=Prop("Телефон",phonePoint.x,phonePoint.y+.06f,phonePoint.z,.51f,.269f,.407f,"333333",Phone);
 registerPhone.GetComponent<Renderer>().enabled=false;
 BuildLandline();
 }
 void SignsTick(){
 if(!windowSign)return;
 bool shut=d.locked||N.slam||!Live(7);
 windowSign.mainTexture=shut?closedArt:openArt;
 float beat=Time.unscaledTime%17;
 foreach(var v in displays){
 bool on=Live(v.power);
 float pulse=v.mat==windowSign&&!softScare&&(beat<.081f||beat>.16f&&beat<.222f)?.17f:1;
 v.mat.SetFloat("_Power",on?v.intensity*pulse:.036f);
 }
 float mins=1320+d.elapsed/3;
 hourNeedle.localEulerAngles=new(0,0,-mins*.5f);
 minuteNeedle.localEulerAngles=new(0,0,-mins*6);
 }
 bool AimingPhone()=>registerPhone&&Physics.Raycast(eye.transform.position,eye.transform.forward,out var h,3.2f,FreightMask)&&h.collider.gameObject==registerPhone;
}
