using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 readonly Dictionary<string,AudioSource> beds=new();
 readonly Dictionary<string,AudioLowPassFilter> walls=new();
 float checkWallAt,duck=1,pulseAt,weatherAt,passAt,dropAt;
 bool openBefore;int lastStation=-1;
 AudioSource tuner;AudioClip rewind;int flipped=-1;
 AudioReverbZone cellarVerb,hallVerb;
 bool BehindWall(Vector3 p){
 Vector3 from=eye.transform.position;var dir=p-from;
 return dir.sqrMagnitude>1.8f&&Physics.Raycast(from,dir.normalized,dir.magnitude-.63f,FreightMask,QueryTriggerInteraction.Ignore);
 }
 AudioSource Bed(string key,Vector3? p=null){
 var src=Group("Микс • "+key,p??Vector3.zero).gameObject.AddComponent<AudioSource>();src.clip=score.Get(key);
 src.loop=true;src.playOnAwake=false;src.volume=0;src.priority=p.HasValue?115:44;
 src.spatialBlend=p.HasValue?1:0;src.dopplerLevel=0;src.minDistance=2;src.maxDistance=24;src.rolloffMode=AudioRolloffMode.Linear;
 if(p.HasValue)walls[key]=src.gameObject.AddComponent<AudioLowPassFilter>();
 beds[key]=src;return src;
 }
 AudioReverbZone Room(Vector3 at,float radius,AudioReverbPreset kind){
 var z=Group("Акустика",at).gameObject.AddComponent<AudioReverbZone>();
 z.reverbPreset=kind;z.minDistance=radius*.64f;z.maxDistance=radius;return z;
 }
 void SoundSetup(){
 VoiceSetup();score=new LibraryPCM("Soundtrack",64);
 foreach(string id in new[]{"mist","glass","pulse","hunt","sun","draft","rain","pipe"})Bed(id);
 Bed("cool",new(0,1.56f,14));Bed("buzz",new(-3,3.54f,5));Bed("ventfan",new(2,3.42f,8));Bed("static",new(-1.88f,2.91f,15.51f));
 tuner=Bed("station0",new(4.9f,1.18f,21));tuner.maxDistance=32;tuner.minDistance=5;
 hallVerb=Room(new(0,2,9),10,AudioReverbPreset.Room);
 cellarVerb=Room(new(0,-8.4f,10),11,AudioReverbPreset.StoneCorridor);
 var start=AudioSettings.dspTime+.26;
 foreach(var s in beds.Values)s.PlayScheduled(start);
 }
 void FadeBed(string key,float target,float speed=2){
 var src=beds[key];src.volume=Mathf.Lerp(src.volume,Mathf.Clamp01(target),1-Mathf.Exp(-speed*Time.unscaledDeltaTime));
 }
 void SoundReset(){
 Silence();weatherAt=14;passAt=26;dropAt=4;pulseAt=1;lastStation=-1;openBefore=false;
 foreach(var src in shots)if(src)src.Stop();
 }
 void RadioMix(bool play,float master){
 int id=Mathf.Clamp(OS.track,0,2);bool back=d.rule==10;
 if(play&&(lastStation!=id||tuner.clip.name.StartsWith("reverse")!=back)){
 var clip=score.Get("station"+id);
 if(back){
 if(flipped!=id){
 if(rewind)Destroy(rewind);
 float[] samples=new float[clip.samples];clip.GetData(samples,0);System.Array.Reverse(samples);
 rewind=AudioClip.Create("reverse"+id,samples.Length,1,clip.frequency,false);rewind.SetData(samples,0);flipped=id;
 }
 clip=rewind;
 }
 tuner.Stop();tuner.clip=clip;tuner.Play();lastStation=id;
 if(!back&&OS.volume>.01f)Voice("dj"+id,2,tuner.transform.position,true);
 }
 if(!play)lastStation=-1;
 FadeBed("station0",play?master*.77f*OS.volume:0,7);
 }
 void MixTick(){
 if(!talk)return;VoiceTick();
 bool title=screen=="Ночная смена",ending=screen=="Финал",paused=screen=="Пауза"||screen=="Настройки";
 bool game=!title&&!ending;
 duck=Mathf.MoveTowards(duck,Speaking?.23f:1,Time.unscaledDeltaTime*(Speaking?5:1.04f));
 float music=vol[0]*duck*(paused?.32f:1);
 float stress=game&&!d.calm?Mathf.InverseLerp(15,86,d.fear):0;
 bool pursuit=game&&HasThreat;
 float danger=pursuit?1:game&&(d.blackout||d.inside||d.rule>=0)?.62f:stress;
 float day=ending?(d.ending==1||d.ending==2?0:1):game?Mathf.SmoothStep(0,.66f,(d.elapsed-1320)/120):0;
 float baseGain=music*(game&&d.radio?.18f:1);
 FadeBed("mist",baseGain*(title?.41f:.26f)*(1-day)*(1-danger*.67f),.84f);
 FadeBed("glass",baseGain*(ending&&day==0?.42f:danger*.32f),1.5f);
 FadeBed("pulse",baseGain*(pursuit?.34f:stress*.27f),2);
 FadeBed("hunt",pursuit?music*.52f:0,pursuit?2.8f:1.04f);
 FadeBed("sun",day*music*.54f,.95f);
 RadioMix(game&&d.radio&&!d.blackout,music);
 float air=vol[1]*(paused?.13f:1)*(Speaking?.52f:1);
 bool outside=title||ending||P.z<0;
 float breeze=.66f+.76f*wind+.11f*wind*Mathf.Sin(Time.unscaledTime*.92f);
 FadeBed("draft",air*(outside?.27f:d.inside?.008f:.046f)*breeze);
 FadeBed("rain",game?air*(outside?.43f:d.inside?.013f:.119f)*Mathf.Clamp01(storm+.13f*snowfall):0);
 FadeBed("pipe",game&&d.inside?air*.29f:0);
 FadeBed("cool",game&&Live(1)?air*.129f:0);
 FadeBed("buzz",game&&Live(0)?air*.041f:0);
 FadeBed("ventfan",game&&Live(0)?air*.103f:0);
 FadeBed("static",game&&effect==16?air*.33f:0);
 if(Time.unscaledTime>=checkWallAt){
 checkWallAt=Time.unscaledTime+.21f;
 foreach(var e in walls)e.Value.cutoffFrequency=BehindWall(beds[e.Key].transform.position)?1130:e.Key=="station0"?5360:15200;
 }
 }
 readonly List<AudioSource> shots=new();
 AudioSource PlayAt(AudioClip clip,Vector3 pos,float gain,int bus=3,float pitch=1,float delay=0,float blend=.95f,float distance=23){
 if(!clip||vol[bus]==0)return null;
 AudioSource s=null;
 foreach(var f in shots)if(!f.isPlaying&&f.timeSamples==0){s=f;break;}
 if(!s){
 if(shots.Count>=28)return null;
 s=Group("Местный звук",pos).gameObject.AddComponent<AudioSource>();s.playOnAwake=false;
 s.gameObject.AddComponent<AudioLowPassFilter>();s.dopplerLevel=0;s.rolloffMode=AudioRolloffMode.Linear;shots.Add(s);
 }
 s.transform.position=pos;bool muffled=blend>.1f&&BehindWall(pos);
 s.GetComponent<AudioLowPassFilter>().cutoffFrequency=muffled?1380:17900;
 s.clip=clip;s.pitch=pitch;s.spatialBlend=blend;s.minDistance=2.65f;s.maxDistance=distance;
 s.volume=vol[bus]*gain*(muffled?.57f:1);s.PlayDelayed(delay);return s;
 }
 void Fx(string key,Vector3 at,float amount=.48f,int bus=3,float pitch=1,float delay=0){
 PlayAt(score.Get(key),at,amount,bus,pitch,delay);
 }
 void DoorAudio(bool open){
 if(!talk||openBefore==open)return;
 openBefore=open;Fx("slide",new(0,1,0),.53f,3,open?1:.86f);
 if(open)Fx("bell",new(0,2,0),.23f,3,1,.21f);
 }
 readonly System.Random soundRandom=new(312);
 void AudioTick(){
 if(!d.calm&&d.fear>=22&&pulseAt<d.elapsed){
 float a=d.fear*.01f;pulseAt=d.elapsed+ClockSpeed*Mathf.Lerp(1.16f,.48f,a);
 PlayAt(score.Get("beat"),P,.15f+.51f*a,3,.9f+.35f*a,0,0);
 }
 if(d.inside&&dropAt<d.elapsed){dropAt=d.elapsed+3+soundRandom.Next(6);Fx("drip",new(1,-8,9),.61f,1);}
 if(d.weather==2&&weatherAt<d.elapsed){weatherAt=d.elapsed+ClockSpeed*(11+soundRandom.Next(23));flashTime=Time.unscaledTime;PlayAt(score.Get("thunder"),new(10,9,-14),.86f,1,.95f,0,.49f,74);}
 if(passAt<d.elapsed){passAt=d.elapsed+36+soundRandom.Next(48);PlayAt(score.Get("pass"),new(-6,1,-17),.61f,1,1,0,.87f,58);}
 }

}
