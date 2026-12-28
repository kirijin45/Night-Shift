using UnityEngine;

public partial class GameManager {
 ParticleSystem drops,flakes,drift;
 Texture2D cloudBank;
 Material rainFilm,snowFilm;
 Quaternion[] firPose;

 // Seamless low and high frequency noise shared by the sky and roadside fog.
 static Texture2D MakeCloudBank(){
  const int width=128;
  var image=new Texture2D(width,width,TextureFormat.RGBA32,true,true){
   name="Облачность",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear
  };
  float Field(float u,float v,int scale){
   float x=scale*u+17.6f,y=scale*v+10.3f;
   float h=Mathf.SmoothStep(0,1,u),k=Mathf.SmoothStep(0,1,v);
   float a=Mathf.Lerp(Mathf.PerlinNoise(x,y),Mathf.PerlinNoise(x-scale,y),h);
   float b=Mathf.Lerp(Mathf.PerlinNoise(x,y-scale),Mathf.PerlinNoise(x-scale,y-scale),h);
   return Mathf.Clamp01((Mathf.Lerp(a,b,k)-.5f)*1.8f+.5f);
  }
  var pixels=new Color32[width*width];
  for(int j=0;j<width;j++)for(int i=0;i<width;i++){
   float u=(float)i/width,v=(float)j/width;
   pixels[j*width+i]=new Color(Field(u,v,6),Field(u,v,15),Field(u,v,38),1);
  }
  image.SetPixels32(pixels);image.Apply(true,true);return image;
 }
 Material OutsideParticles(ParticleSystem ps,float type,float small,float large){
  ps.gameObject.layer=24;
  var mat=new Material(particle);mat.SetFloat("_Kind",type);
  var renderer=ps.GetComponent<ParticleSystemRenderer>();
  renderer.sharedMaterial=mat;renderer.maxParticleSize=.065f;
  var main=ps.main;main.startSize=new ParticleSystem.MinMaxCurve(small,large);
  var flow=ps.velocityOverLifetime;flow.enabled=true;flow.space=ParticleSystemSimulationSpace.World;
  return mat;
 }
 void SetupSquall(){
  cloudBank=MakeCloudBank();
  firPose=new Quaternion[crowns.Count];
  for(int i=0;i<firPose.Length;i++)firPose[i]=crowns[i].rotation;
  // Separate emitters let earlier drops fall out naturally during snow transitions.
  rain=drops=Air("Дождь",new(0,9.3f,-16),new(46,37,.02f),new(.61f,.75f,.91f,.38f),.021f,13,.72f,4400,5200);
  rainFilm=OutsideParticles(drops,1,.012f,.026f);
  var streak=drops.GetComponent<ParticleSystemRenderer>();
  streak.renderMode=ParticleSystemRenderMode.Stretch;streak.velocityScale=.018f;streak.lengthScale=1.1f;
  flakes=Air("Снег",new(0,8.2f,-16),new(44,37,.15f),new(.7f,.8f,.94f,.67f),.05f,1.8f,5.8f,0,5100);
  snowFilm=OutsideParticles(flakes,2,.024f,.096f);
  var snow=flakes.main;snow.startSpeed=new ParticleSystem.MinMaxCurve(1.47f,2.38f);
  var flutter=flakes.noise;flutter.enabled=true;flutter.strength=.29f;flutter.frequency=.62f;
  flutter.quality=ParticleSystemNoiseQuality.Low;
  splashes=Air("Брызги",new(0,.01f,-11),new(31,21,.012f),new(.66f,.79f,.91f,.52f),.035f,1,.22f,0,410);
  OutsideParticles(splashes,3,.023f,.067f);
  splashes.transform.rotation=Quaternion.Euler(-90,0,0);
  var rebound=splashes.main;rebound.gravityModifier=1;rebound.startSpeed=new ParticleSystem.MinMaxCurve(.56f,1.33f);
  var spray=splashes.shape;spray.randomDirectionAmount=.31f;
  var shrink=splashes.sizeOverLifetime;shrink.enabled=true;shrink.size=new ParticleSystem.MinMaxCurve(1,AnimationCurve.Linear(0,1,1,.14f));
  mist=Air("Поземный туман",new(0,1,-18),new(68,31,1.5f),new(.23f,.33f,.46f,.09f),9,.011f,19,3,106);
  OutsideParticles(mist,4,5,12);
  mist.GetComponent<ParticleSystemRenderer>().maxParticleSize=.53f;
  var ease=mist.sizeOverLifetime;ease.enabled=true;
  ease.size=new ParticleSystem.MinMaxCurve(1,new AnimationCurve(new Keyframe(0,0),new Keyframe(.34f,1),new Keyframe(.7f,.98f),new Keyframe(1,0)));
  drift=Air("Сухие листья",new(0,.37f,-16),new(32,23,.68f),new(.45f,.27f,.126f,.8f),.09f,0,3.8f,0,86);
  OutsideParticles(drift,5,.05f,.117f);
  var roll=drift.rotationOverLifetime;roll.enabled=true;roll.z=7.6f;
  var flicker=drift.noise;flicker.enabled=true;flicker.frequency=.63f;flicker.strength=.34f;
 }
 static void PushAir(ParticleSystem ps,Vector3 centre,float rate,float dx,float dz){
  ps.transform.position=centre;
  var flow=ps.velocityOverLifetime;flow.x=dx;flow.z=dz;
  var emission=ps.emission;emission.rateOverTime=rate;
 }
 void SquallTick(float t,float gust,bool white,float lightning){
  for(int i=0;i<firPose.Length;i++){
   var tree=crowns[i];
   float wave=Mathf.Sin(t*1.86f-tree.position.x*.31f+tree.position.z*.14f);
   tree.rotation=Quaternion.Euler(wind*.82f*wave,0,-gust*(1.55f+wave))*firPose[i];
  }
  var p=eye.transform.position;
  float x=p.x,z=p.z;
  if(z>0&&z<23&&Mathf.Abs(x)<10)z=z>17?26:-8;
  float east=gust*3.48f,north=wind*Mathf.Sin(t*.61f)*1.29f;
  rain=white?flakes:drops;
  PushAir(drops,new(x-east*.6f,9.3f,z),storm*6120,east,north);
  PushAir(flakes,new(x-east,8.2f,z),snowfall*985,east*.4f,north*.71f);
  PushAir(splashes,new(x,.012f,z),storm*1660,east*.12f,north*.2f);
  PushAir(mist,new(x-5,1.11f,z),.7f+4.4f*fogLevel+storm*1.42f,.31f+gust*.84f,north*.28f);
  PushAir(drift,new(x-8,.38f,z),Mathf.Max(0,wind-.43f)*29*(1-storm)*(1-snowfall),east*1.54f,north);
  var illumination=new Vector4(Live(4)?1:0,Live(0)?1:0,lightning,0);
  rainFilm.SetVector("_Lamps",illumination);snowFilm.SetVector("_Lamps",illumination);
 }
}
