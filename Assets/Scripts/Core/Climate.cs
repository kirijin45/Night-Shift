using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 readonly List<(Transform lamp,int zone)> tubes=new();
 Material frost,haze;
 Renderer fogSheet;
 void FogScreen(){
 haze=new Material(Resources.Load<Shader>("RoadFog"));haze.SetTexture("_Noise",Resources.Load<Texture2D>("Surfaces/Stone"));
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
 var m=new Material(Resources.Load<Shader>("RainGlass"));m.SetTexture("_Drops",Resources.Load<Texture2D>("Surfaces/Pane"));m.SetFloat("_Amount",amount);return m;
 }
 void Weather(){
 particle=new Material(Resources.Load<Shader>("MistDrop"));
 rain=Air("Осадки",new(0,9.3f,-16),new(60,30,.1f),new(.71f,.81f,.94f,.46f),.034f,12,.84f,3800,9700);
 dust=Air("Пыль",new(0,3.55f,8),new(18,14,.32f),new(1,.95f,.77f,.24f),.021f,.1f,26,22,510);
 mist=Air("Низовой туман",new(0,2.1f,-18),new(74,38,2),new(.22f,.33f,.46f,.13f),12,.064f,21,6,168);
 splashes=Air("Брызги",new(0,.034f,-11),new(42,19,.025f),new(.55f,.68f,.78f,.36f),.076f,.018f,.16f,1700,290);
 var noise=dust.noise;noise.enabled=true;noise.strength=.13f;noise.frequency=.62f;
 var mn=mist.noise;mn.enabled=true;mn.strength=.3f;mn.frequency=.19f;
 waterSky=new Material(Resources.Load<Shader>("Skydome"));waterSky.SetTexture("_Noise",Resources.Load<Texture2D>("Surfaces/Stone"));RenderSettings.skybox=waterSky;
 damp=new Material(Resources.Load<Shader>("Puddle"));damp.SetTexture("_Noise",Resources.Load<Texture2D>("Surfaces/Road"));
 var q=GameObject.CreatePrimitive(PrimitiveType.Quad);q.name="Мокрая стоянка";q.layer=24;q.GetComponent<Collider>().enabled=false;
 q.transform.position=new(0,.004f,-11.23f);q.transform.localEulerAngles=new(90,0,0);q.transform.localScale=new(48,22,1);q.GetComponent<Renderer>().sharedMaterial=damp;
 puddleRT=new RenderTexture(640,360,16,RenderTextureFormat.DefaultHDR);puddleRT.Create();
 damp.SetTexture("_Map",puddleRT);puddleCam=Group("Отражение фасада",Vector3.zero).gameObject.AddComponent<Camera>();
 puddleCam.enabled=false;puddleCam.depth=-6;puddleCam.targetTexture=puddleRT;puddleCam.clearFlags=CameraClearFlags.Skybox;
 puddleCam.cullingMask&=~((1<<24)|(1<<27)|(1<<28)|(1<<29)|(1<<26));
 puddleCam.nearClipPlane=.1f;puddleCam.farClipPlane=65;puddleCam.allowHDR=true;
 frost=new Material(Resources.Load<Shader>("Snow"));frost.SetTexture("_Noise",Resources.Load<Texture2D>("Surfaces/Road"));
 SnowPlane(new(0,.006f,-10),new(48,20));SnowPlane(new(0,.006f,-25),new(200,10));
 SnowPlane(new(0,-.041f,0),new(200,200));
 wet=.77f;storm=.78f;
 }
 void ReflectionPass(){
 puddleCam.enabled=false;
 bool show=eye.transform.position.z<-.4f&&eye.transform.position.y>0&&wet>.07f;
 damp.SetFloat("_Rain",show?wet:0);
 if(!show||Time.unscaledTime<mirrorNext)return;
 mirrorNext=Time.unscaledTime+(screen=="Ночная смена"?.2f:.083f);
 var pos=eye.transform.position;pos.y*=-1;
 var look=eye.transform.forward;look.y*=-1;
 puddleCam.transform.SetPositionAndRotation(pos,Quaternion.LookRotation(look,Vector3.up));
 puddleCam.fieldOfView=eye.fieldOfView;puddleCam.aspect=eye.aspect;
 puddleCam.enabled=true;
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
 skyClock+=delta*(.001f+wind*.009f);
 float morning=title?0:Mathf.SmoothStep(0,1,(d.elapsed-1248)/192);
 float stormBeat=t-flashTime;float lightning=mode==2&&(stormBeat<.096f||stormBeat>.21f&&stormBeat<.34f)?1:0;
 waterSky.SetVector("_SkyState",new(skyClock,storm+snowfall,morning,lightning));
 pane.SetFloat("_Amount",wet);
 bool indoor=P.y<0&&d.inside||P.z>=0&&P.z<23&&(Mathf.Abs(P.x)<10||P.z>=16&&P.x<=-10&&P.x>-15);
 float veil=Mathf.Clamp01(fogLevel+.27f*snowfall+.069f*storm);
 fogSheet.enabled=veil>.014f&&!d.inside;
 haze.SetVector("_FogState",new Vector4(veil,morning,indoor?12.5f:2.24f,0));
 RenderSettings.fogMode=FogMode.ExponentialSquared;
 RenderSettings.fogDensity=.014f+.013f*storm+.058f*fogLevel+.025f*snowfall;
 RenderSettings.fogColor=Color.Lerp(Hue("203344"),Hue("ab8372"),morning);
 moon.intensity=.23f+1.6f*lightning+.88f*morning;
 moon.color=Color.Lerp(Hue("97bcf7"),Hue("ffc799"),morning);
 float target=indoor&&Live(0)?.184f-.039f*Pressure:.095f+morning*.24f;
 adaptation=Mathf.MoveTowards(adaptation,target,delta*.15f);
 RenderSettings.ambientLight=Hue("9cb5d3")*(adaptation+lightning*.28f);
 bool surge=HasThreat&&!softScare&&Time.time<flashUntil;
 float blink=(Mathf.Sin(t*81)>.25f&&t%13<.38f)?.08f:1;
 foreach(var entry in tubes)entry.lamp.gameObject.SetActive(Live(entry.zone)&&!(surge&&entry.zone==0)&&(entry.lamp!=tubes[6].lamp||blink>.3f));
 for(int i=1;i<lights.Count;i++){
 var l=lights[i];l.enabled=Live(int.Parse(l.name))&&!(surge&&l.name=="0")&&!(i==7&&blink<.2f);
 }
 if(rotor&&Live(2))rotor.Rotate(0,0,delta*721);
 int index=0;
 foreach(var x in crowns){
 var a=x.localEulerAngles;
 x.localRotation=Quaternion.Euler(Mathf.Sin(t*1.35f+index)*wind*2.85f,a.y,Mathf.Sin(t*.98f+index*3)*wind*1.73f);index++;
 }
 var rainfallCenter=eye.transform.position;
 // Let precipitation follow the player out past the road while keeping the roof dry.
 float fieldZ=rainfallCenter.z<-17?rainfallCenter.z-1:-16;
 bool rear=rainfallCenter.z>23;
 rain.transform.position=new(Mathf.Clamp(rainfallCenter.x,-80,80),9.3f,rear?38:fieldZ);
 var em=rain.emission;em.rateOverTime=storm*5700+snowfall*1760;
 var aRain=rain.main;var render=rain.GetComponent<ParticleSystemRenderer>();
 aRain.startLifetime=white?5.1f:.79f;aRain.startSpeed=white?1.98f:12.9f;
 aRain.startSize=white?.126f:.026f;
 render.renderMode=white?ParticleSystemRenderMode.Billboard:ParticleSystemRenderMode.Stretch;render.velocityScale=.025f;render.lengthScale=1.6f;
 var force=rain.velocityOverLifetime;force.enabled=true;force.space=ParticleSystemSimulationSpace.World;force.x=wind*(white?1.15f:3.34f);
 var fog=mist.emission;fog.rateOverTime=1.6f+7*fogLevel+storm*2;
 var hit=splashes.emission;hit.rateOverTime=1850*storm;
 SignsTick();ReflectionPass();
 }

}
