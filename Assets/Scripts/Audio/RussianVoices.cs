using UnityEngine;
using System.Collections.Generic;
public partial class GameManager {

 sealed class LibraryPCM {
 readonly Dictionary<string,(int start,int count)> entries=new();
 readonly Dictionary<string,AudioClip> cache=new();
 readonly Queue<string> recent=new();
 readonly byte[] raw;readonly int capacity;
 public int Count=>entries.Count;
 public bool Has(string key)=>entries.ContainsKey(key);
 public LibraryPCM(string name,int max){
 capacity=max;var file=Resources.Load<TextAsset>(name);raw=file.bytes;Resources.UnloadAsset(file);
 using var reader=new System.IO.BinaryReader(new System.IO.MemoryStream(raw));
 while(reader.BaseStream.Position<raw.Length){
 string key=reader.ReadString();int length=reader.ReadInt32();
 entries.Add(key,((int)reader.BaseStream.Position,length));
 reader.BaseStream.Position+=2*length;
 }
 }
 public AudioClip Get(string key){
 if(cache.TryGetValue(key,out var clip))return clip;
 var (start,count)=entries[key];
 float[] data=new float[count];
 for(int i=0,j=start;i<count;i++,j+=2)data[i]=(short)(raw[j]|raw[j+1]<<8)/32768f;
 clip=AudioClip.Create(key,count,1,22050,false);clip.SetData(data,0);
 if(cache.Count>=capacity){string drop=recent.Dequeue();Object.Destroy(cache[drop]);cache.Remove(drop);}
 cache.Add(key,clip);recent.Enqueue(key);return clip;
 }
 }
 LibraryPCM russian,score;
 struct LineRU {
 public string id;public int fx;public Vector3? place;
 public LineRU(string key,int filter=0,Vector3? p=null){id=key;fx=filter;place=p;}
 }
 readonly Queue<LineRU> speech=new();
 AudioSource talk;AudioLowPassFilter voiceCut;AudioHighPassFilter voiceBass;AudioEchoFilter voiceEcho;
 bool reading;float wordDelay,lineGain;
 string Hero=>N.name==1||N.name==3?"i":"p";
 bool Speaking=>talk&&(talk.isPlaying||speech.Count>0);
 
 void VoiceSetup(){
 russian=new LibraryPCM("DialogueRU",24);
 talk=Group("Русская речь",Vector3.zero).gameObject.AddComponent<AudioSource>();talk.priority=0;talk.playOnAwake=false;
 talk.dopplerLevel=0;talk.minDistance=3;talk.maxDistance=45;talk.rolloffMode=AudioRolloffMode.Linear;
 voiceCut=talk.gameObject.AddComponent<AudioLowPassFilter>();
 voiceBass=talk.gameObject.AddComponent<AudioHighPassFilter>();
 voiceEcho=talk.gameObject.AddComponent<AudioEchoFilter>();voiceEcho.delay=147;voiceEcho.decayRatio=.22f;
 }
 void Silence(){
 if(!talk)return;talk.Stop();voiceEcho.enabled=false;speech.Clear();wordDelay=0;reading=false;
 }
 void Voice(string key,int filter=0,Vector3? point=null,bool optional=false){
 if(!talk||optional&&Speaking)return;
 Silence();AppendLine(key,filter,point);VoiceTick();
 }
 void AppendLine(string key,int filter=0,Vector3? point=null){speech.Enqueue(new LineRU(key,filter,point));}
 void VoiceTick(){
 if(!talk)return;
 if(talk.isPlaying)wordDelay=Time.unscaledTime+(screen=="На линии"?.28f:.16f);
 else if(speech.Count>0&&Time.unscaledTime>=wordDelay){
 var next=speech.Dequeue();int fx=next.fx;
 talk.clip=russian.Get(next.id);
 talk.transform.position=next.place??eye.transform.position;
 talk.spatialBlend=next.place.HasValue?(fx==2?.39f:.81f):0;
 float high=fx==1?4580:fx==2?4300:fx==3?5200:fx==4?2400:15800;
 if(next.place.HasValue&&BehindWall(talk.transform.position))high=Mathf.Min(high,1750);
 voiceCut.cutoffFrequency=high;voiceBass.cutoffFrequency=fx==1?195:fx==2?225:82;
 voiceEcho.enabled=fx==2||fx==4;voiceEcho.wetMix=fx==2?.19f:.29f;
 lineGain=fx==1?.99f:.87f;
 talk.volume=vol[2]*lineGain;talk.Play();
 }
 talk.volume=vol[2]*lineGain;
 }
 void PlayCall(bool replay){
 int n=S.replies[logIndex];Voice("c"+logIndex+"_0",1);
 if(replay&&n>0)AnswerVoice(n);
 }
 void AnswerVoice(int n){
 string stem="c"+logIndex+"_";
 AppendLine(stem+n+Hero);
 AppendLine(logIndex==12&&!S.identity?"unseen"+(n-1):stem+(n+2),1);
 }
 void PageSound(string dest){
 if(!talk)return;
 if(reading||dest=="Финал"||dest=="Ночная смена"||dest=="Инструктаж"||dest=="Пауза")Silence();
 if(dest=="На линии"){skippedCall=false;PlayCall(true);reading=true;}
 if(dest=="Финал"){Voice("end"+d.ending);reading=true;}
 }
 void ReadAloud(string key,int fx=0){Voice(key,fx);reading=true;}
 void ReadRules(){
 if(Speaking&&reading){Silence();return;}
 Voice("rule0",3);for(int i=1;i<12;i++)AppendLine("rule"+i,3);reading=true;
 }
 void SpeakShopper(CustomerData c,string part){
 if(c.anomaly==29&&part=="pay")return;
 string key=part=="hello"?c.anomaly==28?"missing":"npc"+c.type:
 part=="pay"?c.anomaly==27?"future":c.anomaly==28?"yesterday":(c.card?"card":"cash")+c.type:"bye"+c.type;
 Voice(key,c.type>=8?4:0,c.pos+Vector3.up*1.52f,true);
 }

}
