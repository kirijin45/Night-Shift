using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Rendering;

public partial class GameManager {
 readonly List<GameObject> shelfStrips=new();
 readonly List<(Material material,Color tint,int zone)> litSurfaces=new();
 Transform mastBeacon;
 Light weakBallast;
 Transform flickeringTube;
 int previousMask=-1;
 Material CircuitFace(string hex,int zone,float gain){
  Color c=Hue(hex);
  var mat=new Material(Resources.Load<Material>("M7Neon"));
  mat.color=c;mat.EnableKeyword("_EMISSION");
  litSurfaces.Add((mat,c*gain,zone));
  return mat;
 }
 void Downlight(Light source,Vector3 aim,float cone,float inner,bool casts){
  source.type=LightType.Spot;
  source.transform.LookAt(aim,Vector3.forward);
  source.spotAngle=cone;source.innerSpotAngle=inner;
  if(!casts)return;
  source.shadows=LightShadows.Soft;source.shadowStrength=.78f;
  source.shadowNearPlane=.14f;source.shadowBias=.064f;source.shadowNormalBias=.29f;
 }
 void DressHighway(){
  for(int s=-1;s<=1;s+=2){
   DressModel("LampHead",new(s*14,6,-8));
   DressModel("LampFoot",new(s*14,0,-8));
   for(int i=0;i<5;i++){
    DressModel("Drain",new(s*(1.17f+1.86f*i),0,-2.61f));
    DressModel("BumpStop",new(s*(1.5f+3*i),0,-7.95f));
   }
   for(int i=0;i<6;i++)DressModel("CrashBarrier",new(16+s*(6+i*6),-.04f,-30.75f),0);
   for(int i=0;i<7;i++){
    float x=16+s*(5+i*6);
    DressModel("Reflector",new(x,-.027f,-30.21f),0);
    DressModel("Shoulder",new(x,-.045f,-31.85f),i%2*180+7);
   }
   for(int i=0;i<4;i++)DressModel("Shoulder",new(s*(25.23f+.58f*Mathf.Sin(i)),0,-16+i*6),90+i*4);
   for(int i=0;i<3;i++)DressModel("Shoulder",new(s*12.61f,-.04f,3.8f+i*5.96f),91+i*3);
  }
  DressModel("LayBy",new(15,0,-18),0);
  DressModel("LayByBin",new(12.32f,0,-17.35f),0);
  GroundShade(new(15,0,-18),7.3f,3.04f);
  DressModel("RelayMast",new(34,-.03f,-53),19);
  mastBeacon=DressModel("RelayBeacon",new(34,-.03f,-53),19);
  for(int j=0;j<4;j++)DressModel("Reflector",new(-19+10*j,0,-19.69f),180);
  for(int i=0;i<6;i++){
   float x=i*3.67f-9.17f;
   DressModel("CanopyLamp",new(x,3.42f,-1.85f));
  }
  DressModel("DoorSill",new(0,.001f,1.05f));
  GroundShade(new(0,0,1.05f),3.7f,1.97f);
  for(int j=0;j<10;j++){
   var p=shelves[j];
   DressModel("ShelfHood",p);
   var beam=DressModel("ShelfBeam",p);
   beam.GetComponent<Renderer>().sharedMaterial=Paint(j%5==4?"+ffd09c":"+f8edd2");
   shelfStrips.Add(beam.gameObject);
   var task=Lamp(p+new Vector3(0,1.65f,-1.29f),j%5==4?"ffbc79":"ffe3b6",.79f,2.72f,0);
   Downlight(task,p+new Vector3(0,.89f,-.17f),139,105,false);
  }
  // Narrow glazing on the sides of the shelter, set behind its frame.
  for(int s=-1;s<=1;s+=2)Block("Витрина",new(15+s*2.013f,1.435f,-18),new(.022f,2.31f,1.74f),"80b7cc32");
 }
 void Photometry(){
  RenderSettings.ambientMode=AmbientMode.Trilight;
  moon.shadowStrength=.82f;moon.shadowBias=.05f;moon.shadowNormalBias=.26f;
  // Match failing tube with its actual emitter, even if the build order changes.
  foreach(var entry in tubes)if(entry.zone==0&&Vector3.Distance(entry.lamp.position,new Vector3(0,3.72f,4))<.2f)flickeringTube=entry.lamp;
  foreach(var l in lights){
   var p=l.transform.position;
   if(l.type!=LightType.Point)continue;
   if(l.name=="0"&&Mathf.Abs(p.y-2.96f)<.01f){
    l.intensity=2.84f;l.range=5.9f;
    l.color=Hue(p.x<0?"bce8ef":p.x>0?"fbebd9":"d1ede9");
    if(flickeringTube&&(p-flickeringTube.position).sqrMagnitude<1)weakBallast=l;
   }
   if(l.name=="4"&&p.y>5){
    l.intensity=68;l.range=14;
    Downlight(l,new(p.x*.78f,0,p.z-1),113,64,false);
   }
   if(l.name=="4"&&Mathf.Abs(p.z+1)<.01f){
    l.intensity=14;l.range=7;l.color=Hue("ffc58f");
    Downlight(l,new(p.x,0,-2.4f),116,68,false);
   }
  }
  var awning=Lamp(new(.09f,3.24f,-1.87f),"ffdb9e",12,7,4);
  Downlight(awning,new(0,0,-3.3f),119,79,true);
  var loaves=Lamp(new(6.56f,2.51f,2.81f),"ffae57",4.34f,3.54f,0);
  Downlight(loaves,new(6.55f,.81f,3.58f),90,48,false);
  var red=Lamp(new(-8.47f,1.37f,2.15f),"ef4131",.74f,2.83f,0);
  Downlight(red,new(-6.96f,.54f,2.4f),122,64,false);
  Lamp(new(3.92f,1.46f,1.75f),"ff9857",.73f,2.56f,2);
  Lamp(new(6.77f,1.64f,1.75f),"67ddef",.45f,2.01f,2);
  Lamp(new(14.98f,2.38f,-17.65f),"ffb66d",2.5f,5.1f,4);
  // Spill from the cold cases washes the opposite aisle.
  for(int i=0;i<3;i++){
   var fill=Lamp(new(-3+i*3,1.58f,14.54f),"8fd8ff",2.9f,4.78f,1);
   Downlight(fill,new(-3+i*3,.37f,12.77f),112,69,false);
  }
 }
 void BlueHourTick(float t,bool inside,float morning,float bolt,float delta,bool surge){
  float cover=Mathf.Clamp01(.68f*storm+.42f*snowfall+.62f*fogLevel);
  moon.intensity=(.28f+.94f*morning)*(1-.59f*cover)+bolt*1.72f;
  moon.color=Color.Lerp(Hue("93baff"),Hue("ffc089"),morning);
  float night=inside&&Live(0)&&!surge?.153f-.036f*Pressure:.076f;
  adaptation=Mathf.MoveTowards(adaptation,night+.22f*morning,delta*.155f);
  float bounce=adaptation+.31f*bolt+.033f*snowCover;
  RenderSettings.ambientSkyColor=Color.Lerp(Hue("a2c6fc"),Hue("ffdbc6"),morning)*(bounce*1.34f);
  RenderSettings.ambientEquatorColor=Color.Lerp(Hue("7492af"),Hue("f4bd96"),morning)*bounce;
  RenderSettings.ambientGroundColor=Hue("907e75")*bounce*.72f;
  mastBeacon.gameObject.SetActive(t%2.85f<.79f);
  int mask=(Live(0)&&!surge?1:0)|(Live(1)?2:0)|(Live(4)?16:0);
  if(mask!=previousMask){
   previousMask=mask;
   foreach(var strip in shelfStrips)strip.SetActive((mask&1)!=0);
   foreach(var glow in litSurfaces){
    bool on=(mask&(1<<glow.zone))!=0;
    glow.material.SetColor("_EmissionColor",on?glow.tint:Color.black);
    glow.material.color=on?glow.tint*.58f:Hue("363e42");
   }
  }
  pane.SetFloat("_Storm",storm);
  Shader.SetGlobalVector("_M7Lighting",new Vector4((mask&1)!=0?1:0,(mask&2)!=0?1:0,(mask&16)!=0?1:0,morning));
 }
}
