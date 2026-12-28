using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 readonly List<(Transform lamp,int zone)> tubes=new();
 Material frost,haze;
 Renderer fogSheet;
 void FogScreen(){
 haze=new Material(Resources.Load<Shader>("RoadFog"));haze.SetTexture("_Noise",cloudBank);
 var o=GameObject.CreatePrimitive(PrimitiveType.Quad);o.name="Туман";o.layer=28;
 o.transform.SetParent(eye.transform,false);o.transform.localPosition=Vector3.forward*.061f;
 o.GetComponent<Collider>().enabled=false;fogSheet=o.GetComponent<Renderer>();
 fogSheet.sharedMaterial=haze;fogSheet.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 fogSheet.enabled=false;
 }
 float snowCover,flashTime=-10;
 readonly List<Renderer> flurries=new();
 void SnowPlane(Vector3 center,Vector2 extent){
 var t=GameObject.CreatePrimitive(PrimitiveType.Quad);t.name="Позёмка";t.layer=24;
 t.GetComponent<Collider>().enabled=false;t.transform.position=center;
 t.transform.localEulerAngles=new(90,0,0);t.transform.localScale=new(extent.x,extent.y,1);
 var r=t.GetComponent<Renderer>();r.sharedMaterial=frost;
 r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;flurries.Add(r);
 }
 Material waterSky,damp,pane,coldGlass,particle;
 Camera puddleCam;RenderTexture puddleRT;ParticleSystem dust,mist,splashes;
 float mirrorNext,storm,wet,snowfall,wind,skyClock,fogLevel;
 readonly string[] weatherNames={"Ясно","Ливень","Гроза","Туман","Ветер","Снег"};
 ParticleSystem Air(string title,Vector3 position,Vector3 field,Color color,float size,float speed,float life,float rate,int max){
 var ps=Group(title,position).gameObject.AddComponent<ParticleSystem>();ps.Stop();
 var a=ps.main;a.startLifetime=life;a.startSpeed=speed;a.startSize=size;a.maxParticles=max;a.startColor=color;a.useUnscaledTime=true;
 a.simulationSpace=ParticleSystemSimulationSpace.World;
 var s=ps.shape;s.shapeType=ParticleSystemShapeType.Box;s.scale=field;
 var em=ps.emission;em.rateOverTime=rate;
 var r=ps.GetComponent<ParticleSystemRenderer>();r.sharedMaterial=particle;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
 ps.transform.eulerAngles=new(90,0,0);ps.Play();return ps;
 }
 Material NewGlass(float amount){
 var m=new Material(Resources.Load<Shader>("RainGlass"));m.SetTexture("_Drops",Resources.Load<Texture2D>("Surfaces/Pane"));m.SetFloat("_Amount",amount);m.SetFloat("_Chilled",amount>0?1:0);return m;
 }
 void Weather(){
 particle=new Material(Resources.Load<Shader>("MistDrop"));
 SetupSquall();
 dust=Air("Пыль",new(0,3.55f,8),new(18,14,.32f),new(1,.95f,.77f,.24f),.021f,.1f,26,22,510);
 var noise=dust.noise;noise.enabled=true;noise.strength=.13f;noise.frequency=.62f;
 waterSky=new Material(Resources.Load<Shader>("Skydome"));waterSky.SetTexture("_Noise",cloudBank);RenderSettings.skybox=waterSky;
 BuildWetSurfaces();
 frost=new Material(Resources.Load<Shader>("Snow"));frost.SetTexture("_Noise",Resources.Load<Texture2D>("Surfaces/Road"));
 SnowPlane(new(0,.006f,-10),new(48,20));SnowPlane(new(0,.006f,-25),new(200,10));
 SnowPlane(new(0,-.041f,0),new(200,200));
 wet=.77f;storm=.78f;
 }
 void ClimateTick(){
 float t=Time.unscaledTime;
 float delta=Mathf.Min(.1f,Time.unscaledDeltaTime);
 if(screen==""&&(!testing||runningRoute)&&d.elapsed>d.weatherAt){
 d.weatherAt=d.elapsed+Random.Range(236,389);
 d.weather=d.weather switch{2=>1,1=>Random.value>.46f?2:3,5=>4,3=>0,_=>Random.Range(0,6)};
 }
 bool title=screen=="Ночная смена";int mode=title?1:d.weather;
 bool stormy=mode==1||mode==2,white=mode==5;
 storm=Mathf.MoveTowards(storm,stormy?1:0,delta*.21f);
 wet=Mathf.MoveTowards(wet,stormy?1:0,delta*(stormy?.108f:.024f));
 wind=Mathf.MoveTowards(wind,mode==4?1:mode==2?.82f:.21f,delta*.39f);
 snowfall=Mathf.MoveTowards(snowfall,white?1:0,delta*.27f);
 fogLevel=Mathf.MoveTowards(fogLevel,mode==3?1:0,delta*.185f);
 snowCover=Mathf.MoveTowards(snowCover,white?1:0,delta*(white?.017f:stormy?.04f:.009f));
 frost.SetFloat("_Cover",snowCover);
 foreach(var r in flurries)r.enabled=snowCover>.013f;
 float gust=wind*(.82f+.39f*Mathf.Sin(t*.92f)+.23f*Mathf.Sin(t*2.35f+.5f));
 skyClock+=delta*(.0012f+gust*.007f);
 float morning=title?0:Mathf.SmoothStep(0,1,(d.elapsed-1248)/192);
 float stormBeat=t-flashTime;
 float lightning=mode==2?(Mathf.Exp(-stormBeat*16)+.69f*Mathf.Exp(-Mathf.Abs(stormBeat-.246f)*27))*(softScare?.26f:1):0;
 waterSky.SetVector("_SkyState",new(skyClock,Mathf.Clamp01(storm+snowfall+.55f*fogLevel),morning,lightning));
 pane.SetFloat("_Amount",wet);
 bool indoor=P.y<0&&d.inside||P.z>=0&&P.z<23&&(Mathf.Abs(P.x)<10||P.z>=16&&P.x<=-10&&P.x>-15);
 float veil=Mathf.Clamp01(fogLevel+.27f*snowfall+.069f*storm);
 fogSheet.enabled=veil>.014f&&!d.inside;
 haze.SetVector("_FogState",new Vector4(veil,morning,indoor?13.5f:2.24f,skyClock));
 RenderSettings.fogMode=FogMode.ExponentialSquared;
 RenderSettings.fogDensity=.014f+.012f*storm+(indoor?.009f:.04f)*fogLevel+.019f*snowfall;
 RenderSettings.fogColor=Color.Lerp(Hue("203344"),Hue("ab8372"),morning);
 bool surge=HasThreat&&!softScare&&Time.time<flashUntil;
 BlueHourTick(t,indoor,morning,lightning,delta,surge);
 float blink=(!softScare&&Mathf.Sin(t*81)>.25f&&t%13<.38f)?.08f:1;
 foreach(var entry in tubes)entry.lamp.gameObject.SetActive(Live(entry.zone)&&!(surge&&entry.zone==0)&&(entry.lamp!=flickeringTube||blink>.3f));
 for(int i=1;i<lights.Count;i++){
 var l=lights[i];l.enabled=Live(int.Parse(l.name))&&!(surge&&l.name=="0")&&!(l==weakBallast&&blink<.2f);
 }
 if(rotor&&Live(2))rotor.Rotate(0,0,delta*721);
 SquallTick(t,gust,white,lightning);
 SignsTick();ReflectionPass();
 }

}
